// Room 3, the tower. "C1" is criterion 1 in Docs/Specs/room-03.md. Run it from Room03.
List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}

Rigidbody2D body = null, one = null, two = null;
Health hp = null;

// A fresh Room03: platform 1 stands at the right end and platform 2 at the left end.
IEnumerator Fresh()
{
    ReleaseAll();
    SceneManager.LoadScene("Room03");
    yield return null;
    yield return Until(() => Scene() == "Room03", 5f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    var platforms = All<MovingPlatform>();
    platforms.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
    one = platforms[0].GetComponent<Rigidbody2D>();
    two = platforms[1].GetComponent<Rigidbody2D>();
}

void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }
void ShootersOff() { foreach (var s in All<Shooter>()) s.enabled = false; }
void EnemiesOff() { ShootersOff(); foreach (var c in All<Chaser>()) c.enabled = false; }
string At(Vector2 p) => $"({p.x:F2}, {p.y:F2})";
bool Stands(float y) => Near(body.position.y, y, 0.05f) && Mathf.Abs(body.linearVelocity.y) < 0.01f;

// A full jump in one direction. The key is let go above stopX, so it comes down there.
IEnumerator JumpTo(Key side, System.Func<float> stopX)
{
    Hold(side); Hold(Key.Space);
    yield return Until(() => side == Key.D ? body.position.x >= stopX() : body.position.x <= stopX(), 1f);
    Release(side);
    yield return Wait(0.2f);
    yield return Until(() => Mathf.Abs(body.linearVelocity.y) < 0.01f, 2f);
    ReleaseAll();
    yield return Wait(0.06f);
}

IEnumerator RunTo(Key side, float x)
{
    Hold(side);
    yield return Until(() => side == Key.D ? body.position.x >= x : body.position.x <= x, 4f);
    Release(side);
    yield return Wait(0.06f);
}

void Link(Component target, string field, Object value)
{
    var link = new UnityEditor.SerializedObject(target);
    link.FindProperty(field).objectReferenceValue = value;
    link.ApplyModifiedPropertiesWithoutUndo();
}

IEnumerator Run()
{
    // C1: the layout
    yield return Fresh();
    int holes = 0;
    for (float x = -10.75f; x < 11f; x += 0.5f) if (!Physics2D.OverlapPoint(new Vector2(x, -4.5f))) holes++;
    Check("C1: the floor has no hole", holes == 0, $"{holes} holes");
    Check("C1: the player starts at x -9 with 3 HP", Near(body.position.x, -9f, 0.02f) && hp.Current == 3, $"{At(body.position)}, HP {hp.Current}");
    var chasers = All<Chaser>();
    var shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    Check("C1: one Chaser at x 4, Shooters at (-9.5, 1.5) and on platform 2",
        chasers.Count == 1 && shooters.Count == 2 && Near(chasers[0].transform.position.x, 4f, 0.01f)
        && Near(shooters[0].transform.position.x, -9.5f, 0.01f) && Near(shooters[0].transform.position.y, 1.5f, 0.01f)
        && Near(shooters[1].transform.position.x, two.position.x + 1f, 0.05f) && Near(shooters[1].transform.position.y, 4f, 0.01f),
        $"Shooters at {At(shooters[0].transform.position)} and {At(shooters[1].transform.position)}");
    var door = Comp<Door>();
    Check("C1: the door is closed and at the top right", Near(door.transform.position.x, 11.5f, 0.01f) && Near(door.transform.position.y, 5.25f, 0.01f) && !door.GetComponent<SpriteRenderer>().enabled, "at " + At(door.transform.position));
    var cam = Comp<Camera>();
    var lowLeft = cam.ViewportToWorldPoint(Vector3.zero);
    var highRight = cam.ViewportToWorldPoint(Vector3.one);
    Check("C1: the camera shows the whole room", lowLeft.x <= -11f && highRight.x >= 11.95f && lowLeft.y <= -4.9f && highRight.y >= 7.5f, $"from {At(lowLeft)} to {At(highRight)}");

    // C2 and C12: one crossing of both platforms, with Shooter 2 on platform 2
    var rider = shooters[1].transform;
    var seen = new HashSet<PaintBlob>();
    float worstPair = 0f, worstRider = 0f, worstBlob = 0f, left = -1f, arrived = -1f, back = -1f;
    while (Time.timeSinceLevelLoad < 4.6f)
    {
        worstPair = Mathf.Max(worstPair, Mathf.Abs(one.position.x + two.position.x));
        worstRider = Mathf.Max(worstRider, Mathf.Abs(rider.position.x - two.transform.position.x - 1f));
        float v = one.linearVelocity.x;
        if (left < 0f && v < 0f) left = Time.timeSinceLevelLoad;
        if (left > 0f && arrived < 0f && v == 0f) arrived = Time.timeSinceLevelLoad;
        if (arrived > 0f && back < 0f && v > 0f) back = Time.timeSinceLevelLoad;
        foreach (var blob in All<PaintBlob>())
            if (seen.Add(blob) && blob.transform.position.y > 3f)
                worstBlob = Mathf.Max(worstBlob, Vector2.Distance(blob.transform.position, rider.position));
        yield return null;
    }
    Check("C2: it waits 0.5 s, crosses in 2.7 s and waits 0.5 s again", Near(left, 0.5f, 0.06f) && Near(arrived - left, 2.73f, 0.06f) && Near(back - arrived, 0.5f, 0.06f), $"starts at {left:F2}, {arrived - left:F2} s to cross, waits {back - arrived:F2} s");
    Check("C2: the platforms are always opposite each other", worstPair < 0.01f, $"off by {worstPair:F3}");
    Check("C12: Shooter 2 stays on its spot of platform 2 and fires from there", worstRider < 0.02f && seen.Count == 4 && worstBlob < 0.3f, $"off by {worstRider:F3}, {seen.Count} blobs, first seen {worstBlob:F2} from it");

    // C3, C4, C8, C9: the whole way up with the keys, from the start to the door
    yield return Fresh();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var target in root.GetComponentsInChildren<Health>())
            if (target != hp) target.TakeDamage(99);
    float began = Time.time;
    yield return RunTo(Key.D, 5f);
    yield return JumpTo(Key.D, () => 8f);
    Check("C3: a full jump from the floor lands on the right ledge", Stands(-0.75f) && body.position.x > 6.5f, "lands at " + At(body.position));
    yield return RunTo(Key.A, 7.5f);
    yield return Until(() => one.position.x >= 4.09f, 8f);
    yield return JumpTo(Key.A, () => one.position.x + 0.6f);
    Check("C4: a full jump lands on platform 1 at its right end", Stands(1.25f) && Mathf.Abs(body.position.x - one.position.x) < 2f, $"lands at {At(body.position)}, platform at {one.position.x:F2}");
    yield return Until(() => one.position.x <= -4.09f, 5f);
    yield return JumpTo(Key.A, () => -8f);
    Check("C8: a jump from platform 1 lands on the left ledge", Stands(1.75f) && body.position.x < -6.5f, "lands at " + At(body.position));
    yield return Until(() => two.position.x <= -4.09f, 8f);
    yield return JumpTo(Key.D, () => two.position.x - 0.5f);
    Check("C8: a full jump from the left ledge lands on platform 2", Stands(4.25f) && Mathf.Abs(body.position.x - two.position.x) < 2f, $"lands at {At(body.position)}, platform at {two.position.x:F2}");
    yield return Until(() => two.position.x >= 4.09f, 5f);
    yield return JumpTo(Key.D, () => 8f);
    Check("C9: a jump from platform 2 lands on the top ledge", Stands(5f) && body.position.x > 6.5f, "lands at " + At(body.position));
    Hold(Key.D);
    yield return Until(() => Scene() != "Room03", 3f);
    ReleaseAll();
    Check("Door: the way up ends in the door, with 3 HP", Scene() == "PaintingReveal", $"scene {Scene()} after {Time.time - began:F1} s");

    // C5: standing still on platform 1 for a whole crossing, the stop and the way back
    yield return Fresh();
    EnemiesOff();
    Place(one.position.x + 0.8f, 1.25f);
    yield return Wait(0.2f);
    float spot = body.position.x - one.position.x, slid = 0f, high = 0f;
    while (Time.timeSinceLevelLoad < 5.5f)
    {
        slid = Mathf.Max(slid, Mathf.Abs(body.position.x - one.position.x - spot));
        high = Mathf.Max(high, Mathf.Abs(body.position.y - 1.25f));
        yield return null;
    }
    Check("C5: the player stays on the same spot of the platform, also at the turn", slid <= 0.1f && high < 0.05f && one.position.x > -2f && one.linearVelocity.x > 0f, $"slides {slid:F3}, height off by {high:F3}, platform back at {one.position.x:F2}");

    // C6: running with and against the platform (it moves right now)
    Hold(Key.D);
    yield return Wait(0.1f);
    float with = body.linearVelocity.x;
    ReleaseAll();
    Hold(Key.A);
    yield return Wait(0.1f);
    float against = body.linearVelocity.x;
    ReleaseAll();
    Check("C6: D runs at 10 and A at 4 on a platform that moves right", Near(with, 10f, 0.05f) && Near(against, -4f, 0.05f), $"{with:F2} and {against:F2} units/s");

    // C7: a jump straight up
    yield return Fresh();
    EnemiesOff();
    Place(one.position.x, 1.25f);
    yield return Until(() => one.position.x < 3.8f, 2f);
    spot = body.position.x - one.position.x;
    Hold(Key.Space);
    yield return Wait(0.2f);
    bool flew = body.position.y > 2f;
    yield return Until(() => Stands(1.25f), 2f);
    ReleaseAll();
    Check("C7: a jump straight up lands on the same spot of the moving platform", flew && Near(body.position.x - one.position.x, spot, 0.2f) && one.linearVelocity.x < 0f, $"off by {Mathf.Abs(body.position.x - one.position.x - spot):F3}");

    // C10: the top ledge can't be reached from platform 1
    yield return Fresh();
    EnemiesOff();
    Place(one.position.x + 1.4f, 1.25f);
    yield return Wait(0.1f);
    float top = -10f;
    bool reached = false;
    Hold(Key.D); Hold(Key.Space);
    float end = Time.time + 1.5f;
    while (Time.time < end) { top = Mathf.Max(top, body.position.y); reached |= Stands(5f); yield return null; }
    ReleaseAll();
    Check("C10: no full jump from platform 1 reaches the top ledge", !reached && body.position.y < 0f, $"highest y {top:F2} (the ledge needs 5.00), ends at {At(body.position)}");

    // C11: a fall costs no HP, and the speed of the platform is gone on the floor
    yield return Fresh();
    EnemiesOff();
    Place(two.position.x, 4.25f);
    yield return Wait(0.1f);
    Hold(Key.D);
    yield return Until(() => body.position.y < 3.5f, 2f);
    ReleaseAll();
    yield return Until(() => Stands(-3.25f), 2f);
    yield return Wait(0.1f);
    Check("C11: a fall from platform 2 ends on the floor with 3 HP, standing still", Stands(-3.25f) && hp.Current == 3 && Mathf.Abs(body.linearVelocity.x) < 0.01f, $"{At(body.position)}, HP {hp.Current}, speed {body.linearVelocity.x:F2}");

    // C11: with the Chaser alive, it waits under the player, and landing on it costs 1 HP
    yield return Fresh();
    ShootersOff();
    Place(one.position.x - 1f, 1.25f);
    yield return Wait(0.3f);
    Hold(Key.A);
    yield return Until(() => body.position.y < 0.5f, 2f);
    ReleaseAll();
    yield return Until(() => Stands(-3.25f), 2f);
    yield return Wait(0.4f);
    Check("C11: landing next to the living Chaser costs 1 HP", hp.Current == 2, $"HP {hp.Current}, player at {At(body.position)}, Chaser at {At(Comp<Chaser>().transform.position)}");

    // C9: the last jump from three more spots on platform 2
    foreach (float offset in new[] { -0.5f, 0.5f, 1.4f })
    {
        yield return Fresh();
        EnemiesOff();
        yield return Until(() => two.position.x >= 4.09f, 5f);
        Place(two.position.x + offset, 4.25f);
        yield return Wait(0.1f);
        yield return JumpTo(Key.D, () => 8f);
        Check($"C9: the last jump works from {offset} on platform 2", Stands(5f) && body.position.x > 6.5f, "lands at " + At(body.position));
    }

    // Edge case: jumping into the underside of a platform
    yield return Fresh();
    EnemiesOff();
    Place(one.position.x, -3.25f);
    yield return Wait(0.1f);
    Hold(Key.Space);
    top = -10f;
    end = Time.time + 1.2f;
    while (Time.time < end) { top = Mathf.Max(top, body.position.y); yield return null; }
    ReleaseAll();
    Check("Edge: the underside of a platform stops a jump", Near(top, -0.75f, 0.05f) && Stands(-3.25f), $"highest y {top:F2}, then back at {At(body.position)}");

    // Edge case: running off a moving platform keeps its speed in the air
    yield return Fresh();
    EnemiesOff();
    Place(two.position.x + 1.4f, 4.25f);
    yield return Until(() => two.linearVelocity.x > 0f, 2f);
    yield return Wait(0.1f);
    Hold(Key.D);
    yield return Until(() => body.position.y < 3.8f, 2f);
    ReleaseAll();
    yield return Frames(3);
    yield return Wait(0.05f);
    Check("Edge: in the air the player keeps the platform's speed", Near(body.linearVelocity.x, 3f, 0.05f) && body.position.y > -3f, $"{body.linearVelocity.x:F2} units/s at {At(body.position)}");

    // C13: killing Shooter 2 with the brush while the platform moves
    yield return Fresh();
    foreach (var c in All<Chaser>()) c.enabled = false;
    shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    var riderHp = shooters[1].GetComponent<Health>();
    Place(two.position.x - 0.6f, 4.25f);
    yield return Until(() => two.linearVelocity.x > 0f, 2f);
    yield return Wait(0.2f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.J); yield return Wait(0.15f); }
    Check("C13: two swings kill Shooter 2 while the platform moves", riderHp.IsDead && two.linearVelocity.x > 0f, $"HP {riderHp.Current}, platform at {two.linearVelocity.x:F1} units/s");

    // C14: the door needs all three enemies
    yield return Fresh();
    var glow = Comp<Door>().GetComponent<SpriteRenderer>();
    var enemies = new List<Health> { Comp<Chaser>().GetComponent<Health>() };
    foreach (var s in All<Shooter>()) enemies.Add(s.GetComponent<Health>());
    enemies[0].TakeDamage(99);
    enemies[1].TakeDamage(99);
    yield return Wait(2f);
    Check("C14: the door stays closed with one enemy left", !glow.enabled, "glow " + glow.enabled);
    enemies[2].TakeDamage(99);
    float killed = Time.time;
    yield return Until(() => glow.enabled, 3f);
    Check("C14: the door opens 0.5 s after the last enemy", glow.enabled && Near(Time.time - killed, 0.5f, 0.06f), $"{Time.time - killed:F2} s");

    // C18: the speed comes from the config. A copy is used, so the asset never changes.
    yield return Fresh();
    var slow = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<RoomConfig>("Assets/_Game/Config/RoomConfig.asset"));
    slow.platformSpeed = 1f;
    Link(one.GetComponent<MovingPlatform>(), "config", slow);
    yield return Wait(1f);
    Check("C18: with platformSpeed 1 the platform moves at 1 unit/s", Near(one.linearVelocity.x, -1f, 0.01f) && Near(two.linearVelocity.x, 3f, 0.01f), $"{one.linearVelocity.x:F2} units/s, the other one {two.linearVelocity.x:F2}");

    // Edge case: the Chaser stays on the floor under a player who is high up
    yield return Fresh();
    ShootersOff();
    var legs = Comp<Chaser>().GetComponent<Rigidbody2D>();
    Place(9f, 5f);
    float highest = -10f;
    end = Time.time + 2f;
    while (Time.time < end) { highest = Mathf.Max(highest, legs.position.y); yield return null; }
    Check("Edge: the Chaser waits on the floor under the player", Near(legs.position.x, 9f, 0.1f) && Near(highest, -3.5f, 0.01f), $"at {At(legs.position)}, highest y {highest:F2}");

    // Edge case: the space between a platform and a ledge is wide enough to fall through
    yield return Fresh();
    EnemiesOff();
    Place(-6.3f, 5.5f);
    yield return Until(() => Stands(-3.25f), 3f);
    Check("Edge: the player fits through the space next to a platform", Stands(-3.25f) && Near(body.position.x, -6.3f, 0.2f), "at " + At(body.position));

    // Edge case: a platform's side pushes the player along
    yield return Fresh();
    EnemiesOff();
    yield return Until(() => two.linearVelocity.x > 0f, 2f);
    yield return Wait(0.3f);
    body.gravityScale = 0f;
    Place(two.position.x + 2.3f, 3.25f);
    yield return Wait(0.6f);
    float gap = body.position.x - two.position.x;
    Check("Edge: the side of a platform pushes the player along", Near(gap, 2f, 0.1f), $"player {gap:F2} right of the platform's centre");

    // Edge case: dying on a platform
    yield return Fresh();
    EnemiesOff();
    Place(one.position.x, 1.25f);
    yield return Until(() => one.position.x < 3.5f, 2f);
    float diedAt = body.position.x;
    hp.TakeDamage(99);
    var old = body;
    yield return Wait(0.6f);
    Check("Edge: a player who dies on a platform stays there, and the platform moves on", Near(body.position.x, diedAt, 0.1f) && one.position.x < diedAt - 1f, $"player at {body.position.x:F2}, platform at {one.position.x:F2}");
    yield return Until(() => !old, 2f);
    yield return Frames(2);
    one = All<MovingPlatform>().Find(p => p.transform.position.y < 2f).GetComponent<Rigidbody2D>();
    Check("Edge: Room03 restarts with the platforms at their first ends and 3 HP", !old && Scene() == "Room03" && Near(one.position.x, 4.1f, 0.05f) && Comp<PlayerController>().GetComponent<Health>().Current == 3, $"scene {Scene()}, platform 1 at {one.position.x:F2}");
}

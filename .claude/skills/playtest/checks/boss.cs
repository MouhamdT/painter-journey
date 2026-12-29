// The boss, the Grey. "C1" is criterion 1 in Docs/Specs/boss.md. Run it from BossRoom.
List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}

Rigidbody2D body = null, rb = null;
Health hp = null, bossHp = null;
Boss boss = null;
SpriteRenderer eye = null, skin = null;
float loadedAt = 0f;

IEnumerator Fresh()
{
    ReleaseAll();
    SceneManager.LoadScene("BossRoom");
    yield return null;
    yield return Until(() => Scene() == "BossRoom", 5f);
    Find();
    loadedAt = Time.time;
}

void Find()
{
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    boss = Comp<Boss>();
    rb = boss.GetComponent<Rigidbody2D>();
    bossHp = boss.GetComponent<Health>();
    eye = boss.transform.Find("Pose/Eye").GetComponent<SpriteRenderer>();
    skin = boss.transform.Find("Pose/Body").GetComponent<SpriteRenderer>();
}

// Starts a fresh fight with this attack first (0 dash, 1 slam, 2 shots) and the player at x.
IEnumerator Fight(int attack, float x)
{
    yield return Fresh();
    var field = typeof(Boss).GetField("attack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    field.SetValue(boss, System.Enum.ToObject(field.FieldType, attack));
    Place(x, -3.24f);
}

void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }
string At(Vector2 p) => $"({p.x:F2}, {p.y:F2})";
bool Same(Color a, string hex) { ColorUtility.TryParseHtmlString(hex, out var b); return Near(a.r, b.r, 0.02f) && Near(a.g, b.g, 0.02f) && Near(a.b, b.b, 0.02f); }
string Eye() => !eye.enabled ? "none" : Same(eye.color, "#F2D27A") ? "yellow" : Same(eye.color, "#E0603A") ? "orange" : Same(eye.color, "#F0DFB8") ? "cream" : "wrong";
bool Moves() => rb.linearVelocity.sqrMagnitude > 0.01f;
IEnumerator UntilEye(string color) { yield return Until(() => Eye() == color, 6f); }
IEnumerator UntilMoves() { yield return Until(() => Moves(), 4f); }
IEnumerator UntilStill() { yield return Until(() => !Moves(), 4f); }

// What the camera really shows at some places.
Color[] Seen(params Vector2[] places)
{
    var cam = Comp<Camera>();
    var target = new RenderTexture(960, 540, 24);
    cam.targetTexture = target;
    cam.Render();
    var before = RenderTexture.active;
    RenderTexture.active = target;
    var picture = new Texture2D(960, 540, TextureFormat.RGB24, false);
    picture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
    picture.Apply();
    var colors = new Color[places.Length];
    for (int i = 0; i < places.Length; i++)
    {
        Vector3 view = cam.WorldToViewportPoint(places[i]);
        colors[i] = picture.GetPixel((int)(view.x * 960f), (int)(view.y * 540f));
    }
    cam.targetTexture = null;
    RenderTexture.active = before;
    Object.Destroy(picture);
    target.Release();
    Object.Destroy(target);
    return colors;
}
float Strength(Color c) => Mathf.Max(c.r, c.g, c.b) - Mathf.Min(c.r, c.g, c.b);

IEnumerator Run()
{
    // C1, C2, C4: the start and the first dash, with the player standing in the middle
    yield return Fresh();
    var glow = Comp<Door>().GetComponent<SpriteRenderer>();
    Check("C1: player at x -9 with 3 HP, boss at x 5 with 12 HP, door closed", Near(body.position.x, -9f, 0.02f) && hp.Current == 3 && Near(rb.position.x, 5f, 0.01f) && bossHp.Current == 12 && !glow.enabled, $"{At(body.position)}, {At(rb.position)}, HP {hp.Current} and {bossHp.Current}");
    Place(0f, -3.24f);
    yield return UntilEye("yellow");
    float warned = Time.time - loadedAt;
    float t = Time.time;
    yield return UntilMoves();
    float warning = Time.time - t;
    float speed = Mathf.Abs(rb.linearVelocity.x);
    yield return UntilStill();
    float stopped = Time.time;
    Check("C2: the first warning comes after 1.5 s, lasts 0.6 s, and the dash has speed 14", Near(warned, 1.5f, 0.06f) && Near(warning, 0.6f, 0.04f) && Near(speed, 14f, 0.01f), $"{warned:F2} s, {warning:F2} s, speed {speed:F1}");
    Check("C3: standing still costs exactly 1 HP", hp.Current == 2, "HP " + hp.Current);
    Check("C4: it stops 3 units past the player with an empty hood", Near(rb.position.x, -3f, 0.05f) && Eye() == "none", $"x {rb.position.x:F2}, eye {Eye()}");
    yield return UntilEye("cream");
    Check("C4: it rests for 1.2 s, then the slam comes", Near(Time.time - stopped, 1.2f, 0.04f), $"{Time.time - stopped:F2} s");
    hp.Initialize(50); // enough to stand through the next two attacks
    yield return UntilEye("none");
    yield return UntilEye("orange");
    yield return UntilEye("none");
    yield return UntilEye("yellow");
    Check("The order is dash, slam, shots, then the dash again", Eye() == "yellow", "eye " + Eye());

    // C3: the jump over the dash, with the player 10 units away
    string early = "";
    bool over = true;
    foreach (float wait in new[] { 0.06f, 0.2f, 0.34f })
    {
        yield return Fight(0, -5f);
        yield return UntilMoves();
        yield return Wait(wait);
        Hold(Key.W);
        yield return UntilStill();
        bool passed = rb.position.x < body.position.x - 2.9f;
        yield return Wait(0.9f);
        ReleaseAll();
        over &= passed && hp.Current == 3;
        early += $"{wait:F2} s: HP {hp.Current}, boss at {rb.position.x:F1}; ";
    }
    Check("C3: a jump 0.06 to 0.34 s after the start clears the dash from 10 units away", over, early);

    // Edge cases of the dash
    yield return Fight(0, -5f);
    yield return UntilMoves();
    yield return Wait(0.12f);
    Hold(Key.D); Hold(Key.W);
    yield return Wait(1.1f);
    ReleaseAll();
    Check("Edge: jumping toward the dash works too", hp.Current == 3 && body.position.x > -3f, $"HP {hp.Current}, player at {At(body.position)}");
    yield return Fight(0, 0f);
    yield return UntilMoves();
    Hold(Key.A);
    yield return UntilStill();
    ReleaseAll();
    Check("Edge: running away from the dash doesn't help", hp.Current == 2, $"HP {hp.Current}, boss at {rb.position.x:F1}, player at {body.position.x:F1}");
    yield return Fight(0, -10.4f);
    yield return UntilMoves();
    yield return Wait(0.55f);
    Hold(Key.W);
    yield return Wait(1.2f);
    ReleaseAll();
    Check("Edge: the jump works at the wall, and landing on the resting boss is harmless", hp.Current == 3 && Near(rb.position.x, -10.2f, 0.02f), $"HP {hp.Current}, boss at {rb.position.x:F2}");
    yield return Fight(0, 0f);
    yield return UntilEye("yellow");
    yield return Wait(0.3f);
    Place(9f, -3.24f);
    yield return UntilMoves();
    Check("Edge: the boss turns with the player during the warning", rb.linearVelocity.x > 0f, $"speed {rb.linearVelocity.x:F1}");

    foreach (bool jumps in new[] { false, true })
    {
        yield return Fight(0, -10.45f);
        rb.position = new Vector2(-10.2f, -2.8f);
        boss.transform.position = new Vector3(-10.2f, -2.8f, 0f);
        yield return UntilEye("yellow");
        yield return Wait(0.3f);
        if (jumps) Hold(Key.W);
        yield return Wait(1.3f);
        ReleaseAll();
        if (jumps) Check("Edge: jumping in the corner clears the dash", hp.Current == 3, "HP " + hp.Current);
        else Check("Edge: the corner behind the boss isn't safe: it dashes into the room", rb.position.x > -8f && hp.Current == 2, $"boss at {rb.position.x:F2}, HP {hp.Current}");
    }

    // C9: touching it outside an attack
    yield return Fight(0, 5f);
    yield return Wait(1.9f);
    Check("C9: standing inside the boss while it rests and warns is harmless", hp.Current == 3 && !Moves(), $"HP {hp.Current}, eye {Eye()}");

    // C7: the shots
    yield return Fight(2, -5f);
    yield return UntilEye("orange");
    t = Time.time;
    var seen = new HashSet<PaintBlob>();
    var times = new List<float>();
    while (Time.time < t + 1.7f)
    {
        foreach (var b in All<PaintBlob>()) if (seen.Add(b)) times.Add(Time.time - t);
        yield return null;
    }
    Check("C7: three shots, 0.5, 0.9 and 1.3 s after the warning starts", times.Count == 3 && Near(times[0], 0.5f, 0.05f) && Near(times[1], 0.9f, 0.05f) && Near(times[2], 1.3f, 0.05f), string.Join(", ", times.ConvertAll(x => x.ToString("F2"))));
    yield return Fight(2, -5f);
    yield return UntilEye("orange");
    int swats = 0;
    t = Time.time;
    while (Time.time < t + 3f)
    {
        foreach (var b in All<PaintBlob>())
            if (b.transform.position.x - body.position.x < 1.9f) { yield return Tap(Key.Space); swats++; yield return Wait(0.12f); break; }
        yield return null;
    }
    Check("C7: the brush washes all three away", hp.Current == 3 && swats == 3, $"HP {hp.Current}, {swats} swings");
    yield return Fight(2, 3.3f);
    yield return UntilEye("orange");
    yield return Wait(2f);
    Check("C7: standing next to the boss, the first shot that hits is the last one", hp.Current == 2, "HP " + hp.Current);
    yield return Fight(2, 3.3f);
    yield return UntilEye("orange");
    yield return Wait(0.1f);
    Hold(Key.A);
    yield return Wait(0.4f);
    Release(Key.A);
    yield return Tap(Key.D);
    t = Time.time;
    while (Time.time < t + 2f)
    {
        foreach (var b in All<PaintBlob>())
            if (Mathf.Abs(b.transform.position.x - body.position.x) < 1.9f) { yield return Tap(Key.Space); yield return Wait(0.12f); break; }
        yield return null;
    }
    Check("C7: from close up, stepping back during the warning and washing keeps all HP", hp.Current == 3, "HP " + hp.Current);
    yield return Fight(2, 2.6f);
    yield return Until(() => All<PaintBlob>().Count > 0, 4f);
    var near = All<PaintBlob>()[0];
    yield return Until(() => !near || Mathf.Abs(near.transform.position.y - body.position.y) < 0.8f, 1f);
    yield return Tap(Key.Space);
    Check("Edge: one swing hits the boss and washes a shot away", !near && bossHp.Current == 11 && hp.Current == 3, $"boss HP {bossHp.Current}, HP {hp.Current}");

    yield return Fight(1, 5f);
    yield return UntilMoves();
    int crouching = hp.Current;
    Place(-5f, -3.24f);
    yield return UntilEye("none"); // not UntilStill: straight up, it stands still at the top for a moment
    yield return Wait(0.3f);
    Place(rb.position.x, -3.24f);
    yield return UntilEye("orange");
    yield return Wait(0.4f);
    Check("C9: the crouch, the rest after a slam and the orange warning are harmless too", crouching == 3 && hp.Current == 3, $"HP {crouching}, then {hp.Current}");

    // C5 and C6: the slam misses a player who walks away, and the splash can be jumped
    yield return Fight(1, -2f);
    yield return UntilEye("cream");
    t = Time.time;
    yield return UntilMoves();
    float crouched = Time.time - t;
    t = Time.time;
    Hold(Key.A);
    float top = -9f;
    while (Moves() && Time.time < t + 3f) { top = Mathf.Max(top, rb.position.y); yield return null; }
    float flew = Time.time - t;
    ReleaseAll();
    Check("C5: it crouches 0.5 s and lands 0.9 s later where the player was", Near(crouched, 0.5f, 0.04f) && Near(flew, 0.9f, 0.04f) && Near(rb.position.x, -2f, 0.05f) && Near(rb.position.y, -2.8f, 0.02f) && Near(top, 2.2f, 0.1f), $"{crouched:F2} s, {flew:F2} s, lands at {At(rb.position)}, top y {top:F2}");
    Check("C5: walking away costs no HP", hp.Current == 3, "HP " + hp.Current);
    yield return Frames(2);
    var waves = All<PaintBlob>();
    bool both = waves.Count == 2 && waves[0].GetComponent<Rigidbody2D>().linearVelocity.x * waves[1].GetComponent<Rigidbody2D>().linearVelocity.x < 0f;
    Check("C6: two splashes run along the floor, one to each side", both && Near(waves[0].transform.position.y, -3.7f, 0.05f), $"{waves.Count} splashes");
    yield return Until(() => { foreach (var b in All<PaintBlob>()) if (Mathf.Abs(b.transform.position.x - body.position.x) < 2f) return true; return false; }, 3f);
    Hold(Key.W);
    yield return Wait(1.1f);
    ReleaseAll();
    Check("C6: jumping over the splash costs no HP", hp.Current == 3, "HP " + hp.Current);

    // C8: the slam hits
    yield return Fight(1, -2f);
    yield return UntilMoves();
    yield return UntilStill();
    yield return Frames(3);
    int splashes = All<PaintBlob>().Count;
    yield return Wait(0.5f);
    Check("C8: a slam that hits costs exactly 1 HP and makes no splash", hp.Current == 2 && splashes == 0, $"HP {hp.Current}, {splashes} splashes");
    yield return Fight(1, 5f);
    yield return UntilMoves();
    yield return Wait(0.3f);
    int rising = hp.Current;
    Hold(Key.A);
    yield return UntilEye("none");
    ReleaseAll();
    Check("Edge: the rise is harmless from inside, and there is time to walk away", rising == 3 && hp.Current == 3, $"HP {rising}, then {hp.Current}");
    yield return Fight(1, 10.4f);
    yield return UntilMoves();
    yield return UntilStill();
    Check("Edge: near a wall it lands as close as it fits", Near(rb.position.x, 10.2f, 0.05f), $"x {rb.position.x:F2}");

    // C10, C11: hits, protection, and the color of the wall
    yield return Fight(0, -9f);
    // Two plain places inside the painting
    var sky = new Vector2(-1f, 4.8f);
    var grass = new Vector2(-3.5f, -1.2f);
    var c = Seen(sky, grass);
    float grey = Mathf.Max(Strength(c[0]), Strength(c[1]));
    bossHp.TakeDamage(1);
    bossHp.TakeDamage(1);
    bool cream = skin.sharedMaterial.name == "Flash" && Same(skin.color, "#F0DFB8");
    yield return Wait(0.3f);
    yield return Wait(0.2f);
    bossHp.TakeDamage(1);
    int kept = bossHp.Current;
    yield return Wait(0.13f);
    bool normal = skin.sharedMaterial.name != "Flash" && Same(skin.color, "#FFFFFF");
    bossHp.TakeDamage(1);
    Check("C10: a hit counts once and protects for 0.6 s", cream && kept == 11 && normal && bossHp.Current == 10, $"HP {kept} while it blinks, then {bossHp.Current}");
    yield return Wait(0.65f);
    bossHp.TakeDamage(4);
    var halfway = Seen(sky, grass);
    yield return Wait(0.65f);
    bossHp.TakeDamage(6);
    yield return Frames(2);
    var full = Seen(sky, grass);
    Check("C11: the painting is grey at 12 HP, half in color at 6 and in full color at 0", grey < 0.02f && Near(Strength(halfway[0]) / Strength(full[0]), 0.5f, 0.05f) && Near(Strength(halfway[1]) / Strength(full[1]), 0.5f, 0.05f) && Strength(full[0]) > 0.2f, $"sky {Strength(c[0]):F2}, {Strength(halfway[0]):F2}, {Strength(full[0]):F2}, grass {Strength(c[1]):F2}, {Strength(halfway[1]):F2}, {Strength(full[1]):F2}");

    // C12: shorter rests from 6 HP on, the same warnings
    yield return Fight(0, 0f);
    bossHp.TakeDamage(6);
    yield return UntilEye("yellow");
    t = Time.time;
    yield return UntilMoves();
    warning = Time.time - t;
    yield return UntilStill();
    t = Time.time;
    yield return UntilEye("cream");
    Check("C12: at 6 HP it rests 0.8 s, and the warning still takes 0.6 s", Near(Time.time - t, 0.8f, 0.04f) && Near(warning, 0.6f, 0.04f), $"rest {Time.time - t:F2} s, warning {warning:F2} s");

    yield return Fight(1, -5f);
    yield return UntilMoves();
    t = Time.time;
    Hold(Key.A);
    yield return Wait(0.4f);
    bossHp.TakeDamage(6);
    yield return UntilStill();
    ReleaseAll();
    flew = Time.time - t;
    t = Time.time;
    yield return UntilEye("orange");
    float rested = Time.time - t;
    t = Time.time;
    yield return Until(() => All<PaintBlob>().Exists(b => b.GetComponent<Rigidbody2D>().linearVelocity.y < -0.01f), 2f);
    Check("Edge: the 6th hit during a slam changes only the next rest", Near(flew, 0.9f, 0.04f) && Near(rested, 0.8f, 0.04f) && Near(Time.time - t, 0.5f, 0.05f), $"flight {flew:F2} s, rest {rested:F2} s, warning {Time.time - t:F2} s");

    // C10 with keys: how many hits fit into one rest
    yield return Fight(0, 2.4f);
    yield return UntilEye("yellow");
    yield return Wait(0.35f);
    Hold(Key.W);
    yield return UntilMoves();
    yield return UntilStill();
    t = Time.time;
    Release(Key.W);
    while (Eye() == "none" && Time.time < t + 2f)
    {
        float gap = rb.position.x - body.position.x;
        if (Mathf.Abs(gap) > 2.3f) { Key side = gap > 0f ? Key.D : Key.A; Hold(side); yield return null; Release(side); }
        else yield return Tap(Key.Space);
        yield return null;
    }
    int hits = 12 - bossHp.Current;
    Check("C10: one rest is long enough for 2 hits", hits >= 2 && hits <= 3 && hp.Current == 3, $"{hits} hits, HP {hp.Current}");

    // C13: the boss dies with its shots in the air
    yield return Fight(2, -9f);
    yield return Until(() => All<PaintBlob>().Count == 2, 4f);
    glow = Comp<Door>().GetComponent<SpriteRenderer>();
    bossHp.TakeDamage(99);
    t = Time.time;
    yield return Frames(3);
    bool gone = !boss.gameObject.activeInHierarchy && All<PaintBlob>().Count == 0;
    yield return Until(() => glow.enabled, 2f);
    Check("C13: the boss and its shots disappear, and the door opens 0.5 s later", gone && Near(Time.time - t, 0.5f, 0.05f), $"gone {gone}, door after {Time.time - t:F2} s");
    Hold(Key.D);
    yield return Until(() => Scene() != "BossRoom", 5f);
    ReleaseAll();
    Check("Door: walking into the open door loads the painting", Scene() == "PaintingReveal", "scene " + Scene());

    // C14: the player dies, also together with the boss
    yield return Fight(0, -9f);
    bossHp.TakeDamage(5);
    var old = body;
    hp.TakeDamage(99);
    t = Time.time;
    yield return Until(() => !old, 3f);
    float restarted = Time.time - t;
    yield return Frames(2);
    Find();
    Check("C14: BossRoom restarts after 1 s with everything as at the start", Near(restarted, 1f, 0.1f) && Scene() == "BossRoom" && hp.Current == 3 && bossHp.Current == 12 && Strength(Seen(sky)[0]) < 0.02f, $"{restarted:F2} s, HP {hp.Current} and {bossHp.Current}");
    Place(10.4f, -3.24f);
    old = body;
    hp.TakeDamage(99);
    bossHp.TakeDamage(99);
    yield return Until(() => !old, 3f);
    yield return Frames(2);
    Find();
    Check("Edge: when both die together, the room restarts", Scene() == "BossRoom" && hp.Current == 3 && bossHp.Current == 12, $"scene {Scene()}, HP {hp.Current} and {bossHp.Current}");

    // C18: the HP comes from the config. The asset is changed in memory only, and changed back.
    var config = UnityEditor.AssetDatabase.LoadAssetAtPath<BossConfig>("Assets/_Game/Config/BossConfig.asset");
    config.maxHealth = 2;
    yield return Fresh();
    config.maxHealth = 12;
    bossHp.TakeDamage(1);
    yield return Wait(0.65f);
    bossHp.TakeDamage(1);
    Check("C18: with maxHealth 2, two hits beat the boss", bossHp.IsDead, "HP " + bossHp.Current);

    // A player who runs to the boss and only attacks
    yield return Fresh();
    while (!bossHp.IsDead && !hp.IsDead && Time.time < loadedAt + 60f)
    {
        float far = rb.position.x - body.position.x;
        Key toBoss = far > 0f ? Key.D : Key.A;
        Release(toBoss == Key.D ? Key.A : Key.D);
        if (Mathf.Abs(far) > 1.6f || Comp<PlayerController>().Facing != (far > 0f ? 1 : -1)) Hold(toBoss); else Release(toBoss);
        if (Mathf.Abs(far) < 2.6f) yield return Tap(Key.Space);
        yield return null;
    }
    ReleaseAll();
    Check("Edge: only attacking and never dodging loses the fight", hp.IsDead && bossHp.Current >= 3, $"{Time.time - loadedAt:F1} s, HP {hp.Current}, boss {bossHp.Current} HP");

    // A whole fight with keys only. The robot reacts about 0.2 s late and only knows the rules of the spec.
    yield return Fresh();
    string phase = "none";
    float since = Time.time, nextSwing = 0f, jumpUntil = 0f;
    float away = 1f, slamX = 0f;
    string story = "";
    int hadHp = 3;
    bool wasMoving = false;
    while (!bossHp.IsDead && !hp.IsDead && Time.time < loadedAt + 90f)
    {
        string now = Eye();
        bool moving = Moves();
        if (now != phase || moving != wasMoving) { away = body.position.x > 0f ? -1f : 1f; if (moving && !wasMoving) slamX = body.position.x; phase = now; wasMoving = moving; since = Time.time; }
        float gap = rb.position.x - body.position.x, side = Mathf.Sign(gap);
        bool late = Time.time - since > 0.2f;
        float go = 0f;
        bool jump = false, wash = false;
        if (hp.Current < hadHp) { hadHp = hp.Current; story += $", hit at {Time.time - loadedAt:F1} s (eye {phase}, player {At(body.position)}, boss {At(rb.position)})"; }

        if (phase == "yellow")
        {
            float left = moving ? 0f : 0.6f - (Time.time - since);
            float contact = left + (Mathf.Abs(gap) - 1.3f) / 14f;
            jump = contact < 0.36f && rb.linearVelocity.x * gap <= 0f;
        }
        else if (phase == "orange") go = away;
        else if (phase == "cream" && moving && late) go = Mathf.Abs(body.position.x - slamX) < 4f ? away : 0f;
        else if (phase == "none" && late)
        {
            if (Mathf.Abs(gap) > 2.3f) go = side;
            else if (Comp<PlayerController>().Facing != (int)side) go = side;
            else if (Time.time > nextSwing) { nextSwing = Time.time + 0.18f; yield return Tap(Key.Space); }
        }
        foreach (var b in All<PaintBlob>())
        {
            Vector2 d = b.transform.position - body.transform.position;
            if (Mathf.Abs(d.x) < 2f && d.y < -0.2f && b.GetComponent<Rigidbody2D>().linearVelocity.x * d.x < 0f && phase != "orange" && Mathf.Approximately(b.GetComponent<Rigidbody2D>().linearVelocity.y, 0f)) jump = true;
            else if (Mathf.Abs(d.x) < 2.4f && Mathf.Abs(d.y) < 1.2f && d.x * Comp<PlayerController>().Facing > 0f) wash = true;
        }

        if (wash && !jump) yield return Tap(Key.Space);
        if (go > 0f) { Release(Key.A); Hold(Key.D); } else if (go < 0f) { Release(Key.D); Hold(Key.A); } else { Release(Key.A); Release(Key.D); }
        if (jump && Time.time > jumpUntil + 0.6f) { Hold(Key.W); jumpUntil = Time.time + 0.5f; }
        if (Time.time > jumpUntil) Release(Key.W);
        yield return null;
    }
    ReleaseAll();
    Check("A simple robot player beats the boss with keys only", bossHp.IsDead && !hp.IsDead, $"{Time.time - loadedAt:F0} s, {hp.Current} HP left, boss {bossHp.Current} HP{story}");
    if (bossHp.IsDead)
    {
        yield return Wait(0.6f);
        Check("C13: after the last brush hit the door opens", Comp<Door>().GetComponent<SpriteRenderer>().enabled, "open " + Comp<Door>().GetComponent<SpriteRenderer>().enabled);
    }
}

// Room 2, the gap. "C1" is criterion 1 in Docs/Specs/room-02.md. Run it from Room02.
List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}

Rigidbody2D body = null;
Health hp = null;

// A fresh Room02, so every timer starts at 0.
IEnumerator Fresh()
{
    ReleaseAll();
    SceneManager.LoadScene("Room02");
    yield return null;
    yield return Until(() => Scene() == "Room02", 5f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
}

void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }
void ShootersOff() { foreach (var s in All<Shooter>()) s.enabled = false; }
string At(Vector2 p) => $"({p.x:F2}, {p.y:F2})";

// Holds D and W from a start x on the left floor and reports where the feet land.
IEnumerator JumpFrom(float x, System.Action<Vector2> landed)
{
    yield return Fresh();
    ShootersOff();
    Place(x, -3.25f);
    yield return Wait(0.1f);
    Hold(Key.D); Hold(Key.W);
    yield return Wait(0.3f);
    yield return Until(() => Mathf.Abs(body.linearVelocity.y) < 0.01f || body.position.y < -4.5f, 2f);
    landed(body.position);
    ReleaseAll();
    yield return Wait(0.1f);
}

// Runs off the left floor into the gap, with every enemy switched off. Reports the seconds
// from leaving the floor to being back at the start.
IEnumerator FallIn(System.Action<float> back)
{
    ShootersOff();
    foreach (var c in All<Chaser>()) c.enabled = false;
    Place(-6f, -3.25f);
    yield return Wait(0.1f);
    Hold(Key.D);
    yield return Until(() => body.position.y < -3.27f, 2f);
    float left = Time.time;
    ReleaseAll();
    yield return Until(() => body.position.y < -5f, 2f);
    yield return Until(() => body.position.y > -3.4f, 2f);
    back(Time.time - left);
}

IEnumerator Run()
{
    // C1: the layout
    yield return Fresh();
    var clear = new List<string>();
    for (float x = -10.75f; x < 11f; x += 0.5f)
        if (!Physics2D.OverlapPoint(new Vector2(x, -4.5f))) clear.Add(x.ToString("F2"));
    Check("C1: the only hole in the floor is x -5 to -2", clear.Count == 6 && clear[0] == "-4.75" && clear[5] == "-2.25", "no floor at " + string.Join(" ", clear));
    Check("C1: the player starts at x -9 with 3 HP", Near(body.position.x, -9f, 0.02f) && hp.Current == 3, $"{At(body.position)}, HP {hp.Current}");
    var chasers = All<Chaser>();
    var shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    bool enemiesRight = chasers.Count == 1 && shooters.Count == 2
        && Near(chasers[0].transform.position.x, 5f, 0.01f)
        && Near(shooters[0].transform.position.x, 1f, 0.01f) && Near(shooters[0].transform.position.y, -1f, 0.01f)
        && Near(shooters[1].transform.position.x, 9.5f, 0.01f) && Near(shooters[1].transform.position.y, 1.5f, 0.01f);
    Check("C1: one Chaser at x 5, Shooters at (1, -1) and (9.5, 1.5)", enemiesRight, $"{chasers.Count} Chaser, {shooters.Count} Shooters");

    var cam = Comp<Camera>();
    var lowLeft = cam.ViewportToWorldPoint(Vector3.zero);
    var highRight = cam.ViewportToWorldPoint(Vector3.one);
    Check("C1: the camera shows the whole room", lowLeft.x <= -11f && highRight.x >= 12f - 0.05f && lowLeft.y <= -4.9f && highRight.y >= 7.5f, $"from {At(lowLeft)} to {At(highRight)}");

    // C9: both Shooters fire every 2 s from 2 s on, and the blobs arrive at least 0.5 s apart
    var seen = new HashSet<PaintBlob>();
    var shots = new List<float>();
    var hits = new List<float>();
    int lastHp = hp.Current;
    while (Time.timeSinceLevelLoad < 7.8f && Scene() == "Room02" && body)
    {
        foreach (var blob in All<PaintBlob>()) if (seen.Add(blob)) shots.Add(Time.timeSinceLevelLoad);
        if (hp.Current < lastHp) { hits.Add(Time.timeSinceLevelLoad); lastHp = hp.Current; }
        yield return null;
    }
    bool rhythm = shots.Count == 6;
    for (int i = 0; i < shots.Count; i++) rhythm &= Near(shots[i], 2f + 2f * (i / 2), 0.05f);
    float closest = 99f;
    for (int i = 1; i < hits.Count; i++) closest = Mathf.Min(closest, hits[i] - hits[i - 1]);
    Check("C9: both Shooters fire at 2, 4 and 6 s", rhythm, "shots at " + string.Join(" ", shots.ConvertAll(t => t.ToString("F2"))));
    Check("C9: the blobs arrive at least 0.5 s apart", hits.Count == 3 && closest >= 0.5f, "hits at " + string.Join(" ", hits.ConvertAll(t => t.ToString("F2"))));

    // C2: the jump over the gap, from the edge and from further back
    foreach (float start in new[] { -5f, -6f })
    {
        Vector2 landed = Vector2.zero;
        yield return JumpFrom(start, p => landed = p);
        Check($"C2: a full jump from x {start} lands on the low platform with 3 HP", Near(landed.y, -0.75f, 0.05f) && hp.Current == 3, $"lands at {At(landed)}, HP {hp.Current}");
    }

    // C3: from the low platform to the step, then up to the high one
    yield return Fresh();
    ShootersOff();
    Place(1f, -0.75f);
    yield return Wait(0.1f);
    Hold(Key.D); Hold(Key.W);
    yield return Until(() => body.position.x > 5.2f, 2f);
    ReleaseAll();
    yield return Wait(0.8f);
    Check("C3: a jump from the low platform lands on the step", Near(body.position.y, -0.75f, 0.05f) && body.position.x > 4f && body.position.x < 7.5f, "lands at " + At(body.position));
    yield return Wait(0.1f);
    Hold(Key.D); Hold(Key.W);
    yield return Wait(0.9f);
    ReleaseAll();
    yield return Wait(0.3f);
    Check("C3: a full jump from the step lands on the high platform", Near(body.position.y, 1.75f, 0.05f), "lands at " + At(body.position));

    // C4 and C6: a fall costs 1 HP, and a dead enemy stays dead
    yield return Fresh();
    var dead = All<Shooter>()[0].GetComponent<Health>();
    dead.TakeDamage(99);
    float took = 0f;
    yield return FallIn(t => took = t);
    var look = body.transform.Find("Art").GetComponent<SpriteRenderer>();
    yield return Frames(2);
    bool red = look.sharedMaterial.name == "Flash" && look.color == new Color32(0xE0, 0x60, 0x3A, 0xFF);
    Check("C4: a fall puts the player back at the start after about 0.7 s", Near(body.position.x, -9f, 0.02f) && Near(took, 0.7f, 0.1f), $"{At(body.position)} after {took:F2} s");
    Check("C4: a fall at 3 HP leaves 2 HP and flashes orange-red", hp.Current == 2 && red, $"HP {hp.Current}, flash {red}");
    yield return Wait(0.5f);
    Check("C6: the enemy that was dead is still dead", Scene() == "Room02" && dead && !dead.gameObject.activeSelf && hp.Current == 2, $"scene {Scene()}, HP {hp.Current}");

    // C5: a fall at 1 HP restarts Room02
    yield return Fresh();
    hp.TakeDamage(2);
    yield return FallIn(t => took = t);
    yield return Frames(2);
    var oldBody = body;
    float died = Time.time;
    Check("C5: a fall at 1 HP kills the player, at the start position", hp.IsDead && Near(body.position.x, -9f, 0.02f), $"HP {hp.Current} at {At(body.position)}");
    yield return Until(() => !oldBody, 3f);
    float waited = Time.time - died;
    yield return Frames(2);
    var newHp = Comp<PlayerController>().GetComponent<Health>();
    Check("C5: Room02 restarts about 1 s later with 3 HP, 3 enemies and a closed door",
        !oldBody && Scene() == "Room02" && Near(waited, 1f, 0.1f) && newHp.Current == 3 && All<Chaser>().Count == 1 && All<Shooter>().Count == 2 && !Comp<Door>().GetComponent<SpriteRenderer>().enabled,
        $"scene {Scene()} after {waited:F2} s, HP {newHp.Current}, {All<Chaser>().Count + All<Shooter>().Count} enemies");

    // C16: the damage of a fall comes from the config. A copy is used, so the asset never changes.
    yield return Fresh();
    var strong = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<PlayerConfig>("Assets/_Game/Config/PlayerConfig.asset"));
    strong.fallDamage = 2;
    var link = new UnityEditor.SerializedObject(body.GetComponent<PlayerController>());
    link.FindProperty("config").objectReferenceValue = strong;
    link.ApplyModifiedPropertiesWithoutUndo();
    yield return FallIn(t => took = t);
    yield return Frames(2);
    Check("C16: with fallDamage 2, a fall at 3 HP leaves 1 HP", hp.Current == 1, $"HP {hp.Current}");

    // Edge case: a fall while the flash of another hit is running
    yield return Fresh();
    ShootersOff();
    foreach (var c in All<Chaser>()) c.enabled = false;
    Place(-3.5f, -9.8f);
    hp.TakeDamage(1);
    float hit = Time.time;
    yield return Until(() => body.position.y > -4f, 1f);
    float fell = Time.time;
    look = body.transform.Find("Art").GetComponent<SpriteRenderer>();
    yield return Until(() => Time.time > hit + 0.18f, 1f);
    red = look.sharedMaterial.name == "Flash" && look.color == new Color32(0xE0, 0x60, 0x3A, 0xFF);
    Check("Edge: a fall during the flash counts too, and the flash starts again", hp.Current == 1 && fell - hit < 0.15f && red, $"HP {hp.Current}, fell {fell - hit:F2} s after the hit, still flash {red}");

    // Edge case: dead while falling
    yield return Fresh();
    ShootersOff();
    Place(-3.5f, -6f);
    hp.TakeDamage(99);
    yield return Wait(0.6f);
    Check("Edge: a player who dies while falling stays where it is", hp.IsDead && Near(body.position.y, -6f, 0.1f), $"HP {hp.Current} at {At(body.position)}");

    // Edge case: the last enemy dies while the player is falling
    yield return Fresh();
    var glowing = Comp<Door>().GetComponent<SpriteRenderer>();
    All<Chaser>()[0].GetComponent<Health>().TakeDamage(99);
    foreach (var s in All<Shooter>()) { if (s.transform.position.x > 5f) s.GetComponent<Health>().TakeDamage(99); }
    Place(-3.5f, -7f);
    foreach (var s in All<Shooter>()) s.GetComponent<Health>().TakeDamage(99);
    yield return Wait(0.8f);
    Check("Edge: the last enemy dies during a fall: 1 HP less, and the door opens", hp.Current == 2 && Near(body.position.x, -9f, 0.02f) && glowing.enabled, $"HP {hp.Current} at {At(body.position)}, glow {glowing.enabled}");

    // Edge case: the Chaser stands on the start position when the player comes back
    yield return Fresh();
    ShootersOff();
    var waiting = Comp<Chaser>().GetComponent<Rigidbody2D>();
    waiting.position = new Vector2(-9f, -3.5f);
    waiting.transform.position = new Vector3(-9f, -3.5f, 0f);
    Place(-3.5f, -9.8f);
    yield return Wait(0.4f);
    Check("Edge: coming back onto the Chaser costs the fall and one touch", hp.Current == 1, $"HP {hp.Current}, player at {At(body.position)}, Chaser at {At(waiting.position)}");

    // C7: the Chaser walks to the edge, waits 0.4 s, jumps the gap and keeps chasing
    yield return Fresh();
    ShootersOff();
    var legs = Comp<Chaser>().GetComponent<Rigidbody2D>();
    Place(-1f, -3.25f);
    yield return Wait(0.1f);
    Place(-10f, -3.25f);
    yield return Until(() => legs.position.x <= -1.49f, 4f);
    float arrived = Time.time;
    yield return Until(() => legs.position.x < -1.55f, 3f);
    float jumped = Time.time, top = -10f;
    while (legs.position.x > -5.49f && Time.time - jumped < 3f) { top = Mathf.Max(top, legs.position.y); yield return null; }
    float flew = Time.time - jumped;
    Check("C7: the Chaser stands at the edge for 0.4 s before it jumps", Near(jumped - arrived, 0.4f, 0.06f), $"{jumped - arrived:F2} s");
    Check("C7: it jumps 1.5 high and lands on the other edge after 1.0 s", Near(top + 3.5f, 1.5f, 0.05f) && Near(flew, 1f, 0.06f) && Near(legs.position.y, -3.5f, 0.1f), $"{top + 3.5f:F2} high, {flew:F2} s, at {At(legs.position)}");
    yield return Wait(0.2f);
    Check("C7: then it chases at 4 units/s on the floor", Near(legs.linearVelocity.x, -4f, 0.01f) && Near(legs.position.y, -3.5f, 0.01f), $"{legs.linearVelocity.x:F2} units/s, y {legs.position.y:F2}");

    // C8: it jumps back, and stays under a player who stands on a platform
    Place(1f, -0.75f);
    float backTop = -10f;
    float giveUp = Time.time + 5f;
    while (legs.position.x < -1.51f && Time.time < giveUp) { backTop = Mathf.Max(backTop, legs.position.y); yield return null; }
    Check("C8: it jumps back over the gap, 1.5 high", Near(backTop + 3.5f, 1.5f, 0.05f), $"{backTop + 3.5f:F2} high");
    float high2 = -10f;
    yield return Wait(0.1f);
    float until = Time.time + 1.5f;
    while (Time.time < until) { high2 = Mathf.Max(high2, legs.position.y); yield return null; }
    Check("C8: it waits under the platform without jumping up", Near(legs.position.x, 1f, 0.1f) && Near(high2, -3.5f, 0.01f), $"at {At(legs.position)}, highest y {high2:F2}");

    // Edge case: the player changes side during the warning
    Place(-10f, -3.25f);
    yield return Until(() => legs.position.x <= -1.49f, 3f);
    yield return Wait(0.2f);
    Place(9.5f, 1.75f);
    float lowX = 10f;
    until = Time.time + 1f;
    while (Time.time < until) { lowX = Mathf.Min(lowX, legs.position.x); yield return null; }
    Check("Edge: no jump if the player changes side during the warning", lowX > -1.55f, $"lowest x {lowX:F2}");

    // Edge case: touching the player in the air
    yield return Fresh();
    ShootersOff();
    legs = Comp<Chaser>().GetComponent<Rigidbody2D>();
    Place(-1f, -3.25f);
    yield return Wait(0.1f);
    body.constraints = RigidbodyConstraints2D.FreezeAll;
    Place(-3.6f, -2f);
    yield return Until(() => legs.position.x <= -5.49f, 5f);
    Check("Edge: a touch in the air costs 1 HP and doesn't stop the jump", hp.Current == 2 && Near(legs.position.x, -5.5f, 0.1f) && Near(legs.position.y, -3.5f, 0.1f), $"HP {hp.Current}, Chaser at {At(legs.position)}");

    // Edge case: the Chaser is killed in the air
    yield return Fresh();
    ShootersOff();
    legs = Comp<Chaser>().GetComponent<Rigidbody2D>();
    var flier = legs.GetComponent<Health>();
    Place(-1f, -3.25f);
    yield return Wait(0.1f);
    Place(-10f, -3.25f);
    yield return Until(() => legs.position.y > -2.5f, 4f);
    float killedAt = legs.position.y;
    flier.TakeDamage(99);
    yield return Frames(2);
    Check("Edge: a Chaser killed in the air disappears there", killedAt > -2.5f && flier.IsDead && !flier.gameObject.activeSelf, $"killed at y {killedAt:F2}, still there {flier.gameObject.activeSelf}");

    // Example 1: jumping over the Chaser while it stands at its edge
    yield return Fresh();
    ShootersOff();
    legs = Comp<Chaser>().GetComponent<Rigidbody2D>();
    Place(-1f, -3.25f);
    yield return Wait(0.1f);
    Place(-5f, -3.25f);
    yield return Until(() => legs.position.x <= -1.49f, 4f);
    Hold(Key.D); Hold(Key.W);
    yield return Wait(0.3f);
    yield return Until(() => Mathf.Abs(body.linearVelocity.y) < 0.01f || body.position.y < -4.5f, 2f);
    Check("Example 1: I can jump over the Chaser at its edge, onto the low platform", hp.Current == 3 && Near(body.position.y, -0.75f, 0.05f), $"HP {hp.Current} at {At(body.position)}");
    ReleaseAll();

    // C10: blobs that fly down into the gap disappear below the screen
    yield return Fresh();
    yield return Until(() => Time.timeSinceLevelLoad > 1.9f, 3f);
    // Only the low Shooter can hit the gap. The high one is too far to the right.
    foreach (var s in All<Shooter>()) if (s.transform.position.x > 5f) s.enabled = false;
    body.GetComponent<Collider2D>().enabled = false;
    body.constraints = RigidbodyConstraints2D.FreezeAll;
    Place(-3.5f, -4.8f);
    yield return Until(() => All<PaintBlob>().Count > 0, 1f);
    var fallers = All<PaintBlob>();
    ShootersOff();
    float fired = Time.time, lowest = 0f;
    while (Time.time - fired < 6f && All<PaintBlob>().Count > 0)
    {
        foreach (var blob in All<PaintBlob>()) lowest = Mathf.Min(lowest, blob.transform.position.y);
        yield return null;
    }
    Check("C10: a blob in the gap is gone within 4 s, below the screen", fallers.Count == 1 && Time.time - fired < 4f && lowest < -5.2f, $"{fallers.Count} blob, gone after {Time.time - fired:F2} s, lowest y {lowest:F2}");

    // C11: the door needs all three enemies
    yield return Fresh();
    var glow = Comp<Door>().GetComponent<SpriteRenderer>();
    var enemies = new List<Health> { Comp<Chaser>().GetComponent<Health>() };
    foreach (var s in All<Shooter>()) enemies.Add(s.GetComponent<Health>());
    enemies[0].TakeDamage(99);
    enemies[1].TakeDamage(99);
    yield return Wait(2f);
    Check("C11: the door stays closed with one enemy left", !glow.enabled, "glow " + glow.enabled);
    enemies[2].TakeDamage(99);
    float killed = Time.time;
    yield return Until(() => glow.enabled, 3f);
    Check("C11: the door opens 0.5 s after the last enemy", glow.enabled && Near(Time.time - killed, 0.5f, 0.06f), $"{Time.time - killed:F2} s");

    // C11 again, the way a player does it: every enemy is killed with the brush (J)
    yield return Fresh();
    glow = Comp<Door>().GetComponent<SpriteRenderer>();
    shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    var low = shooters[0].GetComponent<Health>();
    var high = shooters[1].GetComponent<Health>();
    var walker = Comp<Chaser>().GetComponent<Health>();
    Place(0f, -0.75f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.Space); yield return Wait(0.15f); }
    Place(8.5f, 1.75f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.Space); yield return Wait(0.15f); }
    Check("C11: two swings kill each Shooter", low.IsDead && high.IsDead, $"low HP {low.Current}, high HP {high.Current}");
    Place(walker.transform.position.x - 1.9f, -3.25f);
    for (int i = 0; i < 12 && !walker.IsDead; i++) { yield return Tap(Key.Space); yield return Wait(0.1f); }
    yield return Wait(0.7f);
    Check("C11: the door opens after all three are killed with the brush", walker.IsDead && glow.enabled, $"Chaser HP {walker.Current}, glow {glow.enabled}");

    // The way out: off the step, down to the floor and through the door
    Place(6.5f, -0.75f);
    Hold(Key.D);
    yield return Until(() => Scene() != "Room02", 4f);
    ReleaseAll();
    Check("Door: walking into the open door loads the painting", Scene() == "PaintingReveal", $"scene {Scene()}" + (Scene() == "Room02" ? ", player at " + At(body.position) : ""));
}

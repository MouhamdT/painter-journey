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

// Holds D and Space from a start x on the left floor and reports where the feet land.
IEnumerator JumpFrom(float x, System.Action<Vector2> landed)
{
    yield return Fresh();
    ShootersOff();
    Place(x, -3.25f);
    yield return Wait(0.1f);
    Hold(Key.D); Hold(Key.Space);
    yield return Wait(0.3f);
    yield return Until(() => Mathf.Abs(body.linearVelocity.y) < 0.01f || body.position.y < -4.5f, 2f);
    landed(body.position);
    ReleaseAll();
    yield return Wait(0.1f);
}

IEnumerator Run()
{
    // C1: the layout
    yield return Fresh();
    var clear = new List<string>();
    for (float x = -7.75f; x < 8f; x += 0.5f)
        if (!Physics2D.OverlapPoint(new Vector2(x, -4.5f))) clear.Add(x.ToString("F2"));
    Check("C1: the only hole in the floor is x -2 to 1", clear.Count == 6 && clear[0] == "-1.75" && clear[5] == "0.75", "no floor at " + string.Join(" ", clear));
    Check("C1: the player starts at x -6 with 3 HP", Near(body.position.x, -6f, 0.02f) && hp.Current == 3, $"{At(body.position)}, HP {hp.Current}");
    var chasers = All<Chaser>();
    var shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    bool enemiesRight = chasers.Count == 1 && shooters.Count == 2
        && Near(chasers[0].transform.position.x, 4f, 0.01f)
        && Near(shooters[0].transform.position.x, 4f, 0.01f) && Near(shooters[0].transform.position.y, -1f, 0.01f)
        && Near(shooters[1].transform.position.x, 7f, 0.01f) && Near(shooters[1].transform.position.y, 1.5f, 0.01f);
    Check("C1: one Chaser at x 4, Shooters at (4, -1) and (7, 1.5)", enemiesRight, $"{chasers.Count} Chaser, {shooters.Count} Shooters");

    // C9: both Shooters fire at 2 s and 4 s, and the two blobs arrive at least 0.5 s apart
    var seen = new HashSet<PaintBlob>();
    var shots = new List<float>();
    var hits = new List<float>();
    int lastHp = hp.Current;
    while (Time.timeSinceLevelLoad < 5f)
    {
        foreach (var blob in All<PaintBlob>()) if (seen.Add(blob)) shots.Add(Time.timeSinceLevelLoad);
        if (hp.Current < lastHp) { hits.Add(Time.timeSinceLevelLoad); lastHp = hp.Current; }
        yield return null;
    }
    bool rhythm = shots.Count == 4 && Near(shots[0], 2f, 0.05f) && Near(shots[1], 2f, 0.05f) && Near(shots[2], 4f, 0.05f) && Near(shots[3], 4f, 0.05f);
    Check("C9: both Shooters fire at 2 s and 4 s", rhythm, "shots at " + string.Join(" ", shots.ConvertAll(t => t.ToString("F2"))));
    Check("C9: the first two blobs arrive at least 0.5 s apart", hits.Count == 2 && hits[1] - hits[0] >= 0.5f, "hits at " + string.Join(" ", hits.ConvertAll(t => t.ToString("F2"))));

    // C2: the jump over the gap, from the edge and from further back
    foreach (float start in new[] { -2f, -3f })
    {
        Vector2 landed = Vector2.zero;
        yield return JumpFrom(start, p => landed = p);
        Check($"C2: a full jump from x {start} lands on the low platform with 3 HP", Near(landed.y, -0.75f, 0.05f) && hp.Current == 3, $"lands at {At(landed)}, HP {hp.Current}");
    }

    // C3: from the low platform up to the high one
    yield return Fresh();
    ShootersOff();
    Place(3f, -0.75f);
    yield return Wait(0.1f);
    Hold(Key.D); Hold(Key.Space);
    yield return Wait(0.9f);
    ReleaseAll();
    yield return Wait(0.3f);
    Check("C3: a full jump from the low platform lands on the high one", Near(body.position.y, 1.75f, 0.05f), "lands at " + At(body.position));

    // C10: blobs that fly down into the gap disappear below the screen
    yield return Fresh();
    yield return Until(() => Time.timeSinceLevelLoad > 1.9f, 3f);
    body.GetComponent<Collider2D>().enabled = false;
    body.constraints = RigidbodyConstraints2D.FreezeAll;
    Place(-0.5f, -4.8f);
    yield return Until(() => All<PaintBlob>().Count > 0, 1f);
    var fallers = All<PaintBlob>();
    ShootersOff();
    float fired = Time.time, lowest = 0f;
    while (Time.time - fired < 5f && All<PaintBlob>().Count > 0)
    {
        foreach (var blob in All<PaintBlob>()) lowest = Mathf.Min(lowest, blob.transform.position.y);
        yield return null;
    }
    Check("C10: blobs in the gap are gone within 3 s, below the screen", fallers.Count == 2 && Time.time - fired < 3f && lowest < -5.2f, $"{fallers.Count} blobs, gone after {Time.time - fired:F2} s, lowest y {lowest:F2}");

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
    Place(3f, -0.75f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.J); yield return Wait(0.15f); }
    Place(6f, 1.75f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.J); yield return Wait(0.15f); }
    Check("C11: two swings kill each Shooter", low.IsDead && high.IsDead, $"low HP {low.Current}, high HP {high.Current}");
    Place(walker.transform.position.x - 1.9f, -3.25f);
    for (int i = 0; i < 12 && !walker.IsDead; i++) { yield return Tap(Key.J); yield return Wait(0.1f); }
    yield return Wait(0.7f);
    Check("C11: the door opens after all three are killed with the brush", walker.IsDead && glow.enabled, $"Chaser HP {walker.Current}, glow {glow.enabled}");

    // The way out: off the low platform, down to the floor and through the door
    Place(5f, -0.75f);
    Hold(Key.D);
    yield return Until(() => Scene() != "Room02", 4f);
    ReleaseAll();
    Check("Door: walking into the open door loads the painting", Scene() == "PaintingReveal", $"scene {Scene()}" + (Scene() == "Room02" ? ", player at " + At(body.position) : ""));
}

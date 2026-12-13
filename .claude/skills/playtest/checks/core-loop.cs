// The whole game: MainMenu, Room01, painting, Room02, painting, Ending, and back to a new run.
// Run it from MainMenu. Every expected number comes from the specs in Docs/Specs/.
bool Shows(string words)
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var text in root.GetComponentsInChildren<TMP_Text>())
            if (text.text == words) return true;
    return false;
}
void KillAll()
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var target in root.GetComponentsInChildren<Health>())
            if (!target.GetComponent<PlayerController>()) target.TakeDamage(99);
}

IEnumerator Run()
{
    yield return Wait(0.5f); // Start ignores presses for the first 0.3 s
    Check("Menu: the game opens on MainMenu", Scene() == "MainMenu", "scene " + Scene());
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 5f);
    Check("Menu: Enter on Start loads Room01", Scene() == "Room01", "scene " + Scene());

    // Movement and health
    yield return Wait(0.3f);
    var player = Comp<PlayerController>();
    var body = player.GetComponent<Rigidbody2D>();
    var hp = player.GetComponent<Health>();
    Check("Room: starts at x -6 with 3 HP", Near(body.position.x, -6f, 0.02f) && hp.Current == 3, $"x {body.position.x:F2}, HP {hp.Current}");

    float floorY = body.position.y, peakY = floorY;
    Hold(Key.Space);
    float end = Time.time + 1.3f;
    while (Time.time < end) { peakY = Mathf.Max(peakY, body.position.y); yield return null; }
    Release(Key.Space);
    Check("Movement: a held jump is 3.5 units high", Near(peakY - floorY, 3.5f, 0.1f), $"{peakY - floorY:F2} units");

    // Switch the Shooter off first, so its blobs can't disturb the other checks.
    var shooter = Comp<Shooter>().GetComponent<Health>();
    shooter.TakeDamage(shooter.Max);
    var chaser = Comp<Chaser>();
    var chaserHp = chaser.GetComponent<Health>();
    var glow = Comp<Door>().GetComponent<SpriteRenderer>();

    Hold(Key.D);
    yield return Wait(0.3f);
    Check("Movement: D runs at 7 units/s", Near(body.linearVelocity.x, 7f, 0.01f), $"{body.linearVelocity.x:F2} units/s");
    // The Chaser stands at x 6 and notices the player within 6 units, so run past x 0.
    yield return Until(() => body.position.x > 0.2f, 3f);
    Release(Key.D);

    // Brush: wait for the Chaser to come close, then swing once.
    yield return Until(() => chaser.transform.position.x - body.position.x < 1.7f, 4f);
    yield return Tap(Key.J);
    yield return Wait(0.15f);
    Check("Brush: one swing takes 1 HP from the Chaser", chaserHp.Current == chaserHp.Max - 1, $"HP {chaserHp.Current} of {chaserHp.Max}");

    // Door
    Check("Door: stays closed while the Chaser lives", !glow.enabled, "glow " + glow.enabled);
    chaserHp.TakeDamage(chaserHp.Max);
    float killed = Time.time;
    yield return Until(() => glow.enabled, 3f);
    Check("Door: opens 0.5 s after the last kill", glow.enabled && Near(Time.time - killed, 0.5f, 0.06f), $"{Time.time - killed:F2} s");
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 5f);
    ReleaseAll();
    Check("Door: walking in loads PaintingReveal", Scene() == "PaintingReveal", "scene " + Scene());

    // Painting reveal and ending
    yield return Wait(1f);
    yield return Tap(Key.Space);
    yield return Wait(0.2f);
    Check("Reveal: Space during the wipe does nothing", Scene() == "PaintingReveal", "scene " + Scene());
    yield return Wait(1.5f);
    yield return Tap(Key.Space);
    yield return Until(() => Scene() == "Ending", 5f);
    Check("Reveal: Space after the second wipe loads Ending", Scene() == "Ending", "scene " + Scene());
    yield return Wait(0.5f);
    Check("Ending: shows \"2 of 5 parts painted\"", Shows("2 of 5 parts painted"), "found " + Shows("2 of 5 parts painted"));

    // A new run starts over
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "MainMenu", 5f);
    yield return Wait(0.6f);
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 5f);
    yield return Wait(0.3f);
    KillAll();
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    yield return Wait(2.3f);
    Check("New run: Room01's painting says \"Part 1 of 5\" again", Scene() == "PaintingReveal" && Shows("Part 1 of 5"), $"scene {Scene()}, found {Shows("Part 1 of 5")}");
}

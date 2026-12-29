// The whole game: MainMenu, Room01 to Room04 and BossRoom with the painting after each one, Ending,
// and back to a new run.
// Run it from MainMenu. Every expected number comes from the specs in Docs/Specs/.
bool Shows(string words)
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var text in root.GetComponentsInChildren<TMP_Text>())
            if (text.text == words) return true;
    return false;
}
// Which parts of the painting are in colour, for example "1 2".
string Parts()
{
    var shown = new List<string>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var t in root.GetComponentsInChildren<Transform>())
            if (t.name.StartsWith("Part") && t.name.EndsWith("Art")) shown.Add(t.name.Substring(4, 1));
    shown.Sort();
    return string.Join(" ", shown);
}
void KillAll()
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var target in root.GetComponentsInChildren<Health>())
            if (!target.GetComponent<PlayerController>()) target.TakeDamage(99);
}

// True if the brush was swung during the last WatchBrush.
bool swung = false;
IEnumerator WatchBrush(float seconds)
{
    var stroke = Comp<PlayerController>().transform.Find("BrushStroke").GetComponent<SpriteRenderer>();
    swung = false;
    float end = Time.time + seconds;
    while (Time.time < end) { swung |= stroke.enabled; yield return null; }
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
    yield return Tap(Key.Space);
    yield return Wait(0.1f);
    Check("Keys: Space doesn't jump", Near(body.position.y, floorY, 0.02f), $"y {body.position.y:F2}");
    Hold(Key.W);
    float end = Time.time + 1.3f;
    while (Time.time < end) { peakY = Mathf.Max(peakY, body.position.y); yield return null; }
    Release(Key.W);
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
    float chaserTop = -10f, giveUp = Time.time + 4f;
    while (chaser.transform.position.x - body.position.x >= 1.7f && Time.time < giveUp) { chaserTop = Mathf.Max(chaserTop, chaser.transform.position.y); yield return null; }
    Check("Room 1: the Chaser comes closer and stays on the floor", chaser.transform.position.x < 5f && Near(chaserTop, -3.5f, 0.01f), $"x {chaser.transform.position.x:F2}, highest y {chaserTop:F2}");
    yield return Tap(Key.Space);
    yield return Wait(0.15f);
    Check("Brush: one swing with Space takes 1 HP from the Chaser", chaserHp.Current == chaserHp.Max - 1, $"HP {chaserHp.Current} of {chaserHp.Max}");
    var brush = player.transform.Find("BrushStroke").GetComponent<SpriteRenderer>();
    Hold(Key.J);
    yield return Until(() => brush.enabled, 0.5f);
    Check("Keys: J still swings the brush too", brush.enabled, "stroke " + brush.enabled);
    ReleaseAll();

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
    Check("Reveal: the first one says \"Part 1 of 5\"", Shows("Part 1 of 5"), "found " + Shows("Part 1 of 5"));
    Check("Reveal: only part 1 is in colour", Parts() == "1", "parts " + Parts());
    Hold(Key.Space);
    yield return Until(() => Scene() != "PaintingReveal", 5f);
    Check("Reveal: Space after the wipe loads Room02", Scene() == "Room02", "scene " + Scene());

    // Room 2: Space is still held from the painting screen
    yield return WatchBrush(0.3f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    Check("Room 2: starts with 3 HP, and the held Space doesn't swing the brush", hp.Current == 3 && !swung, $"HP {hp.Current}, swung {swung}");
    Release(Key.Space);
    KillAll();
    Hold(Key.D);
    yield return Until(() => body.position.x > -5.9f, 3f);
    Hold(Key.W);
    yield return Wait(0.5f);
    Release(Key.W);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    Check("Room 2: over the gap and through the door to the painting", Scene() == "PaintingReveal", "scene " + Scene());
    // The wipe: over panel 2, growing down from the top edge, in 1.5 s
    Transform wipe = null;
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var t in root.GetComponentsInChildren<Transform>()) if (t.name == "WipePivot") wipe = t;
    yield return Until(() => wipe.localScale.y > 0.001f, 3f);
    float wipeStart = Time.time;
    yield return Until(() => wipe.localScale.y > 1f, 3f);
    var mask = wipe.GetComponentInChildren<SpriteMask>().bounds;
    yield return Until(() => wipe.localScale.y > 5.937f, 3f);
    float wiped = Time.time - wipeStart;
    Check("Reveal: the wipe is over panel 2 and starts at the top", Near(mask.center.x, -1.98f, 0.01f) && Near(mask.max.y, 3.41f, 0.01f) && mask.size.y < 2f, $"centre x {mask.center.x:F2}, top y {mask.max.y:F2}");
    Check("Reveal: the wipe takes 1.5 s", Near(wiped, 1.5f, 0.06f), $"{wiped:F2} s");
    yield return Wait(0.3f);
    Check("Reveal: the second one says \"Part 2 of 5\"", Shows("Part 2 of 5"), "found " + Shows("Part 2 of 5"));
    Check("Reveal: parts 1 and 2 are in colour", Parts() == "1 2", "parts " + Parts());
    Hold(Key.Space);
    yield return Until(() => Scene() != "PaintingReveal", 5f);
    Check("Reveal: Space after the second wipe loads Room03", Scene() == "Room03", "scene " + Scene());

    // Room 3: the climb itself is checked in room-03, so here the player starts at the top
    yield return WatchBrush(0.3f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    Check("Room 3: starts with 3 HP, and the held Space doesn't swing the brush", hp.Current == 3 && !swung, $"HP {hp.Current}, swung {swung}");
    Release(Key.Space);
    KillAll();
    body.position = new Vector2(8f, 5f);
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    Check("Room 3: through the door at the top to the painting", Scene() == "PaintingReveal", "scene " + Scene());
    yield return Wait(2.3f);
    Check("Reveal: the third one says \"Part 3 of 5\"", Shows("Part 3 of 5"), "found " + Shows("Part 3 of 5"));
    Check("Reveal: parts 1 to 3 are in colour", Parts() == "1 2 3", "parts " + Parts());
    Hold(Key.Space);
    yield return Until(() => Scene() != "PaintingReveal", 5f);
    Check("Reveal: Space after the third wipe loads Room04", Scene() == "Room04", "scene " + Scene());

    // Room 4: the dark itself is checked in room-04
    yield return WatchBrush(0.3f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    Check("Room 4: starts with 3 HP, and the held Space doesn't swing the brush", hp.Current == 3 && !swung, $"HP {hp.Current}, swung {swung}");
    Release(Key.Space);
    KillAll();
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    Check("Room 4: through the door to the painting", Scene() == "PaintingReveal", "scene " + Scene());
    yield return Wait(2.3f);
    Check("Reveal: the fourth one says \"Part 4 of 5\"", Shows("Part 4 of 5"), "found " + Shows("Part 4 of 5"));
    yield return Tap(Key.W);
    yield return Tap(Key.J);
    Check("Keys: W and J don't leave the painting", Scene() == "PaintingReveal", "scene " + Scene());
    Check("Reveal: parts 1 to 4 are in colour", Parts() == "1 2 3 4", "parts " + Parts());
    Hold(Key.Space);
    yield return Until(() => Scene() != "PaintingReveal", 5f);
    Check("Reveal: Space after the fourth wipe loads BossRoom", Scene() == "BossRoom", "scene " + Scene());

    // The boss: the fight itself is checked in boss
    yield return WatchBrush(0.3f);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    Check("Boss: starts with 3 HP, and the held Space doesn't swing the brush", hp.Current == 3 && !swung, $"HP {hp.Current}, swung {swung}");
    Release(Key.Space);
    KillAll();
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    Check("Boss: through the door to the painting", Scene() == "PaintingReveal", "scene " + Scene());
    yield return Wait(2.3f);
    Check("Reveal: the fifth one says \"Part 5 of 5\"", Shows("Part 5 of 5"), "found " + Shows("Part 5 of 5"));
    Check("Reveal: all five parts are in colour", Parts() == "1 2 3 4 5", "parts " + Parts());
    yield return Tap(Key.Space);
    yield return Until(() => Scene() == "Ending", 5f);
    Check("Reveal: Space after the fifth wipe loads Ending", Scene() == "Ending", "scene " + Scene());
    yield return Wait(0.5f);
    Check("Ending: shows \"5 of 5 parts painted\"", Shows("5 of 5 parts painted"), "found " + Shows("5 of 5 parts painted"));
    Check("Ending: the title says \"The painting is finished\"", Shows("The painting is finished"), "found " + Shows("The painting is finished"));
    Check("Ending: all five parts are in colour", Parts() == "1 2 3 4 5", "parts " + Parts());

    // A new run starts over
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "MainMenu", 5f);
    yield return Wait(0.6f);
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 5f);
    yield return Wait(0.3f);
    yield return Until(() => Comp<PaintBlob>(), 3f);
    float firstShot = Time.timeSinceLevelLoad;
    var blob = Comp<PaintBlob>();
    float blobSpeed = blob ? blob.GetComponent<Rigidbody2D>().linearVelocity.magnitude : 0f;
    Check("Room 1: the Shooter fires after 2 s at 3.5 units/s", Near(firstShot, 2f, 0.05f) && Near(blobSpeed, 3.5f, 0.01f), $"{firstShot:F2} s, {blobSpeed:F2} units/s");
    KillAll();
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 6f);
    ReleaseAll();
    yield return Wait(2.3f);
    Check("New run: Room01's painting says \"Part 1 of 5\" again", Scene() == "PaintingReveal" && Shows("Part 1 of 5") && Parts() == "1", $"scene {Scene()}, found {Shows("Part 1 of 5")}, parts {Parts()}");
}

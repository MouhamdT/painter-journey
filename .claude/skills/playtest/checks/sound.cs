// Sound and music. "C4" is criterion 4 in Docs/Specs/sound.md. Run it from Room01.
// It reads which file each voice of the SoundPlayer plays. How the sounds sound, only a person can check.
var config = UnityEditor.AssetDatabase.LoadAssetAtPath<SoundConfig>("Assets/_Game/Config/SoundConfig.asset");
Rigidbody2D body = null;
Health hp = null;

// --- Listening: every sound that starts, with its time, pitch and volume --------------------
var heard = new List<(string name, float time, float pitch, float volume)>();
var before = new Dictionary<AudioSource, (AudioClip clip, int place, bool playing)>();
AudioSource Music() => config.Player.transform.Find("Music").GetComponent<AudioSource>();
float Cutoff() => Music().GetComponent<AudioLowPassFilter>().cutoffFrequency;
string MusicState() => $"volume {Music().volume:F2}, {Cutoff():F0} Hz, speed {Music().pitch:F2}";
bool MusicIs(float volume, float cutoff, float speed) => Music().isPlaying && Near(Music().volume, volume, 0.005f) && Near(Cutoff(), cutoff, 20f) && Near(Music().pitch, speed, 0.001f);
AudioSource[] Voices() => config.Player.GetComponents<AudioSource>();
void Hear(bool note = true)
{
    foreach (var voice in Voices())
    {
        if (voice.clip == null) continue; // it has never played anything
        bool known = before.TryGetValue(voice, out var old);
        bool isNew = voice.isPlaying && (!known || !old.playing || old.clip != voice.clip || voice.timeSamples < old.place);
        if (isNew && note) heard.Add((voice.clip.name, Time.time, voice.pitch, voice.volume));
        before[voice] = (voice.clip, voice.timeSamples, voice.isPlaying);
    }
}
IEnumerator Listen(float seconds) { float end = Time.time + seconds; while (Time.time < end) { yield return null; Hear(); } }
IEnumerator ListenUntil(System.Func<bool> done, float max) { float end = Time.time + max; while (!done() && Time.time < end) { yield return null; Hear(); } }
void Forget() { Hear(false); heard.Clear(); }
int Count(string name) { int n = 0; foreach (var h in heard) if (h.name == name) n++; return n; }
string Heard() { var names = new List<string>(); foreach (var h in heard) names.Add(h.name); return names.Count == 0 ? "nothing" : string.Join(", ", names); }
bool Only(params string[] names) => Heard() == (names.Length == 0 ? "nothing" : string.Join(", ", names));

// --- Rooms ---------------------------------------------------------------------------------
IEnumerator Open(string scene)
{
    ReleaseAll();
    SceneManager.LoadScene(scene);
    yield return null;
    Hear(); // also what starts in the frame in which the scene opens
    yield return ListenUntil(() => Scene() == scene, 5f);
}
IEnumerator Room(string scene, bool enemies = false)
{
    yield return Open(scene);
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    if (!enemies)
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var other in root.GetComponentsInChildren<Health>())
                if (other != hp) other.gameObject.SetActive(false);
    yield return Wait(0.3f);
    Forget();
}
void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }

IEnumerator Painter()
{
    // C4: footsteps
    yield return Room("Room01");
    Place(-7f, -3.25f);
    yield return Listen(0.2f);
    Check("C4: standing makes no sound", Only(), Heard());
    Hold(Key.D);
    yield return Listen(1.95f);
    Release(Key.D);
    int steps = Count("footstep");
    bool even = true;
    for (int i = 1; i < heard.Count; i++) even &= Near(heard[i].time - heard[i - 1].time, 0.2f, 0.05f);
    Check("C4: running for 2 seconds makes about 10 footsteps, evenly", steps >= 9 && steps <= 10 && heard.Count == steps && even, $"{steps} footsteps, other sounds {heard.Count - steps}, even {even}");
    float low = 2f, high = 0f;
    foreach (var h in heard) { low = Mathf.Min(low, h.pitch); high = Mathf.Max(high, h.pitch); }
    Check("Footsteps play at a random pitch, at most 8 % off", low >= 0.92f && high <= 1.08f && high - low > 0.01f && Near(heard[0].volume, 0.25f, 0.001f), $"pitch {low:F3} to {high:F3}, volume {heard[0].volume:F2}");
    Place(7.4f, -3.25f);
    Hold(Key.D);
    yield return Listen(0.3f);
    Forget();
    yield return Listen(0.8f);
    Release(Key.D);
    Check("C4: pushing against a wall makes no footsteps", Only() && Near(body.linearVelocity.x, 0f, 0.01f), Heard());

    // C5: jumping and landing
    Place(-7f, -3.25f);
    yield return Listen(0.3f);
    Forget();
    Hold(Key.W);
    yield return Listen(0.3f);
    Release(Key.W);
    Hold(Key.D);
    yield return Listen(0.1f);
    yield return Tap(Key.W);
    bool inAir = Only("jump") && body.position.y > -2.5f;
    string inAirHeard = Heard();
    yield return ListenUntil(() => Count("land") > 0, 1.5f);
    Release(Key.D);
    yield return Listen(0.3f);
    Check("C5: W makes one jump sound, and W in the air makes none", inAir, $"{inAirHeard}, y {body.position.y:F2}");
    Check("C5: one landing sound, and no footsteps in the air", Only("jump", "land"), Heard());

    // C6, first part: a swing at nothing
    Forget();
    yield return Tap(Key.J);
    yield return Listen(0.4f);
    Check("C6: a swing at nothing makes only the swing sound", Only("brush-swing"), Heard());

    // The sound really comes out of the camera's listener. Without the music, which would always be there.
    Music().mute = true;
    var wave = new float[1024];
    float loudest = 0f;
    Hold(Key.J);
    for (float end = Time.time + 0.3f; Time.time < end;) { yield return null; AudioListener.GetOutputData(wave, 0); foreach (float s in wave) loudest = Mathf.Max(loudest, Mathf.Abs(s)); }
    Release(Key.J);
    Music().mute = false;
    Check("The game really gives out sound", loudest > 0.01f, $"loudest {loudest:F3}");

    // C7: a hit and a fall
    yield return Room("Room01", true);
    var duck = Comp<Chaser>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) foreach (var pot in root.GetComponentsInChildren<Shooter>()) pot.gameObject.SetActive(false);
    Place(duck.transform.position.x - 1.5f, -3.25f);
    yield return ListenUntil(() => hp.Current < 3, 2f);
    yield return Listen(0.3f);
    Check("C7: the touch of a duck makes the hurt sound once", hp.Current == 2 && Count("hurt") == 1 && Count("fall") == 0, $"HP {hp.Current}, {Heard()}");
    yield return Room("Room02");
    Place(-3f, -3.25f);
    yield return ListenUntil(() => hp.Current < 3, 2f);
    yield return Listen(0.5f);
    Check("C7: a fall makes the fall sound, no hurt and no landing", hp.Current == 2 && Only("fall"), $"HP {hp.Current}, {Heard()}");

    // C8, first part, and the edge case of the deadly fall
    hp.TakeDamage(1);
    yield return Listen(0.4f);
    Forget();
    Place(-3f, -3.25f);
    yield return ListenUntil(() => hp.IsDead, 2f);
    yield return Listen(0.4f);
    Check("Edge: a fall that takes the last HP makes only the lose jingle", hp.IsDead && Only("jingle-lose"), Heard());
    yield return Room("Room01");
    hp.TakeDamage(1); hp.TakeDamage(1);
    yield return Listen(0.4f);
    Forget();
    hp.TakeDamage(1);
    float died = Time.time;
    var deadBody = body;
    yield return ListenUntil(() => deadBody == null, 2f);
    float restart = Time.time - died;
    bool over = true;
    foreach (var voice in Voices()) over &= !voice.isPlaying;
    yield return Listen(0.3f);
    Check("C8: at 0 HP only the lose jingle, and it ends before the restart", Only("jingle-lose") && over && restart > 0.95f, $"{Heard()}, restart after {restart:F2} s, over {over}");
}

IEnumerator Player()
{
    // One player for the whole game, with the mood of each scene, and no sound when a scene opens
    var first = config.Player;
    string moods = "";
    bool one = true, silent = true;
    foreach (string scene in new[] { "MainMenu", "Room01", "Room02", "Room03", "Room04", "BossRoom", "PaintingReveal", "Ending", "Credits" })
    {
        yield return Open(scene);
        Forget();
        yield return Listen(0.4f);
        silent &= Count("land") == 0 && Count("footstep") == 0;
        one &= config.Player == first && Object.FindObjectsByType<SoundPlayer>(FindObjectsSortMode.None).Length == 1;
        moods += config.Player.Mood + " ";
    }
    Check("One sound player for all scenes, which knows the mood of each one", one && moods == "Quiet Normal Normal Normal Normal Fast Quiet Quiet Quiet ", moods);
    Check("Edge: no landing sound when a room opens", silent, $"silent {silent}");

    // A scene load doesn't cut a sound off
    yield return Room("Room01");
    config.Play(Sound.Hurt);
    yield return null;
    var hurt = System.Array.Find(Voices(), v => v.isPlaying && v.clip.name == "hurt");
    yield return Open("Room02");
    int place = hurt.timeSamples;
    Check("Edge: a sound plays on while a scene loads", hurt != null && (hurt.isPlaying || place == 0) && config.Player == first, $"playing {hurt.isPlaying}, at {place}");

    // The same sound twice, and nine sounds at once
    yield return Wait(0.6f);
    Forget();
    config.Play(Sound.PotShoots); config.Play(Sound.PotShoots);
    yield return Listen(0.03f);
    int together = Count("pot-shoots");
    yield return Listen(0.1f);
    config.Play(Sound.PotShoots);
    yield return Listen(0.1f);
    Check("The same sound plays once within 0.05 seconds, and again after that", together == 1 && Count("pot-shoots") == 2, $"{together}, then {Count("pot-shoots")}");
    yield return Wait(0.5f);
    var nine = new[] { Sound.JingleWin, Sound.BossDefeated, Sound.PaintingWipe, Sound.BossSlam, Sound.DoorOpens, Sound.BossWarnsDash, Sound.JingleLose, Sound.LightGrows, Sound.BossDash };
    foreach (var sound in nine) { config.Play(sound); yield return null; }
    var playing = new List<string>();
    foreach (var voice in Voices()) if (voice.isPlaying) playing.Add(voice.clip.name);
    Check("Edge: 8 sounds play together, and the ninth replaces the oldest one", playing.Count == 8 && !playing.Contains("jingle-win") && playing.Contains("boss-dash"), string.Join(", ", playing));

    // Standing on a moving platform
    yield return Room("Room03");
    var platform = Comp<MovingPlatform>();
    var top = platform.GetComponent<Collider2D>().bounds;
    Place(top.center.x, top.max.y + 0.76f);
    yield return Listen(0.4f);
    Forget();
    float from = body.position.x;
    yield return Listen(3f);
    Check("Edge: riding a moving platform makes no sound", Only() && Mathf.Abs(body.position.x - from) > 0.5f, $"{Heard()}, moved {body.position.x - from:F1}");

    // The list is complete, and every number is the one in the spec
    bool full = config.sounds.Count == 30 && Near(config.sameSoundGap, 0.05f, 0.0001f) && Near(config.landMinAirTime, 0.1f, 0.0001f);
    foreach (Sound sound in System.Enum.GetValues(typeof(Sound))) { var entry = config.Find(sound); full &= entry != null && entry.clip != null && entry.clip.name.Replace("-", "") == sound.ToString().ToLowerInvariant() && (entry.randomPitch == 0f || Near(entry.randomPitch, 0.08f, 0.0001f)); }
    Check("Every sound has its own file in the config", full, $"{config.sounds.Count} sounds");
}

List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}
float When(string name) { foreach (var h in heard) if (h.name == name) return h.time; return -99f; }
void PotsOff() { foreach (var pot in All<Shooter>()) pot.gameObject.SetActive(false); }
void DucksOff() { foreach (var duck in All<Chaser>()) duck.gameObject.SetActive(false); }

IEnumerator Enemies()
{
    // C6: three swings at a duck and two at a pot, with the real key
    yield return Room("Room01", true);
    PotsOff();
    var duck = Comp<Chaser>().GetComponent<Health>();
    Place(duck.transform.position.x - 2f, -3.25f);
    for (int i = 0; i < 6 && !duck.IsDead; i++) { yield return Listen(0.15f); yield return Tap(Key.J); yield return Listen(0.25f); }
    Check("C6: two hits on the duck make brush-hit, and the third makes duck-dies instead", duck.IsDead && Count("brush-hit") == 2 && Count("duck-dies") == 1 && Count("brush-swing") >= 3, Heard());
    yield return Room("Room01", true);
    DucksOff();
    var pot = Comp<Shooter>().GetComponent<Health>();
    var box = pot.GetComponent<Collider2D>().bounds;
    Place(box.min.x - 0.7f, box.min.y + 0.76f);
    yield return Listen(0.1f);
    Forget();
    for (int i = 0; i < 2; i++) { yield return Tap(Key.J); yield return Listen(0.35f); }
    Check("C6: the first hit on the pot makes brush-hit, and the second makes pot-dies instead", pot.IsDead && Only("brush-swing", "brush-hit", "brush-swing", "pot-dies"), Heard());

    // C9: two pots shoot at the same moment, and what becomes of their blobs
    yield return Room("Room02", true);
    DucksOff();
    yield return ListenUntil(() => All<PaintBlob>().Count > 0, 3f);
    yield return Listen(0.3f);
    int shots = All<PaintBlob>().Count;
    Check("C9: two pots shoot at the same moment and make one sound", shots == 2 && Count("pot-shoots") == 1, $"{shots} blobs, {Heard()}");
    PotsOff();
    var blob = All<PaintBlob>()[0].GetComponent<Rigidbody2D>();
    foreach (var other in All<PaintBlob>()) if (other.gameObject != blob.gameObject) other.gameObject.SetActive(false);
    blob.linearVelocity = Vector2.zero;
    blob.position = body.position + new Vector2(1.2f, 0f);
    blob.transform.position = blob.position;
    yield return Listen(0.1f);
    Forget();
    yield return Tap(Key.J);
    yield return Listen(0.4f);
    Check("C9: washing a blob away makes blob-washed", Only("brush-swing", "blob-washed"), Heard());
    yield return Room("Room02", true);
    DucksOff();
    yield return ListenUntil(() => All<PaintBlob>().Count > 0, 3f);
    PotsOff();
    Place(body.position.x, 40f);
    body.simulated = false;
    Forget();
    yield return ListenUntil(() => All<PaintBlob>().Count == 0, 8f);
    yield return Listen(0.1f);
    Check("C9: a blob that hits the room makes blob-splash", Count("blob-splash") >= 1 && Count("blob-splash") == heard.Count, Heard());
    yield return Room("Room02", true);
    DucksOff();
    yield return ListenUntil(() => All<PaintBlob>().Count > 0, 3f);
    PotsOff();
    Forget();
    yield return ListenUntil(() => hp.Current < 3, 6f);
    yield return Listen(0.02f);
    Check("Edge: a blob on the painter makes only the hurt sound", hp.Current == 2 && Only("hurt"), $"HP {hp.Current}, {Heard()}");
    foreach (string name in new[] { "PaintBlob", "PaintBlobBoss" })
    {
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<PaintBlob>("Assets/_Game/Prefabs/" + name + ".prefab");
        Check(name + " knows the sounds", new UnityEditor.SerializedObject(prefab).FindProperty("sounds").objectReferenceValue == config, "checked in the prefab");
    }

    // The pots go on during the second before the restart
    yield return Room("Room02", true);
    DucksOff();
    yield return Listen(1f);
    hp.TakeDamage(99);
    yield return Listen(0.9f);
    Check("Edge: the pots still make their sound when the painter is dead", Only("jingle-lose", "pot-shoots"), Heard());

    // C10: the duck notices once, and jumps over the gap
    yield return Room("Room01", true);
    PotsOff();
    float duckX = Comp<Chaser>().transform.position.x;
    Place(duckX - 6.5f, -3.25f);
    yield return Listen(0.4f);
    bool quiet = Only();
    Place(duckX - 5.9f, -3.25f);
    yield return Listen(0.3f);
    bool once = Only("duck-notices");
    Place(-10f, -3.25f);
    yield return Listen(0.3f);
    Place(Comp<Chaser>().transform.position.x - 5f, -3.25f);
    yield return Listen(0.3f);
    Check("C10: within 6 units I hear duck-notices, once in that try", quiet && once && Count("duck-notices") == 1, $"at 6.5 units quiet {quiet}, {Heard()}");
    yield return Room("Room02", true);
    PotsOff();
    var jumper = Comp<Chaser>();
    float floorY = jumper.transform.position.y, startX = body.position.x;
    Place(jumper.transform.position.x - 1.8f, -3.25f);
    yield return Listen(0.05f);
    Place(startX, -3.25f);
    yield return ListenUntil(() => jumper.transform.position.y > floorY + 0.05f, 8f);
    float left = Time.time;
    yield return Listen(0.3f);
    Check("C10: the duck jumps over the gap with duck-jumps, in the same moment", Count("duck-jumps") == 1 && Near(When("duck-jumps"), left, 0.06f), $"{Heard()}, {(left - When("duck-jumps")) * 1000f:F0} ms before it is in the air");
}

IEnumerator DoorAndLight()
{
    yield return Room("Room01", true);
    Forget();
    foreach (var enemy in All<Health>()) if (enemy != hp) enemy.TakeDamage(99);
    float cleared = Time.time;
    yield return Listen(1.2f);
    Check("C13: the door opens with door-opens, 0.5 s after the last enemy", Count("door-opens") == 1 && Near(When("door-opens") - cleared, 0.5f, 0.06f) && Count("duck-dies") == 1 && Count("pot-dies") == 1 && heard.Count == 3, $"{Heard()}, after {When("door-opens") - cleared:F2} s");

    yield return Room("Room04", true);
    PotsOff();
    Comp<Chaser>().GetComponent<Health>().TakeDamage(99);
    yield return Listen(0.4f);
    Check("C14: in Room 4 the light grows together with the death of the enemy", Count("duck-dies") == 1 && Count("light-grows") == 1 && heard.Count == 2 && Near(When("duck-dies"), When("light-grows"), 0.02f), Heard());
    yield return Room("Room04", true);
    PotsOff();
    hp.TakeDamage(99);
    yield return Listen(0.1f);
    Comp<Chaser>().GetComponent<Health>().TakeDamage(99);
    yield return Listen(0.4f);
    Check("Edge: an enemy that dies while the painter is dead makes no light-grows", Only("jingle-lose", "duck-dies"), Heard());
}

IEnumerator BossFight()
{
    var kind = typeof(Boss).GetField("attack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    var fights = new[]
    {
        (attack: 0, eye: "F2D27A", warning: "boss-warns-dash", strike: "boss-dash", strikes: 1),
        (attack: 1, eye: "F0DFB8", warning: "boss-warns-slam", strike: "boss-slam", strikes: 1),
        (attack: 2, eye: "E0603A", warning: "boss-warns-shots", strike: "boss-shot", strikes: 3),
    };
    foreach (var fight in fights)
    {
        // C11 and C12: a fresh fight that starts with this attack, and the painter far away
        yield return Room("BossRoom", true);
        var boss = Comp<Boss>();
        kind.SetValue(boss, System.Enum.ToObject(kind.FieldType, fight.attack));
        var eye = boss.transform.Find("Pose/Eye").GetComponent<SpriteRenderer>();
        var bossBody = boss.GetComponent<Rigidbody2D>();
        hp.Initialize(50);
        yield return ListenUntil(() => eye.enabled, 3f);
        float warned = Time.time;
        string color = ColorUtility.ToHtmlStringRGB(eye.color);
        yield return ListenUntil(() => fight.attack == 2 ? All<PaintBlob>().Count > 0 : bossBody.linearVelocity.sqrMagnitude > 0.01f, 2f);
        float struck = Time.time;
        float ends = When(fight.warning) + config.Find((Sound)System.Enum.Parse(typeof(Sound), fight.warning.Replace("-", ""), true)).clip.length;
        int warnings = 0;
        foreach (var h in heard) if (h.name.StartsWith("boss-warns")) warnings++;
        Check($"C11: {fight.warning} comes with its eye colour and ends before the attack", color == fight.eye && warnings == 1 && Near(When(fight.warning), warned, 0.03f) && ends < struck, $"eye #{color}, {(When(fight.warning) - warned) * 1000f:F0} ms after the eye, over {(struck - ends) * 1000f:F0} ms before the attack");
        yield return ListenUntil(() => !eye.enabled, 3f);
        float ended = Time.time;
        yield return Listen(0.1f);
        int others = 0;
        foreach (var h in heard) if (h.name.StartsWith("boss") && h.name != fight.warning && h.name != fight.strike) others++;
        float expected = fight.attack == 1 ? ended : struck;
        Check($"C12: the attack makes {fight.strike} {fight.strikes} times", Count(fight.strike) == fight.strikes && others == 0 && Near(When(fight.strike), expected, 0.03f), $"{Heard()}, {(When(fight.strike) - expected) * 1000f:F0} ms off");
    }

    // C12: two real swings, the second one while it blinks
    yield return Room("BossRoom", true);
    var grey = Comp<Boss>().GetComponent<Health>();
    Place(grey.GetComponent<Collider2D>().bounds.min.x - 0.7f, -3.25f);
    yield return Tap(Key.J);
    yield return Listen(0.35f);
    yield return Tap(Key.J);
    yield return Listen(0.15f);
    Check("C12: a hit makes boss-hurt, and a hit while it blinks makes only the swing", grey.Current == 11 && Only("brush-swing", "boss-hurt", "brush-swing"), $"HP {grey.Current}, {Heard()}");

    // C13: it dies while its blobs are in the air
    yield return Room("BossRoom", true);
    kind.SetValue(Comp<Boss>(), System.Enum.ToObject(kind.FieldType, 2));
    grey = Comp<Boss>().GetComponent<Health>();
    yield return ListenUntil(() => All<PaintBlob>().Count > 1, 4f);
    int flying = All<PaintBlob>().Count;
    Forget();
    grey.TakeDamage(99);
    float died = Time.time;
    yield return Listen(1.2f);
    Check("C13: at 0 HP boss-defeated, its blobs vanish silently, and the door opens after 0.5 s", flying == 2 && All<PaintBlob>().Count == 0 && Only("boss-defeated", "door-opens") && Near(When("door-opens") - died, 0.5f, 0.06f), $"{flying} blobs in the air, {Heard()}, door after {When("door-opens") - died:F2} s");
}

Transform Named(string name) { foreach (var t in All<Transform>()) if (t.name == name) return t; return null; }
void MouseAt(Vector2 at, bool down)
{
    var state = new MouseState { position = at };
    if (down) state = state.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left);
    InputSystem.QueueStateEvent(Mouse.current, state);
}
string Selected() { var now = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject; return now == null ? "nothing" : now.name; }

IEnumerator Screens()
{
    // C16: the menu with the keys
    MouseAt(new Vector2(2f, 2f), false);
    Forget();
    yield return Open("MainMenu");
    yield return Listen(0.5f);
    Check("C16: the menu opens without a sound", Only() && Selected() == "StartButton", $"{Heard()}, selected {Selected()}");
    yield return Tap(Key.S);
    yield return Listen(0.3f);
    bool one = Only("button-move") && Selected() == "CreditsButton";
    yield return Tap(Key.W);
    yield return Listen(0.3f);
    Check("C16: S makes button-move once, and W back once more", one && Only("button-move", "button-move") && Selected() == "StartButton", $"{Heard()}, selected {Selected()}");

    // The same with the mouse
    Forget();
    Vector2 quit = Named("QuitButton").position, start = Named("StartButton").position;
    MouseAt(quit, false);
    yield return Listen(0.3f);
    Check("C16: the mouse on Quit makes button-move once", Only("button-move") && Selected() == "QuitButton", $"{Heard()}, selected {Selected()}");
    Forget();
    yield return Open("MainMenu");
    MouseAt(quit + Vector2.one, false); // a mouse that lies still sends nothing, so it trembles by one pixel
    yield return Listen(0.5f);
    Check("Edge: the menu opens without a sound while the mouse rests on Quit", Only() && Selected() == "QuitButton", $"{Heard()}, selected {Selected()}");
    MouseAt(start, false);
    yield return Listen(0.3f);
    MouseAt(new Vector2(2f, 2f), false);
    yield return Listen(0.2f);

    // Enter twice, the second time before the room is there
    Forget();
    Hold(Key.Enter);
    yield return ListenUntil(() => false, 0.02f);
    Release(Key.Enter);
    yield return ListenUntil(() => false, 0.02f);
    Hold(Key.Enter);
    yield return ListenUntil(() => Scene() == "Room01", 3f);
    Release(Key.Enter);
    yield return Listen(0.3f);
    Check("C16: Enter twice on Start makes button-press once", Scene() == "Room01" && Only("button-press"), $"{Heard()}, scene {Scene()}");

    // C15: the painting screen after Room 2
    RunProgress.RoomCleared(2);
    yield return Open("PaintingReveal");
    Forget();
    float opened = Time.time;
    var pivot = Comp<SpriteMask>().transform;
    yield return Listen(0.2f);
    yield return Tap(Key.Space);
    yield return ListenUntil(() => pivot.lossyScale.y > 0f, 2f);
    float grows = Time.time;
    yield return Listen(0.4f);
    yield return Tap(Key.Space);
    yield return ListenUntil(() => Named("PartText") != null, 3f);
    float done = Time.time;
    Check("C15: painting-wipe starts with the wipe after 0.5 s, and Space before the prompt is silent", Only("painting-wipe") && Near(When("painting-wipe"), grows, 0.03f) && Near(grows - opened, 0.5f, 0.1f) && Scene() == "PaintingReveal", $"{Heard()}, wipe after {grows - opened:F2} s, sound {(When("painting-wipe") - grows) * 1000f:F0} ms off, prompt after {done - grows:F2} s");
    yield return Listen(0.1f);
    Forget();
    float pressed = Time.unscaledTime;
    yield return Tap(Key.Space);
    yield return ListenUntil(() => Scene() == "Room03", 3f);
    float goesOn = Time.unscaledTime - pressed;
    var voice = System.Array.Find(Voices(), v => v.clip != null && v.clip.name == "continue");
    bool plays = voice != null && voice.isPlaying;
    yield return ListenUntil(() => voice == null || !voice.isPlaying, 1f);
    Check("C15: Space makes continue, and the next room doesn't cut it off", Scene() == "Room03" && Count("continue") == 1 && heard.Count == 1 && plays, $"{Heard()}, room there after {goesOn:F2} s, still playing {plays}");

    // C17: the Ending
    foreach (int parts in new[] { 5, 4 })
    {
        RunProgress.RoomCleared(parts);
        Forget();
        yield return Open("Ending");
        yield return Listen(1f);
        Check($"C17: the Ending with {parts} parts has {(parts == 5 ? "the win jingle once" : "no jingle")}", parts == 5 ? Only("jingle-win") : Only(), Heard());
        if (parts == 5) foreach (var v in Voices()) v.Stop();
    }

    // A click on the Ending's button, and the mouse stays there while the menu opens
    Vector2 back = Named("MainMenuButton").position;
    MouseAt(back, false);
    yield return Listen(0.3f);
    Forget();
    MouseAt(back, true);
    yield return ListenUntil(() => false, 0.03f);
    MouseAt(back, false);
    yield return ListenUntil(() => Scene() == "MainMenu", 3f);
    yield return Listen(0.5f);
    Check("Edge: a click on the Ending's button makes button-press once, and the menu opens silently", Scene() == "MainMenu" && Only("button-press"), $"{Heard()}, scene {Scene()}, selected {Selected()}");
    MouseAt(new Vector2(2f, 2f), false);
}

IEnumerator MusicChecks()
{
    // C1: from the menu into Room 1
    MouseAt(new Vector2(2f, 2f), false);
    yield return Open("MainMenu");
    yield return Wait(1f);
    Check("C1: on the menu the music is quiet and muffled", MusicIs(0.7f, 900f, 1f), MusicState());
    float place = Music().time, pressed = Time.unscaledTime;
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 3f);
    yield return Wait(0.6f);
    float later = Music().time - place, passed = Time.unscaledTime - pressed;
    Check("C1: in Room 1 it is normal within 0.6 s, and goes on from the same place", MusicIs(1f, 22000f, 1f) && Near(later, passed, 0.15f), $"{MusicState()}, {later:F2} s further after {passed:F2} s");

    // C2: the boss room and the Ending
    RunProgress.RoomCleared(4);
    yield return Open("PaintingReveal");
    yield return Wait(0.6f);
    Check("C2: on the painting screen it is quiet again", MusicIs(0.7f, 900f, 1f), MusicState());
    yield return Open("BossRoom");
    yield return Frames(2);
    float early = Music().pitch;
    yield return Wait(0.6f);
    Check("C2: in the boss room it is 10 % faster within 0.6 s, without a jump", MusicIs(1f, 22000f, 1.1f) && early < 1.09f, $"{MusicState()}, at first {early:F2}");
    RunProgress.RoomCleared(4);
    yield return Open("Ending");
    yield return Wait(0.6f);
    Check("C2: on the Ending it is slow, quiet and muffled again", MusicIs(0.7f, 900f, 1f), MusicState());
    Check("C17: with 4 parts the music stays as it is", Near(Music().volume, 0.7f, 0.005f), MusicState());

    // C17: the win jingle
    yield return Open("MainMenu");
    RunProgress.RoomCleared(5);
    yield return Open("Ending");
    yield return Wait(1f);
    float low = Music().volume;
    yield return Wait(3f);
    Check("C17: the music goes quiet for the win jingle and comes back", Near(low, 0.14f, 0.005f) && Near(Music().volume, 0.7f, 0.005f), $"{low:F2}, then {Music().volume:F2}");

    // C8: a death in Room 3
    yield return Room("Room03");
    yield return Wait(0.5f);
    place = Music().time;
    float died = Time.unscaledTime;
    hp.TakeDamage(99);
    yield return Until(() => Music().volume <= 0.201f, 1f);
    float down = Time.unscaledTime - died;
    var dead = body;
    yield return Until(() => dead == null, 2f);
    float atRestart = Music().volume;
    yield return Wait(0.6f);
    later = Music().time - place;
    passed = Time.unscaledTime - died;
    Check("C8: at 0 HP the music goes down to 0.2 within 0.1 s", down <= 0.13f, $"after {down:F2} s");
    Check("C8: after the restart it is back, and further in the track than before", MusicIs(1f, 22000f, 1f) && atRestart < 0.6f && Near(later, passed, 0.15f), $"at the restart {atRestart:F2}, then {MusicState()}, {later:F2} s further after {passed:F2} s");

    // Edge: a second death while the music comes back
    config.Play(Sound.JingleLose);
    yield return Until(() => Music().volume <= 0.201f, 1f);
    yield return Until(() => Music().volume > 0.5f, 3f);
    float half = Music().volume, highest = 0f;
    config.Play(Sound.JingleLose);
    float again = Time.unscaledTime;
    while (Time.unscaledTime - again < 0.3f) { yield return null; highest = Mathf.Max(highest, Music().volume); }
    Check("Edge: a second jingle takes the music down again from where it is", highest <= half + 0.03f && Near(Music().volume, 0.2f, 0.005f), $"from {half:F2}, never above {highest:F2}, then {Music().volume:F2}");
    yield return Wait(1.6f);

    // C3: the end of the track. The output is measured without any other sound.
    var music = Music();
    float length = music.clip.length;
    music.time = length - 2f;
    yield return Wait(0.2f);
    float from = music.time, start = Time.unscaledTime, longest = 0f, silentSince = -1f;
    bool plays = true;
    var wave = new float[1024];
    while (Time.unscaledTime - start < 4f)
    {
        yield return null;
        plays &= music.isPlaying;
        AudioListener.GetOutputData(wave, 0);
        float loud = 0f;
        foreach (float s in wave) loud = Mathf.Max(loud, Mathf.Abs(s));
        if (loud > 0.0005f) silentSince = -1f;
        else if (silentSince < 0f) silentSince = Time.unscaledTime;
        else longest = Mathf.Max(longest, Time.unscaledTime - silentSince);
    }
    passed = Time.unscaledTime - start;
    later = music.time + length - from;
    Check("C3: at its end the track starts again by itself, without lost time", plays && music.time < 5f && Near(later, passed, 0.15f), $"{later:F2} s of music in {passed:F2} s");
    Check("C3: the output is never silent for longer than 0.1 s at that place", longest < 0.1f, $"longest silence {longest * 1000f:F0} ms");

    // C19: the import settings
    int right = 0;
    foreach (var entry in config.sounds)
    {
        var importer = (UnityEditor.AudioImporter)UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(entry.clip));
        var set = importer.defaultSampleSettings;
        if (importer.assetPath.EndsWith(".wav") && entry.clip.channels == 1 && set.loadType == AudioClipLoadType.DecompressOnLoad && set.compressionFormat == AudioCompressionFormat.ADPCM) right++;
    }
    var track = (UnityEditor.AudioImporter)UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(config.music));
    var trackSet = track.defaultSampleSettings;
    Check("C19: 30 sounds and the track have the right import settings", right == 30 && track.assetPath.EndsWith(".ogg") && trackSet.loadType == AudioClipLoadType.Streaming && trackSet.compressionFormat == AudioCompressionFormat.Vorbis, $"{right} sounds, {track.assetPath}, {trackSet.loadType}, {trackSet.compressionFormat}");

    // Edge: the sound system restarts, for example because headphones are plugged in
    yield return Open("Room02");
    yield return Wait(1f);
    place = Music().time;
    float restarted = Time.unscaledTime;
    AudioSettings.Reset(AudioSettings.GetConfiguration());
    yield return Wait(1f);
    later = Music().time - place;
    passed = Time.unscaledTime - restarted;
    Check("Edge: after a restart of the sound system the music goes on from the same place", MusicIs(1f, 22000f, 1f) && Near(later, passed, 0.3f), $"playing {Music().isPlaying}, {MusicState()}, {later:F2} s further after {passed:F2} s");
    Forget();
    config.Play(Sound.Jump);
    yield return Listen(0.1f);
    Check("Edge: the other sounds still play after it", Only("jump"), Heard());
}

IEnumerator Run()
{
    yield return Painter();
    yield return Player();
    yield return Enemies();
    yield return DoorAndLight();
    yield return BossFight();
    yield return Screens();
    yield return MusicChecks();
}

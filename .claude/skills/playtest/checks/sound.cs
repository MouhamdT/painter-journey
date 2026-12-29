// Sound and music. "C4" is criterion 4 in Docs/Specs/sound.md. Run it from Room01.
// It reads which file each voice of the SoundPlayer plays. How the sounds sound, only a person can check.
var config = UnityEditor.AssetDatabase.LoadAssetAtPath<SoundConfig>("Assets/_Game/Config/SoundConfig.asset");
Rigidbody2D body = null;
Health hp = null;

// --- Listening: every sound that starts, with its time, pitch and volume --------------------
var heard = new List<(string name, float time, float pitch, float volume)>();
var before = new Dictionary<AudioSource, (AudioClip clip, int place, bool playing)>();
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
    yield return Until(() => Scene() == scene, 5f);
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

    // The sound really comes out of the camera's listener
    var wave = new float[1024];
    float loudest = 0f;
    Hold(Key.J);
    for (float end = Time.time + 0.3f; Time.time < end;) { yield return null; AudioListener.GetOutputData(wave, 0); foreach (float s in wave) loudest = Mathf.Max(loudest, Mathf.Abs(s)); }
    Release(Key.J);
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
    foreach (string scene in new[] { "MainMenu", "Room01", "Room02", "Room03", "Room04", "BossRoom", "PaintingReveal", "Ending" })
    {
        yield return Open(scene);
        Forget();
        yield return Listen(0.4f);
        silent &= Count("land") == 0 && Count("footstep") == 0;
        one &= config.Player == first && Object.FindObjectsByType<SoundPlayer>(FindObjectsSortMode.None).Length == 1;
        moods += config.Player.Mood + " ";
    }
    Check("One sound player for all scenes, which knows the mood of each one", one && moods == "Quiet Normal Normal Normal Normal Fast Quiet Quiet ", moods);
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

IEnumerator Run()
{
    yield return Painter();
    yield return Player();
}

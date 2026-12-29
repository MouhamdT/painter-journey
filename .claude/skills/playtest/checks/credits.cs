// The checks for Docs/Specs/credits.md. "C4" is criterion 4 there. Run it from MainMenu.
// Started from Credits, it also checks that the scene works when it is opened on its own.
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);
var cream = new Color32(0xF0, 0xDF, 0xB8, 0xFF);
var nearBlack = new Color32(0x1B, 0x1A, 0x1F, 0xFF);
var empty = new Color32(0x00, 0xFF, 0x00, 0xFF);

T Named<T>(string name) where T : Component
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var found in root.GetComponentsInChildren<T>(true))
            if (found.name == name) return found;
    return null;
}

Color32[] File(string path, out int width, out int height)
{
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/" + path + ".png"));
    var pixels = picture.GetPixels32();
    (width, height) = (picture.width, picture.height);
    Object.Destroy(picture);
    return pixels;
}

List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) found.AddRange(root.GetComponentsInChildren<T>());
    return found;
}

// The canvas lies on the screen, where a camera can't see it. For a photo it hangs in front of the camera,
// on a green background and without the room. Leave() puts everything back by loading the next scene.
RenderTexture screen;
IEnumerator CanvasOnly(int width, int height)
{
    var cam = Comp<Camera>();
    foreach (var drawn in All<SpriteRenderer>()) drawn.enabled = false;
    if (screen) { cam.targetTexture = null; screen.Release(); Object.Destroy(screen); }
    screen = new RenderTexture(width, height, 24);
    cam.targetTexture = screen;
    cam.clearFlags = CameraClearFlags.SolidColor;
    cam.backgroundColor = Color.green;
    var canvas = Comp<Canvas>();
    canvas.renderMode = RenderMode.ScreenSpaceCamera;
    canvas.worldCamera = cam;
    canvas.planeDistance = 5f;
    yield return Frames(4);
}
void Leave() { Comp<Camera>().targetTexture = null; if (screen) { screen.Release(); Object.Destroy(screen); } screen = null; }
Color32[] CanvasPhoto()
{
    Comp<Camera>().Render();
    var before = RenderTexture.active;
    RenderTexture.active = screen;
    var picture = new Texture2D(screen.width, screen.height, TextureFormat.RGB24, false);
    picture.ReadPixels(new Rect(0, 0, screen.width, screen.height), 0, 0);
    picture.Apply();
    RenderTexture.active = before;
    var pixels = picture.GetPixels32();
    Object.Destroy(picture);
    return pixels;
}
bool Same(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) < 8 && Mathf.Abs(a.g - b.g) < 8 && Mathf.Abs(a.b - b.b) < 8;

// The place of a rectangle on the photo, in pixels from the bottom left.
Rect OnPhoto(RectTransform area)
{
    var corners = new Vector3[4];
    area.GetWorldCorners(corners);
    Vector2 low = Comp<Camera>().WorldToScreenPoint(corners[0]), high = Comp<Camera>().WorldToScreenPoint(corners[2]);
    return new Rect(low, high - low);
}

// Is a text sharp? Every pixel has the text's color or none, and each font pixel is a full square on the screen.
// Each line is centred by itself, so it can start half a font pixel beside the others: every line has its own grid.
string Blurred(TMP_Text text, int block)
{
    var pixels = CanvasPhoto();
    int w = screen.width, h = screen.height, soft = 0, lit = 0, inLines = 0, uneven = 0;
    var on = new bool[w * h];
    for (int i = 0; i < pixels.Length; i++)
    {
        if (Same(pixels[i], empty)) continue;
        if (!Same(pixels[i], text.color)) { soft++; continue; }
        on[i] = true;
        lit++;
    }
    float middle = OnPhoto(text.rectTransform).center.y, unit = h / 1080f;
    for (int n = 0; n < text.textInfo.lineCount; n++)
    {
        var line = text.textInfo.lineInfo[n];
        int low = Mathf.RoundToInt(middle + line.descender * unit), high = Mathf.RoundToInt(middle + line.ascender * unit), x0 = w, y0 = high;
        for (int y = low; y < high; y++) for (int x = 0; x < w; x++)
            if (on[y * w + x]) { inLines++; x0 = Mathf.Min(x0, x); y0 = Mathf.Min(y0, y); }
        for (int y = y0; y < high; y++) for (int x = x0; x < w; x++)
            if (on[y * w + x] != on[(y - (y - y0) % block) * w + x - (x - x0) % block]) uneven++;
    }
    return lit > 200 && soft == 0 && uneven == 0 && inLines == lit ? "" : $" {text.name}: {lit} lit, {lit - inLines} outside the lines, {soft} soft, {uneven} uneven;";
}

// How many art pixels of a picture on the canvas differ from its file. The middle of a 9-slice is stretched.
int WrongImage(Color32[] seen, UnityEngine.UI.Image image, int border)
{
    var real = File("UI/" + image.overrideSprite.name, out int width, out int height);
    var place = OnPhoto(image.rectTransform);
    int columns = Mathf.RoundToInt(place.width / 3f), rows = Mathf.RoundToInt(place.height / 3f), wrong = 0;
    int left = Mathf.RoundToInt(place.xMin), low = Mathf.RoundToInt(place.yMin);
    int Source(int at, int all, int size) => border == 0 ? at : at < border ? at : at >= all - border ? size - (all - at) : border;
    if (border == 0 && (columns != width || rows != height)) return 9999;
    for (int y = 0; y < rows * 3; y++) for (int x = 0; x < columns * 3; x++)
    {
        var wanted = real[Source(y / 3, rows, height) * width + Source(x / 3, columns, width)];
        if (!Same(seen[(low + y) * screen.width + left + x], wanted.a == 0 ? empty : wanted)) wrong++;
    }
    return wrong;
}

void MouseAt(Vector2 at, bool down)
{
    var state = new MouseState { position = at };
    if (down) state = state.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left);
    InputSystem.QueueStateEvent(Mouse.current, state);
}

// --- Buttons and sounds ----------------------------------------------------------------------
var config = UnityEditor.AssetDatabase.LoadAssetAtPath<SoundConfig>("Assets/_Game/Config/SoundConfig.asset");
int presses, moves;
void Listen(string clip, ref int count, Dictionary<AudioSource, int> places)
{
    foreach (var voice in config.Player.GetComponents<AudioSource>())
    {
        bool plays = voice.isPlaying && voice.clip != null && voice.clip.name == clip;
        if (plays && (!places.TryGetValue(voice, out int place) || voice.timeSamples < place)) count++;
        if (plays) places[voice] = voice.timeSamples; else places.Remove(voice);
    }
}
var pressPlaces = new Dictionary<AudioSource, int>();
var movePlaces = new Dictionary<AudioSource, int>();
void Hear() { Listen("button-press", ref presses, pressPlaces); Listen("button-move", ref moves, movePlaces); }
IEnumerator Watch(float seconds) { float end = Time.unscaledTime + seconds; while (Time.unscaledTime < end) { Hear(); yield return null; } }
IEnumerator WatchFor(string scene) { float end = Time.unscaledTime + 3f; while (Scene() != scene && Time.unscaledTime < end) { Hear(); yield return null; } }
void Forget() { Hear(); presses = 0; moves = 0; }
AudioSource Music() => config.Player.transform.Find("Music").GetComponent<AudioSource>();

IEnumerator Open(string scene)
{
    ReleaseAll();
    SceneManager.LoadScene(scene);
    yield return null;
    yield return WatchFor(scene);
    yield return Watch(0.5f);
}
// The names of the yellow buttons
string Yellow()
{
    string names = "";
    foreach (var button in All<UnityEngine.UI.Button>())
        if (button.image.overrideSprite.name == "button-selected" && Same(button.GetComponentInChildren<TMP_Text>().color, nearBlack)) names += (names == "" ? "" : " ") + button.name;
    return names;
}
Vector2 Place(string button) => Named<UnityEngine.UI.Button>(button).transform.position;

// Two presses of Enter, 0.2 s from the start of one to the start of the next
IEnumerator EnterTwice()
{
    float first = Time.unscaledTime;
    Hold(Key.Enter); yield return Watch(0.05f); Release(Key.Enter);
    while (Time.unscaledTime - first < 0.2f) { Hear(); yield return null; }
    Hold(Key.Enter); yield return Watch(0.05f); Release(Key.Enter);
    yield return Watch(1f);
}

// Every name the credits need: the tools in the log's tool table, Claude Code, and each pack or font in quotes.
// "unknown" is a source in the log that is none of them and not made from another file of the game.
List<string> Names(string log, out string unknown)
{
    var names = new List<string> { "Claude Code" };
    foreach (var line in log.Substring(log.IndexOf("## Tools and licences")).Split('\n'))
        if (line.StartsWith("| ") && !line.StartsWith("| Tool ")) names.Add(line.Split('|')[1].Split('(')[0].Trim());
    unknown = "";
    int start = log.IndexOf("## Assets in the game"), end = log.IndexOf("\n## ", start + 5);
    foreach (var line in log.Substring(start, end - start).Split('\n'))
    {
        if (!line.StartsWith("| `")) continue;
        string source = line.Split('|')[2].Trim();
        if (source.StartsWith("\"")) names.Add(source.Split('"')[1]);
        else if (!names.Exists(source.StartsWith) && !source.StartsWith("The finished `") && !source.StartsWith("Copy of the finished `")) unknown += " " + source;
    }
    return names;
}

IEnumerator Run()
{
    if (Scene() == "Credits")
    {
        yield return Watch(1f);
        bool selected = Yellow() == "BackButton" && Music().isPlaying && config.Player.Mood == MusicMood.Quiet;
        yield return Tap(Key.Enter);
        yield return WatchFor("MainMenu");
        Check("Edge: opened on its own, the credits scene works the same", selected && Scene() == "MainMenu", $"Back and quiet music {selected}, then {Scene()}");
    }
    if (!Application.CanStreamedLevelBeLoaded("Credits")) { Check("The scene Credits is in the build list", false, "missing"); yield break; }
    var scenes = new List<string>();
    foreach (var s in UnityEditor.EditorBuildSettings.scenes) scenes.Add(System.IO.Path.GetFileNameWithoutExtension(s.path));
    Check("Credits is the last scene in the build list", string.Join(" ", scenes) == "MainMenu Room01 Room02 Room03 Room04 BossRoom PaintingReveal Ending Credits", string.Join(" ", scenes));

    // C1 and C2: the menu
    MouseAt(new Vector2(2f, 2f), false);
    yield return Open("MainMenu");
    string places = "";
    foreach (var button in All<UnityEngine.UI.Button>()) { var area = (RectTransform)button.transform; places += $"{button.name} {area.anchoredPosition.y} {area.rect.width}x{area.rect.height} '{button.GetComponentInChildren<TMP_Text>().text}' "; }
    Check("C1: the menu has Start, Credits and Quit, and Start is yellow", places == "StartButton -180 324x84 'Start' CreditsButton -279 324x84 'Credits' QuitButton -378 324x84 'Quit' " && Yellow() == "StartButton", $"{places}, yellow {Yellow()}");
    string way = "";
    foreach (var key in new[] { Key.S, Key.S, Key.S, Key.W, Key.W, Key.W }) { yield return Tap(key); way += Yellow().Replace("Button", "") + " "; }
    Check("C2: S and W go through the three buttons and stop at the ends", way == "Credits Quit Quit Credits Start Start ", way);
    MouseAt(Place("CreditsButton"), false);
    yield return Watch(0.2f);
    string hovered = Yellow();
    MouseAt(new Vector2(2f, 2f), false);
    yield return Watch(0.2f);
    Check("C2: the mouse on Credits selects it", hovered == "CreditsButton", hovered);

    // C3 and C7: into the credits
    yield return Open("MainMenu");
    var player = config.Player;
    float music = Music().time, since = Time.unscaledTime;
    yield return Tap(Key.S);
    Forget();
    Hold(Key.Enter); yield return Watch(0.05f); Release(Key.Enter);
    yield return WatchFor("Credits");
    yield return Watch(0.6f);
    Check("C3: Enter on Credits opens the credits with one button-press", Scene() == "Credits" && presses == 1 && moves == 0 && Yellow() == "BackButton", $"scene {Scene()}, {presses} presses, {moves} moves, yellow {Yellow()}");
    if (Scene() != "Credits") yield break;
    yield return Tap(Key.S); yield return Tap(Key.W); yield return Watch(0.1f);
    Check("Edge: S and W change nothing on the credits screen", Yellow() == "BackButton" && moves == 0 && Scene() == "Credits", $"yellow {Yellow()}, {moves} moves");

    // C5 and C7: back with Enter, and with a click
    Forget();
    Hold(Key.Enter); yield return Watch(0.05f); Release(Key.Enter);
    yield return WatchFor("MainMenu");
    yield return Watch(0.6f);
    bool enter = Scene() == "MainMenu" && presses == 1;
    float later = Music().time - music, passed = Time.unscaledTime - since;
    Check("C7: the music goes on, quiet as before, on the way there and back", config.Player == player && Music().isPlaying && config.Player.Mood == MusicMood.Quiet && Near(later, passed, 0.2f) && Near(Music().volume, 0.7f, 0.01f), $"{later:F2} s further after {passed:F2} s, volume {Music().volume:F2}");
    yield return Open("Credits");
    var back = Place("BackButton");
    MouseAt(back, false); yield return Watch(0.1f);
    MouseAt(back, true); yield return Watch(0.05f);
    MouseAt(back, false);
    yield return WatchFor("MainMenu");
    Check("C5: Enter and a click on Back open the menu", enter && Scene() == "MainMenu", $"Enter {enter}, click {Scene()}");

    // The mouse rests where Back appears
    MouseAt(back, false);
    yield return Watch(0.3f);
    SceneManager.LoadScene("Credits");
    yield return null;
    Forget();
    yield return WatchFor("Credits");
    MouseAt(back + Vector2.one, false);
    yield return Watch(0.5f);
    Check("Edge: the credits open without a sound while the mouse rests on Back", presses == 0 && moves == 0 && Yellow() == "BackButton", $"{presses} presses, {moves} moves");
    MouseAt(new Vector2(2f, 2f), false);

    // C6: Enter twice quickly
    yield return Open("MainMenu");
    yield return Tap(Key.S);
    Forget();
    yield return EnterTwice();
    Check("C6: Enter twice quickly on Credits stays on the credits", Scene() == "Credits" && presses == 1, $"scene {Scene()}, {presses} presses");
    yield return Open("Credits");
    Forget();
    yield return EnterTwice();
    Check("Edge: Enter twice quickly on Back stays on the menu", Scene() == "MainMenu" && presses == 1, $"scene {Scene()}, {presses} presses");

    // C4 and C8: the screen itself
    yield return Open("Credits");
    var title = Named<TMP_Text>("TitleText");
    var text = Named<TMP_Text>("CreditsText");
    string missing = "";
    var names = Names(System.IO.File.ReadAllText("Docs/AssetLog.md"), out string unknown);
    foreach (var name in names) if (!text.text.Contains(name)) missing += " " + name;
    Check("C8: every tool, pack and font of the asset log is named, and my name too", missing == "" && unknown == "" && names.Count >= 6 && text.text.Contains("Mouhamd Taweel"), $"{string.Join(", ", names)}; missing:{missing}; unknown source:{unknown}");
    string spec = System.IO.File.ReadAllText("Docs/Specs/credits.md");
    string wanted = "";
    foreach (var line in spec.Split('\n')) if (line.StartsWith(">")) wanted += line.Substring(1).Trim().Replace("**", "") + "\n";
    Check("C4: the title and the text are the ones in the spec", title.text == "Credits" && text.text.Trim() == wanted.Trim(), $"title {title.text}, {text.text.Length} of {wanted.Trim().Length} characters");
    string bad = "", soft = "";
    bool control = true;
    foreach (var (width, height) in new[] { (1920, 1080), (1280, 720) })
    {
        yield return CanvasOnly(width, height);
        float unit = height / 1080f;
        var panel = OnPhoto(Named<UnityEngine.UI.Image>("Panel").rectTransform);
        var button = OnPhoto((RectTransform)Named<UnityEngine.UI.Button>("BackButton").transform);
        Rect Ink(TMP_Text of) { of.ForceMeshUpdate(); var box = OnPhoto(of.rectTransform); var size = (Vector2)of.textBounds.size * unit; return new Rect(box.center + (Vector2)of.textBounds.center * unit - size / 2f, size); }
        Rect ink = Ink(text), top = Ink(title);
        float frame = 8f * 3f * unit;
        if (text.textInfo.lineCount != wanted.Trim().Split('\n').Length) bad += $" {text.textInfo.lineCount} lines";
        if (ink.xMin < panel.xMin + frame || ink.xMax > panel.xMax - frame || ink.yMin < panel.yMin + frame || ink.yMax > panel.yMax - frame) bad += $" text {ink} out of the panel {panel}";
        if (top.yMin <= panel.yMax || top.yMax > height || button.yMax >= panel.yMin || button.yMin < 0f) bad += " something overlaps";
        foreach (var place in new[] { panel, button, ink, top }) if (Mathf.Abs(place.center.x - width / 2f) > 4f) bad += $" {place} isn't centred";
        foreach (var of in new[] { title, text }) if (!of.font.HasCharacters(of.text.Replace("\n", ""), out List<char> none) || of.font.name != "NotJamNovel13" || !Same(of.color, cream)) bad += " font of " + of.name;
        if (width == 1920)
        {
            foreach (var of in All<TMP_Text>()) of.enabled = false;
            Named<UnityEngine.UI.Image>("Panel").enabled = false;
            yield return Frames(2);
            int wrongButton = WrongImage(CanvasPhoto(), Named<UnityEngine.UI.Button>("BackButton").image, 4);
            Named<UnityEngine.UI.Image>("Panel").enabled = true;
            yield return Frames(2);
            int wrongPanel = WrongImage(CanvasPhoto(), Named<UnityEngine.UI.Image>("Panel"), 8);
            if (wrongButton + wrongPanel > 0) bad += $" {wrongButton} and {wrongPanel} wrong pixels in button and panel";
        }
        foreach (var image in All<UnityEngine.UI.Image>()) image.enabled = false;
        foreach (var of in new[] { title, text })
        {
            foreach (var other in All<TMP_Text>()) other.enabled = other == of;
            yield return Frames(2);
            soft += Blurred(of, Mathf.RoundToInt(of.fontSize * unit / 13f));
        }
        // A size that doesn't fit the font has to be noticed
        text.fontSize = 40f;
        yield return Frames(2);
        control &= Blurred(text, Mathf.RoundToInt(39f * unit / 13f)) != "";
        text.fontSize = 39f;
        foreach (var of in All<TMP_Text>()) of.enabled = true;
        foreach (var image in All<UnityEngine.UI.Image>()) image.enabled = true;
        yield return Frames(2);
    }
    Leave();
    Check("C4: the text fits into the panel and nothing overlaps, at 1080p and 720p", bad == "", bad == "" ? "fine" : bad);
    Check("C4: every font pixel is one sharp square, at 1080p and 720p", soft == "" && control, (soft == "" ? "fine" : soft) + $", a wrong size is noticed {control}");

    // Last, because a failure stops Play Mode: the top edge of Back is where the menu's Quit opens.
    yield return Open("Credits");
    var edge = (RectTransform)Named<UnityEngine.UI.Button>("BackButton").transform;
    var at = (Vector2)edge.position + new Vector2(0f, (edge.rect.height / 2f - 6f) * edge.lossyScale.y);
    MouseAt(at, false); yield return Watch(0.1f);
    float first = Time.unscaledTime;
    MouseAt(at, true); yield return Watch(0.05f); MouseAt(at, false);
    yield return WatchFor("MainMenu");
    while (Time.unscaledTime - first < 0.25f) yield return null;
    var quit = (RectTransform)Named<UnityEngine.UI.Button>("QuitButton").transform;
    bool onQuit = RectTransformUtility.RectangleContainsScreenPoint(quit, at);
    MouseAt(at, true); yield return Watch(0.05f); MouseAt(at, false);
    yield return Watch(0.5f);
    Check("Edge: a double click on the top edge of Back doesn't quit the game", onQuit && Scene() == "MainMenu", $"second click on Quit {onQuit}, scene {Scene()}");
}

// The checks for Docs/Specs/tiles-and-ui.md. "C4" is criterion 4 there. Run it from Room01.
// The pictures on the screen are compared with their files, pixel by pixel.
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);

bool Is(Color c, Color32 w) => Near(c.r, w.r / 255f, 0.03f) && Near(c.g, w.g / 255f, 0.03f) && Near(c.b, w.b / 255f, 0.03f);

T Named<T>(string name) where T : Component
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var found in root.GetComponentsInChildren<T>(true))
            if (found.name == name) return found;
    return null;
}

// What the camera really shows, as a picture of 1920 x 1080 or another size.
Texture2D Photo(int width = 1920, int height = 1080)
{
    var cam = Comp<Camera>();
    var target = new RenderTexture(width, height, 24);
    cam.targetTexture = target;
    cam.Render();
    var before = RenderTexture.active;
    RenderTexture.active = target;
    var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
    picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
    picture.Apply();
    cam.targetTexture = null;
    RenderTexture.active = before;
    target.Release();
    Object.Destroy(target);
    return picture;
}
// The color at a place in the room, for a camera of 16:9.
Color At(Texture2D photo, float x, float y)
{
    var cam = Comp<Camera>();
    float perUnit = 540f / cam.orthographicSize;
    Vector2 middle = cam.transform.position;
    return photo.GetPixel(Mathf.FloorToInt(960f + (x - middle.x) * perUnit), Mathf.FloorToInt(540f + (y - middle.y) * perUnit));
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

// --- Stones --------------------------------------------------------------------------------
// Which picture belongs to which object. Null: it isn't a wall, a floor or a platform.
string TileOf(string name) =>
    name.StartsWith("Floor") ? "floor" :
    name.StartsWith("MovingPlatform") ? "platform-moving" :
    name.StartsWith("Platform") || name.StartsWith("Ledge") ? "platform" :
    name.StartsWith("Wall") || name.StartsWith("Ceiling") ? "wall" : null;

IEnumerator Open(string scene)
{
    ReleaseAll();
    SceneManager.LoadScene(scene);
    yield return null;
    yield return Until(() => Scene() == scene, 5f);
    yield return Frames(3);
}

// How many art pixels of a picture differ from the file. The tiles start at the bottom left.
// "size" is how many screen pixels an art pixel is wide: with 3, all 3 x 3 of them must match.
string firstWrong = "";
int WrongPixels(Texture2D photo, SpriteRenderer drawn, string file, int size, List<Bounds> inFront, out int looked)
{
    var real = File("Tiles/" + file, out int width, out int height);
    var seen = photo.GetPixels32();
    var cam = Comp<Camera>();
    float perUnit = 540f / cam.orthographicSize;
    Vector2 middle = cam.transform.position, low = drawn.bounds.min;
    int columns = Mathf.RoundToInt(drawn.bounds.size.x * 32f), rows = Mathf.RoundToInt(drawn.bounds.size.y * 32f), wrong = 0;
    looked = 0;
    for (int y = 0; y < rows; y++)
        for (int x = 0; x < columns; x++)
        {
            var place = new Vector3(low.x + (x + 0.5f) / 32f, low.y + (y + 0.5f) / 32f, 0f);
            bool hidden = false;
            foreach (var other in inFront) hidden |= other.Contains(place);
            Vector2 onScreen = new Vector2(960f, 540f) + ((Vector2)place - middle) * perUnit;
            if (hidden || onScreen.x < 2f || onScreen.x > 1918f || onScreen.y < 2f || onScreen.y > 1078f) continue;
            looked++;
            Color32 wanted = real[y % height * width + x % width];
            bool good = true;
            for (int k = 0; k < size * size && good; k++)
            {
                float px = onScreen.x + ((k % size + 0.5f) / size - 0.5f) * perUnit / 32f, py = onScreen.y + ((k / size + 0.5f) / size - 0.5f) * perUnit / 32f;
                Color32 shown = seen[Mathf.FloorToInt(py) * 1920 + Mathf.FloorToInt(px)];
                good = Mathf.Abs(shown.r - wanted.r) < 8 && Mathf.Abs(shown.g - wanted.g) < 8 && Mathf.Abs(shown.b - wanted.b) < 8;
            }
            if (!good) { wrong++; firstWrong = $"({place.x:F2}, {place.y:F2})"; }
        }
    return wrong;
}

// "size" as above, "parts" is how many walls, floors and platforms the room has.
IEnumerator Stones(string scene, int size, int parts)
{
    yield return Open(scene);
    if (scene == "Room04")
    {
        // C6: how many of 44 places on the bright edge of the floor are visible, with each dead enemy
        var steps = new List<int>();
        var enemies = new List<Health>();
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var target in root.GetComponentsInChildren<Health>())
                if (!target.GetComponent<PlayerController>()) enemies.Add(target);
        for (int i = 0; i <= enemies.Count; i++)
        {
            yield return Wait(1f);
            var picture = Photo();
            int visible = 0;
            for (float x = -10.75f; x < 11f; x += 0.5f) if (At(picture, x, -4.06f).grayscale > 0.1f) visible++;
            steps.Add(visible);
            Object.Destroy(picture);
            if (i < enemies.Count) enemies[i].TakeDamage(99);
        }
        bool grows = steps[0] > 0 && steps[steps.Count - 1] == 44;
        for (int i = 1; i < steps.Count; i++) grows &= steps[i] > steps[i - 1];
        Check("C6: in Room04 the floor is dark outside the light, and more of it is visible with each dead enemy", grows && enemies.Count == 3, string.Join(", ", steps) + " of 44 places");
    }

    var pieces = new List<(SpriteRenderer drawn, BoxCollider2D box)>();
    int plain = 0;
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var drawn in root.GetComponentsInChildren<SpriteRenderer>())
        {
            if (TileOf(drawn.name) != null) pieces.Add((drawn, drawn.GetComponent<BoxCollider2D>()));
            else if (drawn.sprite.name == "Square") plain++;
        }
    int good = 0;
    string bad = "";
    foreach (var (drawn, box) in pieces)
    {
        bool ok = drawn.sprite.name == TileOf(drawn.name) && drawn.color == Color.white && drawn.transform.lossyScale == Vector3.one && drawn.transform.childCount == (drawn.name == "MovingPlatform2" ? 1 : 0)
            && Vector2.Distance(drawn.bounds.min, box.bounds.min) < 0.001f && Vector2.Distance(drawn.bounds.max, box.bounds.max) < 0.001f;
        if (ok) good++; else bad += " " + drawn.name;
    }
    Check($"C1: in {scene} every wall, floor and platform has its stones, exactly as big as its hit box", good == parts && pieces.Count == parts && plain == 0, $"{good} of {pieces.Count}, {plain} other plain pieces{bad}");
    if (good != pieces.Count) yield break;

    // Photo and places belong to the same moment, also on the moving platforms
    var photo = Photo();
    int wrong = 0, looked = 0, edges = 0, grounds = 0;
    bad = "";
    foreach (var (drawn, box) in pieces)
    {
        var inFront = new List<Bounds>();
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var other in root.GetComponentsInChildren<SpriteRenderer>())
                if (other.enabled && other.sortingOrder > drawn.sortingOrder)
                {
                    var b = other.bounds;
                    // Characters and blobs stand between two art pixels, so their soft edge reaches one further.
                    float soft = other.drawMode == SpriteDrawMode.Tiled ? 0f : 2f / 32f;
                    b.Expand(new Vector3(soft, soft, 10f));
                    inFront.Add(b);
                }
        // A moving platform stands between two art pixels, so only its edge and its place count.
        bool moves = drawn.name.StartsWith("Moving");
        if (!moves)
        {
            int here = WrongPixels(photo, drawn, TileOf(drawn.name), size, inFront, out int seen);
            wrong += here;
            looked += seen;
            if (here > 0) bad += $" {drawn.name} {here}, last at {firstWrong}";
        }
        if (TileOf(drawn.name) == "wall") continue;
        grounds++;
        var g = drawn.bounds;
        bool edge = true;
        for (float x = g.min.x + 0.1f; x < g.max.x; x += 0.2f)
        {
            bool hidden = false;
            foreach (var other in inFront) hidden |= other.Contains(new Vector3(x, g.max.y - 0.06f, 0f));
            if (hidden) continue;
            edge &= Is(At(photo, x, g.max.y - 0.03f), midGrey) && Is(At(photo, x, g.max.y - 0.09f), midGrey) && !Is(At(photo, x, g.max.y - 0.16f), midGrey);
        }
        if (edge) edges++; else bad += " edge of " + drawn.name;
    }
    Object.Destroy(photo);
    Check($"C2: in {scene} every floor and platform has a bright edge of 0.125 from end to end", edges == grounds && grounds > 0, $"{edges} of {grounds}{bad}");
    Check($"C5: in {scene} all pixels of the stones are right, without gaps between the tiles", wrong == 0 && looked > 10000, $"{wrong} of {looked} are wrong{bad}");
}

IEnumerator Rider()
{
    // C4: the pot on the second moving platform
    yield return Open("Room03");
    var platform = Named<BoxCollider2D>("MovingPlatform2");
    var pot = Named<BoxCollider2D>("ShooterRider");
    var art = pot.transform.Find("Art").GetComponent<SpriteRenderer>();
    float start = platform.transform.position.x, moved = 0f, worst = 0f, end = Time.time + 2f;
    bool normal = true;
    while (Time.time < end)
    {
        moved = Mathf.Max(moved, Mathf.Abs(platform.transform.position.x - start));
        worst = Mathf.Max(worst, Vector2.Distance(pot.transform.position - platform.transform.position, new Vector2(1f, 0.75f)));
        normal &= Near(Mathf.Abs(art.transform.lossyScale.x), 1f, 0.001f) && Near(art.transform.lossyScale.y, 1f, 0.001f) && pot.transform.localScale == Vector3.one;
        yield return null;
    }
    Check("C4: the pot rides along at its normal size", moved > 2f && worst < 0.001f && normal, $"moved {moved:F2}, distance off by {worst:F4}, normal size {normal}");
}

// --- Doors ---------------------------------------------------------------------------------
List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) found.AddRange(root.GetComponentsInChildren<T>());
    return found;
}
Rigidbody2D Painter() => Comp<PlayerController>().GetComponent<Rigidbody2D>();
void KillAll() { foreach (var target in All<Health>()) if (!target.GetComponent<PlayerController>()) target.TakeDamage(99); }

// A door picture is right when it is white, not stretched, and exactly as big as its hit box of 1 x 2.
bool DoorPicture(SpriteRenderer drawn, string picture)
{
    var box = drawn.GetComponent<BoxCollider2D>().bounds;
    return drawn.sprite.name == picture && drawn.color == Color.white && drawn.transform.lossyScale == Vector3.one
        && Vector2.Distance(drawn.bounds.min, box.min) < 0.001f && Vector2.Distance(box.size, new Vector2(1f, 2f)) < 0.001f && Vector2.Distance(drawn.bounds.size, box.size) < 0.001f;
}

IEnumerator Doors(string scene, int size)
{
    yield return Open(scene);
    var door = Comp<Door>().GetComponent<SpriteRenderer>();
    var closed = Named<SpriteRenderer>("ClosedBlock");
    var body = Painter();
    Vector2 start = body.position, place = closed.transform.position;
    bool picture = DoorPicture(closed, "door-closed");
    body.position = place + new Vector2(-2f, -0.25f);
    Hold(Key.D);
    yield return Wait(0.4f);
    float stopped = body.position.x;
    ReleaseAll();
    Check($"C7: in {scene} the closed door is 1 x 2 and I can't walk through it", picture && closed.gameObject.activeInHierarchy && !door.enabled && Near(stopped, place.x - 1f, 0.02f) && Scene() == scene, $"picture {closed.sprite.name}, right {picture}, stopped {place.x - stopped:F2} before its middle");
    // In Room 4 the closed door stands in the dark, so its colours are only compared in the other rooms
    int wrongClosed = 0;
    body.position = start;
    body.linearVelocity = Vector2.zero;
    yield return Frames(3);
    if (picture && scene != "Room04")
    {
        var before = Photo();
        wrongClosed = WrongPixels(before, closed, "door-closed", size, new List<Bounds>(), out _);
        Object.Destroy(before);
    }
    KillAll();
    float killed = Time.time;
    yield return Until(() => door.enabled, 3f);
    float opened = Time.time - killed;
    yield return Wait(0.2f);
    bool light = DoorPicture(door, "door-open");
    int wrongOpen = 0, looked = 0;
    if (light)
    {
        var after = Photo();
        wrongOpen = WrongPixels(after, door, "door-open", size, new List<Bounds>(), out looked);
        Object.Destroy(after);
    }
    Check($"C8: in {scene} the open door takes its place 0.5 s after the last enemy", light && Near(opened, 0.5f, 0.06f) && !closed.gameObject.activeInHierarchy && (Vector2)door.transform.position == place, $"picture {door.sprite.name}, right {light}, after {opened:F2} s");
    Check($"C7 and C8: in {scene} all pixels of both doors are right", picture && light && looked > 1500 && wrongClosed == 0 && wrongOpen == 0, $"closed {wrongClosed}, open {wrongOpen} of {looked} are wrong");
    body.position = place + new Vector2(-2f, -0.25f);
    Hold(Key.D);
    yield return Until(() => Scene() == "PaintingReveal", 2f);
    ReleaseAll();
    Check($"C8: in {scene} touching the open door loads the painting", Scene() == "PaintingReveal", "scene " + Scene());
}

// --- Paint splash --------------------------------------------------------------------------
List<SpriteRenderer> Splashes()
{
    var found = new List<SpriteRenderer>();
    foreach (var drawn in All<SpriteRenderer>()) if (drawn.name.StartsWith("PaintSplash")) found.Add(drawn);
    return found;
}
PaintBlob Shoot(string prefab, Vector2 from, Vector2 velocity)
{
    var blob = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<PaintBlob>("Assets/_Game/Prefabs/" + prefab + ".prefab"), from, Quaternion.identity);
    blob.Launch(velocity, prefab == "PaintBlob" ? 0.4f : 0.5f, 1);
    return blob;
}
// Where a straight line meets the edge of the room.
Vector2 EdgeOfRoom(Vector2 from, Vector2 direction)
{
    foreach (var hit in Physics2D.RaycastAll(from, direction, 30f)) if (hit.collider.GetComponent<RoomBounds>()) return hit.point;
    return Vector2.positiveInfinity;
}
int mostSplashes;
IEnumerator WatchSplashes(float seconds)
{
    mostSplashes = 0;
    float end = Time.time + seconds;
    while (Time.time < end) { mostSplashes = Mathf.Max(mostSplashes, Splashes().Count); yield return null; }
}

IEnumerator OneSplash(string where, string prefab, Vector2 from, Vector2 direction)
{
    Vector2 wanted = EdgeOfRoom(from, direction);
    var material = Shoot(prefab, from, direction * 6f).GetComponent<SpriteRenderer>().sharedMaterial;
    yield return Until(() => Splashes().Count > 0, 2f);
    var seen = Splashes();
    if (seen.Count == 0) { Check("C9: a splash " + where, false, "no splash"); yield break; }
    float start = Time.time;
    Vector2 at = seen[0].transform.position, big = seen[0].bounds.size;
    bool right = seen.Count == 1 && seen[0].sprite.name == "splash" && seen[0].color == Color.white && seen[0].sharedMaterial == material && All<PaintBlob>().Count == 0;
    yield return Until(() => Splashes().Count == 0, 2f);
    float visible = Time.time - start;
    Check("C9: a splash " + where, right && Vector2.Distance(at, wanted) < 0.02f && Vector2.Distance(big, new Vector2(0.5f, 0.5f)) < 0.001f && Near(visible, 0.2f, 0.03f), $"at ({at.x:F2}, {at.y:F2}), wanted ({wanted.x:F2}, {wanted.y:F2}), {big.x:F2} x {big.y:F2}, {visible:F2} s");
}

IEnumerator SplashChecks()
{
    yield return Open("Room01");
    foreach (var target in All<Health>()) if (!target.GetComponent<PlayerController>()) target.gameObject.SetActive(false);
    yield return OneSplash("on the floor", "PaintBlob", new Vector2(-3f, -2.5f), Vector2.down);
    yield return OneSplash("on the left wall", "PaintBlob", new Vector2(-6f, 0f), Vector2.left);
    yield return OneSplash("on the right wall, from the boss", "PaintBlobBoss", new Vector2(6f, 0f), Vector2.right);
    yield return OneSplash("on the ceiling", "PaintBlob", new Vector2(-3f, 2.5f), Vector2.up);
    yield return OneSplash("on the closed door", "PaintBlob", new Vector2(6f, -3f), Vector2.right);

    Shoot("PaintBlob", new Vector2(-6f, 0f), Vector2.left * 6f);
    Shoot("PaintBlob", new Vector2(-6f, 1.5f), Vector2.left * 6f);
    yield return WatchSplashes(0.7f);
    Check("Edge: two blobs on the same wall make two splashes", mostSplashes == 2, $"{mostSplashes} at once");

    // C10 and C11
    var body = Painter();
    var hp = body.GetComponent<Health>();
    body.position = new Vector2(-3f, -3.25f);
    yield return Wait(0.2f);
    Hold(Key.D); yield return Wait(0.05f); ReleaseAll();
    yield return Wait(0.2f);
    var flying = Shoot("PaintBlob", body.position + Vector2.right * 4f, Vector2.left * 6f);
    yield return Until(() => flying.transform.position.x - body.position.x < 2.2f, 2f);
    yield return Tap(Key.Space);
    yield return WatchSplashes(0.5f);
    Check("C10: no splash when I wash a blob away", !flying && mostSplashes == 0 && hp.Current == 3, $"blob gone {!flying}, {mostSplashes} splashes, HP {hp.Current}");
    Shoot("PaintBlob", body.position + Vector2.up * 1.5f, Vector2.down * 6f);
    yield return Until(() => All<PaintBlob>().Count > 0 && hp.Current == 2, 1f);
    yield return WatchSplashes(0.5f);
    Check("C10: no splash when a blob hits me", All<PaintBlob>().Count == 0 && mostSplashes == 0 && hp.Current == 2, $"{mostSplashes} splashes, HP {hp.Current}");
    yield return Wait(1.5f);
    Shoot("PaintBlob", new Vector2(-6f, -3.25f), Vector2.left * 6f);
    yield return Until(() => Splashes().Count > 0, 2f);
    bool there = Splashes().Count == 1;
    if (there) body.position = Splashes()[0].transform.position + Vector3.right * 0.5f;
    yield return Wait(0.1f);
    bool touching = Splashes().Count == 1 && Splashes()[0].bounds.Intersects(body.GetComponent<Collider2D>().bounds) && !Splashes()[0].GetComponent<Collider2D>();
    yield return Wait(0.3f);
    Check("C11: touching a splash costs no HP", there && touching && hp.Current == 2, $"touched {touching}, HP {hp.Current}");

    // The open door
    yield return Open("Room01");
    KillAll();
    var door = Comp<Door>().GetComponent<SpriteRenderer>();
    yield return Until(() => door.enabled, 3f);
    yield return Until(() => All<PaintBlob>().Count == 0 && Splashes().Count == 0, 3f);
    yield return OneSplash("on the open door", "PaintBlob", new Vector2(6f, -3f), Vector2.right);

    // Edge: in the dark, far away from the light
    yield return Open("Room04");
    foreach (var target in All<Health>()) if (!target.GetComponent<PlayerController>()) target.gameObject.SetActive(false);
    Shoot("PaintBlob", new Vector2(9f, 0.5f), Vector2.right * 6f);
    yield return Until(() => Splashes().Count > 0, 2f);
    Color inTheDark = Color.black;
    if (Splashes().Count > 0)
    {
        var photo = Photo();
        inTheDark = At(photo, Splashes()[0].transform.position.x - 0.015f, Splashes()[0].transform.position.y - 0.015f);
        Object.Destroy(photo);
    }
    Check("Edge: in the dark Room04 a splash is as bright as the blob", Is(inTheDark, new Color32(0xE0, 0x60, 0x3A, 0xFF)), "colour #" + ColorUtility.ToHtmlStringRGB(inTheDark));

    yield return Open("BossRoom");
    yield return Until(() => All<PaintBlob>().Count > 0, 20f);
    int blobs = All<PaintBlob>().Count;
    KillAll();
    yield return WatchSplashes(0.6f);
    Check("C10: no splash when the boss dies and its blobs disappear", blobs > 0 && All<PaintBlob>().Count == 0 && mostSplashes == 0, $"{blobs} blobs before, {mostSplashes} splashes");
}

// --- Texts, HP drops and buttons -------------------------------------------------------------
var cream = new Color32(0xF0, 0xDF, 0xB8, 0xFF);
var nearBlack = new Color32(0x1B, 0x1A, 0x1F, 0xFF);
var empty = new Color32(0x00, 0xFF, 0x00, 0xFF);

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
string Blurred(TMP_Text text, int block)
{
    var pixels = CanvasPhoto();
    int w = screen.width, h = screen.height, soft = 0, lit = 0, x0 = w, y0 = h;
    var on = new bool[w * h];
    for (int i = 0; i < pixels.Length; i++)
    {
        if (Same(pixels[i], empty)) continue;
        if (!Same(pixels[i], text.color)) { soft++; continue; }
        on[i] = true;
        lit++;
        x0 = Mathf.Min(x0, i % w);
        y0 = Mathf.Min(y0, i / w);
    }
    int uneven = 0;
    for (int y = y0; y < h; y++) for (int x = x0; x < w; x++)
        if (on[y * w + x] != on[(y - (y - y0) % block) * w + x - (x - x0) % block]) uneven++;
    return lit > 200 && soft == 0 && uneven == 0 ? "" : $" {text.name}: {lit} lit, {soft} soft, {uneven} uneven;";
}

IEnumerator Texts(string scene, int count, params string[] later)
{
    yield return Open(scene);
    yield return Wait(scene == "PaintingReveal" ? 2.2f : 0.1f);
    string bad = "", outside = "", soft = "";
    var texts = All<TMP_Text>();
    foreach (var text in texts)
    {
        bool title = text.name == "TitleText" || text.name == "PartText";
        bool chosen = Same(text.color, nearBlack) && text.name == "Label";
        if (text.font.name != "NotJamNovel13" || text.fontSize != (title ? 78f : 39f) || !(Same(text.color, cream) || chosen)) bad += $" {text.name} {text.font.name} {text.fontSize} #{ColorUtility.ToHtmlStringRGB(text.color)}";
        var words = new List<string>(later) { text.text };
        foreach (var word in words) if (!text.font.HasCharacters(word, out List<char> missing)) bad += $" {text.name} has no '{string.Join("", missing)}'";
    }
    Check($"C15: in {scene} all texts have the new font, its two sizes and all characters", bad == "" && texts.Count == count, $"{texts.Count} texts{bad}");
    foreach (var (width, height) in new[] { (1920, 1080), (1280, 720) })
    {
        yield return CanvasOnly(width, height);
        // C16: everything is in the middle, inside the screen, and nothing lies on something else
        var places = new List<(string name, Rect place)>();
        foreach (var button in All<UnityEngine.UI.Button>()) places.Add((button.name, OnPhoto((RectTransform)button.transform)));
        foreach (var text in texts)
        {
            text.ForceMeshUpdate();
            var box = OnPhoto(text.rectTransform);
            float unit = height / 1080f;
            var size = (Vector2)text.textBounds.size * unit;
            var ink = new Rect(box.center + (Vector2)text.textBounds.center * unit - size / 2f, size);
            if (text.textInfo.lineCount != 1 || size.x > box.width || Mathf.Abs(ink.center.x - width / 2f) > 4f) outside += $" {text.name} {size.x:F0} of {box.width:F0}, middle {ink.center.x:F1}";
            if (text.name == "Label") { if (ink.yMin < box.yMin || ink.yMax > box.yMax) outside += " label out of its button"; }
            else places.Add((text.name, ink));
        }
        foreach (var drawn in All<SpriteRenderer>())
            if (drawn.sprite && drawn.sprite.name.StartsWith("painting-frame"))
            {
                Vector2 low = Comp<Camera>().WorldToScreenPoint(drawn.bounds.min), high = Comp<Camera>().WorldToScreenPoint(drawn.bounds.max);
                places.Add(("painting", new Rect(low, high - low)));
            }
        for (int i = 0; i < places.Count; i++)
        {
            var a = places[i].place;
            if (Mathf.Abs(a.center.x - width / 2f) > 4f || a.yMin < 0f || a.yMax > height) outside += $" {places[i].name} at {a}";
            for (int k = 0; k < i; k++) if (a.Overlaps(places[k].place)) outside += $" {places[i].name} on {places[k].name}";
        }
        foreach (var image in All<UnityEngine.UI.Image>()) image.enabled = false;
        foreach (var text in texts)
        {
            foreach (var other in texts) other.enabled = other == text;
            yield return Frames(2);
            soft += Blurred(text, Mathf.RoundToInt(text.fontSize * height / 1080f / 13f));
        }
        foreach (var text in texts) text.enabled = true;
        foreach (var image in All<UnityEngine.UI.Image>()) image.enabled = true;
        yield return Frames(2);
    }
    Leave();
    Check($"C16: in {scene} everything is centred and nothing overlaps, at 1080p and 720p", outside == "", outside == "" ? "fine" : outside);
    Check($"C15: in {scene} every font pixel is one sharp square, at 1080p and 720p", soft == "", soft == "" ? "fine" : soft);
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

IEnumerator Buttons(string scene, string firstName, Vector2 size, float firstY, float secondY)
{
    yield return Open(scene);
    yield return Wait(0.2f);
    var first = Named<UnityEngine.UI.Button>(firstName);
    var second = Named<UnityEngine.UI.Button>("QuitButton");
    // "10": the first button is yellow with near-black text, and the second one grey with cream text
    string Look()
    {
        string look = "";
        foreach (var button in new[] { first, second })
        {
            var text = button.GetComponentInChildren<TMP_Text>();
            var picture = button.image.overrideSprite;
            string name = picture ? picture.name : "none";
            look += name == "button-selected" && Same(text.color, nearBlack) ? "1" : name == "button" && Same(text.color, cream) ? "0" : "?";
        }
        return look;
    }
    void Mouse(bool enters, UnityEngine.UI.Button button)
    {
        var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        if (enters) UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject, e, UnityEngine.EventSystems.ExecuteEvents.pointerEnterHandler);
        else UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject, e, UnityEngine.EventSystems.ExecuteEvents.pointerExitHandler);
    }
    string opened = Look();
    // In the menu, Credits is between Start and Quit
    int steps = All<UnityEngine.UI.Button>().Count - 1;
    for (int i = 0; i < steps; i++) yield return Tap(Key.S);
    string down = Look();
    for (int i = 0; i < steps; i++) yield return Tap(Key.W);
    string up = Look();
    Mouse(true, second);
    yield return Frames(2);
    string mouse = Look();
    for (int i = 0; i < steps; i++) yield return Tap(Key.W);
    string resting = Look();
    Mouse(false, second);
    yield return Frames(2);
    string number = scene == "Ending" ? "C14" : "C13";
    Check($"{number}: in {scene} the selected button is yellow, with keys and mouse", opened == "10" && down == "01" && up == "10" && mouse == "01" && resting == "10", $"open {opened}, S {down}, W {up}, mouse on Quit {mouse}, W with the mouse still there {resting}");
    bool right = true;
    foreach (var (button, y) in new[] { (first, firstY), (second, secondY) })
    {
        var area = (RectTransform)button.transform;
        right &= area.rect.size == size && area.anchoredPosition == new Vector2(0f, y);
    }
    int wrong = 0;
    if (opened == "10")
    {
        yield return CanvasOnly(1920, 1080);
        foreach (var text in All<TMP_Text>()) text.enabled = false;
        yield return Frames(2);
        var seen = CanvasPhoto();
        wrong = WrongImage(seen, first.image, 4) + WrongImage(seen, second.image, 4);
        Leave();
    }
    else wrong = -1;
    Check($"{number}: in {scene} the buttons have their size and place, and all their pixels are right", right && wrong == 0, $"size and place {right}, {wrong} pixels are wrong");
}

string Drops()
{
    string row = "";
    var drops = new List<UnityEngine.UI.Image>();
    foreach (var image in Comp<HealthHud>().GetComponentsInChildren<UnityEngine.UI.Image>()) drops.Add(image);
    drops.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    foreach (var drop in drops) row += !drop.sprite || drop.color != Color.white ? "?" : drop.sprite.name == "hp-full" ? "1" : drop.sprite.name == "hp-empty" ? "0" : "?";
    return row;
}
IEnumerator HpDrops()
{
    yield return Open("Room01");
    foreach (var target in All<Health>()) if (!target.GetComponent<PlayerController>()) target.gameObject.SetActive(false);
    var hp = Painter().GetComponent<Health>();
    string start = Drops();
    hp.TakeDamage(1);
    yield return Frames(2);
    string hit = Drops();
    hp.Heal(1);
    yield return Frames(2);
    string healed = Drops();
    hp.TakeDamage(3);
    yield return Frames(2);
    string dead = Drops();
    var old = hp;
    yield return Until(() => !old, 3f);
    yield return Frames(3);
    string again = Drops();
    Check("C12: a lost HP empties the right-most blue drop, and a restart fills all three", start == "111" && hit == "110" && healed == "111" && dead == "000" && again == "111", $"start {start}, hit {hit}, healed {healed}, 0 HP {dead}, restart {again}");
    string others = "";
    foreach (var scene in new[] { "Room02", "Room03", "Room04", "BossRoom" }) { yield return Open(scene); others += Drops() + " "; }
    Check("C12: the other rooms start with three blue drops too", others == "111 111 111 111 ", others);

    yield return Open("Room01");
    foreach (var target in All<Health>()) if (!target.GetComponent<PlayerController>()) target.gameObject.SetActive(false);
    Painter().GetComponent<Health>().TakeDamage(1);
    int wrong = 0, seenDrops = 0;
    string places = "";
    if (Drops() == "110")
    {
        yield return CanvasOnly(1920, 1080);
        var seen = CanvasPhoto();
        foreach (var image in Comp<HealthHud>().GetComponentsInChildren<UnityEngine.UI.Image>())
        {
            var place = OnPhoto(image.rectTransform);
            wrong += WrongImage(seen, image, 0);
            places += $"{place.xMin:F0} ";
            if (Near(place.yMax, 1080f - 54f, 0.1f) && Near(place.width, 48f, 0.1f)) seenDrops++;
        }
        Leave();
    }
    Check("C12: the drops are 48 x 48, 15 apart, in the same corner, and all their pixels are right", wrong == 0 && seenDrops == 3 && places == "54 117 180 ", $"from the left {places}, {wrong} pixels are wrong");
}

IEnumerator NothingPlain()
{
    string plain = "";
    foreach (var scene in new[] { "MainMenu", "Room01", "Room02", "Room03", "Room04", "BossRoom", "PaintingReveal", "Ending", "Credits" })
    {
        yield return Open(scene);
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (var drawn in root.GetComponentsInChildren<SpriteRenderer>(true)) if (drawn.sprite && drawn.sprite.name == "Square") plain += $" {scene}/{drawn.name}";
            foreach (var image in root.GetComponentsInChildren<UnityEngine.UI.Image>(true)) if (!image.sprite || image.sprite.name == "Square") plain += $" {scene}/{image.name}";
        }
    }
    Check("C18: no scene shows a plain square", plain == "", plain == "" ? "none" : plain);
    var palette = new List<Color32> { nearBlack, new Color32(0x3A, 0x3A, 0x3A, 0xFF), midGrey, cream, new Color32(0xF2, 0xD2, 0x7A, 0xFF), new Color32(0xE0, 0x60, 0x3A, 0xFF), new Color32(0x7E, 0xC8, 0xE3, 0xFF) };
    int files = 0;
    string bad = "";
    foreach (var (folder, names) in new[] { ("Tiles", "*.png"), ("UI", "*.png"), ("Sprites", "splash.png") })
        if (System.IO.Directory.Exists("Assets/_Game/Art/" + folder))
            foreach (var path in System.IO.Directory.GetFiles("Assets/_Game/Art/" + folder, names))
            {
                files++;
                foreach (var pixel in File(folder + "/" + System.IO.Path.GetFileNameWithoutExtension(path), out _, out _))
                    if (pixel.a != 0 && (pixel.a != 255 || !palette.Exists(c => c.r == pixel.r && c.g == pixel.g && c.b == pixel.b))) { bad += " " + path; break; }
            }
    Check("C18: the pictures have only palette colours and no half-transparent pixels", files == 12 && bad == "", $"{files} pictures{bad}");
    int old = UnityEditor.AssetDatabase.FindAssets("LiberationSans").Length;
    Check("C15: the new font is the standard font, and the old one is gone", TMP_Settings.defaultFontAsset && TMP_Settings.defaultFontAsset.name == "NotJamNovel13" && old == 0, $"standard {(TMP_Settings.defaultFontAsset ? TMP_Settings.defaultFontAsset.name : "none")}, {old} old files");
}

IEnumerator Run()
{
    yield return Stones("Room01", 3, 5);
    yield return Stones("Room02", 1, 8);
    yield return Stones("Room03", 1, 10);
    yield return Stones("Room04", 1, 7);
    yield return Stones("BossRoom", 1, 4);
    yield return Rider();
    yield return Doors("Room01", 3);
    yield return Doors("Room02", 1);
    yield return Doors("Room03", 1);
    yield return Doors("Room04", 1);
    yield return Doors("BossRoom", 1);
    yield return SplashChecks();
    yield return Texts("MainMenu", 5);
    yield return Texts("PaintingReveal", 2, "Part 1234567890 of 5");
    yield return Texts("Ending", 4, "The painting is finished", "The journey continues...", "0 of 5 parts painted");
    yield return Buttons("MainMenu", "StartButton", new Vector2(324f, 84f), -180f, -378f);
    yield return Buttons("Ending", "MainMenuButton", new Vector2(300f, 66f), -300f, -390f);
    yield return HpDrops();
    yield return NothingPlain();
}

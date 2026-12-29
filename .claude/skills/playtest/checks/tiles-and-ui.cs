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

// How many art pixels of the stones differ from the file. The tiles start at the bottom left.
// "size" is how many screen pixels an art pixel is wide: with 3, all 3 x 3 of them must match.
string firstWrong = "";
int WrongStones(Texture2D photo, SpriteRenderer drawn, int size, List<Bounds> inFront, out int looked)
{
    var real = File("Tiles/" + TileOf(drawn.name), out int width, out int height);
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
            else if (drawn.sprite.name == "Square" && drawn.name != "Door" && drawn.name != "ClosedBlock") plain++;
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
            int here = WrongStones(photo, drawn, size, inFront, out int seen);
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

IEnumerator Run()
{
    yield return Stones("Room01", 3, 5);
    yield return Stones("Room02", 1, 8);
    yield return Stones("Room03", 1, 10);
    yield return Stones("Room04", 1, 7);
    yield return Stones("BossRoom", 1, 4);
    yield return Rider();
}

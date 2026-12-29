// The checks for Docs/Specs/backgrounds.md. Run it from Room01.
// Every expected number comes from the spec. The pictures are compared with their files.
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);
var nearBlack = new Color32(0x1B, 0x1A, 0x1F, 0xFF);
var wallGrey = new Color32(0x4C, 0x4C, 0x4C, 0xFF);

bool Is(Color c, Color32 w) => Near(c.r, w.r / 255f, 0.03f) && Near(c.g, w.g / 255f, 0.03f) && Near(c.b, w.b / 255f, 0.03f);
string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

T Named<T>(string name) where T : Component
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var found in root.GetComponentsInChildren<T>(true))
            if (found.name == name) return found;
    return null;
}

// What the camera really shows, as a picture of 1920 x 1080.
Texture2D Photo()
{
    var cam = Comp<Camera>();
    var target = new RenderTexture(1920, 1080, 24);
    cam.targetTexture = target;
    cam.Render();
    var before = RenderTexture.active;
    RenderTexture.active = target;
    var picture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
    picture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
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

// How many art pixels of a picture file differ from the photo, above a height where nothing
// stands in front of it. With size 3, all 3 x 3 screen pixels of an art pixel must match.
int WrongPixels(Texture2D photo, SpriteRenderer drawn, string file, float fromY, int size, out int looked)
{
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/Backgrounds/" + file + ".png"));
    var low = drawn.bounds.min;
    int wrong = 0;
    looked = 0;
    for (int y = 0; y < picture.height; y++)
        for (int x = 0; x < picture.width; x++)
        {
            if (low.y + y / 32f < fromY) continue;
            looked++;
            Color wanted = picture.GetPixel(x, y);
            bool good = true;
            for (int k = 0; k < size * size; k++)
                good &= Is(At(photo, low.x + (x + (k % size + 0.5f) / size) / 32f, low.y + (y + (k / size + 0.5f) / size) / 32f), wanted);
            if (!good) wrong++;
        }
    Object.Destroy(picture);
    return wrong;
}

bool IsGround(string name) => name.StartsWith("Floor") || name.StartsWith("Platform") || name.StartsWith("Ledge") || name.StartsWith("MovingPlatform");

// C1 and C2 for one room: "side" is the inner side of the walls, "low" and "high" the floor and the ceiling.
IEnumerator Room(string scene, string file, float side, float low, float high, float freeFrom, int pixelSize, int grounds)
{
    SceneManager.LoadScene(scene);
    yield return null;
    yield return Until(() => Scene() == scene, 5f);
    yield return Frames(3);
    if (scene == "Room04")
    {
        // The last dead enemy lights up the whole room. How it looks in the dark is checked in room-04.
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var target in root.GetComponentsInChildren<Health>())
                if (!target.GetComponent<PlayerController>()) target.TakeDamage(99);
        yield return Wait(1f);
    }

    var background = Named<SpriteRenderer>(scene == "Room04" ? "BackWall" : "Background");
    var b = background.bounds;
    bool fits = Near(b.min.x, -side, 0.001f) && Near(b.max.x, side, 0.001f) && Near(b.min.y, low, 0.001f) && Near(b.max.y, high, 0.001f);
    bool behind = true;
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var other in root.GetComponentsInChildren<SpriteRenderer>(true))
            if (other != background && other.sortingOrder <= background.sortingOrder) behind = false;
    Check($"C1: {scene} has its picture, as big as the inside of the room and behind everything", background.sprite.name == file && fits && behind && background.transform.localScale == Vector3.one, $"{background.sprite.name}, x {b.min.x:F2} to {b.max.x:F2}, y {b.min.y:F2} to {b.max.y:F2}");

    var photo = Photo();
    int wrong = WrongPixels(photo, background, file, freeFrom, pixelSize, out int looked);
    Check($"C1: {scene} shows the real colors of the picture", wrong == 0 && looked > 10000, $"{wrong} of {looked} art pixels are wrong");

    // C2: a line on top of everything the player can stand on
    int good = 0, all = 0;
    string bad = "";
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var box in root.GetComponentsInChildren<BoxCollider2D>())
        {
            if (!IsGround(box.name) || box.isTrigger) continue;
            all++;
            var line = box.transform.Find("LightLine");
            var l = line ? line.GetComponent<SpriteRenderer>().bounds : default;
            var g = box.bounds;
            float from = Mathf.Max(g.min.x, -side), to = Mathf.Min(g.max.x, side);
            bool ok = line && !line.GetComponent<Collider2D>() && Near(l.max.y, g.max.y, 0.001f) && Near(l.size.y, 0.125f, 0.001f) && Near(l.min.x, from, 0.001f) && Near(l.max.x, to, 0.001f)
                && Is(At(photo, from + 0.05f, g.max.y - 0.06f), midGrey) && Is(At(photo, to - 0.05f, g.max.y - 0.06f), midGrey);
            if (ok) good++; else bad += " " + box.name;
        }
    Check($"C2: {scene} has a light line of 0.125 on every floor and platform", good == all && all == grounds, $"{good} of {all}{bad}");
    Object.Destroy(photo);
}

IEnumerator Run()
{
    yield return Room("Room01", "bg-room01", 8f, -4f, 4f, 0f, 3, 2);

    // C4: the camera of Room 1
    var cam = Comp<Camera>();
    float halfWide = cam.orthographicSize * 16f / 9f;
    var room1 = Photo();
    bool walls = true;
    foreach (var place in new[] { new Vector2(-9.9f, 5.5f), new Vector2(9.9f, 5.5f), new Vector2(-9.9f, -5.5f), new Vector2(9.9f, -5.5f), new Vector2(0f, 5.5f), new Vector2(0f, -5.5f), new Vector2(9.5f, -3f), new Vector2(-9.5f, 0f), new Vector2(9.5f, 0f) })
        walls &= Is(At(room1, place.x, place.y), wallGrey);
    Object.Destroy(room1);
    int outside = 0, colliders = 0;
    foreach (var piece in Named<Transform>("OutsideWalls").GetComponentsInChildren<SpriteRenderer>()) { outside++; if (piece.GetComponent<Collider2D>()) colliders++; }
    Check("C4: Room01 shows x -10 to 10 and y -5.625 to 5.625", Near(halfWide, 10f, 0.001f) && Near(cam.orthographicSize, 5.625f, 0.001f) && Near(cam.transform.position.x, 0f, 0.001f) && Near(cam.transform.position.y, 0f, 0.001f), $"half {halfWide:F3} x {cam.orthographicSize:F3}");
    Check("C4: there are walls up to the edges, and the new ones have no hit box", walls && outside == 4 && colliders == 0, $"walls {walls}, {outside} pieces, {colliders} hit boxes");

    yield return Room("Room02", "bg-room02", 11f, -4f, 7.5f, 2.5f, 1, 5);

    // C3: the gap
    var room2 = Photo();
    var gap = new[] { At(room2, -4.8f, -4.1f), At(room2, -3.5f, -4.5f), At(room2, -2.2f, -4.9f) };
    Object.Destroy(room2);
    Check("C3: the gap in Room02 is near black", Is(gap[0], nearBlack) && Is(gap[1], nearBlack) && Is(gap[2], nearBlack), $"{Hex(gap[0])} {Hex(gap[1])} {Hex(gap[2])}");

    yield return Room("Room03", "bg-room03", 11f, -4f, 7.5f, 5f, 1, 6);

    // C2: the lines move with the platforms in Room 3
    var one = Named<BoxCollider2D>("MovingPlatform1");
    var two = Named<BoxCollider2D>("MovingPlatform2");
    float worst = 0f, moved = 0f, start = one.transform.position.x;
    float end = Time.time + 2f;
    while (Time.time < end)
    {
        foreach (var box in new[] { one, two })
        {
            var l = box.transform.Find("LightLine").GetComponent<SpriteRenderer>().bounds;
            var p = box.GetComponent<SpriteRenderer>().bounds;
            worst = Mathf.Max(worst, Mathf.Abs(l.center.x - p.center.x), Mathf.Abs(l.max.y - p.max.y));
        }
        moved = Mathf.Max(moved, Mathf.Abs(one.transform.position.x - start));
        yield return null;
    }
    Check("C2: the lines move with the two platforms", worst < 0.001f && moved > 2f, $"moved {moved:F2}, biggest distance {worst:F4}");

    yield return Room("Room04", "bg-room04", 11f, -4f, 7.5f, 4f, 1, 4);
}

// The checks for Docs/Specs/backgrounds.md. Run it from Room01.
// Every expected number comes from the spec. The pictures are compared with their files.
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);
var nearBlack = new Color32(0x1B, 0x1A, 0x1F, 0xFF);
var darkGrey = new Color32(0x3A, 0x3A, 0x3A, 0xFF);

bool Is(Color c, Color32 w) => Near(c.r, w.r / 255f, 0.03f) && Near(c.g, w.g / 255f, 0.03f) && Near(c.b, w.b / 255f, 0.03f);
string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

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

// How many art pixels of a picture file differ from the photo. "size" is how many screen pixels
// an art pixel is wide: with size 3, all 3 x 3 of them must match. Empty pixels of the file and
// places that something else covers don't count.
int WrongPixels(Texture2D photo, SpriteRenderer drawn, string file, int size, System.Func<float, float, bool> covered, out int looked)
{
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/Backgrounds/" + file + ".png"));
    var cam = Comp<Camera>();
    float perUnit = 540f / cam.orthographicSize;
    Vector2 middle = cam.transform.position;
    var low = drawn.bounds.min;
    float wide = drawn.bounds.size.x / picture.width, tall = drawn.bounds.size.y / picture.height;
    int columns = picture.width, rows = picture.height;
    Color32[] real = picture.GetPixels32(), seen = photo.GetPixels32();
    int wrong = 0;
    looked = 0;
    for (int y = 0; y < rows; y++)
        for (int x = 0; x < columns; x++)
        {
            if (covered(low.x + (x + 0.5f) * wide, low.y + (y + 0.5f) * tall)) continue;
            Color32 wanted = real[y * columns + x];
            if (wanted.a < 128) continue;
            looked++;
            bool good = true;
            for (int k = 0; k < size * size && good; k++)
            {
                float px = low.x + (x + (k % size + 0.5f) / size) * wide, py = low.y + (y + (k / size + 0.5f) / size) * tall;
                Color32 shown = seen[Mathf.FloorToInt(540f + (py - middle.y) * perUnit) * 1920 + Mathf.FloorToInt(960f + (px - middle.x) * perUnit)];
                good = Mathf.Abs(shown.r - wanted.r) < 8 && Mathf.Abs(shown.g - wanted.g) < 8 && Mathf.Abs(shown.b - wanted.b) < 8;
            }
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
    int wrong = WrongPixels(photo, background, file, pixelSize, (x, y) => y < freeFrom, out int looked);
    Check($"C1: {scene} shows the real colors of the picture", wrong == 0 && looked > 10000, $"{wrong} of {looked} art pixels are wrong");

    // C2: a bright edge on top of everything the player can stand on
    int good = 0, all = 0;
    string bad = "";
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var box in root.GetComponentsInChildren<BoxCollider2D>())
        {
            if (!IsGround(box.name) || box.isTrigger) continue;
            all++;
            var l = box.GetComponent<SpriteRenderer>().bounds;
            var g = box.bounds;
            float from = Mathf.Max(g.min.x, -side), to = Mathf.Min(g.max.x, side);
            bool ok = Vector2.Distance(l.min, g.min) < 0.001f && Vector2.Distance(l.max, g.max) < 0.001f;
            foreach (float x in new[] { from + 0.05f, to - 0.05f })
                ok &= Is(At(photo, x, g.max.y - 0.03f), midGrey) && Is(At(photo, x, g.max.y - 0.09f), midGrey) && !Is(At(photo, x, g.max.y - 0.16f), midGrey);
            if (ok) good++; else bad += " " + box.name;
        }
    Check($"C2: {scene} has a bright edge of 0.125 on every floor and platform", good == all && all == grounds, $"{good} of {all}{bad}");
    Object.Destroy(photo);
}

// The frame lies on top of the painting, and its corner blocks cover 5 x 5 art pixels of each corner.
bool UnderCorner(Bounds painting, float px, float py)
{
    float block = 5f * painting.size.x / 190f;
    return Mathf.Min(px - painting.min.x, painting.max.x - px) < block && Mathf.Min(py - painting.min.y, painting.max.y - py) < block;
}

// The top and the bottom of a text or a button on the screen, in pixels.
Vector2 OnScreen(string name)
{
    var corners = new Vector3[4];
    Named<RectTransform>(name).GetWorldCorners(corners);
    return new Vector2(corners[0].y, corners[1].y);
}

// C9 to C12: the studio, the painting with its frame, and which parts are in colour.
// "scale" is the size of the painting, "above" and "below" are the texts next to it.
void Studio(string what, float scale, float y, int painted, string frameFile, string above, string below)
{
    var cam = Comp<Camera>();
    var studio = Named<SpriteRenderer>("Background");
    var frame = Named<SpriteRenderer>("Frame");
    var grey = Named<SpriteRenderer>("Grey");
    var f = frame.bounds;
    var g = grey.bounds;
    var s = studio.bounds;
    bool sizes = Near(g.size.x, 190f / 32f * scale, 0.001f) && Near(g.size.y, 114f / 32f * scale, 0.001f) && Near(f.size.x, 206f / 32f * scale, 0.001f) && Near(f.size.y, 130f / 32f * scale, 0.001f)
        && Near(g.center.x, 0f, 0.001f) && Near(g.center.y, y, 0.001f) && Near(f.center.x, 0f, 0.001f) && Near(f.center.y, y, 0.001f);
    bool full = Near(cam.orthographicSize, 5.625f, 0.001f) && Near(s.size.x, 20f, 0.001f) && Near(s.size.y, 11.25f, 0.001f) && Vector2.Distance(s.center, cam.transform.position) < 0.001f && Is(cam.backgroundColor, nearBlack);
    Check($"{what}: the studio fills the screen, and the painting has its size and place", sizes && full, $"painting {g.size.x:F2} x {g.size.y:F2}, with the frame {f.size.x:F2} x {f.size.y:F2}, centre y {g.center.y:F4}");

    int size = Mathf.RoundToInt(3f * scale);
    float paintedTo = g.min.x + painted * g.size.x / 5f;
    var photo = Photo();
    int room = WrongPixels(photo, studio, "bg-studio", 1, (px, py) => px > f.min.x && px < f.max.x && py > f.min.y && py < f.max.y, out int inRoom);
    int around = WrongPixels(photo, frame, frameFile, size, (px, py) => false, out int inFrame);
    int unpainted = WrongPixels(photo, grey, "painting-grey", size, (px, py) => px < paintedTo || UnderCorner(g, px, py), out int inGrey);
    int wrong = 0, inColour = 0;
    for (int i = 1; i <= painted; i++)
    {
        wrong += WrongPixels(photo, Named<SpriteRenderer>($"Part{i}Art"), $"painting-part{i}", size, (px, py) => UnderCorner(g, px, py), out int one);
        inColour += one;
    }
    Object.Destroy(photo);
    Check($"{what}: the studio and the {(frameFile == "painting-frame" ? "grey" : "golden")} frame show their real colors", room == 0 && inRoom > 100000 && around == 0 && inFrame > 4000 && frame.sprite.name == frameFile, $"{room} of {inRoom} and {around} of {inFrame} art pixels are wrong, {frame.sprite.name}");
    Check($"{what}: {painted} parts in colour, the others grey, no line between them", wrong == 0 && unpainted == 0 && inColour + inGrey == 190 * 114 - 100 && inColour == painted * 38 * 114 - (painted == 0 ? 0 : painted == 5 ? 100 : 50), $"{wrong} of {inColour} and {unpainted} of {inGrey} art pixels are wrong");

    float top = cam.WorldToScreenPoint(f.max).y, bottom = cam.WorldToScreenPoint(f.min).y;
    Check($"{what}: the texts and buttons don't touch the frame", (above == null || OnScreen(above).x > top) && OnScreen(below).y < bottom, $"{(above == null ? 0f : OnScreen(above).x - top):F0} above and {bottom - OnScreen(below).y:F0} below, on a screen {cam.pixelHeight} high");
}

IEnumerator Open(string scene)
{
    SceneManager.LoadScene(scene);
    yield return null;
    yield return Until(() => Scene() == scene, 5f);
    yield return Frames(3);
}

// Every thing in the painting belongs to one room, so no cloud may cross the border between two parts.
string CutClouds(string folder = "Assets/_Game/Art/Backgrounds/")
{
    Texture2D Load(string name)
    {
        var picture = new Texture2D(2, 2);
        ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes(folder + name + ".png"));
        return picture;
    }
    // The clouds are the only cream things in the upper 36 rows.
    var cream = new Color32(0xF0, 0xDF, 0xB8, 255);
    bool Cut(Texture2D left, int leftX, Texture2D right, int rightX)
    {
        for (int y = left.height - 1; y >= left.height - 36; y--)
            if (Is(left.GetPixel(leftX, y), cream) && Is(right.GetPixel(rightX, y), cream)) return true;
        return false;
    }
    // The boss room shows the whole painting, and the painting screen and the Ending show the cut parts.
    string cut = "";
    var whole = Load("painting");
    for (int n = 1; n < 5; n++)
    {
        Texture2D part = Load($"painting-part{n}"), next = Load($"painting-part{n + 1}");
        if (Cut(whole, n * 38 - 1, whole, n * 38)) cut += $", painting between parts {n} and {n + 1}";
        if (Cut(part, part.width - 1, next, 0)) cut += $", files of parts {n} and {n + 1}";
        Object.Destroy(part);
        Object.Destroy(next);
    }
    Object.Destroy(whole);
    return cut;
}

IEnumerator Screens()
{
    string cut = CutClouds();
    Check("C11: no cloud is cut by the border between two parts", cut == "", cut == "" ? "all clouds are inside one part, in the painting and in the cut files" : "cut" + cut);
    yield return Open("MainMenu");
    Studio("C9 menu", 1f, 1.1875f, 0, "painting-frame", "TitleText", "StartButton");
    Check("C9 menu: the controls line is below the buttons", OnScreen("ControlsText").y < OnScreen("QuitButton").x, $"{OnScreen("QuitButton").x - OnScreen("ControlsText").y:F0} between them");

    // The painting screen after each room. The new part is uncovered from the top down.
    for (int part = 1; part <= 5; part++)
    {
        PainterJourney.Core.RunProgress.RoomCleared(part);
        yield return Open("PaintingReveal");
        var mask = Named<SpriteMask>("WipeMask");
        var fresh = Named<SpriteRenderer>($"Part{part}Art");
        var text = Named<RectTransform>("PartText");
        yield return Until(() => mask.bounds.size.y > 2.5f, 3f);
        float edge = mask.bounds.min.y;
        bool early = text.gameObject.activeInHierarchy;
        var half = Photo();
        var whole = Named<SpriteRenderer>("Grey").bounds;
        int over = WrongPixels(half, fresh, $"painting-part{part}", 5, (px, py) => py < edge + 0.06f || UnderCorner(whole, px, py), out int above);
        int under = WrongPixels(half, Named<SpriteRenderer>("Grey"), "painting-grey", 5, (px, py) => py > edge - 0.06f || px < fresh.bounds.min.x || UnderCorner(whole, px, py), out int below);
        Object.Destroy(half);
        Check($"C{(part == 1 ? 10 : 11)} part {part}: during the wipe it is in colour above the edge and grey below it", over == 0 && above > 1000 && under == 0 && below > 1000 && !early, $"{over} of {above} and {under} of {below} art pixels are wrong, text {early}");
        yield return Until(() => text.gameObject.activeInHierarchy, 3f);
        Studio($"C{(part == 1 ? 10 : 11)} part {part}", 5f / 3f, 0.4375f, part, "painting-frame", null, "PartText");
    }

    // The Ending: golden only when everything is painted
    foreach (int painted in new[] { 5, 4, 0 })
    {
        PainterJourney.Core.RunProgress.RoomCleared(painted);
        yield return Open("Ending");
        Studio(painted == 0 ? "C12 Ending on its own" : $"C12 Ending with {painted} parts", 4f / 3f, 0.75f, painted == 0 ? 1 : painted, painted == 5 ? "painting-frame-gold" : "painting-frame", "TitleText", "ProgressText");
    }
}

// C2 and C13 in the boss room: the hall, and the painting that gets its color back.
IEnumerator Hall()
{
    yield return Room("BossRoom", "bg-hall", 11f, -4f, 7.5f, 6.1f, 1, 1);
    var painting = Named<SpriteRenderer>("Painting");
    var frame = Named<SpriteRenderer>("Frame");
    var hall = Named<SpriteRenderer>("Background");
    var p = painting.bounds;
    var f = frame.bounds;
    Check("C13: the painting hangs in its frame at (0, 2), twice as big as on the menu", Near(p.size.x, 11.875f, 0.001f) && Near(p.size.y, 7.125f, 0.001f) && Near(f.size.x, 12.875f, 0.001f) && Near(f.size.y, 8.125f, 0.001f)
        && Vector2.Distance(p.center, new Vector2(0f, 2f)) < 0.001f && Vector2.Distance(f.center, p.center) < 0.001f && frame.sprite.name == "painting-frame", $"{p.size.x:F2} x {p.size.y:F2}, with the frame {f.size.x:F2} x {f.size.y:F2}");

    // The Grey, its brush and the player stand in front of some places, so look only above them.
    var boss = Comp<Boss>().GetComponent<Health>();
    foreach (int hp in new[] { 12, 6, 0 })
    {
        if (boss.Current > hp) { yield return Wait(0.65f); boss.TakeDamage(boss.Current - hp); yield return Frames(2); }
        var photo = Photo();
        float above = 1.5f;
        int grey = WrongPixels(photo, painting, "painting-grey", 1, (x, y) => y < above || UnderCorner(p, x, y), out int looked);
        int color = WrongPixels(photo, painting, "painting", 1, (x, y) => y < above || UnderCorner(p, x, y), out int _);
        int around = WrongPixels(photo, frame, "painting-frame", 1, (x, y) => y < above, out int inFrame);
        int wall = WrongPixels(photo, hall, "bg-hall", 1, (x, y) => y < above || (x > f.min.x && x < f.max.x && y < f.max.y), out int inHall);
        // Halfway, a color must lie in the middle between the two pictures: the sky.
        Color sky = At(photo, -1f, 4.8f), middle = new Color32((0x3A + 0x7E) / 2, (0x3A + 0xC8) / 2, (0x3A + 0xE3) / 2, 255);
        Object.Destroy(photo);
        bool good = hp == 12 ? grey == 0 : hp == 0 ? color == 0 : Is(sky, middle) && grey > looked / 2 && color > looked / 2;
        Check($"C13: at {hp} HP the painting {(hp == 12 ? "is completely grey" : hp == 0 ? "has all of its color" : "has half of its color")}, and the hall and the frame are grey", good && looked > 10000 && around == 0 && inFrame > 1000 && wall == 0 && inHall > 40000, $"{grey} not grey, {color} not in color of {looked}, sky {Hex(sky)}, frame {around} of {inFrame} and hall {wall} of {inHall} wrong");
    }

    // C14: the player dies, and the painting is grey again
    yield return Open("BossRoom");
    boss = Comp<Boss>().GetComponent<Health>();
    boss.TakeDamage(6);
    yield return Frames(2);
    var before = Photo();
    Color half = At(before, -1f, 4.8f);
    Object.Destroy(before);
    var old = Comp<PlayerController>();
    old.GetComponent<Health>().TakeDamage(99);
    float died = Time.time;
    yield return Until(() => !old, 3f);
    float took = Time.time - died;
    yield return Frames(3);
    var again = Photo();
    int left = WrongPixels(again, Named<SpriteRenderer>("Painting"), "painting-grey", 1, (x, y) => y < 1.5f || UnderCorner(p, x, y), out int all);
    Object.Destroy(again);
    Check("C14: when the player dies, BossRoom restarts after 1 s with a grey painting", Near(took, 1f, 0.1f) && left == 0 && all > 10000 && !Is(half, new Color32(0x3A, 0x3A, 0x3A, 255)), $"{took:F2} s, sky {Hex(half)} before, {left} of {all} not grey after");
}

// C5 and C6: the Pixel Perfect Camera draws every art pixel 2 x 2 at 1536 x 864 and then makes the
// whole picture 1.25 times bigger, evenly. So the big photo must be the small one, enlarged.
int NotEven(out int looked)
{
    Texture2D big = Photo(), small = Photo(1536, 864);
    Color32[] shown = big.GetPixels32(), exact = small.GetPixels32();
    Object.Destroy(big);
    Object.Destroy(small);
    var linear = new float[256];
    for (int i = 0; i < 256; i++) linear[i] = Mathf.GammaToLinearSpace(i / 255f);
    float Mix(int x, int y, float right, float up, int part)
    {
        float L(int dx, int dy) { var c = exact[Mathf.Min(y + dy, 863) * 1536 + Mathf.Min(x + dx, 1535)]; return linear[part == 0 ? c.r : part == 1 ? c.g : c.b]; }
        return Mathf.LinearToGammaSpace(Mathf.Lerp(Mathf.Lerp(L(0, 0), L(1, 0), right), Mathf.Lerp(L(0, 1), L(1, 1), right), up)) * 255f;
    }
    int wrong = 0;
    looked = 0;
    for (int y = 1; y < 1079; y += 3)
        for (int x = 1; x < 1919; x++)
        {
            float fx = (x + 0.5f) * 0.8f - 0.5f, fy = (y + 0.5f) * 0.8f - 0.5f;
            int x0 = (int)fx, y0 = (int)fy;
            var c = shown[y * 1920 + x];
            looked++;
            if (Mathf.Abs(Mix(x0, y0, fx - x0, fy - y0, 0) - c.r) > 6f || Mathf.Abs(Mix(x0, y0, fx - x0, fy - y0, 1) - c.g) > 6f || Mathf.Abs(Mix(x0, y0, fx - x0, fy - y0, 2) - c.b) > 6f) wrong++;
        }
    return wrong;
}

// How many art pixels of the painter are not exactly 2 x 2 at 1536 x 864.
int WrongPainter(SpriteRenderer art, Color32[] file)
{
    var photo = Photo(1536, 864);
    var seen = photo.GetPixels32();
    Object.Destroy(photo);
    var b = art.bounds;
    bool left = art.transform.lossyScale.x < 0f;
    int best = int.MaxValue;
    for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
        {
            int x0 = Mathf.RoundToInt((b.min.x + 12f) * 64f) + dx, y0 = Mathf.RoundToInt((b.min.y + 5f) * 64f) + dy, wrong = 0;
            for (int y = 0; y < 48; y++)
                for (int x = 0; x < 32; x++)
                {
                    var w = file[y * 32 + (left ? 31 - x : x)];
                    if (w.a < 128) continue;
                    bool good = true;
                    for (int k = 0; k < 4; k++)
                    {
                        var c = seen[(y0 + y * 2 + k / 2) * 1536 + x0 + x * 2 + k % 2];
                        good &= Mathf.Abs(c.r - w.r) < 8 && Mathf.Abs(c.g - w.g) < 8 && Mathf.Abs(c.b - w.b) < 8;
                    }
                    if (!good) wrong++;
                }
            best = Mathf.Min(best, wrong);
        }
    return best;
}

IEnumerator EvenPixels()
{
    foreach (string scene in new[] { "Room02", "Room03", "Room04", "BossRoom" })
    {
        yield return Open(scene);
        var cam = Comp<Camera>();
        Vector2 low = cam.ViewportToWorldPoint(Vector3.zero), high = cam.ViewportToWorldPoint(Vector3.one);
        if (scene == "Room04")
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var target in root.GetComponentsInChildren<Health>())
                    if (!target.GetComponent<PlayerController>()) target.TakeDamage(99);
            yield return Wait(1f);
        }
        var photo = Photo();
        // A border would hide the edges of the outermost stones, which are 1.5 art pixels from the end of the room.
        const float In = 1.5f / 32f;
        float[] stones = { 0f, 0f, 0f, 0f };
        for (int i = 0; i < 100; i++)
        {
            float x = Mathf.Lerp(-11.9f, 11.9f, i / 99f), y = Mathf.Lerp(-4.9f, 8.4f, i / 99f);
            if (Is(At(photo, -12f + In, y), darkGrey)) stones[0]++;
            if (Is(At(photo, 12f - In, y), darkGrey)) stones[1]++;
            if (Is(At(photo, x, -5f + In), darkGrey)) stones[2]++;
            if (Is(At(photo, x, 8.5f - In), darkGrey)) stones[3]++;
        }
        bool walls = Mathf.Min(stones) > 60f;
        Object.Destroy(photo);
        Check($"C5: {scene} shows x -12 to 12 and y -5 to 8.5, without a black border", Vector2.Distance(low, new Vector2(-12f, -5f)) < 0.001f && Vector2.Distance(high, new Vector2(12f, 8.5f)) < 0.001f && walls, $"{low.x:F3} to {high.x:F3} and {low.y:F3} to {high.y:F3}, stones at {string.Join(", ", stones)} of 100 places");
        int wrong = NotEven(out int looked);
        Check($"C6: {scene}: all pixels are equally big", wrong == 0 && looked > 600000, $"{wrong} of {looked} screen pixels are wrong");
    }

    // The painter while running through Room 2: every art pixel stays 2 x 2, in every picture.
    yield return Open("Room02");
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var other in root.GetComponentsInChildren<Health>())
            if (!other.GetComponent<PlayerController>()) other.gameObject.SetActive(false);
    var player = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    var art = player.transform.Find("Art").GetComponent<SpriteRenderer>();
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/Sprites/painter.png"));
    var file = picture.GetPixels32();
    bool size = picture.width == 32 && picture.height == 48;
    Object.Destroy(picture);
    player.position = new Vector2(-1f, -3.25f);
    yield return Wait(0.1f);
    int most = 0, pictures = 0;
    float from = player.position.x;
    foreach (var key in new[] { Key.D, Key.A })
    {
        Hold(key);
        yield return Wait(0.2f);
        for (int i = 0; i < 12; i++) { most = Mathf.Max(most, WrongPainter(art, file)); pictures++; yield return Frames(3); }
        from = player.linearVelocity.x;
        Release(key);
        yield return Wait(0.1f);
    }
    ReleaseAll();
    Check("C6: while the painter runs, all of its pixels stay equally big and the outline doesn't flicker", size && most == 0 && pictures == 24 && Near(from, -7f, 0.1f), $"at most {most} wrong art pixels in {pictures} pictures, speed {from:F1}");
}

IEnumerator Run()
{
    yield return Room("Room01", "bg-room01", 8f, -4f, 4f, 0f, 3, 2);

    // C4: the camera of Room 1
    var cam = Comp<Camera>();
    float halfWide = cam.orthographicSize * 16f / 9f;
    var room1 = Photo();
    bool dark = true;
    foreach (var place in new[] { new Vector2(-9.9f, 5.5f), new Vector2(9.9f, 5.5f), new Vector2(-9.9f, -5.5f), new Vector2(9.9f, -5.5f), new Vector2(0f, 5.5f), new Vector2(0f, -5.5f), new Vector2(9.5f, -3f), new Vector2(-9.5f, 0f), new Vector2(9.5f, 0f) })
        dark &= Is(At(room1, place.x, place.y), nearBlack);
    Object.Destroy(room1);
    Check("C4: Room01 shows x -10 to 10 and y -5.625 to 5.625", Near(halfWide, 10f, 0.001f) && Near(cam.orthographicSize, 5.625f, 0.001f) && Near(cam.transform.position.x, 0f, 0.001f) && Near(cam.transform.position.y, 0f, 0.001f), $"half {halfWide:F3} x {cam.orthographicSize:F3}");
    Check("C4: around the walls it is near black, without the old plain pieces", dark && !Named<Transform>("OutsideWalls"), $"near black {dark}");

    yield return Room("Room02", "bg-room02", 11f, -4f, 7.5f, 2.5f, 1, 5);

    // C3: the gap
    var room2 = Photo();
    var gap = new[] { At(room2, -4.8f, -4.1f), At(room2, -3.5f, -4.5f), At(room2, -2.2f, -4.9f) };
    Object.Destroy(room2);
    Check("C3: the gap in Room02 is near black", Is(gap[0], nearBlack) && Is(gap[1], nearBlack) && Is(gap[2], nearBlack), $"{Hex(gap[0])} {Hex(gap[1])} {Hex(gap[2])}");

    yield return Room("Room03", "bg-room03", 11f, -4f, 7.5f, 5f, 1, 6);

    // C2: the bright edges move with the platforms in Room 3
    var one = Named<BoxCollider2D>("MovingPlatform1");
    var two = Named<BoxCollider2D>("MovingPlatform2");
    float moved = 0f, start = one.transform.position.x;
    int right = 0;
    for (int i = 0; i < 4; i++)
    {
        yield return Wait(0.5f);
        var now = Photo();
        foreach (var box in new[] { one, two })
        {
            var p = box.GetComponent<SpriteRenderer>().bounds;
            if (Is(At(now, p.min.x + 0.1f, p.max.y - 0.06f), midGrey) && Is(At(now, p.max.x - 0.1f, p.max.y - 0.06f), midGrey)) right++;
        }
        Object.Destroy(now);
        moved = Mathf.Max(moved, Mathf.Abs(one.transform.position.x - start));
    }
    Check("C2: the bright edges move with the two platforms", right == 8 && moved > 2f, $"moved {moved:F2}, {right} of 8 right");

    yield return Room("Room04", "bg-room04", 11f, -4f, 7.5f, 4f, 1, 4);

    yield return Hall();
    yield return Screens();
    yield return EvenPixels();
}

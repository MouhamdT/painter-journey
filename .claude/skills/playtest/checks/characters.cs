// The characters with real art. "C1" is criterion 1 in Docs/Specs/characters.md. Run it from Room01.
// "Movement 9", "Attack 2", "Duck 4" and "Pot 2" are criteria of player-movement, brush-attack,
// enemy-type-a and enemy-type-b. They are here because this feature changes these objects.
const float Pixel = 1f / 32f;
var sky = new Color32(0x7E, 0xC8, 0xE3, 0xFF);
var orange = new Color32(0xE0, 0x60, 0x3A, 0xFF);
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);
var darkGrey = new Color32(0x3A, 0x3A, 0x3A, 0xFF);
var cream = new Color32(0xF0, 0xDF, 0xB8, 0xFF);
var yellow = new Color32(0xF2, 0xD2, 0x7A, 0xFF);

List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}

Rigidbody2D body = null;
Health hp = null;
SpriteRenderer art = null, stroke = null;

void Find()
{
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    art = body.transform.Find("Art").GetComponent<SpriteRenderer>();
    stroke = body.transform.Find("BrushStroke").GetComponent<SpriteRenderer>();
}

// A fresh room, with the enemies switched off unless they are needed.
IEnumerator Fresh(string scene, bool enemies = false)
{
    ReleaseAll();
    SceneManager.LoadScene(scene);
    yield return null;
    yield return Until(() => Scene() == scene, 5f);
    Find();
    if (!enemies)
    {
        foreach (var c in All<Chaser>()) c.gameObject.SetActive(false);
        foreach (var s in All<Shooter>()) s.gameObject.SetActive(false);
    }
    yield return Wait(0.1f);
}

void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }
float Lift() => art.transform.localPosition.y / Pixel;
float Side() => Mathf.Sign(art.transform.lossyScale.x);
bool Flashing() => art.sharedMaterial.name == "Flash";
bool Is(Color c, Color32 w) => Near(c.r, w.r / 255f, 0.03f) && Near(c.g, w.g / 255f, 0.03f) && Near(c.b, w.b / 255f, 0.03f);
string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

// The place in the room of one pixel of the painter's picture, counted from its top left.
Vector2 At(int x, int y) => art.transform.TransformPoint(new Vector3((x + 0.5f - 16f) * Pixel, (24f - y - 0.5f) * Pixel, 0f));
// Beret, face, sleeve and trousers.
Vector2[] Spots() => new[] { At(14, 6), At(17, 16), At(17, 26), At(12, 41) };

// What the camera really shows at some places in the room.
Color[] Seen(params Vector2[] places)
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
    var colors = new Color[places.Length];
    for (int i = 0; i < places.Length; i++)
    {
        Vector3 view = cam.WorldToViewportPoint(places[i]);
        colors[i] = picture.GetPixel((int)(view.x * 1920f), (int)(view.y * 1080f));
    }
    cam.targetTexture = null;
    RenderTexture.active = before;
    Object.Destroy(picture);
    target.Release();
    Object.Destroy(target);
    return colors;
}

// Gives a component a copy of its config with one change, so the asset never changes.
void UseConfig(Component user, System.Action<PlayerConfig> change)
{
    var copy = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<PlayerConfig>("Assets/_Game/Config/PlayerConfig.asset"));
    change(copy);
    var link = new UnityEditor.SerializedObject(user);
    link.FindProperty("config").objectReferenceValue = copy;
    link.ApplyModifiedPropertiesWithoutUndo();
}

// Watches the picture for some seconds: how high it goes, how often, and if the hit box stays still.
float highest = 0f, lowest = 0f;
int bobs = 0;
bool wholePixels = true, boxStill = true;
IEnumerator Watch(float seconds)
{
    var box = body.GetComponent<BoxCollider2D>();
    highest = lowest = 0f; bobs = 0; wholePixels = boxStill = true;
    float before = Lift(), end = Time.time + seconds;
    while (Time.time < end)
    {
        float now = Lift();
        highest = Mathf.Max(highest, now);
        lowest = Mathf.Min(lowest, now);
        wholePixels &= Near(now, Mathf.Round(now), 0.01f);
        if (now > 0.5f && before < 0.5f) bobs++;
        boxStill &= box.offset == Vector2.zero && box.size == new Vector2(1f, 1.5f) && body.transform.localScale == Vector3.one;
        before = now;
        yield return null;
    }
}

float peak = 0f, airTime = 0f;
IEnumerator WatchJump()
{
    peak = body.position.y;
    float start = Time.time, floor = body.position.y;
    yield return Until(() => body.position.y > floor + 0.05f, 0.5f);
    while (Time.time - start < 2f && (body.position.y > floor + 0.02f || body.linearVelocity.y > 0f)) { peak = Mathf.Max(peak, body.position.y); yield return null; }
    airTime = Time.time - start;
}

// --- The duck and the pot ---------------------------------------------------------------
SpriteRenderer Art(Component enemy) => enemy.transform.Find("Art").GetComponent<SpriteRenderer>();
float SideOf(Component enemy) => Mathf.Sign(Art(enemy).transform.lossyScale.x);
Vector2 Offset(Component enemy) => Art(enemy).transform.localPosition / Pixel;
bool FlashingOf(Component enemy) => Art(enemy).sharedMaterial.name == "Flash";
Vector2 PixelOf(Component enemy, int x, int y) => Art(enemy).transform.TransformPoint(new Vector3((x + 0.5f - 16f) * Pixel, (16f - y - 0.5f) * Pixel, 0f));

// The hit box is 1 x 1 and sits on the enemy itself. The Rigidbody has the real position: what is
// drawn is smoothed and up to one physics step behind.
bool BoxOfOne(Component enemy)
{
    var box = enemy.GetComponent<BoxCollider2D>();
    var own = enemy.GetComponent<Rigidbody2D>(); // the pot on the platform has none of its own
    Vector2 real = own ? own.position : (Vector2)enemy.transform.position;
    return Near(box.bounds.size.x, 1f, 0.001f) && Near(box.bounds.size.y, 1f, 0.001f) && Vector2.Distance(box.bounds.center, real) < 0.02f;
}

// How many of the 32 x 32 pixels on the screen are not as they should be in the dark: the eye
// pixels of the picture in their full color, and everything else almost black.
int WrongEyePixels(Component enemy, string file, Color32 eye, RectInt area)
{
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/Sprites/" + file + ".png"));
    var places = new Vector2[32 * 32];
    for (int i = 0; i < places.Length; i++) places[i] = PixelOf(enemy, i % 32, i / 32);
    var seen = Seen(places);
    int wrong = 0;
    for (int i = 0; i < places.Length; i++)
    {
        int x = i % 32, y = i / 32;
        Color drawn = picture.GetPixel(x, 31 - y);
        bool isEye = drawn.a > 0.5f && Is(drawn, eye) && area.Contains(new Vector2Int(x, y));
        if (isEye ? !Is(seen[i], eye) : seen[i].maxColorComponent > 0.1f) wrong++;
    }
    Object.Destroy(picture);
    return wrong;
}

IEnumerator RunEnemies()
{
    var whole = new RectInt(0, 0, 32, 32);

    // C1, C17: the pictures in Rooms 1 to 4
    foreach (var room in new[] { "Room01", "Room02", "Room03", "Room04" })
    {
        yield return Fresh(room, true);
        bool ok = true;
        int ducks = 0, pots = 0;
        foreach (var c in All<Chaser>()) { ducks++; ok &= Art(c).sprite.name == "duck" && BoxOfOne(c) && Near(Art(c).bounds.size.x, 1f, 0.001f) && Near(Art(c).bounds.size.y, 1f, 0.001f) && !c.GetComponent<SpriteRenderer>() && SideOf(c) < 0f; }
        foreach (var s in All<Shooter>()) { pots++; ok &= Art(s).sprite.name == "paint-pot" && BoxOfOne(s) && Near(Art(s).bounds.size.x, 1f, 0.001f) && Near(Art(s).bounds.size.y, 1f, 0.001f) && !s.GetComponent<SpriteRenderer>(); }
        Check($"C1, C17: {room}: ducks and pots are pictures as big as their hit boxes", ok && ducks == 1 && pots == (room == "Room01" ? 1 : 2), $"{ducks} duck, {pots} pots");
    }

    // Duck 4, C4: it notices, walks, bobs and turns
    yield return Fresh("Room01", true);
    var duck = Comp<Chaser>();
    var duckBody = duck.GetComponent<Rigidbody2D>();
    Comp<Shooter>().gameObject.SetActive(false);
    Place(-1f, -3.25f);
    yield return Wait(0.5f);
    Check("Duck 3: it waits while the painter is 7 units away", duckBody.linearVelocity == Vector2.zero && Offset(duck) == Vector2.zero && SideOf(duck) < 0f, $"speed {duckBody.linearVelocity.x:F1}");
    Place(0f, -3.25f);
    yield return Until(() => duckBody.linearVelocity.x != 0f, 0.5f);
    Check("Duck 4: at 6 units it walks left at 4", Near(duckBody.linearVelocity.x, -4f, 0.01f), $"speed {duckBody.linearVelocity.x:F1}");
    Place(-7f, -3.25f);
    float high = 0f, low = 0f, before = 0f;
    int steps = 0;
    bool still = true;
    float end = Time.time + 1f;
    while (Time.time < end)
    {
        float now = Offset(duck).y;
        high = Mathf.Max(high, now); low = Mathf.Min(low, now);
        if (now > 0.5f && before < 0.5f) steps++;
        before = now;
        still &= BoxOfOne(duck);
        yield return null;
    }
    Check("C1: a walking duck bobs 2 pixels up, 4 times per second", Near(high, 2f, 0.01f) && Near(low, 0f, 0.01f) && steps == 4, $"{low:F0} to {high:F0} pixels, {steps} times in 1 s");
    Check("C17: the duck's hit box doesn't move with the bob", still, $"still {still}");
    Check("Duck 5: it follows when the painter is far away", Near(duckBody.linearVelocity.x, -4f, 0.01f), $"speed {duckBody.linearVelocity.x:F1}");
    Place(duckBody.position.x + 2.5f, -3.25f);
    yield return Until(() => duckBody.linearVelocity.x > 0f, 0.5f);
    Check("C4: it turns when it starts to walk back", SideOf(duck) > 0f && duckBody.linearVelocity.x > 0f, $"side {SideOf(duck):F0}, speed {duckBody.linearVelocity.x:F1}");

    // Duck 6: it waits under the platform
    Place(3f, -0.75f);
    yield return Until(() => duckBody.linearVelocity.x == 0f, 3f);
    float side = SideOf(duck);
    yield return Frames(3);
    still = true;
    end = Time.time + 0.4f;
    while (Time.time < end) { still &= Offset(duck) == Vector2.zero && SideOf(duck) == side && duckBody.linearVelocity.x == 0f; yield return null; }
    Check("Duck 6: under the painter it stands still, without a bob, and keeps its side", still && Near(duckBody.position.x, 3f, 0.1f) && hp.Current == 3, $"x {duckBody.position.x:F2}, still {still}, HP {hp.Current}");

    // Duck 7 and 8: the touch and the pause
    Place(5.5f, -3.25f);
    yield return Until(() => hp.Current == 2, 2f);
    float touched = Time.time;
    yield return Wait(0.1f);
    still = duckBody.linearVelocity.x == 0f && Offset(duck) == Vector2.zero;
    yield return Until(() => hp.Current == 1, 2f);
    Check("Duck 7: after a touch it stands still, without a bob", still, $"still {still}");
    Check("Duck 8: the next touch hurts 1.0 s later", Near(Time.time - touched, 1f, 0.05f), $"{Time.time - touched:F2} s");

    // C7: the cream flash of the duck
    yield return Fresh("Room01", true);
    duck = Comp<Chaser>();
    var pot = Comp<Shooter>();
    duck.GetComponent<Health>().TakeDamage(1);
    pot.GetComponent<Health>().TakeDamage(1);
    var c1 = Seen(PixelOf(duck, 10, 20), PixelOf(duck, 19, 8), PixelOf(pot, 16, 23), PixelOf(pot, 4, 21), PixelOf(pot, 8, 24));
    bool all = true;
    foreach (var color in c1) all &= Is(color, cream);
    Check("C7: the whole duck and the whole pot are cream after a hit", all, $"duck {Hex(c1[0])} {Hex(c1[1])}, pot {Hex(c1[2])} {Hex(c1[3])} {Hex(c1[4])}");
    yield return Wait(0.5f);
    duck.GetComponent<Health>().TakeDamage(1);
    float hit = Time.time;
    yield return Until(() => !FlashingOf(duck), 1f);
    Check("C7: for 0.15 s", Near(Time.time - hit, 0.15f, 0.03f), $"{Time.time - hit:F2} s");

    // C5: the pot turns toward the painter
    duck.gameObject.SetActive(false);
    Place(1.6f, -0.75f);
    yield return Frames(3);
    float first = SideOf(pot);
    Place(3f, 0.5f);
    yield return null;
    float above = SideOf(pot);
    Place(4.4f, -0.75f);
    yield return Frames(3);
    Check("C5: the pot turns when the painter passes it, and keeps its side when it is exactly above", first < 0f && above < 0f && SideOf(pot) > 0f, $"side {first:F0}, above {above:F0}, then {SideOf(pot):F0}");

    // C6, Pot 2 to 4: the shake and the shots, with a hit during the second shake
    ReleaseAll();
    SceneManager.LoadScene("Room01");
    yield return null;
    yield return Until(() => Scene() == "Room01", 5f);
    Find();
    pot = Comp<Shooter>();
    Comp<Chaser>().gameObject.SetActive(false);
    var starts = new List<float>();
    var shots = new List<float>();
    bool wasShaking = false, sides = true, hitWhileShaking = false, shakesInCream = false;
    still = true;
    float left = 0f, right = 0f, blobSpeed = 0f, hurt = 0f;
    var from = Vector2.zero;
    int known = 0;
    while (Time.timeSinceLevelLoad < 4.9f)
    {
        float now = Time.timeSinceLevelLoad;
        float x = Offset(pot).x;
        bool shaking = x != 0f;
        if (shaking && !wasShaking) starts.Add(now);
        wasShaking = shaking;
        left = Mathf.Min(left, x); right = Mathf.Max(right, x);
        still &= BoxOfOne(pot);
        var blobs = All<PaintBlob>();
        if (blobs.Count > known) { shots.Add(now); if (shots.Count == 1) { blobSpeed = blobs[0].GetComponent<Rigidbody2D>().linearVelocity.magnitude; from = blobs[0].transform.position; } }
        known = blobs.Count;
        if (now > 3.7f && !hitWhileShaking) { hitWhileShaking = true; pot.GetComponent<Health>().TakeDamage(1); }
        if (hitWhileShaking && shaking && FlashingOf(pot)) shakesInCream = true;
        if (hurt == 0f && hp.Current == 2) hurt = now;
        yield return null;
    }
    Check("C6, Pot 3: the blobs still come at 2 and 4 s", shots.Count == 2 && Near(shots[0], 2f, 0.05f) && Near(shots[1], 4f, 0.05f), string.Join(" and ", shots.ConvertAll(v => v.ToString("F2"))) + " s");
    Check("C6: it shakes 2 pixels to each side for 0.4 s before each shot", starts.Count == 2 && shots.Count == 2 && Near(shots[0] - starts[0], 0.4f, 0.03f) && Near(shots[1] - starts[1], 0.4f, 0.03f) && Near(left, -2f, 0.01f) && Near(right, 2f, 0.01f), $"from {string.Join(" and ", starts.ConvertAll(v => v.ToString("F2")))} s, {left:F0} to {right:F0} pixels");
    Check("C17: the pot's hit box doesn't shake", still, $"still {still}");
    Check("Pot 2: a blob leaves the centre at 3.5 units/s", Near(blobSpeed, 3.5f, 0.01f) && Vector2.Distance(from, new Vector2(3f, -1f)) < 0.2f, $"{blobSpeed:F2} from ({from.x:F2}, {from.y:F2})");
    Check("Pot 4: a blob costs 1 HP", hurt > 4f && hp.Current == 2, $"HP {hp.Current} at {hurt:F2} s");
    Check("Edge: a pot that is hit while it shakes goes on shaking in cream", shakesInCream, $"{shakesInCream}");

    // Edge case: the pot on the moving platform
    yield return Fresh("Room03", true);
    Shooter rider = null;
    foreach (var s in All<Shooter>()) if (s.name == "ShooterRider") rider = s;
    float startX = rider.transform.position.x;
    Place(rider.transform.position.x - 3f, 3f);
    yield return null; yield return null;
    first = SideOf(rider);
    Place(rider.transform.position.x + 3f, 3f);
    yield return null; yield return null;
    float second = SideOf(rider);
    yield return Until(() => Offset(rider).x != 0f, 3f);
    var size = Art(rider).bounds.size;
    Check("Edge: the pot on the moving platform keeps its size, turns and shakes", first < 0f && second > 0f && Offset(rider).x != 0f && Near(size.x, 1f, 0.001f) && Near(size.y, 1f, 0.001f) && Mathf.Abs(rider.transform.position.x - startX) > 0.3f, $"{size.x:F2} x {size.y:F2}, side {first:F0} then {second:F0}, moved {Mathf.Abs(rider.transform.position.x - startX):F1}");

    // Edge case: the duck at the gap
    yield return Fresh("Room02", true);
    foreach (var s in All<Shooter>()) s.gameObject.SetActive(false);
    duck = Comp<Chaser>();
    duckBody = duck.GetComponent<Rigidbody2D>();
    Place(0f, -3.25f);
    yield return Until(() => duckBody.linearVelocity.x < 0f, 1f);
    Place(-9f, -3.25f);
    yield return Until(() => duckBody.linearVelocity.x == 0f, 3f);
    yield return Frames(3);
    bool waits = Offset(duck) == Vector2.zero && SideOf(duck) < 0f;
    yield return Until(() => duckBody.position.y > -3.45f, 1f);
    bool noBob = true;
    float top = -3.5f;
    while (duckBody.position.y > -3.45f) { noBob &= Offset(duck) == Vector2.zero && SideOf(duck) < 0f; top = Mathf.Max(top, duckBody.position.y); yield return null; }
    Check("Edge: at the gap the duck waits and jumps without a bob, facing the way it jumps", waits && noBob && Near(top, -2f, 0.05f), $"waits {waits}, no bob {noBob}, top at y {top:F2}");

    // C12: the glowing eyes in the dark, on both sides
    yield return Fresh("Room04", true);
    duck = Comp<Chaser>();
    duck.enabled = false;
    var potsHere = All<Shooter>();
    foreach (var s in potsHere) s.enabled = false;
    foreach (var light in body.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>()) light.enabled = false;
    yield return Frames(2);
    var middle = new RectInt(10, 18, 12, 11);
    foreach (int facing in new[] { -1, 1 })
    {
        duck.GetComponentInChildren<CharacterArt>().SetFacing(facing);
        int wrong = WrongEyePixels(duck, "duck", yellow, whole);
        string found = $"duck {wrong}";
        foreach (var s in potsHere) { s.GetComponentInChildren<CharacterArt>().SetFacing(facing); int w = WrongEyePixels(s, "paint-pot", orange, middle); wrong += w; found += $", {s.name} {w}"; }
        Check($"C12: facing {(facing < 0 ? "left" : "right")}, exactly the eyes of the pictures glow", wrong == 0, "wrong pixels: " + found);
    }

    // Edge case: a hit in the dark. A duck that is switched off doesn't notice hits.
    duck.enabled = true;
    duck.GetComponent<Health>().TakeDamage(1);
    var night = Seen(PixelOf(duck, 10, 20), PixelOf(duck, 17, 5));
    Check("Edge: in the dark a hit can't be seen on the body, and the eyes stay", FlashingOf(duck) && night[0].maxColorComponent < 0.1f && Is(night[1], yellow), $"body {Hex(night[0])}, eye {Hex(night[1])}");
}

// --- The brush stroke and the blobs -------------------------------------------------------
// How many pixels of a picture on the screen are wrong: a drawn pixel in another color, or a
// transparent one that has the main color of the picture.
int WrongPixels(SpriteRenderer drawn, string file, Color32 main)
{
    var picture = new Texture2D(2, 2);
    ImageConversion.LoadImage(picture, System.IO.File.ReadAllBytes("Assets/_Game/Art/Sprites/" + file + ".png"));
    int w = picture.width, h = picture.height;
    var places = new Vector2[w * h];
    for (int i = 0; i < places.Length; i++) places[i] = drawn.transform.TransformPoint(new Vector3((i % w + 0.5f - w * 0.5f) * Pixel, (h * 0.5f - i / w - 0.5f) * Pixel, 0f));
    var seen = Seen(places);
    int wrong = 0;
    for (int i = 0; i < places.Length; i++)
    {
        Color pixel = picture.GetPixel(i % w, h - 1 - i / w);
        if (pixel.a > 0.5f ? !Is(seen[i], pixel) : Is(seen[i], main)) wrong++;
    }
    Object.Destroy(picture);
    return wrong;
}

// The picture and the hit box of a blob are both as big as they should be, and in the same place.
// Unity gives a new hit box its size in the next physics step, so wait for one before you measure.
bool Fits(PaintBlob blob, float size)
{
    var picture = blob.GetComponent<SpriteRenderer>().bounds;
    var box = blob.GetComponent<BoxCollider2D>();
    Vector2 real = box.bounds.size;
    return Near(picture.size.x, size, 0.002f) && Near(picture.size.y, size, 0.002f) && Near(real.x, size, 0.002f) && Near(real.y, size, 0.002f) && box.offset == Vector2.zero;
}

string SizeOf(PaintBlob blob) => $"{blob.GetComponent<SpriteRenderer>().sprite.name}, picture {blob.GetComponent<SpriteRenderer>().bounds.size.x:F3}, hit box {blob.GetComponent<BoxCollider2D>().bounds.size.x:F3}";

IEnumerator RunStrokeAndBlobs()
{
    // C10: the stroke in every room, on both sides
    foreach (var room in new[] { "Room01", "Room02", "Room03", "Room04", "BossRoom" })
    {
        yield return Fresh(room);
        bool hidden = !stroke.enabled;
        Hold(Key.J);
        yield return Until(() => stroke.enabled, 0.5f);
        var size = stroke.bounds.size;
        ReleaseAll();
        Check($"C10: {room}: the stroke is a picture as big as the hit box", hidden && stroke.sprite.name == "brush-stroke" && Near(size.x, 1.5f, 0.002f) && Near(size.y, 1.2f, 0.002f), $"{stroke.sprite.name}, {size.x:F3} x {size.y:F3}");
    }
    foreach (var key in new[] { Key.D, Key.A })
    {
        yield return Fresh("Room01");
        Place(-3f, -3.25f);
        yield return Tap(key);
        yield return Wait(0.2f);
        Hold(Key.J);
        yield return Until(() => stroke.enabled, 0.5f);
        int wrong = WrongPixels(stroke, "brush-stroke", sky);
        float side = Mathf.Sign(stroke.transform.lossyScale.x);
        bool rightSide = Mathf.Sign(stroke.transform.position.x - body.transform.position.x) == side && side == (key == Key.D ? 1f : -1f);
        ReleaseAll();
        Check($"C10: the stroke to the {(key == Key.D ? "right" : "left, mirrored,")} is drawn as in the picture", wrong == 0 && rightSide, $"{wrong} wrong pixels, side {side:F0}");
    }

    // C11: the blob of the pot
    yield return Fresh("Room01", true);
    Comp<Chaser>().gameObject.SetActive(false);
    yield return Until(() => All<PaintBlob>().Count > 0, 3f);
    var blob = All<PaintBlob>()[0];
    yield return Wait(0.05f);
    Check("C11: the pot's blob is a picture as big as its hit box, 0.4", blob.GetComponent<SpriteRenderer>().sprite.name == "blob" && Fits(blob, 0.4f), SizeOf(blob));
    yield return Until(() => blob.transform.position.x < 1.5f, 2f);
    int wrongBlob = WrongPixels(blob.GetComponent<SpriteRenderer>(), "blob", orange);
    Check("C11: it is round and orange-red, as in the picture", wrongBlob == 0, $"{wrongBlob} wrong pixels");
    yield return Until(() => !blob || Vector2.Distance(blob.transform.position, body.position) < 1.8f, 4f);
    bool flying = blob;
    yield return Tap(Key.J);
    yield return Frames(2);
    Check("C11: the stroke washes it away and I lose no HP", flying && !blob && hp.Current == 3, $"there before {flying}, gone {!blob}, HP {hp.Current}");

    // C11: the shots and splashes of the Grey
    foreach (int attack in new[] { 2, 1 })
    {
        yield return Fresh("BossRoom");
        var boss = Comp<Boss>();
        var field = typeof(Boss).GetField("attack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        field.SetValue(boss, System.Enum.ToObject(field.FieldType, attack));
        Place(-5f, -3.24f);
        yield return Until(() => All<PaintBlob>().Count > 0, 6f);
        var fired = All<PaintBlob>();
        yield return Wait(0.05f);
        bool fits = fired.Count > 0;
        foreach (var one in fired) fits &= one.GetComponent<SpriteRenderer>().sprite.name == "blob-boss" && Fits(one, 0.5f);
        Check($"C11: the Grey's {(attack == 2 ? "shot is a picture" : "splashes are pictures")} as big as the hit box, 0.5", fits, fired.Count > 0 ? SizeOf(fired[0]) : "nothing fired");
    }

    // Edge case: another size in the config
    yield return Fresh("Room01", true);
    Comp<Chaser>().gameObject.SetActive(false);
    var other = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<ShooterConfig>("Assets/_Game/Config/ShooterConfig.asset"));
    other.blobSize = 0.8f;
    var link = new UnityEditor.SerializedObject(Comp<Shooter>());
    link.FindProperty("config").objectReferenceValue = other;
    link.ApplyModifiedPropertiesWithoutUndo();
    yield return Until(() => All<PaintBlob>().Count > 0, 3f);
    blob = All<PaintBlob>()[0];
    yield return Wait(0.05f);
    Check("Edge: with blobSize 0.8 the picture and the hit box are both 0.8", Fits(blob, 0.8f), SizeOf(blob));
}

// --- The Grey ----------------------------------------------------------------------------
Boss grey = null;
Rigidbody2D greyBody = null;
Health greyHp = null;
SpriteRenderer greyArt = null, greyEye = null, greyBrush = null;

// A fresh fight with this attack first (0 dash, 1 slam, 2 shots) and the painter at x.
IEnumerator FreshGrey(int attack, float x)
{
    yield return Fresh("BossRoom");
    grey = Comp<Boss>();
    greyBody = grey.GetComponent<Rigidbody2D>();
    greyHp = grey.GetComponent<Health>();
    greyArt = grey.transform.Find("Pose/Body").GetComponent<SpriteRenderer>();
    greyEye = grey.transform.Find("Pose/Eye").GetComponent<SpriteRenderer>();
    greyBrush = grey.transform.Find("Pose/Brush").GetComponent<SpriteRenderer>();
    var field = typeof(Boss).GetField("attack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    field.SetValue(grey, System.Enum.ToObject(field.FieldType, attack));
    Place(x, -3.24f);
}

bool EyeIs(Color32 color) => greyEye.enabled && Is(greyEye.color, color);
bool GreyCream() => greyArt.sharedMaterial.name == "Flash" && Is(greyArt.color, cream);
// The middle of the brush, seen from the middle of the Grey: x toward where it looks, y up.
Vector2 BrushAt() { Vector2 d = greyBrush.transform.position - grey.transform.position; return new Vector2(d.x * Mathf.Sign(greyArt.transform.lossyScale.x), d.y); }
// The middle of the bristles, which are the top 16 of the 77 pixels.
Vector2 Bristles() => greyBrush.transform.TransformPoint(new Vector3(0f, 30.5f * Pixel, 0f));
bool GreyBox() { var box = grey.GetComponent<BoxCollider2D>(); return Near(box.bounds.size.x, 1.6f, 0.001f) && Near(box.bounds.size.y, 2.4f, 0.001f) && Vector2.Distance(box.bounds.center, greyBody.position) < 0.02f; }
string V(Vector2 v) => $"({v.x:F2}, {v.y:F2})";

IEnumerator RunGrey()
{
    // C1, C13, C17: the picture and the rest
    yield return FreshGrey(0, -5f);
    float opened = Time.time - Time.timeSinceLevelLoad;
    bool pictures = true;
    foreach (var s in grey.GetComponentsInChildren<SpriteRenderer>(true)) pictures &= s.sprite.name.StartsWith("grey") && Near(Mathf.Abs(s.transform.lossyScale.x), 1f, 0.001f) && Near(s.transform.lossyScale.y, 1f, 0.001f);
    Check("C1, C17: the Grey is a picture as big as its hit box, with its feet on the floor", pictures && greyArt.sprite.name == "grey" && GreyBox() && Near(greyArt.bounds.size.x, 1.6f, 0.01f) && Near(greyArt.bounds.size.y, 2.4f, 0.01f) && Near(greyArt.bounds.min.y, -4f, 0.005f), $"{greyArt.sprite.name}, {greyArt.bounds.size.x:F2} x {greyArt.bounds.size.y:F2}, feet at y {greyArt.bounds.min.y:F3}");
    Check("C13: it rests with an empty hood and the brush on its back, bristles up", !greyEye.enabled && BrushAt().x < -0.5f && Bristles().y > greyBrush.transform.position.y + 0.9f, $"eye {greyEye.enabled}, brush at {V(BrushAt())}");
    Check("The brush is behind the body and has no collider", greyBrush.sortingOrder < greyArt.sortingOrder && greyBrush.GetComponentsInChildren<Collider2D>(true).Length == 0 && grey.GetComponentsInChildren<Collider2D>(true).Length == 1, $"order {greyBrush.sortingOrder} and {greyArt.sortingOrder}");
    yield return Until(() => greyEye.enabled, 3f);
    float warned = Time.time - opened;
    float lean = Mathf.DeltaAngle(0f, greyArt.transform.eulerAngles.z);
    Check("C13: after 1.5 s it leans back with a yellow eye and the brush behind it", Near(warned, 1.5f, 0.05f) && EyeIs(yellow) && lean < -10f && BrushAt().x < -0.5f && GreyBox(), $"{warned:F2} s, lean {lean:F0}, brush at {V(BrushAt())}");
    var hood = Seen(greyEye.transform.TransformPoint(new Vector3(-1.5f * Pixel, -1.5f * Pixel, 0f)), greyEye.transform.TransformPoint(new Vector3(0f, -4.5f * Pixel, 0f)));
    Check("C13: the eye is drawn yellow inside the dark hood", Is(hood[0], yellow) && hood[1].maxColorComponent < 0.15f, $"{Hex(hood[0])} in {Hex(hood[1])}");

    // C15: only the brush passes through the painter
    yield return Until(() => greyBody.linearVelocity.x < -1f, 2f);
    bool through = false, box = true, behind = true;
    while (greyBody.linearVelocity.x < -1f)
    {
        Place(greyBody.position.x + 1.65f, -3.24f);
        through |= greyBrush.bounds.Intersects(body.GetComponent<BoxCollider2D>().bounds) || greyBrush.bounds.Intersects(art.bounds);
        box &= GreyBox();
        behind &= BrushAt().x < -0.5f && EyeIs(yellow);
        yield return new WaitForFixedUpdate();
    }
    Check("C15: the brush behind the dashing Grey passes through me and costs no HP", through && behind && hp.Current == 3, $"touched {through}, brush behind {behind}, HP {hp.Current}");
    Check("C17: the hit box of the Grey doesn't lean", box, $"{box}");

    // C14: the slam
    yield return FreshGrey(1, -5f);
    yield return Until(() => greyEye.enabled, 3f);
    bool crouch = EyeIs(cream) && BrushAt().y > 0.5f && Bristles().y > greyArt.bounds.max.y - 0.1f && GreyBox();
    var low = BrushAt();
    yield return Until(() => greyBody.linearVelocity.y > 1f, 2f);
    yield return Wait(0.2f);
    Check("C14: for the slam the eye is cream and the brush is overhead, also in the air", crouch && EyeIs(cream) && BrushAt().y > 1.2f, $"brush at {V(low)}, then {V(BrushAt())}");
    yield return Until(() => !greyEye.enabled, 3f);
    Check("After the slam the brush goes back on its back", BrushAt().x < -0.5f, V(BrushAt()));

    // C14: the shots
    yield return FreshGrey(2, -5f);
    yield return Until(() => greyEye.enabled, 3f);
    var from = Bristles();
    bool up = EyeIs(orange) && Near(BrushAt().x, 0f, 0.01f) && from.y > greyArt.bounds.max.y;
    var seen = new HashSet<PaintBlob>();
    float aside = 0f, along = 0f, back = 0f;
    float end = Time.time + 1.6f;
    while (Time.time < end)
    {
        foreach (var b in All<PaintBlob>())
        {
            if (!seen.Add(b)) continue;
            // The blob has flown for a step or two already, so look back along its way.
            var way = b.GetComponent<Rigidbody2D>().linearVelocity.normalized;
            Vector2 gone = b.GetComponent<Rigidbody2D>().position - from;
            along = Mathf.Max(along, Vector2.Dot(gone, way));
            back = Mathf.Min(back, Vector2.Dot(gone, way));
            aside = Mathf.Max(aside, Mathf.Abs(gone.x * way.y - gone.y * way.x));
        }
        yield return null;
    }
    Check("C14: for the shots the eye is orange-red, the brush points up, and all 3 come out of the bristles", up && seen.Count == 3 && aside < 0.05f && back > -0.05f && along < 0.4f, $"{seen.Count} shots, {aside:F3} beside the bristles, first seen {along:F2} away");
    Check("After the last shot the brush goes back on its back", !greyEye.enabled && BrushAt().x < -0.5f, V(BrushAt()));

    // C16: the blink
    yield return FreshGrey(0, -5f);
    greyHp.TakeDamage(1);
    float hit = Time.time, last = Time.time, longest = 0f, shortest = 9f, ends = 0f;
    int times = 1;
    bool was = GreyCream(), first = was;
    while (Time.time < hit + 0.9f)
    {
        yield return null;
        bool now = GreyCream();
        if (now == was) continue;
        longest = Mathf.Max(longest, Time.time - last); shortest = Mathf.Min(shortest, Time.time - last);
        last = Time.time;
        if (now) times++; else ends = Time.time - hit;
        was = now;
    }
    Check("C16: after a hit it blinks cream 2 times in 0.6 s, 0.2 s each", first && times == 2 && Near(ends, 0.6f, 0.03f) && Near(longest, 0.2f, 0.03f) && Near(shortest, 0.2f, 0.03f), $"{times} times, {shortest:F2} to {longest:F2} s, ends at {ends:F2} s");
    greyHp.TakeDamage(1);
    Check("C16: a hit after the blinking counts", greyHp.Current == 10 && GreyCream(), $"HP {greyHp.Current}");

    // Edge case: a hit during a warning
    yield return FreshGrey(0, -5f);
    yield return Until(() => greyEye.enabled, 3f);
    yield return Wait(0.1f);
    var place = BrushAt();
    float angle = greyArt.transform.eulerAngles.z;
    greyHp.TakeDamage(1);
    yield return null;
    bool creamNow = GreyCream();
    bool stays = EyeIs(yellow) && Vector2.Distance(place, BrushAt()) < 0.01f && Near(angle, greyArt.transform.eulerAngles.z, 0.01f);
    var spot = Seen(greyArt.transform.TransformPoint(new Vector3(-0.2f, -0.3f, 0f)), greyEye.transform.TransformPoint(new Vector3(-1.5f * Pixel, -1.5f * Pixel, 0f)));
    Check("Edge: a hit during a warning blinks, but the pose, the brush and the eye stay", creamNow && stays && Is(spot[0], cream) && Is(spot[1], yellow), $"body {Hex(spot[0])}, eye {Hex(spot[1])}, stays {stays}");

    // Edge case: the killing hit
    yield return FreshGrey(0, -5f);
    greyHp.TakeDamage(99);
    Check("Edge: the killing hit makes it disappear at once, with its brush", !grey.gameObject.activeInHierarchy && !greyBrush.gameObject.activeInHierarchy && !GreyCream(), $"there {grey.gameObject.activeInHierarchy}");
}

IEnumerator Run()
{
    yield return RunGrey();
    yield return RunStrokeAndBlobs();
    yield return RunPainter();
    yield return RunEnemies();
}

IEnumerator RunPainter()
{
    // C1, C17: the picture and the hit box in every room
    foreach (var room in new[] { "Room01", "Room02", "Room03", "Room04", "BossRoom" })
    {
        yield return Fresh(room, true);
        var size = body.GetComponent<BoxCollider2D>().bounds.size;
        var drawn = art.bounds.size;
        Check($"C1, C17: {room}: the painter is a picture as big as its hit box, without a marker",
            art.sprite.name == "painter" && art.color == Color.white && !body.transform.Find("FacingMarker") && !body.GetComponent<SpriteRenderer>()
            && Near(size.x, 1f, 0.001f) && Near(size.y, 1.5f, 0.001f) && Near(drawn.x, 1f, 0.001f) && Near(drawn.y, 1.5f, 0.001f) && Near(body.position.y, -3.25f, 0.02f),
            $"{art.sprite.name}, hit box {size.x:F2} x {size.y:F2}, picture {drawn.x:F2} x {drawn.y:F2}");
    }

    // C1: the real colors on the screen
    yield return Fresh("Room01");
    var c = Seen(Spots());
    Check("C1: the beret and the smock are sky blue and the trousers mid grey", Is(c[0], sky) && Is(c[2], sky) && Is(c[3], midGrey), $"{Hex(c[0])} {Hex(c[1])} {Hex(c[2])} {Hex(c[3])}");

    // C2: turning
    bool right = Side() > 0f;
    Hold(Key.A);
    yield return Until(() => Comp<PlayerController>().Facing == -1, 1f);
    bool left = Side() < 0f;
    ReleaseAll();
    yield return Wait(0.1f);
    Hold(Key.D);
    yield return Until(() => Comp<PlayerController>().Facing == 1, 1f);
    Check("C2: the picture turns left and right on the same frame as the painter", right && left && Side() > 0f, $"right {right}, left {left}, right again {Side() > 0f}");

    // C3: the bob while running, and Movement 3: the speed
    yield return Fresh("Room01");
    Hold(Key.D);
    yield return Until(() => body.linearVelocity.x > 0f, 1f);
    yield return Watch(1f);
    float speed = body.linearVelocity.x;
    Check("C3: running bobs 2 pixels up, 5 times per second, in whole pixels", Near(highest, 2f, 0.01f) && Near(lowest, 0f, 0.01f) && bobs == 5 && wholePixels, $"{lowest:F0} to {highest:F0} pixels, {bobs} times in 1 s");
    Check("C17: the hit box doesn't move with the bob", boxStill && Near(body.position.y, -3.25f, 0.02f), $"still {boxStill}, y {body.position.y:F2}");
    Check("Movement 3: runs at 7", Near(speed, 7f, 0.01f), $"speed {speed:F2}");

    // C3: against the wall. Movement 18: stops at the wall
    yield return Until(() => Mathf.Abs(body.linearVelocity.x) < 0.01f, 2f);
    yield return Frames(3);
    yield return Watch(0.4f);
    Check("C3: no bob against the wall", highest == 0f && lowest == 0f, $"{highest:F0} pixels");
    Check("Movement 18: stops with its side at the wall", Near(body.position.x, 7.5f, 0.05f) && Near(body.linearVelocity.x, 0f, 0.01f), $"x {body.position.x:F2}");

    // Movement 19: a jump at the wall doesn't stick
    Hold(Key.W);
    yield return WatchJump();
    ReleaseAll();
    Check("Movement 19: a jump along the wall takes as long as a normal one", Near(airTime, 1f, 0.12f) && Near(peak, 0.25f, 0.1f), $"{airTime:F2} s, top at y {peak:F2}");

    // C3: standing still after the run
    yield return Fresh("Room01");
    Hold(Key.D);
    yield return Wait(0.5f);
    yield return Until(() => Lift() > 0.5f, 0.5f);
    ReleaseAll();
    yield return Frames(3);
    yield return Watch(0.3f);
    Check("C3: stands on the floor when D is released", highest == 0f && lowest == 0f, $"{highest:F0} pixels");

    // C3: in the air. Movement 9: the full jump
    yield return Fresh("Room01");
    Hold(Key.A); Hold(Key.W);
    yield return Until(() => body.position.y > -3.1f, 1f);
    yield return Watch(0.7f);
    bool airStill = highest == 0f && lowest == 0f;
    Check("C3: no bob in the air", airStill, $"{highest:F0} pixels");
    yield return Fresh("Room01");
    Hold(Key.W);
    yield return WatchJump();
    ReleaseAll();
    Check("Movement 9: a full jump", Near(peak, 0.25f, 0.1f) && Near(airTime, 1f, 0.12f), $"top at y {peak:F2}, {airTime:F2} s");
    yield return Wait(0.1f);
    Hold(Key.W);
    yield return Frames(1);
    Release(Key.W);
    yield return WatchJump();
    Check("Movement 10: a tap gives a short hop", Near(peak, -1.75f, 0.2f), $"top at y {peak:F2}");

    // Movement 14 and 20: the platform
    yield return Fresh("Room01");
    Hold(Key.D);
    yield return Until(() => body.position.x >= -2f, 2f);
    Hold(Key.W);
    yield return Until(() => body.position.x >= 2.5f, 2f);
    ReleaseAll();
    yield return Wait(0.5f);
    Check("Movement 14: lands on the platform", Near(body.position.y, -0.75f, 0.03f), $"y {body.position.y:F2}");
    Place(3f, -3.25f);
    yield return Wait(0.1f);
    Hold(Key.W);
    yield return WatchJump();
    ReleaseAll();
    Check("Movement 20: hits its head on the platform", Near(peak, -2.75f, 0.05f) && Near(body.position.y, -3.25f, 0.03f), $"top at y {peak:F2}, back at {body.position.y:F2}");

    // Attack 2, 3 and 11: the stroke is still the hit box
    yield return Fresh("Room01");
    Hold(Key.J);
    yield return Until(() => stroke.enabled, 0.5f);
    float swung = Time.time;
    var b = stroke.bounds;
    yield return Until(() => !stroke.enabled, 0.5f);
    ReleaseAll();
    Check("Attack 2: the stroke is 1.5 x 1.2 and touches the right side", Near(b.size.x, 1.5f, 0.01f) && Near(b.size.y, 1.2f, 0.01f) && Near(b.min.x, -5.5f, 0.02f) && Near(b.center.y, -3.25f, 0.02f) && Near(Time.time - swung, 0.1f, 0.03f), $"{b.size.x:F2} x {b.size.y:F2} from x {b.min.x:F2}, {Time.time - swung:F2} s");
    yield return Tap(Key.A);
    yield return Wait(0.1f);
    float edge = body.position.x - 0.5f;
    Hold(Key.J);
    yield return Until(() => stroke.enabled, 0.5f);
    b = stroke.bounds;
    ReleaseAll();
    Check("Attack 3: on the left side after A", Near(b.max.x, edge, 0.02f) && Near(b.size.x, 1.5f, 0.01f), $"up to x {b.max.x:F2}, side at {edge:F2}");
    yield return Fresh("Room01");
    Hold(Key.D);
    yield return Wait(0.3f);
    Hold(Key.J);
    yield return Until(() => stroke.enabled, 0.5f);
    float gap = 0f;
    speed = body.linearVelocity.x;
    while (stroke.enabled) { gap = Mathf.Max(gap, Mathf.Abs(stroke.bounds.min.x - body.transform.position.x - 0.5f)); yield return null; }
    ReleaseAll();
    Check("Attack 11: the stroke moves along while running", gap < 0.02f && Near(speed, 7f, 0.01f), $"off by {gap:F3}, speed {speed:F2}");
    yield return Fresh("Room01");
    UseConfig(body.GetComponent<PlayerAttack>(), copy => copy.attackWidth = 3f);
    Hold(Key.J);
    yield return Until(() => stroke.enabled, 0.5f);
    b = stroke.bounds;
    ReleaseAll();
    Check("Attack 18: with attackWidth 3 the stroke is 3 wide", Near(b.size.x, 3f, 0.01f) && Near(b.min.x, -5.5f, 0.02f), $"{b.size.x:F2} wide from x {b.min.x:F2}");

    // C8: the hit flash
    yield return Fresh("Room01");
    hp.TakeDamage(1);
    c = Seen(Spots());
    // Taking the picture stops the game for a moment, so the time is measured with a new hit.
    yield return Wait(0.5f);
    hp.Heal(1);
    hp.TakeDamage(1);
    float hit = Time.time;
    yield return Until(() => !Flashing(), 1f);
    float flashed = Time.time - hit;
    var after = Seen(Spots());
    yield return Wait(0.1f);
    Check("C8: the whole painter is orange-red", Is(c[0], orange) && Is(c[1], orange) && Is(c[2], orange) && Is(c[3], orange), $"{Hex(c[0])} {Hex(c[1])} {Hex(c[2])} {Hex(c[3])}");
    Check("C8: after 0.15 s its colors are back", Near(flashed, 0.15f, 0.03f) && Is(after[0], sky) && Is(after[3], midGrey), $"{flashed:F2} s, then {Hex(after[0])}");
    hp.Heal(1);
    yield return null;
    Check("C8: a heal doesn't flash", !Flashing() && hp.Current == 3, $"HP {hp.Current}");
    hp.TakeDamage(1);
    yield return Wait(0.1f);
    hp.TakeDamage(1);
    hit = Time.time;
    yield return Until(() => !Flashing(), 1f);
    Check("Edge: a hit during the flash starts it again", Near(Time.time - hit, 0.15f, 0.03f), $"{Time.time - hit:F2} s after the second hit");

    // C9: the color goes away at 0 HP
    yield return Fresh("Room01");
    Hold(Key.D);
    yield return Wait(0.3f);
    yield return Until(() => Lift() > 0.5f, 0.5f);
    hp.TakeDamage(1);
    hp.TakeDamage(99);
    float died = Time.time;
    ReleaseAll();
    yield return Frames(2);
    c = Seen(Spots());
    Check("C9: the painter loses its color, without a flash", art.sprite.name == "painter-grey" && !Flashing() && Is(c[0], darkGrey) && Is(c[1], midGrey) && Is(c[2], darkGrey) && Is(c[3], midGrey), $"{Hex(c[0])} {Hex(c[1])} {Hex(c[2])} {Hex(c[3])}");
    Check("Edge: a painter that dies in the middle of a step stands on the floor", Lift() == 0f, $"{Lift():F0} pixels");
    var old = body;
    yield return Until(() => !old || !art.enabled, 3f);
    float waited = Time.time - died;
    yield return Frames(2);
    Find();
    Check("C9: it stays visible until the restart after 1 s, and its colors come back", !old && Near(waited, 1f, 0.1f) && art.sprite.name == "painter", $"{waited:F2} s, then {art.sprite.name}");

    // Edge case: turning during a swing
    yield return Fresh("Room01");
    Hold(Key.J);
    yield return Until(() => stroke.enabled, 0.5f);
    Hold(Key.A);
    yield return Until(() => Side() < 0f, 0.5f);
    bool stays = stroke.enabled && stroke.bounds.center.x > body.position.x;
    ReleaseAll();
    Check("Edge: the painter turns during a swing, the stroke stays on its side", Side() < 0f && stays, $"painter left {Side() < 0f}, stroke right {stays}");

    // Edge case: standing on a moving platform
    yield return Fresh("Room03");
    var ride = Comp<MovingPlatform>().GetComponent<Collider2D>();
    foreach (var s in ride.GetComponentsInChildren<Shooter>()) s.gameObject.SetActive(false);
    Place(ride.bounds.center.x, ride.bounds.max.y + 0.76f);
    yield return Wait(0.3f);
    float from = body.position.x;
    yield return Watch(0.6f);
    Check("Edge: no bob while standing on the moving platform", highest == 0f && Mathf.Abs(body.position.x - from) > 0.3f, $"{highest:F0} pixels, carried {Mathf.Abs(body.position.x - from):F2} units");

    // Edge case: a fall in Room 2
    yield return Fresh("Room02");
    Hold(Key.A);
    yield return Wait(0.1f);
    ReleaseAll();
    Place(-3.5f, -9.8f);
    yield return Until(() => hp.Current == 2, 1f);
    Check("Edge: after a fall it faces right again and flashes", Side() > 0f && Flashing(), $"right {Side() > 0f}, flash {Flashing()}");

    // Edge case: the flash reacts to light, so it can't be seen in the dark
    yield return Fresh("Room04");
    hp.TakeDamage(1);
    float lit = Seen(At(14, 6))[0].maxColorComponent;
    foreach (var light in body.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>()) light.enabled = false;
    float dark = Seen(At(14, 6))[0].maxColorComponent;
    Check("Edge: the flash is bright in the light and dark in the dark", Flashing() && lit > 0.7f && dark < 0.15f, $"{lit:F2} in the light, {dark:F2} without it");

    // C18: the bob comes from the config
    yield return Fresh("Room01");
    UseConfig(body.GetComponent<PlayerController>(), copy => copy.bobPixels = 0);
    Hold(Key.D);
    yield return Wait(0.1f);
    yield return Watch(0.6f);
    ReleaseAll();
    Check("C18: with bobPixels 0 the painter doesn't bob", highest == 0f && lowest == 0f, $"{highest:F0} pixels");
}

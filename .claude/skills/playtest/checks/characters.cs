// The characters with real art. "C1" is criterion 1 in Docs/Specs/characters.md. Run it from Room01.
// "Movement 9" and "Attack 2" are criteria of player-movement and brush-attack. They are here
// because this feature changes the scale of the painter.
const float Pixel = 1f / 32f;
var sky = new Color32(0x7E, 0xC8, 0xE3, 0xFF);
var orange = new Color32(0xE0, 0x60, 0x3A, 0xFF);
var midGrey = new Color32(0x77, 0x76, 0x7D, 0xFF);
var darkGrey = new Color32(0x3A, 0x3A, 0x3A, 0xFF);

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

IEnumerator Run()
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

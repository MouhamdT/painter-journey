// Room 4, the dark. "C1" is criterion 1 in Docs/Specs/room-04.md. Run it from Room04.
List<T> All<T>() where T : Component
{
    var found = new List<T>();
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        found.AddRange(root.GetComponentsInChildren<T>(false));
    return found;
}

Rigidbody2D body = null;
Health hp = null, chaser = null, middle = null, high = null;
UnityEngine.Rendering.Universal.Light2D room = null, lamp = null;

IEnumerator Fresh()
{
    ReleaseAll();
    SceneManager.LoadScene("Room04");
    yield return null;
    yield return Until(() => Scene() == "Room04", 5f);
    Find();
}

void Find()
{
    body = Comp<PlayerController>().GetComponent<Rigidbody2D>();
    hp = body.GetComponent<Health>();
    chaser = Comp<Chaser>().GetComponent<Health>();
    var shooters = All<Shooter>();
    shooters.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    middle = shooters[0].GetComponent<Health>();
    high = shooters[1].GetComponent<Health>();
    foreach (var light in All<UnityEngine.Rendering.Universal.Light2D>())
        if (light.lightType == UnityEngine.Rendering.Universal.Light2D.LightType.Global) room = light; else lamp = light;
}

void Place(float x, float y) { body.position = new Vector2(x, y); body.transform.position = new Vector3(x, y, 0f); body.linearVelocity = Vector2.zero; }
void ShootersOff() { foreach (var s in All<Shooter>()) s.enabled = false; }
void EnemiesOff() { ShootersOff(); foreach (var c in All<Chaser>()) c.enabled = false; }
string At(Vector2 p) => $"({p.x:F2}, {p.y:F2})";
bool Stands(float y) => Near(body.position.y, y, 0.05f) && Mathf.Abs(body.linearVelocity.y) < 0.01f;
float Radius() => lamp.enabled ? lamp.pointLightOuterRadius : 0f;

// What the camera really shows: the colours at some places in the room (0 is black, 1 is white).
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
// The brightness of the plain wall in the picture (#3A3A3A) and of the bright edge of the floor (#77767D).
const float WallGrey = 58f / 255f, FloorGrey = 119f / 255f;
bool Is(Color c, float r, float g, float b) => Near(c.r, r / 255f, 0.05f) && Near(c.g, g / 255f, 0.05f) && Near(c.b, b / 255f, 0.05f);

IEnumerator JumpTo(Key side, System.Func<float> stopX)
{
    Hold(side); Hold(Key.W);
    yield return Until(() => side == Key.D ? body.position.x >= stopX() : body.position.x <= stopX(), 1f);
    Release(side);
    yield return Wait(0.2f);
    yield return Until(() => Mathf.Abs(body.linearVelocity.y) < 0.01f, 2f);
    ReleaseAll();
    yield return Wait(0.06f);
}

IEnumerator Run()
{
    // C1 and C3: what is visible at the start
    yield return Fresh();
    yield return Wait(0.2f);
    int holes = 0;
    for (float x = -10.75f; x < 11f; x += 0.5f) if (!Physics2D.OverlapPoint(new Vector2(x, -4.5f))) holes++;
    Check("C1: the player starts at x -9 with 3 HP, and the floor has no hole", Near(body.position.x, -9f, 0.02f) && hp.Current == 3 && holes == 0, $"{At(body.position)}, HP {hp.Current}, {holes} holes");
    Check("C1: the Chaser stands at x 2, the Shooters at (0.5, 1.5) and (9.5, 4)",
        Near(chaser.transform.position.x, 2f, 0.01f) && Vector2.Distance(middle.transform.position, new Vector2(0.5f, 1.5f)) < 0.01f && Vector2.Distance(high.transform.position, new Vector2(9.5f, 4f)) < 0.01f,
        $"{At(chaser.transform.position)}, {At(middle.transform.position)}, {At(high.transform.position)}");
    Vector2 me = body.position;
    // One pixel of each eye of the pictures, counted from the top left of the 32 x 32 pixels.
    Vector2 EyePixel(Health enemy, int x, int y) => enemy.transform.Find("Art").TransformPoint(new Vector3((x - 15.5f) / 32f, (15.5f - y) / 32f, 0f));
    // Three plain places of the wall picture: 2 and 8 units away from the player, and far away.
    var c = Seen(new Vector2(-7.61f, -1.81f), new Vector2(-1f, -3.53f), new Vector2(8f, -2f), EyePixel(chaser, 17, 6), EyePixel(chaser, 26, 7), EyePixel(middle, 13, 22), EyePixel(high, 13, 22));
    Check("C3: the light's radius is 6", Near(Radius(), 6f, 0.01f), $"radius {Radius():F2}");
    Check("C3: the wall has its full brightness 2 units away, and is almost black 8 units away and far away", c[0].grayscale > 0.9f * WallGrey && c[1].grayscale < 0.15f * WallGrey && c[2].grayscale < 0.15f * WallGrey, $"{c[0].grayscale / WallGrey:P0}, {c[1].grayscale / WallGrey:P0} and {c[2].grayscale / WallGrey:P0} of its brightness");
    Check("C1: all four eyes glow in the dark", Is(c[3], 242, 210, 122) && Is(c[4], 242, 210, 122) && Is(c[5], 224, 96, 58) && Is(c[6], 224, 96, 58), $"Chaser #{ColorUtility.ToHtmlStringRGB(c[3])}, Shooters #{ColorUtility.ToHtmlStringRGB(c[5])} #{ColorUtility.ToHtmlStringRGB(c[6])}");

    // C2: the light moves with the player
    EnemiesOff();
    Hold(Key.D);
    yield return Wait(0.5f);
    float apart = Vector2.Distance(lamp.transform.position, body.transform.position);
    float ran = body.position.x + 9f;
    ReleaseAll();
    Check("C2: the light moves with the player", ran > 3f && apart < 0.01f, $"ran {ran:F2} units, light {apart:F3} away from the player");

    // C6: a blob glows outside the circle
    yield return Fresh();
    yield return Until(() => All<PaintBlob>().Count == 2, 3f);
    yield return Wait(0.7f);
    var blobs = All<PaintBlob>();
    var shot = Seen(blobs[0].transform.position, blobs[1].transform.position);
    float closest = Mathf.Min(Vector2.Distance(blobs[0].transform.position, body.position), Vector2.Distance(blobs[1].transform.position, body.position));
    Check("C6: both blobs glow outside the circle of light", closest > 6f && Is(shot[0], 224, 96, 58) && Is(shot[1], 224, 96, 58), $"#{ColorUtility.ToHtmlStringRGB(shot[0])} and #{ColorUtility.ToHtmlStringRGB(shot[1])}, {closest:F1} units away");

    // C4, C5, C9, C11: the light grows with every dead enemy
    yield return Fresh();
    ShootersOff();
    var eyes = new List<GameObject>();
    foreach (var t in chaser.GetComponentsInChildren<SpriteRenderer>()) if (t.name == "Eyes") eyes.Add(t.gameObject);
    chaser.TakeDamage(99);
    yield return Wait(0.25f);
    float half = Radius();
    yield return Wait(0.3f);
    Check("C4: the first dead enemy makes the radius 8 in 0.5 s", half > 6.5f && half < 7.6f && Near(Radius(), 8f, 0.01f), $"{half:F2} halfway, then {Radius():F2}");
    Check("C9: the eyes disappear with the Chaser", eyes.Count == 1 && !eyes[0].activeInHierarchy, $"{eyes.Count} picture with both eyes");
    middle.TakeDamage(99);
    yield return Wait(2f);
    var glow = Comp<Door>().GetComponent<SpriteRenderer>();
    Check("C4: the second one makes it 10", Near(Radius(), 10f, 0.01f), $"{Radius():F2}");
    Check("C11: with one enemy left the door is closed and the room dark", !glow.enabled && Near(room.intensity, 0.01f, 0.001f), $"glow {glow.enabled}, brightness {room.intensity:F2}");
    high.TakeDamage(99);
    float killed = Time.time;
    yield return Until(() => glow.enabled, 3f);
    float opened = Time.time - killed;
    yield return Frames(3);
    var spots = new[] { new Vector2(-7.61f, -1.81f), new Vector2(8f, -2f), new Vector2(-4f, -4.06f), new Vector2(-3.75f, 2.79f) };
    var lit = Seen(spots);
    Check("C5: the door opens 0.5 s after the last enemy, and the room has full brightness", Near(opened, 0.5f, 0.06f) && Near(room.intensity, 1f, 0.001f) && !lamp.enabled, $"{opened:F2} s, brightness {room.intensity:F2}, painter's light {lamp.enabled}");
    var real = new[] { WallGrey, WallGrey, FloorGrey, WallGrey };
    float off = 0f;
    for (int i = 0; i < spots.Length; i++) off = Mathf.Max(off, Mathf.Abs(lit[i].grayscale - real[i]));
    Check("C5: in the lit room the wall and the floor have their real brightness", off < 0.02f, $"biggest difference {off:F3}");

    // C7 and C8: the way up, and the next ledge is visible each time
    yield return Fresh();
    EnemiesOff();
    Hold(Key.D);
    yield return Until(() => body.position.x > -7.6f, 2f);
    yield return JumpTo(Key.D, () => -4.8f);
    Check("C7: a full jump from the floor lands on the first ledge", Stands(-0.75f), "lands at " + At(body.position));
    Place(-3f, -0.75f);
    yield return Wait(0.1f);
    var next = Seen(new Vector2(-0.75f, 0.94f), new Vector2(-0.75f, 0.33f));
    float contrast = Mathf.Abs(next[0].grayscale - next[1].grayscale);
    Check("C8: from there the line of the middle ledge is visible", Vector2.Distance(body.position, new Vector2(-1f, 1f)) < 6f && contrast > 0.08f, $"brightness {next[0].grayscale:F2} on {next[1].grayscale:F2}");
    yield return JumpTo(Key.D, () => -0.2f);
    Check("C7: a full jump lands on the middle ledge", Stands(1.75f), "lands at " + At(body.position));
    Place(2f, 1.75f);
    yield return Wait(0.1f);
    next = Seen(new Vector2(5.7f, 3.44f), new Vector2(5.7f, 2.8f));
    contrast = Mathf.Abs(next[0].grayscale - next[1].grayscale);
    Check("C8: from there the line of the high ledge is visible", Vector2.Distance(body.position, new Vector2(5.5f, 3.5f)) < 6f && contrast > 0.08f, $"brightness {next[0].grayscale:F2} on {next[1].grayscale:F2}");
    yield return JumpTo(Key.D, () => 6.2f);
    Check("C7: a full jump lands on the high ledge", Stands(4.25f), "lands at " + At(body.position));

    // C9: the eyes move with the Chaser
    yield return Fresh();
    ShootersOff();
    var eye = chaser.transform.Find("Art/Eyes");
    yield return Wait(0.5f);
    float waited = eye.position.x;
    Place(-4f, -3.25f);
    yield return Wait(0.5f);
    Check("C9: the Chaser waits until the player is at x -4, and its eyes move with it", Near(waited, 2f, 0.01f) && Near(eye.position.x, chaser.transform.position.x, 0.01f) && eye.position.x < 0.5f, $"eye from {waited:F2} to {eye.position.x:F2}");

    // Edge case: a hit in the dark turns the body cream, not the eyes
    var skin = chaser.transform.Find("Art").GetComponent<SpriteRenderer>();
    var eyeSkin = eye.GetComponent<SpriteRenderer>();
    Color eyeColor = eyeSkin.color;
    chaser.TakeDamage(1);
    yield return Frames(2);
    Check("Edge: a hit turns the body cream and leaves the eyes alone", skin.sharedMaterial.name == "Flash" && skin.color == new Color32(0xF0, 0xDF, 0xB8, 0xFF) && eyeSkin.sharedMaterial.name == "Glow" && eyeSkin.color == eyeColor && eyeSkin.enabled, $"body #{ColorUtility.ToHtmlStringRGB(skin.color)}, eye #{ColorUtility.ToHtmlStringRGB(eyeSkin.color)}");

    // C10: the light goes out when the player dies, and the room restarts dark
    yield return Fresh();
    EnemiesOff();
    middle.TakeDamage(99);
    yield return Wait(0.7f);
    var old = body;
    hp.TakeDamage(99);
    float died = Time.time;
    yield return Wait(0.25f);
    half = Radius();
    yield return Wait(0.3f);
    Check("C10: the circle closes in 0.5 s", half > 2f && half < 6f && Radius() == 0f, $"{half:F2} halfway, then {Radius():F2}");
    yield return Until(() => !old, 3f);
    float restarted = Time.time - died;
    yield return Frames(2);
    Find();
    Check("C10: Room04 restarts after 1 s with radius 6 and three enemies", Near(restarted, 1f, 0.1f) && Scene() == "Room04" && Near(Radius(), 6f, 0.01f) && Near(room.intensity, 0.01f, 0.001f) && All<Chaser>().Count + All<Shooter>().Count == 3, $"{restarted:F2} s, radius {Radius():F2}, {All<Chaser>().Count + All<Shooter>().Count} enemies");

    // Edge case: the player dies while the light is still growing
    yield return Fresh();
    EnemiesOff();
    middle.TakeDamage(99);
    yield return Wait(0.2f);
    float growing = Radius(), before = growing, step = 0f;
    hp.TakeDamage(99);
    float stop = Time.time + 0.6f;
    while (Time.time < stop) { step = Mathf.Max(step, Mathf.Abs(Radius() - before)); before = Radius(); yield return null; }
    Check("Edge: the player dies while the light grows: it closes without a jump", growing > 6.2f && growing < 7.9f && step < 0.8f && Radius() == 0f, $"from {growing:F2}, biggest step {step:F2} in one frame, then {Radius():F2}");

    // C9: a Shooter's eye goes with it. The Shooters stay on here, because a dead one hides itself.
    yield return Fresh();
    var eyeMiddle = middle.transform.Find("Art/Eye").gameObject;
    var eyeHigh = high.transform.Find("Art/Eye").gameObject;
    bool shown = eyeMiddle.activeInHierarchy && eyeHigh.activeInHierarchy;
    middle.TakeDamage(99);
    high.TakeDamage(99);
    yield return Frames(3);
    Check("C9: the eyes of both Shooters disappear with them", shown && !(eyeMiddle && eyeMiddle.activeInHierarchy) && !(eyeHigh && eyeHigh.activeInHierarchy), $"visible before: {shown}");

    // C16: the glowing material doesn't change the blobs in the bright rooms
    string looks = "";
    bool same = true;
    foreach (var name in new[] { "Room01", "Room02", "Room03" })
    {
        SceneManager.LoadScene(name);
        yield return null;
        yield return Until(() => Scene() == name && All<PaintBlob>().Count > 0, 5f);
        yield return Wait(0.5f);
        var flying = All<PaintBlob>();
        Color blob = flying.Count > 0 ? Seen(flying[0].transform.position)[0] : Color.clear;
        same &= Is(blob, 224, 96, 58);
        looks += $"{name} #{ColorUtility.ToHtmlStringRGB(blob)} ";
    }
    Check("C16: the blobs in Rooms 1 to 3 still have their colour #E0603A", same, looks);

    // Edge case: two enemies die at the same moment
    yield return Fresh();
    ShootersOff();
    chaser.TakeDamage(99);
    middle.TakeDamage(99);
    yield return Wait(0.6f);
    Check("Edge: two enemies dying together count for two", Near(Radius(), 10f, 0.01f), $"radius {Radius():F2}");

    // Edge case: an enemy dies while the light is still growing
    yield return Fresh();
    ShootersOff();
    chaser.TakeDamage(99);
    yield return Wait(0.2f);
    float last = Radius(), jump = 0f;
    middle.TakeDamage(99);
    float end = Time.time + 0.6f;
    while (Time.time < end) { jump = Mathf.Max(jump, Mathf.Abs(Radius() - last)); last = Radius(); yield return null; }
    Check("Edge: the light grows on without a jump", jump < 0.8f && Near(last, 10f, 0.01f), $"biggest step {jump:F2} in one frame, then {last:F2}");

    // Edge case: the last enemy dies just before the player
    yield return Fresh();
    chaser.TakeDamage(99); middle.TakeDamage(99); high.TakeDamage(99);
    yield return Wait(0.1f);
    hp.TakeDamage(99);
    yield return Wait(0.6f);
    Check("Edge: the room stays bright when the player dies after the last enemy", Near(room.intensity, 1f, 0.001f) && !lamp.enabled, $"brightness {room.intensity:F2}, painter's light {lamp.enabled}");

    // C15: the radius comes from the config. The asset is changed in memory only, and changed back.
    var config = UnityEditor.AssetDatabase.LoadAssetAtPath<DarkRoomConfig>("Assets/_Game/Config/DarkRoomConfig.asset");
    config.lightRadius = 3f;
    yield return Fresh();
    float small = Radius();
    config.lightRadius = 6f;
    Check("C15: with lightRadius 3 the circle is half as wide", Near(small, 3f, 0.01f), $"radius {small:F2}");

    // The way a player does it: every enemy is killed with the brush, then out through the door
    yield return Fresh();
    ShootersOff();
    Place(-0.6f, 1.75f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.Space); yield return Wait(0.15f); }
    Place(8.4f, 4.25f);
    yield return Wait(0.1f);
    for (int i = 0; i < 2; i++) { yield return Tap(Key.Space); yield return Wait(0.15f); }
    Place(chaser.transform.position.x - 1.9f, -3.25f);
    for (int i = 0; i < 12 && !chaser.IsDead; i++) { yield return Tap(Key.Space); yield return Wait(0.1f); }
    yield return Wait(0.7f);
    glow = Comp<Door>().GetComponent<SpriteRenderer>();
    Check("The brush kills all three, and the door opens", middle.IsDead && high.IsDead && chaser.IsDead && glow.enabled, $"HP {middle.Current} {high.Current} {chaser.Current}, glow {glow.enabled}");
    Hold(Key.D);
    yield return Until(() => Scene() != "Room04", 5f);
    ReleaseAll();
    Check("Door: walking into the open door loads the painting", Scene() == "PaintingReveal", "scene " + Scene());
}

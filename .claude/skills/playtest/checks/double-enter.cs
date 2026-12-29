// Bug: on the Ending, pressing Enter twice quickly opens the menu and then starts Room01.
// A double click on the Ending's Main Menu button lands on the menu's Credits button instead.
// Expected: the menu opens and waits for a new press or click. Run it from Ending.
IEnumerator DoubleEnter(float gap, string when)
{
    if (Scene() != "Ending") SceneManager.LoadScene("Ending");
    yield return Until(() => Scene() == "Ending", 5f);
    yield return Wait(0.5f);

    // Two presses, "gap" seconds from the start of one to the start of the next.
    float first = Time.unscaledTime;
    Hold(Key.Enter);
    while (Time.unscaledTime - first < gap / 2f) yield return null;
    Release(Key.Enter);
    while (Time.unscaledTime - first < gap) yield return null;
    string at = Scene();
    float measured = Time.unscaledTime - first;
    Hold(Key.Enter);
    yield return Frames(3);
    Release(Key.Enter);
    yield return Wait(0.5f);
    Check($"Ending: Enter twice, {when}, stays on the menu", Scene() == "MainMenu", $"scene {Scene()}, second press after {measured:F2} s on {at}");
}

// The left mouse button at a point on the screen.
void Mouse1(Vector2 at, bool down)
{
    var state = new MouseState { position = at };
    if (down) state = state.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left);
    InputSystem.QueueStateEvent(Mouse.current, state);
}
IEnumerator Click(Vector2 at) { Mouse1(at, true); yield return Frames(2); Mouse1(at, false); }

// If the second click reaches Credits, the credits screen opens and the check fails.
IEnumerator DoubleClick()
{
    SceneManager.LoadScene("Ending");
    yield return Until(() => Scene() == "Ending", 5f);
    yield return Wait(0.5f);
    Vector2 at = Vector2.zero;
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach (var button in root.GetComponentsInChildren<UnityEngine.UI.Button>())
            if (button.name == "MainMenuButton") at = button.transform.position;
    Mouse1(at, false);
    yield return Frames(5);

    float first = Time.unscaledTime;
    yield return Click(at);
    yield return Until(() => Scene() == "MainMenu", 5f);
    while (Time.unscaledTime - first < 0.25f) yield return null;
    string on = Scene();
    float measured = Time.unscaledTime - first;
    Note($"double click: second click after {measured:F2} s on {on}");
    yield return Click(at);
    yield return Wait(0.5f);
    Check("Ending: a double click on Main Menu stays on the menu", on == "MainMenu" && Scene() == "MainMenu", "scene " + Scene());
}

IEnumerator Run()
{
    yield return Frames(10);
    // The menu takes about 0.17 s to load, so a faster second press always lands then.
    yield return DoubleEnter(0.05f, "as soon as the menu loads");
    yield return DoubleEnter(0.2f, "0.20 s apart");
    yield return DoubleEnter(0.25f, "0.25 s apart");

    // The menu still works: a new press after a pause starts the game.
    SceneManager.LoadScene("Ending");
    yield return Until(() => Scene() == "Ending", 5f);
    yield return Wait(0.5f);
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "MainMenu", 5f);
    yield return Wait(1f);
    Check("Ending: one Enter opens the menu and stays there", Scene() == "MainMenu", "scene " + Scene());
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 5f);
    Check("Menu: a new Enter 1 s later starts Room01", Scene() == "Room01", "scene " + Scene());

    // After an ignored second press, the next new press counts.
    yield return DoubleEnter(0.2f, "0.20 s apart");
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 5f);
    Check("Menu: a new Enter after the ignored one starts Room01", Scene() == "Room01", "scene " + Scene());

    // The pause is 0.3 s and not longer.
    SceneManager.LoadScene("MainMenu");
    yield return Until(() => Scene() == "MainMenu", 5f);
    yield return Frames(1);
    yield return Wait(0.4f);
    yield return Tap(Key.Enter);
    yield return Until(() => Scene() == "Room01", 2f);
    Check("Menu: Enter 0.4 s after the menu opens starts Room01", Scene() == "Room01", "scene " + Scene());

    // Last, because a failure here leaves the menu.
    yield return DoubleClick();
}

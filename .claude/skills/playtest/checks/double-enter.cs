// Bug: on the Ending, pressing Enter twice quickly opens the menu and then starts Room01.
// Expected: the menu opens and waits for a new press. Run it from Ending.
IEnumerator DoubleEnter(float gap)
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
    Check($"Ending: Enter twice, {gap:F2} s apart, stays on the menu", Scene() == "MainMenu", $"scene {Scene()}, second press after {measured:F2} s on {at}");
}

IEnumerator Run()
{
    yield return Frames(10);
    yield return DoubleEnter(0.05f);
    yield return DoubleEnter(0.1f);
    yield return DoubleEnter(0.15f);
    yield return DoubleEnter(0.2f);
    yield return DoubleEnter(0.25f);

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
    yield return DoubleEnter(0.2f);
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
}

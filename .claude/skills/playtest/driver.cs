// Play Mode driver. run.sh puts a checks file where the CHECKS line is and runs the
// result in the open Editor with "unity command script eval". Not compiled into the game.
using System.Collections;
using System.Collections.Generic;
using PainterJourney.Core;
using PainterJourney.Enemies;
using PainterJourney.Player;
using PainterJourney.Rooms;
using PainterJourney.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

var log = new List<string>();
System.AppDomain.CurrentDomain.SetData("painter_playtest_log", log);

// --- Results -------------------------------------------------------------------------
void Note(string text) => log.Add("      " + text);
void Check(string name, bool ok, string measured) => log.Add((ok ? "PASS  " : "FAIL  ") + name + "  |  " + measured);
bool Near(float a, float b, float tolerance) => Mathf.Abs(a - b) <= tolerance;

// --- Finding things in the open scene (test code only: game code never uses Find) ------
string Scene() => SceneManager.GetActiveScene().name;
T Comp<T>() where T : Component
{
    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
    {
        var found = root.GetComponentInChildren<T>(true);
        if (found) return found;
    }
    return null;
}

// --- Keys ----------------------------------------------------------------------------
var held = new HashSet<Key>();
void PushKeys() { var keys = new Key[held.Count]; held.CopyTo(keys); InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys)); }
void Hold(Key key) { held.Add(key); PushKeys(); }
void Release(Key key) { held.Remove(key); PushKeys(); }
void ReleaseAll() { held.Clear(); PushKeys(); }

// Unity normally sends the game no keys while another app is in front. During a play test it does.
// Finish() puts both settings back.
var input = InputSystem.settings;
var oldBackground = input.backgroundBehavior;
var oldEditorInput = input.editorInputBehaviorInPlayMode;
void KeysWithoutFocus()
{
    input.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
    input.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
}
void NormalKeys() { input.backgroundBehavior = oldBackground; input.editorInputBehaviorInPlayMode = oldEditorInput; }

// --- Waiting: use these with "yield return" --------------------------------------------
IEnumerator Frames(int count) { for (int i = 0; i < count; i++) yield return null; }
IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }
IEnumerator Until(System.Func<bool> done, float maxSeconds) { float end = Time.time + maxSeconds; while (!done() && Time.time < end) yield return null; }
IEnumerator Tap(Key key) { Hold(key); yield return Frames(3); Release(key); yield return Frames(3); }

//CHECKS

// --- Runs Run() one step per game frame ------------------------------------------------
var stack = new Stack<IEnumerator>();
stack.Push(Run());
int lastFrame = -1;
UnityEditor.EditorApplication.CallbackFunction tick = null;
void Finish(string how) { UnityEditor.EditorApplication.update -= tick; if (Application.isPlaying) ReleaseAll(); NormalKeys(); log.Add(how); }
tick = () =>
{
    if (!Application.isPlaying) { Finish("ENDED Play Mode stopped before the checks finished"); return; }
    if (Time.frameCount == lastFrame) return;
    lastFrame = Time.frameCount;
    try
    {
        while (stack.Count > 0)
        {
            var top = stack.Peek();
            if (!top.MoveNext()) { stack.Pop(); continue; }
            if (top.Current is IEnumerator child) { stack.Push(child); continue; }
            return;
        }
        Finish("DONE");
    }
    catch (System.Exception e) { Finish("ENDED " + e); }
};
KeysWithoutFocus();
UnityEditor.EditorApplication.update += tick;
return "started";

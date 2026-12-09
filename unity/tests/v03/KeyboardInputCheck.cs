using System;
using MEJA;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

[InitializeOnLoad]
public static class KeyboardInputCheck
{
    private const string Active = "MEJA.KeyboardInputCheck";
    private static Keyboard keyboard;
    private static Mouse mouse;
    private static KeyboardGameInput source;
    private static int step, lastFrame=-1;
    private static readonly Key[] keys = {Key.A,Key.D,Key.LeftArrow,Key.RightArrow,Key.Space,Key.F,Key.E,Key.Escape,Key.R,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4};
    static KeyboardInputCheck() { EditorApplication.update += Tick; }
    public static void Run() { SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SpringLevel.unity"); EditorApplication.isPlaying=true; }
    private static void Tick()
    {
        if (!SessionState.GetBool(Active,false) || !EditorApplication.isPlaying || UnityEngine.Object.FindAnyObjectByType<SpringPuzzleController>()?.Progress == null) return;
        if (lastFrame==Time.frameCount) return;
        lastFrame=Time.frameCount;
        try {
            if (keyboard==null) {
                Application.runInBackground=true;
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                keyboard=InputSystem.AddDevice<Keyboard>(); mouse=InputSystem.AddDevice<Mouse>(); source=new KeyboardGameInput();
            }
            keyboard.MakeCurrent();
            if (step < keys.Length*2)
            {
                if (step%2==0) InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                else InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys[step/2]));
                InputSystem.Update();
                if (step%2==1)
                {
                    bool ok = (step/2) switch {
                        0 => source.MoveAxis==-1, 1 => source.MoveAxis==1, 2 => source.MoveAxis==-1, 3 => source.MoveAxis==1,
                        4 => source.JumpPressed && source.StartPressed, 5 => source.RevealPressed, 6 => source.CollectPressed, 7 => source.PausePressed,
                        8 => source.RestartPressed, 9 => source.VoicePressed(0), 10 => source.VoicePressed(1), 11 => source.VoicePressed(2), 12 => source.VoicePressed(3), _ => false
                    };
                    if (!ok) throw new Exception("Missing input: "+keys[step/2]+" edge="+keyboard.spaceKey.wasPressedThisFrame+" isPressed="+keyboard.spaceKey.isPressed+" any="+keyboard.anyKey.wasPressedThisFrame+" current="+(Keyboard.current==keyboard));
                }
                step++; return;
            }
            if (step==keys.Length*2) { InputSystem.QueueStateEvent(keyboard,new KeyboardState()); InputSystem.Update(); step++; return; }
            mouse.MakeCurrent(); InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left)); InputSystem.Update();
            if (!source.StartPressed) throw new Exception("Mouse start missing");
            Debug.Log("MEJA_KEYBOARD_INPUT_VERIFIED A/D, arrows, space, F, E, Escape, R, 1-4, title mouse");
            SessionState.SetBool(Active,false); EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }
}

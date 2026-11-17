using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Xasu.HighLevel;
using static UnityEngine.InputSystem.InputAction;

public class PCKeybindsController : MonoBehaviour
{
    [SerializeField]
    private GameObject[] tracks;

    private Action<CallbackContext>[] pointerDownFuncs;
    private Action<CallbackContext>[] pointerUpFuncs;

    private void Start()
    {
        pointerDownFuncs = new Action<CallbackContext>[tracks.Length];
        pointerUpFuncs = new Action<CallbackContext>[tracks.Length];

        // apply bindings
        for (int i = 1; i <= 4; i++)
        {
            int num = i;
            void pointerDownAction(CallbackContext ctx) => ExecuteEvents.Execute(tracks[num - 1], new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
            void pointerUpAction(CallbackContext ctx) => ExecuteEvents.Execute(tracks[num - 1], new PointerEventData(EventSystem.current), ExecuteEvents.pointerUpHandler);
            InputSystem.actions[$"Track_{num}"].started += pointerDownAction;
            InputSystem.actions[$"Track_{num}"].canceled += pointerUpAction;
            pointerDownFuncs[num - 1] = pointerDownAction;
            pointerUpFuncs[num - 1] = pointerUpAction;

            if (SaveManager.Instance.XasuEnabled)
            {
                InputSystem.actions[$"Track_{num}"].RegisterAnalytics();
            }
        }

        if (SaveManager.Instance.XasuEnabled)
        {
            InputSystem.actions["Click"].RegisterAnalytics(statement => statement.WithPosition(Mouse.current.position.value));
        }
    }

    public void DisableKeybinds()
    {
        for (int i = 1; i <= 4; i++)
        {
            InputSystem.actions[$"Track_{i}"].Disable();
        }
    }

    public void EnableKeybinds()
    {
        for (int i = 1; i <= 4; i++)
        {
            InputSystem.actions[$"Track_{i}"].Enable();
        }
    }

    private void OnDestroy()
    {
        for (int i = 1; i <= 4; i++)
        {
            int num = i;
            InputSystem.actions[$"Track_{num}"].started -= pointerDownFuncs[num - 1];
            InputSystem.actions[$"Track_{num}"].canceled -= pointerUpFuncs[num - 1];
            if (SaveManager.Instance.XasuEnabled)
            {
                InputSystem.actions[$"Track_{num}"].UnregisterAnalytics();
            }
        }
        if (SaveManager.Instance.XasuEnabled)
        {
            InputSystem.actions["Click"].UnregisterAnalytics();
        }
    }
}

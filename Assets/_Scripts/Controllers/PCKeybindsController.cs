using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.InputSystem.InputAction;

public class PCKeybindsController : MonoBehaviour
{
    [SerializeField]
    private Button[] tracks;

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
            void pointerDownAction(CallbackContext ctx) => ExecuteEvents.Execute(tracks[num - 1].gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
            void pointerUpAction(CallbackContext ctx) => ExecuteEvents.Execute(tracks[num - 1].gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerUpHandler);
            InputSystem.actions[$"Track {num}"].started += pointerDownAction;
            InputSystem.actions[$"Track {num}"].canceled += pointerUpAction;
            pointerDownFuncs[num - 1] = pointerDownAction;
            pointerUpFuncs[num - 1] = pointerUpAction;
        }
    }

    private void OnDestroy()
    {
        for (int i = 1; i <= 4; i++)
        {
            int num = i;
            InputSystem.actions[$"Track {num}"].started -= pointerDownFuncs[num - 1];
            InputSystem.actions[$"Track {num}"].canceled -= pointerUpFuncs[num - 1];
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PCKeybindsManager : MonoBehaviour
{
    [SerializeField]
    private Button[] tracks;

    private static PCKeybindsManager _instance;
    public static PCKeybindsManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        // apply bindings
        for (int i = 1; i <= 4; i++)
        {
            int num = i;
            InputSystem.actions[$"Track {num}"].started += ctx =>
            {
                ExecuteEvents.Execute(tracks[num - 1].gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
            };
            InputSystem.actions[$"Track {num}"].canceled += ctx =>
            {
                ExecuteEvents.Execute(tracks[num - 1].gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerUpHandler);
            };
        }
    }
}

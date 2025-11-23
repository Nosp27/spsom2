using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public static Vector3 CurrentMousePosition;
    public static bool Click = false;
    public static bool ClickDown = false;
    public static bool PauseMode = false;
    public static UnityEvent OnShipEnginesToggle = new UnityEvent();
    public static Vector3 PlayerToPointerDirection => CurrentMousePosition - LevelController.playerPosition;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        CurrentMousePosition = MousePosition();
        ProcessClickInput();
        ProcessPauseInput();
        ProcessShipEnginesMode();
    }

    private Vector3 MousePosition()
    {
        Vector3 mousePos = Mouse.current.position.value;
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
            
        Plane plane = new Plane(Vector3.up, new Vector3(0, 0, 0));

        if (plane.Raycast(ray, out float dist))
        {
            return ray.GetPoint(dist);
        }
        return Vector3.zero;
    }

    private void ProcessClickInput()
    {
        ClickDown = Mouse.current.leftButton.wasPressedThisFrame;
        Click = Mouse.current.leftButton.isPressed;
    }

    private void ProcessPauseInput()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            PauseMode = !PauseMode;
        }
    }
    
    private void ProcessShipEnginesMode()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OnShipEnginesToggle.Invoke();
        }
    }
}
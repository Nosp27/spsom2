using UnityEngine;
using UnityEngine.InputSystem;

public class CursorController : MonoBehaviour
{
    public bool enableFlightActionsOnAwake = false;
    public static Vector3 CurrentMousePosition;

    private Camera mainCamera;
    private InputAction cursorAction;

    void Start()
    {
        if (enableFlightActionsOnAwake)
        {
            InputSystem.actions.FindActionMap("SpaceFlight").Enable();
        }
        mainCamera = Camera.main;
        cursorAction = InputSystem.actions.FindAction("Cursor");
    }

    void Update()
    {
        CurrentMousePosition = MousePosition();
    }

    public static Vector3 DirectionToPointer(Vector3 source)
    {
        return CurrentMousePosition - source;
    }

    private Vector3 MousePosition()
    {
        Vector3 mousePos = cursorAction.ReadValue<Vector2>();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
            
        Plane plane = new Plane(Vector3.up, new Vector3(0, 0, 0));

        if (plane.Raycast(ray, out float dist))
        {
            return ray.GetPoint(dist);
        }
        return Vector3.zero;
    }
}
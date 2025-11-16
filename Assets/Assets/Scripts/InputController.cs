using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public static Vector3 CurrentMousePosition;
    public static Vector3 PlayerToPointerDirection => CurrentMousePosition - LevelController.playerPosition;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        CurrentMousePosition = MousePosition();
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
}
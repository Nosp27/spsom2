using UnityEngine;
using UnityEngine.InputSystem;

public class DisableOnAnyKey : MonoBehaviour
{
    void Update()
    {
        if (
            Keyboard.current.anyKey.wasPressedThisFrame
            || Mouse.current.leftButton.wasPressedThisFrame
            || Mouse.current.rightButton.wasPressedThisFrame
        )
        {
            gameObject.SetActive(false);
        }
    }
}
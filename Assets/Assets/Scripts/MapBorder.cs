using System;
using UnityEngine;

public class MapBorder : MonoBehaviour
{
    static bool gameoverSent = false;
    private void Start()
    {
        gameoverSent = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!gameoverSent && other.transform.IsChildOf(LevelController.player.transform))
        {
            gameoverSent = true;
            Invoke("InvokeGameover", 0.3f);
        }
    }

    private void InvokeGameover()
    {
        LevelController.Gameover();
    }
}

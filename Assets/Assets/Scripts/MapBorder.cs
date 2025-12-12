using System;
using UnityEngine;
using UnityEngine.Splines;

public class MapBorder : MonoBehaviour
{
    static bool gameoverSent = false;
    private void Start()
    {
        gameoverSent = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!LevelController.player)
        {
            return;
        }

        SplineAnimate sa;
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

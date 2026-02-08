using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Narrative;
using UnityEngine;

public class MapBorder : MonoBehaviour
{
    [SerializeField] private PlayerTrigger inner;
    [SerializeField] private PlayerTrigger outer;
    [SerializeField] private GameObject spookers;

    static bool gameoverSent = false;

    private void Start()
    {
        gameoverSent = false;
        inner.onEnter.AddListener(InnerTriggerEnter);
        outer.onEnter.AddListener(OuterTriggerEnter);
        outer.onExit.AddListener(OuterTriggerExit);
        
        if (spookers)
        {
            spookers.GetComponent<ColorChange>().Fade(false, immideate: true);
            spookers.SetActive(false);
        }
    }

    private void InnerTriggerEnter(Collider _)
    {
        if (gameoverSent)
        {
            return;
        }
        
        if (!Player.Current)
        {
            return;
        }

        gameoverSent = true;
        Invoke("InvokeGameover", 0.3f);
    }

    private void OuterTriggerEnter(Collider _)
    {
        if (spookers)
        {
            spookers.SetActive(true);
            spookers.GetComponent<ColorChange>().Fade(true);
        }
        GameEvents.C?.APPROACH_MAP_BORDER.Invoke(Labels.Empty);
    }

    private async void OuterTriggerExit(Collider _)
    {
        if (gameoverSent)
        {
            return;
        }

        if (spookers)
        {
            await spookers.GetComponent<ColorChange>().Fade(false);
            spookers.SetActive(false);
        }
    }

    private void InvokeGameover()
    {
        Player.Current.GetComponent<Damageable>().Die();
        UIController.ShowGameoverWindow();
    }
}
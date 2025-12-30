using System.Collections.Generic;
using Assets.Scripts;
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
            spookers.GetComponent<ColorChange>().Tweak(new Color(1,1,1,0), tween: false);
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
            spookers.GetComponent<ColorChange>().Tweak(Color.white);
        }
        GameEvents.Invoke(GameEventTypes.APPROACH_MAP_BORDER, new HashSet<string>());
    }

    private async void OuterTriggerExit(Collider _)
    {
        if (gameoverSent)
        {
            return;
        }

        if (spookers)
        {
            await spookers.GetComponent<ColorChange>().Tweak(new Color(1,1,1,0));
            spookers.SetActive(false);
        }
    }

    private void InvokeGameover()
    {
        Player.Current.GetComponent<Damageable>().Die();
    }
}
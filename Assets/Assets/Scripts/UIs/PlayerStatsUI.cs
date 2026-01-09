using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Narrative;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private SwitchAnimation engineSwitch;

    [SerializeField] private Image Eye;

    private Damageable playerDamageable;
    private ShipMovement playerMovement;
    private ShipWeaponLayout playerWeapon;

    public void LinkPlayer(GameObject player)
    {
        playerDamageable = player.GetComponent<Damageable>();
        playerDamageable.onHealthChanged.AddListener(HealthChangedListener);
        HealthChangedListener(playerDamageable.currentHealth);
        playerMovement = player.GetComponent<ShipMovement>();
        playerWeapon = player.GetComponent<ShipWeaponLayout>();
        
        if (engineSwitch)
        {
            engineSwitch.Init();
            engineSwitch.Move(playerMovement.EnginesEnabled);
            playerMovement.EngineSwitched.AddListener(b => engineSwitch.Move(b));
        }
    }

    public void LinkWorldHUD(GameObject worldHUD)
    {
        Eye = worldHUD.transform.Find("Canvas/eye_image").GetComponent<Image>();
        GameEvents.C.ENEMY_START_TRACKING_PLAYER.AddListener(RenderEye);
        GameEvents.C.ENEMY_LOSES_PLAYER.AddListener(RenderEye);
        Eye.color = Eye.color.WithAlpha(0);
        RenderEye(Labels.Empty);
    }

    private void HealthChangedListener(int newHealth)
    {
        DOTween.To(
            () => healthSlider.value,
            value => healthSlider.value = value,
            1.0f * newHealth / playerDamageable.initialHealth, 
            0.2f
        );
        healthText.text = newHealth.ToString();
    }

    private void RenderEye(Labels _)
    {
        if (!Eye)
        {
            return;
        }

        Eye.DOKill(true);
        if (ShipDetector.NowTracking > 0)
        {
            Eye.DOFade(1, 0.4f);
            Eye.transform.DOShakePosition(0.7f, 0.7f);
            Eye.transform.DOShakeRotation(0.6f, 40f);
        }
        else
        {
            Eye.DOFade(0, 1f);
        }
    }

    void UpdateWeaponHeat(float heatRatio)
    {
    }
}
using Assets.Scripts;
using Assets.Scripts.Narrative;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [SerializeField] private CellSlider healthSlider;
    [SerializeField] private CellSlider overheatSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private SwitchAnimation engineSwitch;

    [SerializeField] private Image Eye;

    private Damageable playerDamageable;
    private ShipMovement playerMovement;
    private ShipWeaponLayout playerWeapon;

    public void LinkPlayer(GameObject player)
    {
        playerDamageable = player.GetComponent<Damageable>();
        healthSlider.Init();
        healthSlider.maxValue = playerDamageable.initialHealth;
        healthSlider.SetValue(playerDamageable.initialHealth);
        playerDamageable.onHealthChanged.AddListener(HealthChangedListener);
        playerMovement = player.GetComponent<ShipMovement>();
        playerWeapon = player.GetComponent<ShipWeaponLayout>();
        playerWeapon.OnHeatChanged.AddListener(HeatChangedListener);
        overheatSlider.Init();
        overheatSlider.SetValue(0);
        
        if (engineSwitch)
        {
            engineSwitch.Switch(playerMovement.EnginesEnabled);
            playerMovement.EngineSwitched.AddListener(b => engineSwitch.Switch(b));
        }
    }

    public void LinkWorldHUD(GameObject worldHUD)
    {
        Eye = worldHUD.transform.Find("Canvas/eye_image").GetComponent<Image>();
        GameEvents.C?.ENEMY_START_TRACKING_PLAYER.AddListener(RenderEye);
        GameEvents.C?.ENEMY_LOSES_PLAYER.AddListener(RenderEye);
        Eye.color = Eye.color.WithAlpha(0);
        RenderEye(Labels.Empty);
    }

    private void HealthChangedListener(int newHealth)
    {
        DOTween.To(
            () => healthSlider.CurrentValue,
            value => healthSlider.SetValue(value),
            newHealth,
            0.2f
        );
        if (healthText)
        {
            healthText.text = newHealth.ToString();
        }
    }
    
    private void HeatChangedListener(float heatRatio)
    {
        DOTween.To(
            () => overheatSlider.CurrentRatio,
            value => overheatSlider.SetValue(value),
            heatRatio,
            0.2f
        );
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
}
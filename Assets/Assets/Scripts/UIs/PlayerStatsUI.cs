using System.Collections.Generic;
using Assets.Scripts;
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

    [SerializeField] private Image Eye;

    private GameObject player;
    private Damageable playerDamageable;
    private ShipMovement playerMovement;
    private ShipWeaponLayout playerWeapon;

    async void Start()
    {
        await UniTask.WaitUntil(() => Player.Current);
        player = Player.Current;
        playerDamageable = player.GetComponent<Damageable>();
        playerDamageable.onHealthChanged.AddListener(HealthChangedListener);
        HealthChangedListener(playerDamageable.currentHealth);
        playerMovement = player.GetComponent<ShipMovement>();
        playerWeapon = player.GetComponent<ShipWeaponLayout>();
    }

    public void LinkEye(Image eye)
    {
        Eye = eye;
        GameEvents.AddListener(GameEventTypes.ENEMY_START_TRACKING_PLAYER, RenderEye);
        GameEvents.AddListener(GameEventTypes.ENEMY_LOSES_PLAYER, RenderEye);
        Eye.color = Eye.color.WithAlpha(0);
        RenderEye(null);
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

    private void RenderEye(HashSet<string> _)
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

    void Update()
    {
        
    }

    void UpdateWeaponHeat(float heatRatio)
    {
    }
}
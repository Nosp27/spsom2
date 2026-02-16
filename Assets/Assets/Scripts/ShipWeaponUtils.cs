using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts
{
    public interface IWeapon
    {
        void SetAimTarget(Vector3 target);
        void Fire();

        OverheatTracker Heat { get; }
        float Range { get; }
        int Damage { get; set; }
    }

    public class OverheatTracker
    {
        public float heatLimit = 0;
        public float heatCooldownRate;

        public bool isDummy => heatLimit == 0;
        public float heatFactor => isDummy ? 0 : currentHeat / heatLimit;
        private float currentHeat;
        public bool isOverheated { get; private set; }

        // Public events for UI
        public UnityEvent<float> OnHeatChanged = new();
        public UnityEvent<bool> OnOverheatChanged = new();

        public void DissolveTick()
        {
            if (isDummy) return;
            if (isOverheated) return;

            if (currentHeat > 0)
            {
                currentHeat -= heatCooldownRate * Time.deltaTime;
                currentHeat = Mathf.Clamp(currentHeat, 0, heatLimit);
                OnHeatChanged?.Invoke(heatFactor);
            }
        }

        public void AddHeat(int heat)
        {
            if (isDummy) return;
            currentHeat += heat;
            OnHeatChanged?.Invoke(heatFactor);

            if (currentHeat > heatLimit)
            {
                isOverheated = true;
                OnOverheatChanged?.Invoke(true);
                CoolDown();
            }
        }

        private async UniTask CoolDown()
        {
            if (isDummy) return;
            await UniTask.Delay(TimeSpan.FromSeconds(currentHeat / heatCooldownRate));

            currentHeat = 0;
            isOverheated = false;
            OnOverheatChanged?.Invoke(false);
            OnHeatChanged?.Invoke(0);
        }
    }
}
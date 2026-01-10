using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Animation
{
    internal enum AnimType
    {
        NONE,
        SLIDE_IN_FROM_LEFT_QUICK,
        SLIDE_OUT_TO_LEFT_QUICK,
        FADE_IN,
        FADE_OUT
    }
    public class UIAnimate : MonoBehaviour
    {
        [SerializeField] private AnimType startAnim = AnimType.NONE;
        [SerializeField] private AnimType endAnim = AnimType.NONE;
        [SerializeField] private float startDelay = 0f;
        [SerializeField] private float lifetime = 1f;
        [SerializeField] private float animSpeedScale = 1f;
        [SerializeField] private GameObject containerToDestroy;

        private float tweenDuration => 0.12f / animSpeedScale;
        
        async void Start()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(startDelay));
            await Anim(startAnim);
            await UniTask.Delay(TimeSpan.FromSeconds(lifetime));
            await Anim(endAnim);
            Destroy(containerToDestroy ?? gameObject);
        }

        private async UniTask Anim(AnimType at)
        {
            var rt = GetComponent<RectTransform>();
            var allRenderers = GetComponentsInChildren<Graphic>();
            var initialPos = rt.anchoredPosition;
            var outLeftPos = initialPos + Vector2.left * rt.rect.width * 2;
            switch (at)
            {
                case AnimType.NONE:
                    return;
                case AnimType.SLIDE_IN_FROM_LEFT_QUICK:
                    rt.anchoredPosition = outLeftPos;
                    await rt.DOAnchorPos(initialPos, tweenDuration).AsyncWaitForCompletion();
                    return;
                case AnimType.SLIDE_OUT_TO_LEFT_QUICK:
                    await rt.DOAnchorPos(outLeftPos, tweenDuration).AsyncWaitForCompletion();
                    return;
                case AnimType.FADE_IN:
                    var fades = allRenderers.Select(x => x.color.a).ToArray();
                    allRenderers.Select(x => x.color = x.color.WithAlpha(0)).ToArray();
                    allRenderers.Zip(fades, (g, f) => g.DOFade(f, tweenDuration)).ToArray();
                    await UniTask.Delay(TimeSpan.FromSeconds(tweenDuration));
                    return;
                case AnimType.FADE_OUT:
                    allRenderers.Select(g => g.DOFade(0, tweenDuration)).ToArray();
                    await UniTask.Delay(TimeSpan.FromSeconds(tweenDuration));
                    return;
            }
        }
    }
}

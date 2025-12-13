using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Docking : MonoBehaviour
{
    private InputAction extractAction;
    private bool playerInTrigger;
    [SerializeField] private Transform[] points;
    [SerializeField] private GameObject effect;

    private void Awake()
    {
        extractAction = InputSystem.actions.FindAction("Use");
    }

    private void OnTriggerStay(Collider other)
    {
        if (LevelController.player && other.transform.IsChildOf(LevelController.player.transform))
        {
            UIController.HighlightFKey(true);
            if (extractAction.WasPressedThisFrame())
            {
                Dock();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (LevelController.player && other.transform.IsChildOf(LevelController.player.transform))
        {
            UIController.HighlightFKey(false);   
        }
    }


    public void Dock()
    {
        UIController.HighlightFKey(false);
        FindFirstObjectByType<VisibilityField>().enabled = false;
        Destroy(effect);
        var player = LevelController.player;
        if (!player)
        {
            return;
        }

        player.GetComponent<ShipMovement>().enabled = false;
        player.GetComponentsInChildren<Collider>().Select(x => x.enabled = false).ToArray();

        var seq = DOTween.Sequence();
        foreach (var p in points)
        {
            seq.Append(player.transform.DOLookAt(p.position, 0.3f));
            seq.Append(player.transform.DOMove(p.position, 1));
        }

        seq.OnComplete(() =>
        {
            Destroy(player);
            FlyAway();
            LevelController.SuccessfulExtraction();
        });
        seq.Play();
    }

    private void FlyAway()
    {
        var ce = GetComponentInParent<CarrierExtraction>().transform;
        ce.DOMove(ce.forward * 500, 6).SetEase(Ease.InOutQuint);
    }
}
using System;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class AimTargetController : MonoBehaviour
{
    [SerializeField] private GameObject MarkObject;
    [SerializeField] private float RotationSpeed = 70;
    private static AimTargetController C;
    private Vector3 rotationAxis = Vector3.up;
    private static Hideable attachedHidable;
    public static Transform HighlightedTarget { get; private set; }
    
    private void OnDestroy()
    {
        C = null;
        attachedHidable = null;
        HighlightedTarget = null;
    }
    
    private void Awake()
    {
        C = this;
    }

    private void Start()
    {
    }

    private Transform ChooseHighlightTarget()
    {
        var cursor = CursorController.CurrentMousePosition;
        var cols = Physics.OverlapSphere(cursor, 5f, LayerMask.GetMask("Enemy"));
        var nearest = cols.OrderBy(x => Vector3.Distance(cursor, x.transform.position)).ToArray();
        foreach (var col in nearest)
        {
            var hidable = col.GetComponentInParent<Hideable>();
            if (hidable.isVisible && HighlightedTarget != hidable.transform)
            {
                return hidable.transform;
            }
        }

        return null;
    }

    private void Update()
    {
        var target = ChooseHighlightTarget();
        if (target)
        {
            Highlight(target);
        }
        var axisDrift = RotationSpeed * Time.deltaTime / 7f;
        rotationAxis = Quaternion.Euler(axisDrift * 0.75f, 0, axisDrift) * rotationAxis;
        Debug.DrawRay(MarkObject.transform.position, rotationAxis, Color.red);
        MarkObject.transform.Rotate(rotationAxis * (Time.deltaTime * RotationSpeed));
    }

    public static void Highlight(Transform t)
    {
        var mark = C.MarkObject;
        mark.transform.localScale = 10 * Vector3.one;
        mark.SetActive(true);
        mark.transform.SetParent(t);
        mark.transform.localPosition = Vector3.zero;
        mark.transform.DOScale(Vector3.one, 0.3f);
        attachedHidable = mark.GetComponentInParent<Hideable>();
        if (attachedHidable)
        {
            attachedHidable.onHide.AddListener(C.Unhighlight);
        }

        HighlightedTarget = t;
    }

    public void Unhighlight()
    {
        var mark = C.MarkObject;
        mark.transform.SetParent(transform);
        if (attachedHidable)
        {
            attachedHidable.onHide.RemoveListener(C.Unhighlight);
            attachedHidable = null;
        }

        mark.transform.localPosition = Vector3.zero;
        mark.SetActive(false);
    }
}
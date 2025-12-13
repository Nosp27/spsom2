using System;
using DG.Tweening;
using UnityEngine;

public class CarrierExtraction : MonoBehaviour
{
    public GameObject effect;
    public Waypoint triggeringWaypoint;
    public Transform arrivePoint;

    private void Start()
    {
        triggeringWaypoint.onReach.AddListener(Arrive);
    }

    public void Arrive()
    {
        print("ARRIVE");
        transform.position = arrivePoint.position - arrivePoint.forward * 100;
        transform.LookAt(arrivePoint.position);
        StartEffect();
        transform.DOMove(arrivePoint.position, 1f).SetEase(Ease.OutExpo);
    }

    void StartEffect()
    {
        if (effect)
        {
            effect.SetActive(true);
        }
    }
}

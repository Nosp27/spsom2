using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CollisionPushout : MonoBehaviour
{
    [SerializeField] private float pushback = 1000;
    [SerializeField] private float faceThreshold = 0.5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (U.FitsMask(
                other.collider.gameObject,
                LayerMask.GetMask("PlayerProjectile", "NonPlayerProjectile")))
        {
            return;
        }

        var avgNormal =
            other.contacts.Select(x => x.normal).Aggregate((x, y) => x + y).normalized;
        var forwardProjection = Mathf.Abs(Vector3.Dot(transform.forward, avgNormal));

        var sm = GetComponent<ShipMovement>();
        if (forwardProjection >= faceThreshold)
        {
            if (U.FitsMask(gameObject, LayerMask.GetMask("Player")))
            {
                GameEvents.Invoke(GameEventTypes.PLAYER_COLLISION_ENTER, GameEventLabels.CollectFrom(this));
            }
            sm.ToggleShipEngines(false);
            rb.AddForce(avgNormal.normalized * pushback);
        }
        else if (!sm.EnginesEnabled)
        {
            rb.AddForce(avgNormal.normalized * pushback / 2f);
        }
    }
}
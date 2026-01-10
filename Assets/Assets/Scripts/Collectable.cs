using Assets.Scripts.Narrative;
using UnityEngine;


[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    public string itemID;
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            GameEvents.C?.PLAYER_COLLECTS_ITEM.Invoke(new Labels{type = itemID});
            Destroy(gameObject);
        }
    }
}

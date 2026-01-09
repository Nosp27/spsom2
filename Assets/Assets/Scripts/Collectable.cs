using UnityEngine;


[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    public string itemID;
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            GameEvents.Invoke(GameEventTypes.PLAYER_COLLECTS_ITEM, new(){ itemID });
            Destroy(gameObject);
        }
    }
}

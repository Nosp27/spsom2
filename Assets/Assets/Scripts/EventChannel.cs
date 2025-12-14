using UnityEngine;
using UnityEngine.Events;


[CreateAssetMenu(menuName = "ScriptableObjects/EventChannel")]
public class EventChannel : ScriptableObject
{
    private UnityEvent Event;

    private void Awake()
    {
        Event = new UnityEvent();
    }

    public void AddListener(UnityAction call)
    {
        Event.AddListener(call);
    }
    
    public void RemoveListener(UnityAction call)
    {
        Event.RemoveListener(call);
    }

    public void Invoke()
    {
        Event.Invoke();
    }
    
    private void OnDestroy()
    {
        Event.RemoveAllListeners();
    }
}
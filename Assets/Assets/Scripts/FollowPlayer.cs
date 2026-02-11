using Assets.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Vector3 offset;

    private async void Start()
    {
        if (offset == default)
        {
            await UniTask.WaitUntil(() => Player.Current);
            offset = transform.position - Player.Position;
        }
    }

    private void Update()
    {
        if (!Player.Current)
            return;
        transform.position = Player.Position + offset;
    }
}

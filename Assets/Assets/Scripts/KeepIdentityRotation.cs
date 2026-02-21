using UnityEngine;

namespace Assets.Scripts
{
    public class KeepIdentityRotation : MonoBehaviour
    {
        private void LateUpdate()
        {
            transform.rotation = Quaternion.identity;
        }
    }
}
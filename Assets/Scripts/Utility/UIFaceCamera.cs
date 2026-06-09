using UnityEngine;

public class UIFaceCamera : MonoBehaviour
{
    private void LateUpdate()
    {
        Vector3 forward = Camera.main.transform.forward;
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}
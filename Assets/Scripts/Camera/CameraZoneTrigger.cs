
using UnityEngine;
using Unity.Cinemachine;

public class CameraZoneTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera targetCamera;
    [SerializeField] private CinemachineCamera[] otherCameras;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        foreach (CinemachineCamera cam in otherCameras)
        {
            if (cam != null)
                cam.Priority = 0;
        }

        if (targetCamera != null)
        {
            targetCamera.Priority = 10;
            Debug.Log("Active camera switched to: " + targetCamera.name);
        }
    }
}

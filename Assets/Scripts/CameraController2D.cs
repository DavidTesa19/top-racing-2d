using UnityEngine;
using Unity.Cinemachine;

public class CameraController2D : MonoBehaviour
{
    private Camera mainCamera;
    private Camera cullingCamera;
    public CinemachineCamera vcam;
    [SerializeField] private float extraFrustumCullRange = 10;

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();

        vcam = GetComponent<CinemachineCamera>();
    }

}
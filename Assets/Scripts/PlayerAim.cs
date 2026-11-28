
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform aimPivot;

    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rotationSpeed = 1080f;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        RotateTowardsMouse();
    }

    private void RotateTowardsMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {
            Vector3 direction = hit.point - aimPivot.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            aimPivot.rotation = Quaternion.RotateTowards(aimPivot.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}


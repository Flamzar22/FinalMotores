using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private StarterAssetsInputs inputs;

    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 1080f;

    private bool isAttacking;
    private Vector3 lockedAttackDirection;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (inputs == null)
            inputs = GetComponent<StarterAssetsInputs>();
    }

    private void Update()
    {
        if (isAttacking)
        {
            RotateTowards(lockedAttackDirection);
        }
        else
        {
            RotateTowardsMovement();
        }
    }

    private void RotateTowardsMovement()
    {
        if (inputs.move == Vector2.zero) { return; }           

        Vector3 inputDirection = new Vector3(inputs.move.x, 0f, inputs.move.y).normalized;

        Vector3 cameraForward = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direction = cameraForward * inputDirection.z + cameraRight * inputDirection.x;

        RotateTowards(direction);
    }

    private void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) { return; }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        aimPivot.rotation = Quaternion.RotateTowards(aimPivot.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    public void BeginAttack()
    {
        if (Mouse.current == null) { return; }           

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            lockedAttackDirection = hitPoint - aimPivot.position;
            lockedAttackDirection.y = 0f;

            if (lockedAttackDirection.sqrMagnitude > 0.001f)
            {
                lockedAttackDirection.Normalize();
                isAttacking = true;
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
    }
}

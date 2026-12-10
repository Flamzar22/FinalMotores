using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        public AudioClip[] FootstepAudioClips;
        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Header("Dash Settings")]           //Agregado por mi
        public float dashSpeed = 15f;
        public float dashDuration = 0.2f;
        public float dashCooldown = 0.8f;

        private bool isDashing;
        private float dashTimer;
        private float dashCooldownTimer;
        private Vector3 dashDirection;

        private PlayerInput _playerInput;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private GameObject _mainCamera;
        private Animator animator;
        private AudioSource audioSource;
        [SerializeField]private AudioClip dashClip;

        private void Awake()
        {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }

        private void Start()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
            _playerInput = GetComponent<PlayerInput>();
            audioSource = GetComponent<AudioSource>();
            animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            Move();

            if(_controller.velocity.sqrMagnitude > 0)
            {
                animator.SetBool("Running", true);
            }
            else
            {
                animator.SetBool("Running", false);
            }
        }

        private void Move()
        {
            Vector3 inputDirection = new Vector3(_input.move.x, 0f, _input.move.y).normalized;

            Vector3 cameraForward = _mainCamera.transform.forward;
            Vector3 cameraRight = _mainCamera.transform.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 targetDirection = cameraForward * inputDirection.z + cameraRight * inputDirection.x;

            targetDirection = Vector3.ClampMagnitude(targetDirection, 1f);

            if (dashCooldownTimer > 0f)            //Agregado por mi
            {
                dashCooldownTimer -= Time.deltaTime;
            }

            if (_input.dash)           //Agregado por mi
            {
                _input.dash = false;

                if (!isDashing && dashCooldownTimer <= 0f && targetDirection.sqrMagnitude > 0.01f)
                {
                    isDashing = true;
                    audioSource.PlayOneShot(dashClip);

                    dashTimer = dashDuration;
                    dashCooldownTimer = dashCooldown;

                    dashDirection = targetDirection.normalized;
                }
            }

            if (isDashing)           //Agregado por mi
            {
                _controller.Move(dashDirection * dashSpeed * Time.deltaTime);

                dashTimer -= Time.deltaTime;

                if (dashTimer <= 0f)
                {
                    isDashing = false;
                }
            }
            else
            {
                _controller.Move(targetDirection * (MoveSpeed * Time.deltaTime));
            }
        }
        public void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                if (FootstepAudioClips.Length > 0)
                {
                    var index = Random.Range(0, FootstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(_controller.center), FootstepAudioVolume);
                }
            }
        }
    }
}
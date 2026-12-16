using DreamsOfBlood.Core;
using DreamsOfBlood.UI;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DreamsOfBlood.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float sprintSpeed = 7.5f;
        [SerializeField] private float crouchSpeed = 2.4f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float standHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.0f;

        [Header("Look")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float lookSensitivity = 0.15f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;
        [SerializeField] private bool lockCursorOnStart = true;

        private CharacterController _controller;
        private float _verticalVelocity;
        private float _pitch;
        private float _standPivotY;
        private bool _isCrouching;
        private float _bobTimer;

        public bool IsMoving { get; private set; }
        public bool IsCrouching => _isCrouching;
        public bool IsSprinting { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            standHeight = _controller.height;
            if (cameraPivot == null)
            {
                Camera cam = GetComponentInChildren<Camera>();
                if (cam != null)
                {
                    cameraPivot = cam.transform;
                }
            }
            if (cameraPivot != null)
            {
                _standPivotY = cameraPivot.localPosition.y;
            }
        }

        private void Start()
        {
            if (lockCursorOnStart)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            SceneFlowManager flow = SceneFlowManager.Instance;
            if (Time.timeScale <= 0f || GameHUDController.HasModalOpen || (flow != null && (flow.IsPaused || flow.IsLevelsOverlayOpen)))
            {
                return;
            }

            HandleCrouch();
            HandleLook();
            HandleMove();
        }

        private void HandleCrouch()
        {
            if (WasCrouchPressed())
            {
                _isCrouching = !_isCrouching;
                _controller.height = _isCrouching ? crouchHeight : standHeight;
                if (cameraPivot != null)
                {
                    Vector3 pos = cameraPivot.localPosition;
                    pos.y = _isCrouching ? _standPivotY * 0.55f : _standPivotY;
                    cameraPivot.localPosition = pos;
                }

                if (GameStateManager.Instance != null)
                {
                    GameStateManager.Instance.IsCrouching = _isCrouching;
                }
            }
        }

        private void HandleLook()
        {
            Vector2 delta = ReadLookDelta();
            if (delta.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            transform.Rotate(Vector3.up, delta.x * lookSensitivity, Space.Self);
            if (cameraPivot != null)
            {
                _pitch = Mathf.Clamp(_pitch - delta.y * lookSensitivity, minPitch, maxPitch);
                cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void HandleMove()
        {
            Vector2 moveInput = ReadMoveInput();
            Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            float speed = _isCrouching ? crouchSpeed : (IsSprintHeld() ? sprintSpeed : walkSpeed);
            IsSprinting = !_isCrouching && IsSprintHeld();
            IsMoving = _controller.isGrounded && move.sqrMagnitude > 0.05f;

            if (cameraPivot != null)
            {
                float baseY = _isCrouching ? _standPivotY * 0.55f : _standPivotY;
                if (IsMoving)
                {
                    float bobFreq = _isCrouching ? 6f : (IsSprinting ? 13f : 9.5f);
                    float bobAmp = _isCrouching ? 0.02f : (IsSprinting ? 0.06f : 0.04f);
                    _bobTimer += Time.deltaTime * bobFreq;
                    Vector3 cp = cameraPivot.localPosition;
                    cp.y = baseY + Mathf.Sin(_bobTimer) * bobAmp;
                    cameraPivot.localPosition = cp;
                }
                else
                {
                    _bobTimer = 0f;
                    Vector3 cp = cameraPivot.localPosition;
                    cp.y = Mathf.Lerp(cp.y, baseY, Time.deltaTime * 10f);
                    cameraPivot.localPosition = cp;
                }
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = move * speed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
        }

        private static Vector2 ReadMoveInput()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;
            float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#else
            return Vector2.zero;
#endif
        }

        private static Vector2 ReadLookDelta()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxis("Mouse X") * 15f, Input.GetAxis("Mouse Y") * 15f);
#else
            return Vector2.zero;
#endif
        }

        private static bool IsSprintHeld()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.LeftShift);
#else
            return false;
#endif
        }

        private static bool WasCrouchPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && (Keyboard.current.cKey.wasPressedThisFrame || Keyboard.current.leftCtrlKey.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl);
#else
            return false;
#endif
        }
    }
}

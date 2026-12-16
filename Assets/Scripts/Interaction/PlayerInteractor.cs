using DreamsOfBlood.Core;
using DreamsOfBlood.UI;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DreamsOfBlood.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float interactDistance = 3.5f;
        [SerializeField] private LayerMask interactMask = ~0;

        public IInteractable CurrentTarget { get; private set; }
        public string CurrentPrompt => CurrentTarget != null ? CurrentTarget.InteractionPrompt : string.Empty;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Update()
        {
            SceneFlowManager flow = SceneFlowManager.Instance;
            if (Time.timeScale <= 0f || GameHUDController.HasModalOpen || (flow != null && (flow.IsPaused || flow.IsLevelsOverlayOpen)))
            {
                CurrentTarget = null;
                return;
            }

            UpdateTarget();
            if (CurrentTarget != null && WasInteractPressed())
            {
                CurrentTarget.Interact(gameObject);
            }
        }

        private void UpdateTarget()
        {
            Camera cam = playerCamera != null ? playerCamera : Camera.main;
            if (cam == null)
            {
                CurrentTarget = null;
                return;
            }

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Collide))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract(gameObject))
                {
                    CurrentTarget = interactable;
                    return;
                }
            }

            CurrentTarget = null;
        }

        private static bool WasInteractPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.E);
#else
            return false;
#endif
        }
    }
}

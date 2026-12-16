using DreamsOfBlood.Interaction;
using UnityEngine;

namespace DreamsOfBlood.World
{
    public class TeleportPoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private ZoneId targetZone = ZoneId.Mall;
        [SerializeField] private Transform customDestination;
        [SerializeField] private string prompt = "Travel";

        public string InteractionPrompt => prompt;

        public void Configure(ZoneId target, string interactionPrompt)
        {
            targetZone = target;
            prompt = interactionPrompt;
        }

        public bool CanInteract(GameObject interactor) => interactor != null;

        public void Interact(GameObject interactor)
        {
            if (interactor == null)
            {
                return;
            }

            if (customDestination != null)
            {
                ZoneRegistry.TeleportTransform(interactor.transform, customDestination.position, customDestination.rotation);
                return;
            }

            ZoneRegistry.TeleportActivePlayer(targetZone);
        }
    }
}

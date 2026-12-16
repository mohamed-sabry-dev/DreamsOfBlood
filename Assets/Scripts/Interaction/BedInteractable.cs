using DreamsOfBlood.Core;
using UnityEngine;

namespace DreamsOfBlood.Interaction
{
    public class BedInteractable : MonoBehaviour, IInteractable
    {
        public string InteractionPrompt => "Sleep (End Day & Restore Energy)";

        public bool CanInteract(GameObject interactor) => GameStateManager.Instance != null && !GameStateManager.Instance.IsGameEnded;

        public void Interact(GameObject interactor)
        {
            GameStateManager.Instance?.SleepAndAdvanceDay();
        }
    }
}

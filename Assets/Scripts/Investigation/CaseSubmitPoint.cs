using DreamsOfBlood.Interaction;
using UnityEngine;

namespace DreamsOfBlood.Investigation
{
    public class CaseSubmitPoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Submit Case Evidence";
        [SerializeField] private bool validAccusation = true;

        public string InteractionPrompt => prompt;

        public bool CanInteract(GameObject interactor) => CaseManager.Instance != null;

        public void Interact(GameObject interactor)
        {
            CaseManager.Instance?.SubmitCase(validAccusation);
        }
    }
}

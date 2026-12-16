using DreamsOfBlood.Interaction;
using DreamsOfBlood.UI;
using UnityEngine;

namespace DreamsOfBlood.Investigation
{
    public class CaseBoardInteractable : MonoBehaviour, IInteractable
    {
        public string InteractionPrompt => "Open Case Board (Link Clues & Accuse)";

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            GameHUDController.Instance?.OpenCaseBoardPanel();
        }
    }
}

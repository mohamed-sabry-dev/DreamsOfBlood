using DreamsOfBlood.Interaction;
using DreamsOfBlood.UI;
using UnityEngine;

namespace DreamsOfBlood.Mall
{
    public class MallShopInteractable : MonoBehaviour, IInteractable
    {
        public string InteractionPrompt => "Browse Mall Counter (Tools & Food)";

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            GameHUDController.Instance?.OpenMallPanel();
        }
    }
}

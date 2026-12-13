using DreamsOfBlood.Interaction;
using UnityEngine;

namespace DreamsOfBlood.Mall
{
    public class MallItemTrigger : MonoBehaviour, IInteractable
    {
        [SerializeField] private MallItemId itemId = MallItemId.Flashlight;
        [SerializeField] private string itemLabel = "Item";
        [SerializeField] private bool hideAfterPurchase = true;

        public string InteractionPrompt => $"Buy {itemLabel}";

        public bool CanInteract(GameObject interactor)
        {
            return MallPurchases.Instance != null && !MallPurchases.Instance.HasItem(itemId);
        }

        public void Interact(GameObject interactor)
        {
            if (MallPurchases.Instance == null)
            {
                return;
            }

            if (MallPurchases.Instance.Buy(itemId) && hideAfterPurchase)
            {
                gameObject.SetActive(false);
            }
        }
    }
}

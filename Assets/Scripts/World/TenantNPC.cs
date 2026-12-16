using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using DreamsOfBlood.Interaction;
using DreamsOfBlood.UI;
using UnityEngine;

namespace DreamsOfBlood.World
{
    public class TenantNPC : MonoBehaviour, IInteractable
    {
        [SerializeField] private string tenantId = "resident_3";
        [SerializeField] private string fallbackTitle = "Resident 3";
        [SerializeField] private bool alwaysPresent = true;
        [SerializeField] private TimeSlot[] presentSlots = new[] { TimeSlot.Morning, TimeSlot.Afternoon, TimeSlot.Evening };

        public string TenantId => tenantId;

        public void Configure(string id, string title)
        {
            tenantId = id;
            fallbackTitle = title;
        }

        public string InteractionPrompt
        {
            get
            {
                TenantDefinitionSO def = GameStateManager.Instance?.Database?.GetTenant(tenantId);
                string title = def != null ? def.roleTitle : fallbackTitle;
                return $"Talk to {title}";
            }
        }

        public bool CanInteract(GameObject interactor) => true;

        public bool IsPresentNow()
        {
            if (alwaysPresent || GameStateManager.Instance == null) return true;
            TimeSlot slot = GameStateManager.Instance.CurrentSlot;
            for (int i = 0; i < presentSlots.Length; i++)
            {
                if (presentSlots[i] == slot) return true;
            }
            return false;
        }

        public void Interact(GameObject interactor)
        {
            if (!IsPresentNow())
            {
                GameStateManager.Instance?.Notify("They aren't here at this time of day.");
                return;
            }

            GameHUDController.Instance?.OpenDialoguePanel(tenantId);
        }
    }
}

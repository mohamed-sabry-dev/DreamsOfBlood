using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using UnityEngine;

namespace DreamsOfBlood.Interaction
{
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string doorId = "door_flat1b";
        [SerializeField] private string doorLabel = "Victim's Flat (1B)";
        [SerializeField] private string ownerTenantId = "victim";
        [SerializeField] private int lockDifficulty = 10;
        [SerializeField] private int tenantAlertness = 3;
        [SerializeField] private bool startsLocked = true;
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 0f, 1.4f);

        private bool _isOpen;
        private Vector3 _closedPos;

        public void Configure(string id, string label, string ownerId, int diff, int alertness, bool locked, Vector3 slideOffset)
        {
            doorId = id;
            doorLabel = label;
            ownerTenantId = ownerId;
            lockDifficulty = diff;
            tenantAlertness = alertness;
            startsLocked = locked;
            openOffset = slideOffset;
            _closedPos = transform.localPosition;
            if (!startsLocked && GameStateManager.Instance != null)
            {
                GameStateManager.Instance.UnlockDoor(doorId);
            }
        }

        private void Awake()
        {
            _closedPos = transform.localPosition;
            if (!startsLocked && GameStateManager.Instance != null)
            {
                GameStateManager.Instance.UnlockDoor(doorId);
            }
        }

        private bool IsUnlocked => !startsLocked || (GameStateManager.Instance != null && GameStateManager.Instance.IsDoorUnlocked(doorId));

        public string InteractionPrompt => IsUnlocked
            ? (_isOpen ? $"Close {doorLabel}" : $"Open {doorLabel}")
            : $"Break into {doorLabel} (Diff {lockDifficulty})";

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            GameStateManager gsm = GameStateManager.Instance;
            if (gsm == null || gsm.IsGameEnded) return;

            if (IsUnlocked)
            {
                _isOpen = !_isOpen;
                transform.localPosition = _isOpen ? _closedPos + openOffset : _closedPos;
                return;
            }

            gsm.MarkInvestigated(transform.position.y >= 7.5f);
            int toolBonus = gsm.GetBreakInToolBonus();
            bool success = gsm.RollSkillCheck(SkillType.BreakIn, lockDifficulty, toolBonus, out int chance, out int roll);

            if (success)
            {
                gsm.UnlockDoor(doorId);
                _isOpen = true;
                transform.localPosition = _closedPos + openOffset;
                gsm.Notify($"Unlocked {doorLabel}! (Roll {roll} <= {chance}%)");
            }
            else
            {
                gsm.AddNoise(1);
                int alertness = tenantAlertness;
                if (gsm.Database != null)
                {
                    TenantDefinitionSO tenant = gsm.Database.GetTenant(ownerTenantId);
                    if (tenant != null) alertness = tenant.alertness;
                }

                if (gsm.CurrentNoise > alertness)
                {
                    GameBalanceConfigSO cfg = gsm.Config;
                    int susp = cfg != null ? cfg.caughtBreakInSuspicionGain : 25;
                    int trustLoss = cfg != null ? cfg.caughtBreakInTrustLoss : 2;
                    gsm.ModifySuspicion(susp);
                    gsm.ModifyTrust(ownerTenantId, -trustLoss);
                    gsm.Notify($"CAUGHT breaking into {doorLabel}! Suspicion +{susp}, Trust -{trustLoss}.");
                }
                else
                {
                    gsm.Notify($"Break-in failed (Roll {roll} > {chance}%). Noise: {gsm.CurrentNoise}/{alertness}.");
                }
            }
        }
    }
}

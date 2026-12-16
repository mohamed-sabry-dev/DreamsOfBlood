using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using UnityEngine;

namespace DreamsOfBlood.Interaction
{
    public class HidingSpot : MonoBehaviour, IInteractable
    {
        [SerializeField] private string spotName = "Closet";
        [SerializeField] private int sneakDifficulty = 10;

        private bool _isHiding;

        public string InteractionPrompt => _isHiding ? $"Leave {spotName}" : $"Hide in {spotName}";

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            GameStateManager gsm = GameStateManager.Instance;
            if (gsm == null || gsm.IsGameEnded) return;

            if (_isHiding)
            {
                _isHiding = false;
                gsm.Notify($"Stepped out of {spotName}.");
                return;
            }

            bool success = gsm.RollSkillCheck(SkillType.Sneaking, sneakDifficulty, 0, out int chance, out int roll);
            if (success)
            {
                _isHiding = true;
                gsm.ResetNoise();
                gsm.Notify($"Hidden in {spotName}. Noise reset. (Roll {roll} <= {chance}%)");
            }
            else
            {
                GameBalanceConfigSO cfg = gsm.Config;
                int susp = cfg != null ? cfg.sneakFailSuspicionGain : 10;
                int aggro = cfg != null ? cfg.sneakFailAggroGain : 10;
                gsm.ModifySuspicion(susp);
                gsm.ModifyKillerAggro(aggro);
                gsm.Notify($"Failed to hide in {spotName}! Suspicion +{susp}, Aggro +{aggro}.");
            }
        }
    }
}

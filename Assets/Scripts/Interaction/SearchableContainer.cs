using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using DreamsOfBlood.Investigation;
using UnityEngine;

namespace DreamsOfBlood.Interaction
{
    public class SearchableContainer : MonoBehaviour, IInteractable
    {
        [SerializeField] private string containerName = "Drawer";
        [SerializeField] private bool isTrashContainer;
        [SerializeField] private int searchDifficulty = 10;
        [SerializeField] private string rewardClueId;
        [SerializeField] private bool canGiveMoney = true;

        private bool _searched;

        public void Configure(string label, bool isTrash, int diff, string clueId, bool giveMoney = true)
        {
            containerName = label;
            isTrashContainer = isTrash;
            searchDifficulty = diff;
            rewardClueId = clueId;
            canGiveMoney = giveMoney;
        }

        public string InteractionPrompt => _searched
            ? $"{containerName} (Empty)"
            : (isTrashContainer ? $"Search {containerName}" : $"Search {containerName}");

        public bool CanInteract(GameObject interactor) => !_searched;

        public void Interact(GameObject interactor)
        {
            if (_searched) return;
            GameStateManager gsm = GameStateManager.Instance;
            if (gsm == null || gsm.IsGameEnded) return;

            gsm.MarkInvestigated(transform.position.y >= 7.5f);

            if (isTrashContainer)
            {
                bool success = gsm.RollSkillCheck(SkillType.SearchTrash, searchDifficulty, 0, out int chance, out int roll);
                if (!success)
                {
                    int susp = gsm.Config != null ? gsm.Config.searchTrashFailSuspicionGain : 15;
                    gsm.ModifySuspicion(susp);
                    gsm.Notify($"Spotted searching {containerName}! (Roll {roll} > {chance}%) Suspicion +{susp}.");
                    return;
                }
            }
            else
            {
                gsm.AdvanceActionSlot(false);
            }

            _searched = true;

            if (!string.IsNullOrEmpty(rewardClueId) && gsm.AddClue(rewardClueId))
            {
                CaseManager.Instance?.CollectClueById(rewardClueId);
                ClueDefinitionSO clue = gsm.Database != null ? gsm.Database.GetClue(rewardClueId) : null;
                gsm.Notify($"Found clue in {containerName}: {(clue != null ? clue.title : rewardClueId)}!");
                return;
            }

            if (canGiveMoney)
            {
                int minM = gsm.Config != null ? gsm.Config.trashMoneyMin : 5;
                int maxM = gsm.Config != null ? gsm.Config.trashMoneyMax : 15;
                int found = Random.Range(minM, maxM + 1);
                gsm.ModifyMoney(found);
                gsm.Notify($"Searched {containerName}: found ${found}.");
            }
            else
            {
                gsm.Notify($"Searched {containerName}: nothing useful inside.");
            }
        }
    }
}

using DreamsOfBlood.Interaction;
using UnityEngine;

namespace DreamsOfBlood.Investigation
{
    public enum ClueSource
    {
        VictimApartment = 0,
        KillerApartment = 1
    }

    public class ClueItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private string clueId = "clue_01";
        [SerializeField] private string clueTitle = "Evidence";
        [SerializeField] private ClueSource sourceApartment = ClueSource.VictimApartment;
        [SerializeField] private bool deactivateOnCollect = true;

        public string ClueId => clueId;
        public string ClueTitle => clueTitle;
        public ClueSource SourceApartment => sourceApartment;
        public bool IsCollected { get; private set; }

        public void Configure(string id, string title, ClueSource source)
        {
            clueId = id;
            clueTitle = title;
            sourceApartment = source;
        }

        public string InteractionPrompt => $"Inspect {clueTitle}";

        public bool CanInteract(GameObject interactor) => !IsCollected;

        public void Interact(GameObject interactor)
        {
            if (IsCollected)
            {
                return;
            }

            IsCollected = true;
            CaseManager.Instance?.CollectClue(this);

            if (deactivateOnCollect)
            {
                gameObject.SetActive(false);
            }
        }
    }
}

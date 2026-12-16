using UnityEngine;

namespace DreamsOfBlood.Data
{
    public enum ClueCategory
    {
        Evidence = 0,
        Dream = 1,
        Interrogation = 2,
        Trash = 3
    }

    [CreateAssetMenu(fileName = "ClueDefinition", menuName = "DreamsOfBlood/Clue Definition")]
    public class ClueDefinitionSO : ScriptableObject
    {
        public string clueId;
        public string title;
        [TextArea] public string description;
        public ClueCategory category;
        public string linkedSuspectId;
        public bool isTrueClue = true;
    }
}

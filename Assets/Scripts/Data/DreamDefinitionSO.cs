using UnityEngine;

namespace DreamsOfBlood.Data
{
    [CreateAssetMenu(fileName = "DreamDefinition", menuName = "DreamsOfBlood/Dream Definition")]
    public class DreamDefinitionSO : ScriptableObject
    {
        public string dreamId;
        public string title;
        [TextArea(3, 6)] public string surrealText;
        public string hintedClueId;
        public int minCluesRequired;
        public string supportsSuspectId;
        public bool castsDoubt;
    }
}

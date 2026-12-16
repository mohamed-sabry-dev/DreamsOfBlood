using UnityEngine;

namespace DreamsOfBlood.Data
{
    public enum SkillType
    {
        Sneaking = 0,
        Interrogation = 1,
        BreakIn = 2,
        Bribe = 3,
        SearchTrash = 4,
        Dreaming = 5
    }

    [CreateAssetMenu(fileName = "SkillDefinition", menuName = "DreamsOfBlood/Skill Definition")]
    public class SkillDefinitionSO : ScriptableObject
    {
        public SkillType skillType;
        public string displayName;
        [TextArea] public string description;
        public int defaultDifficulty = 10;
        public bool isPassive;
    }
}

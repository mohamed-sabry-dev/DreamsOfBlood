using UnityEngine;

namespace DreamsOfBlood.Data
{
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "DreamsOfBlood/Item Definition")]
    public class ItemDefinitionSO : ScriptableObject
    {
        public string itemId;
        public string displayName;
        [TextArea] public string description;
        public int price = 10;
        public bool soldInMall = true;
        public bool isConsumable;

        [Header("Effects")]
        public int breakInBonus;
        public int energyRestore;

        [Header("Crafting / Combination")]
        public string combinesWithItemId;
        public string combinedResultItemId;
    }
}

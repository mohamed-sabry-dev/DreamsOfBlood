using System.Collections.Generic;
using UnityEngine;

namespace DreamsOfBlood.Data
{
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "DreamsOfBlood/Game Database")]
    public class GameDatabaseSO : ScriptableObject
    {
        public GameBalanceConfigSO balanceConfig;
        public List<SkillDefinitionSO> skills = new List<SkillDefinitionSO>();
        public List<ItemDefinitionSO> items = new List<ItemDefinitionSO>();
        public List<TenantDefinitionSO> tenants = new List<TenantDefinitionSO>();
        public List<ClueDefinitionSO> clues = new List<ClueDefinitionSO>();
        public List<DreamDefinitionSO> dreams = new List<DreamDefinitionSO>();

        public SkillDefinitionSO GetSkill(SkillType type)
        {
            for (int i = 0; i < skills.Count; i++)
            {
                if (skills[i] != null && skills[i].skillType == type)
                    return skills[i];
            }
            return null;
        }

        public ItemDefinitionSO GetItem(string itemId)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null && items[i].itemId == itemId)
                    return items[i];
            }
            return null;
        }

        public TenantDefinitionSO GetTenant(string tenantId)
        {
            for (int i = 0; i < tenants.Count; i++)
            {
                if (tenants[i] != null && tenants[i].tenantId == tenantId)
                    return tenants[i];
            }
            return null;
        }

        public ClueDefinitionSO GetClue(string clueId)
        {
            for (int i = 0; i < clues.Count; i++)
            {
                if (clues[i] != null && clues[i].clueId == clueId)
                    return clues[i];
            }
            return null;
        }
    }
}

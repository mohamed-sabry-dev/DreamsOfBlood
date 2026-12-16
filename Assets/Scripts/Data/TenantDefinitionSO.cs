using DreamsOfBlood.World;
using UnityEngine;

namespace DreamsOfBlood.Data
{
    [CreateAssetMenu(fileName = "TenantDefinition", menuName = "DreamsOfBlood/Tenant Definition")]
    public class TenantDefinitionSO : ScriptableObject
    {
        public string tenantId;
        public string roleTitle;
        [TextArea] public string description;
        public ZoneId homeZone;

        [Header("Traits")]
        public int alertness = 2;
        public int interrogationDifficulty = 10;
        public bool isPolice;
        public bool isKiller;
        public bool isSuspect = true;
        public int initialTrust = 0;

        [Header("Dialogue & Secrets")]
        [TextArea] public string greetingLine;
        [TextArea] public string friendlyChatLine;
        [TextArea] public string detectiveSuccessLine;
        [TextArea] public string detectiveFailLine;
        [TextArea] public string bribeSuccessLine;
        [TextArea] public string secretRevealLine;
        public string grantedClueId;
        public string secretClueId;
    }
}

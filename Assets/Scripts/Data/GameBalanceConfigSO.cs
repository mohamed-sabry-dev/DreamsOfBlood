using UnityEngine;

namespace DreamsOfBlood.Data
{
    [CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "DreamsOfBlood/Game Balance Config")]
    public class GameBalanceConfigSO : ScriptableObject
    {
        [Header("Time & Economy")]
        public int totalDays = 7;
        public int extraDaysOnWrongAccusation = 2;
        public int startingMoney = 30;
        public int dailyIncome = 30;
        public int trashMoneyMin = 5;
        public int trashMoneyMax = 15;

        [Header("Energy")]
        public int startingEnergy = 8;
        public int maxEnergy = 10;
        public int actionEnergyCost = 1;
        public int failedCheckEnergyCost = 2;
        public int lowEnergySkillPenalty = 20;

        [Header("Suspicion (0-100)")]
        public int maxSuspicion = 100;
        public int suspicionDecayLyingLow = 10;
        public int suspicionInterrogationPenaltyThreshold = 50;
        public int suspicionInterrogationPenalty = 10;
        public int caughtBreakInSuspicionGain = 25;
        public int searchTrashFailSuspicionGain = 15;
        public int sneakFailSuspicionGain = 10;

        [Header("Killer Aggro (0-100)")]
        public int maxKillerAggro = 100;
        public int killerAggroDecayPerDayAway = 5;
        public int sneakFailAggroGain = 10;
        public int floor2InvestigateAggroGain = 5;
        public int wrongAccusationAggroGain = 30;

        [Header("Trust (-5 to +5)")]
        public int minTrust = -5;
        public int maxTrust = 5;
        public int caughtBreakInTrustLoss = 2;
        public int failedCheckTrustLoss = 1;
        public int friendlyChatTrustGain = 1;
        public int resident3LookoutTrustThreshold = 3;
        public int resident3LookoutSneakBonus = 10;

        [Header("Skills")]
        public int skillBaseChance = 40;
        public int skillPerLevelBonus = 10;
        public int skillMinChance = 5;
        public int skillMaxChance = 95;
        public int maxSkillLevel = 5;
        public int[] usesPerLevelUp = new[] { 3, 6, 10, 15 };

        [Header("Bribe Costs")]
        public int copBribeCost = 20;
        public int tenantBribeCost = 10;
        public int defaultBribeDifficulty = 10;

        [Header("Case Board & Accusation")]
        public int minCluesForTheory = 2;
        public int minCluesForStrongTheory = 3;
        public int maxWrongAccusationsBeforeLoss = 2;
        public int confrontationMinEnergy = 3;
        public int confrontationMaxAggro = 70;

        [Header("Dreams")]
        public int[] guaranteedDreamNights = new[] { 2, 4, 6 };
        [Range(0f, 1f)] public float randomDreamChance = 0.30f;

        [Header("Stealth & Noise")]
        public int crouchNoiseReduction = 1;
    }
}

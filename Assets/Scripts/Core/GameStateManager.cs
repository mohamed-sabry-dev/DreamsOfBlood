using System;
using System.Collections.Generic;
using System.IO;
using DreamsOfBlood.Data;
using DreamsOfBlood.World;
using UnityEngine;

namespace DreamsOfBlood.Core
{
    public enum TimeSlot
    {
        Morning = 0,
        Afternoon = 1,
        Evening = 2,
        Night = 3
    }

    public enum GameEndReason
    {
        None = 0,
        Won = 1,
        Arrested = 2,
        KilledOnFloor2 = 3,
        SecondWrongAccusation = 4,
        OutOfDays = 5,
        DiedInConfrontation = 6
    }

    [Serializable]
    public class SkillSaveEntry
    {
        public SkillType skill;
        public int level = 1;
        public int uses;
    }

    [Serializable]
    public class StringIntPair
    {
        public string key;
        public int value;
    }

    [Serializable]
    public class GameSaveData
    {
        public int day = 1;
        public int maxDays = 7;
        public TimeSlot slot = TimeSlot.Morning;
        public int money = 30;
        public int energy = 8;
        public int suspicion;
        public int killerAggro;
        public int wrongAccusations;
        public ZoneId currentZone = ZoneId.Mall;
        public List<SkillSaveEntry> skills = new List<SkillSaveEntry>();
        public List<StringIntPair> trust = new List<StringIntPair>();
        public List<StringIntPair> inventory = new List<StringIntPair>();
        public List<string> collectedClues = new List<string>();
        public List<string> unlockedDoors = new List<string>();
    }

    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        [SerializeField] private GameDatabaseSO database;

        private readonly Dictionary<SkillType, SkillSaveEntry> _skills = new Dictionary<SkillType, SkillSaveEntry>();
        private readonly Dictionary<string, int> _trust = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _inventory = new Dictionary<string, int>();
        private readonly HashSet<string> _collectedClues = new HashSet<string>();
        private readonly HashSet<string> _unlockedDoors = new HashSet<string>();

        public GameDatabaseSO Database => database;
        public GameBalanceConfigSO Config => database != null ? database.balanceConfig : null;

        public int CurrentDay { get; private set; } = 1;
        public int MaxDays { get; private set; } = 7;
        public TimeSlot CurrentSlot { get; private set; } = TimeSlot.Morning;
        public int Money { get; private set; } = 30;
        public int Energy { get; private set; } = 8;
        public int Suspicion { get; private set; }
        public int KillerAggro { get; private set; }
        public int CurrentNoise { get; private set; }
        public int WrongAccusations { get; private set; }
        public ZoneId CurrentZone { get; private set; } = ZoneId.Mall;
        public GameEndReason EndReason { get; private set; } = GameEndReason.None;
        public bool IsGameEnded => EndReason != GameEndReason.None;
        public static string LastEndSummary { get; private set; } = string.Empty;

        public bool VisitedFloor2Today { get; private set; }
        public bool InvestigatedToday { get; private set; }
        public bool IsCrouching { get; set; }

        public event Action OnStateChanged;
        public event Action<string> OnStatusMessage;
        public event Action<GameEndReason> OnGameEnded;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "dreamsofblood_save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (database == null)
            {
                database = Resources.Load<GameDatabaseSO>("GameDatabase");
            }

            EnsureRuntimeDatabaseEntries();
            InitializeNewGame();
        }

        private void EnsureRuntimeDatabaseEntries()
        {
            if (database == null)
            {
                database = ScriptableObject.CreateInstance<GameDatabaseSO>();
                database.balanceConfig = ScriptableObject.CreateInstance<GameBalanceConfigSO>();
            }

            AddRuntimeTenantIfMissing("resident_1", "Resident 1", ZoneId.VictimApartment, 2, 10, false, false, false,
                "\"Did you hear the hallway around midnight?\"",
                "\"I keep my deadbolt thrown these days.\"",
                "\"I saw someone in heavy boots hurry toward the stairs from 1B.\"",
                "\"Don't flash fake authority at me.\"",
                "\"Keep your $10. Boots went up toward Floor 2.\"",
                "", "clue_footsteps", "");

            AddRuntimeTenantIfMissing("resident_4", "Resident 4", ZoneId.KillerApartment, 2, 20, false, false, false,
                "\"Floor 2 gives me the creeps.\"",
                "\"Resident 2 barely talks to anyone.\"",
                "\"I spotted coveralls by the trash chute after midnight.\"",
                "\"Leave me out of this.\"",
                "\"Resident 2 kept a spare key ring in their workbench.\"",
                "", "clue_coveralls_sighting", "");

            AddRuntimeTenantIfMissing("resident_5", "Resident 5", ZoneId.PoliceStation, 2, 20, false, false, true,
                "\"I was asleep on Floor 3. Prove otherwise.\"",
                "\"Everyone in this building has a temper.\"",
                "\"Fine, I yelled at 1B last week—that doesn't make me a killer!\"",
                "\"Get out of my flat!\"",
                "\"I threw out old work gloves, nothing else.\"",
                "", "clue_argument_witness", "");

            AddRuntimeClueIfMissing("clue_footsteps", "Midnight Bootprints", "Resident 1 heard heavy boots heading up from 1B toward Floor 2.", ClueCategory.Interrogation, "resident_2", true);
            AddRuntimeClueIfMissing("clue_coveralls_sighting", "Coveralls Sighting", "Resident 4 saw someone in maintenance coveralls at the Floor 2 chute.", ClueCategory.Interrogation, "resident_2", true);
            AddRuntimeClueIfMissing("clue_spare_key_log", "Duplicate Key Ledger", "A ledger in Flat 2B notes Resident 2 copied master keys.", ClueCategory.Evidence, "resident_2", true);
            AddRuntimeClueIfMissing("clue_argument_witness", "Hallway Argument", "Resident 5 had a loud argument with 1B days ago (red herring).", ClueCategory.Interrogation, "resident_5", false);
            AddRuntimeClueIfMissing("clue_torn_gloves", "Torn Work Gloves", "Found in Flat 3B closet; paint-stained, not blood (red herring).", ClueCategory.Evidence, "resident_5", false);
            AddRuntimeClueIfMissing("clue_angry_note_3b", "Threatening Note (3B)", "Found in Flat 3B desk: 'Keep the noise down or else' (red herring).", ClueCategory.Evidence, "resident_5", false);
            AddRuntimeClueIfMissing("clue_spare_key_missing", "Missing Spare Key (3A)", "Resident 3's spare key to 1B is missing from their drawer (red herring).", ClueCategory.Evidence, "resident_3", false);
            AddRuntimeClueIfMissing("clue_late_visit_3a", "Late Night Receipt (3A)", "Receipt placing Resident 3 near Floor 1 late that night (red herring).", ClueCategory.Evidence, "resident_3", false);
        }

        private void AddRuntimeTenantIfMissing(string id, string role, ZoneId zone, int alert, int diff, bool police, bool killer, bool suspect,
            string greet, string friendly, string detOk, string detFail, string bribeOk, string secretLine, string grantedClue, string secretClue)
        {
            if (database.GetTenant(id) != null) return;
            TenantDefinitionSO t = ScriptableObject.CreateInstance<TenantDefinitionSO>();
            t.tenantId = id;
            t.roleTitle = role;
            t.homeZone = zone;
            t.alertness = alert;
            t.interrogationDifficulty = diff;
            t.isPolice = police;
            t.isKiller = killer;
            t.isSuspect = suspect;
            t.greetingLine = greet;
            t.friendlyChatLine = friendly;
            t.detectiveSuccessLine = detOk;
            t.detectiveFailLine = detFail;
            t.bribeSuccessLine = bribeOk;
            t.secretRevealLine = secretLine;
            t.grantedClueId = grantedClue;
            t.secretClueId = secretClue;
            database.tenants.Add(t);
        }

        private void AddRuntimeClueIfMissing(string id, string title, string desc, ClueCategory cat, string suspectId, bool isTrue)
        {
            if (database.GetClue(id) != null) return;
            ClueDefinitionSO c = ScriptableObject.CreateInstance<ClueDefinitionSO>();
            c.clueId = id;
            c.title = title;
            c.description = desc;
            c.category = cat;
            c.linkedSuspectId = suspectId;
            c.isTrueClue = isTrue;
            database.clues.Add(c);
        }

        public void InitializeNewGame()
        {
            GameBalanceConfigSO cfg = Config;
            CurrentDay = 1;
            MaxDays = cfg != null ? cfg.totalDays : 7;
            CurrentSlot = TimeSlot.Morning;
            Money = cfg != null ? cfg.startingMoney : 30;
            Energy = cfg != null ? cfg.startingEnergy : 8;
            Suspicion = 0;
            KillerAggro = 0;
            CurrentNoise = 0;
            WrongAccusations = 0;
            CurrentZone = ZoneId.Mall;
            EndReason = GameEndReason.None;
            VisitedFloor2Today = false;
            InvestigatedToday = false;
            IsCrouching = false;

            _skills.Clear();
            foreach (SkillType st in Enum.GetValues(typeof(SkillType)))
            {
                _skills[st] = new SkillSaveEntry { skill = st, level = 1, uses = 0 };
            }

            _trust.Clear();
            if (database != null)
            {
                for (int i = 0; i < database.tenants.Count; i++)
                {
                    TenantDefinitionSO t = database.tenants[i];
                    if (t != null && !string.IsNullOrEmpty(t.tenantId))
                    {
                        _trust[t.tenantId] = t.initialTrust;
                    }
                }
            }

            _inventory.Clear();
            _collectedClues.Clear();
            _unlockedDoors.Clear();
            OnStateChanged?.Invoke();
        }

        public void SetCurrentZone(ZoneId zone)
        {
            CurrentZone = zone;
            if (zone == ZoneId.KillerApartment)
            {
                VisitedFloor2Today = true;
                InvestigatedToday = true;
                CheckKillerFloor2Death();
            }
            OnStateChanged?.Invoke();
        }

        public void MarkInvestigated(bool onFloor2 = false)
        {
            InvestigatedToday = true;
            if (onFloor2)
            {
                VisitedFloor2Today = true;
                int gain = Config != null ? Config.floor2InvestigateAggroGain : 5;
                ModifyKillerAggro(gain);
            }
        }

        public void AdvanceActionSlot(bool failedCheck = false)
        {
            if (IsGameEnded) return;

            GameBalanceConfigSO cfg = Config;
            int energyCost = failedCheck
                ? (cfg != null ? cfg.failedCheckEnergyCost : 2)
                : (cfg != null ? cfg.actionEnergyCost : 1);

            ModifyEnergy(-energyCost);

            if (CurrentSlot < TimeSlot.Night)
            {
                CurrentSlot = (TimeSlot)((int)CurrentSlot + 1);
            }
            else
            {
                SleepAndAdvanceDay();
                return;
            }

            OnStateChanged?.Invoke();
        }

        public void SleepAndAdvanceDay()
        {
            if (IsGameEnded) return;

            GameBalanceConfigSO cfg = Config;
            int resetEnergy = cfg != null ? cfg.startingEnergy : 8;
            int dailyIncome = cfg != null ? cfg.dailyIncome : 30;
            int suspDecay = cfg != null ? cfg.suspicionDecayLyingLow : 10;
            int aggroDecay = cfg != null ? cfg.killerAggroDecayPerDayAway : 5;

            Energy = resetEnergy;
            CurrentNoise = 0;
            Money += dailyIncome;

            if (!InvestigatedToday)
            {
                Suspicion = Mathf.Max(0, Suspicion - suspDecay);
            }

            if (!VisitedFloor2Today)
            {
                KillerAggro = Mathf.Max(0, KillerAggro - aggroDecay);
            }

            CurrentDay++;
            CurrentSlot = TimeSlot.Morning;
            VisitedFloor2Today = false;
            InvestigatedToday = false;

            if (CurrentDay > MaxDays)
            {
                TriggerGameEnd(GameEndReason.OutOfDays);
                return;
            }

            SaveDayStart();
            OnStateChanged?.Invoke();
            Notify($"Day {CurrentDay} begins. +${dailyIncome}. Energy restored to {Energy}.");
        }

        public int GetSkillLevel(SkillType skill)
        {
            return _skills.TryGetValue(skill, out SkillSaveEntry entry) ? entry.level : 1;
        }

        public int GetSkillUses(SkillType skill)
        {
            return _skills.TryGetValue(skill, out SkillSaveEntry entry) ? entry.uses : 0;
        }

        public int CalculateSkillChance(SkillType skill, int difficulty, int toolBonus = 0)
        {
            GameBalanceConfigSO cfg = Config;
            int baseChance = cfg != null ? cfg.skillBaseChance : 40;
            int perLevel = cfg != null ? cfg.skillPerLevelBonus : 10;
            int minC = cfg != null ? cfg.skillMinChance : 5;
            int maxC = cfg != null ? cfg.skillMaxChance : 95;

            int level = GetSkillLevel(skill);
            int chance = baseChance + (perLevel * level) + toolBonus - difficulty;

            if (Energy <= 0)
            {
                chance -= cfg != null ? cfg.lowEnergySkillPenalty : 20;
            }

            if (skill == SkillType.Interrogation &&
                Suspicion >= (cfg != null ? cfg.suspicionInterrogationPenaltyThreshold : 50))
            {
                chance -= cfg != null ? cfg.suspicionInterrogationPenalty : 10;
            }

            if (skill == SkillType.Sneaking &&
                CurrentZone == ZoneId.KillerApartment &&
                GetTrust("resident_3") >= (cfg != null ? cfg.resident3LookoutTrustThreshold : 3))
            {
                chance += cfg != null ? cfg.resident3LookoutSneakBonus : 10;
            }

            return Mathf.Clamp(chance, minC, maxC);
        }

        public bool RollSkillCheck(SkillType skill, int difficulty, int toolBonus, out int chance, out int roll)
        {
            chance = CalculateSkillChance(skill, difficulty, toolBonus);
            roll = UnityEngine.Random.Range(1, 101);
            bool success = roll <= chance;

            RecordSkillUse(skill);
            AdvanceActionSlot(!success);
            return success;
        }

        private void RecordSkillUse(SkillType skill)
        {
            if (!_skills.TryGetValue(skill, out SkillSaveEntry entry))
            {
                entry = new SkillSaveEntry { skill = skill, level = 1, uses = 0 };
                _skills[skill] = entry;
            }

            GameBalanceConfigSO cfg = Config;
            int maxLevel = cfg != null ? cfg.maxSkillLevel : 5;
            if (entry.level >= maxLevel) return;

            entry.uses++;
            int[] thresholds = cfg != null && cfg.usesPerLevelUp != null && cfg.usesPerLevelUp.Length > 0
                ? cfg.usesPerLevelUp
                : new[] { 3, 6, 10, 15 };

            int idx = entry.level - 1;
            if (idx >= 0 && idx < thresholds.Length && entry.uses >= thresholds[idx])
            {
                entry.level++;
                entry.uses = 0;
                Notify($"{skill} leveled up to Level {entry.level}!");
            }
        }

        public void ModifyMoney(int delta)
        {
            Money = Mathf.Max(0, Money + delta);
            OnStateChanged?.Invoke();
        }

        public bool TrySpendMoney(int amount)
        {
            if (Money < amount) return false;
            Money -= amount;
            OnStateChanged?.Invoke();
            return true;
        }

        public void ModifyEnergy(int delta)
        {
            int maxE = Config != null ? Config.maxEnergy : 10;
            int prev = Energy;
            Energy = Mathf.Clamp(Energy + delta, 0, maxE);
            if (prev > 0 && Energy == 0)
            {
                Notify("Energy depleted (0/10)! All skill checks suffer -20%. Sleep in Flat 1A or eat Food.");
            }
            OnStateChanged?.Invoke();
        }

        public void ModifySuspicion(int delta)
        {
            int maxS = Config != null ? Config.maxSuspicion : 100;
            Suspicion = Mathf.Clamp(Suspicion + delta, 0, maxS);
            if (Suspicion >= maxS)
            {
                TriggerGameEnd(GameEndReason.Arrested);
                return;
            }
            OnStateChanged?.Invoke();
        }

        public void ModifyKillerAggro(int delta)
        {
            int maxA = Config != null ? Config.maxKillerAggro : 100;
            KillerAggro = Mathf.Clamp(KillerAggro + delta, 0, maxA);
            CheckKillerFloor2Death();
            OnStateChanged?.Invoke();
        }

        private void CheckKillerFloor2Death()
        {
            int maxA = Config != null ? Config.maxKillerAggro : 100;
            if (CurrentZone == ZoneId.KillerApartment && KillerAggro >= maxA)
            {
                TriggerGameEnd(GameEndReason.KilledOnFloor2);
            }
        }

        public int GetTrust(string tenantId)
        {
            return !string.IsNullOrEmpty(tenantId) && _trust.TryGetValue(tenantId, out int val) ? val : 0;
        }

        public void ModifyTrust(string tenantId, int delta)
        {
            if (string.IsNullOrEmpty(tenantId)) return;
            GameBalanceConfigSO cfg = Config;
            int minT = cfg != null ? cfg.minTrust : -5;
            int maxT = cfg != null ? cfg.maxTrust : 5;
            int next = Mathf.Clamp(GetTrust(tenantId) + delta, minT, maxT);
            _trust[tenantId] = next;
            OnStateChanged?.Invoke();
        }

        public void AddNoise(int amount)
        {
            int reduction = IsCrouching && Config != null ? Config.crouchNoiseReduction : 0;
            int actual = Mathf.Max(0, amount - reduction);
            CurrentNoise += actual;
            OnStateChanged?.Invoke();
        }

        public void ResetNoise()
        {
            CurrentNoise = 0;
            OnStateChanged?.Invoke();
        }

        public int GetItemCount(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && _inventory.TryGetValue(itemId, out int count) ? count : 0;
        }

        public void AddItem(string itemId, int count = 1)
        {
            if (string.IsNullOrEmpty(itemId) || count <= 0) return;
            _inventory[itemId] = GetItemCount(itemId) + count;
            OnStateChanged?.Invoke();
        }

        public bool RemoveItem(string itemId, int count = 1)
        {
            int cur = GetItemCount(itemId);
            if (cur < count) return false;
            int next = cur - count;
            if (next <= 0) _inventory.Remove(itemId);
            else _inventory[itemId] = next;
            OnStateChanged?.Invoke();
            return true;
        }

        public int GetBreakInToolBonus()
        {
            if (database == null) return 0;
            int bonus = 0;
            foreach (KeyValuePair<string, int> kv in _inventory)
            {
                if (kv.Value <= 0) continue;
                ItemDefinitionSO def = database.GetItem(kv.Key);
                if (def != null && def.breakInBonus > 0)
                {
                    bonus += def.breakInBonus;
                }
            }
            return bonus;
        }

        public bool TryCombineItems(string itemA, string itemB)
        {
            if (database == null) return false;
            ItemDefinitionSO defA = database.GetItem(itemA);
            ItemDefinitionSO defB = database.GetItem(itemB);
            if (defA == null || defB == null) return false;
            if (GetItemCount(itemA) <= 0 || GetItemCount(itemB) <= 0) return false;

            string resultId = null;
            if (defA.combinesWithItemId == itemB) resultId = defA.combinedResultItemId;
            else if (defB.combinesWithItemId == itemA) resultId = defB.combinedResultItemId;

            if (string.IsNullOrEmpty(resultId)) return false;

            RemoveItem(itemA, 1);
            RemoveItem(itemB, 1);
            AddItem(resultId, 1);
            ItemDefinitionSO resultDef = database.GetItem(resultId);
            Notify($"Combined into {(resultDef != null ? resultDef.displayName : resultId)}!");
            return true;
        }

        public bool UseConsumable(string itemId)
        {
            if (database == null) return false;
            ItemDefinitionSO def = database.GetItem(itemId);
            if (def == null || !def.isConsumable || !RemoveItem(itemId, 1)) return false;

            if (def.energyRestore > 0)
            {
                ModifyEnergy(def.energyRestore);
                Notify($"Used {def.displayName}: +{def.energyRestore} Energy.");
            }
            return true;
        }

        public bool HasClue(string clueId) => !string.IsNullOrEmpty(clueId) && _collectedClues.Contains(clueId);

        public IReadOnlyCollection<string> CollectedClueIds => _collectedClues;

        public bool AddClue(string clueId)
        {
            if (string.IsNullOrEmpty(clueId) || !_collectedClues.Add(clueId)) return false;
            MarkInvestigated();
            OnStateChanged?.Invoke();
            return true;
        }

        public bool IsDoorUnlocked(string doorId) => !string.IsNullOrEmpty(doorId) && _unlockedDoors.Contains(doorId);

        public void UnlockDoor(string doorId)
        {
            if (string.IsNullOrEmpty(doorId)) return;
            _unlockedDoors.Add(doorId);
            OnStateChanged?.Invoke();
        }

        public void AccuseSuspect(string suspectId)
        {
            if (IsGameEnded || database == null) return;

            TenantDefinitionSO suspect = database.GetTenant(suspectId);
            if (suspect != null && suspect.isKiller)
            {
                GameBalanceConfigSO cfg = Config;
                int minE = cfg != null ? cfg.confrontationMinEnergy : 3;
                int maxA = cfg != null ? cfg.confrontationMaxAggro : 70;
                if (Energy >= minE && KillerAggro < maxA)
                {
                    TriggerGameEnd(GameEndReason.Won);
                }
                else
                {
                    TriggerGameEnd(GameEndReason.DiedInConfrontation);
                }
                return;
            }

            WrongAccusations++;
            GameBalanceConfigSO balance = Config;
            int maxWrong = balance != null ? balance.maxWrongAccusationsBeforeLoss : 2;
            if (WrongAccusations >= maxWrong)
            {
                TriggerGameEnd(GameEndReason.SecondWrongAccusation);
                return;
            }

            int aggroGain = balance != null ? balance.wrongAccusationAggroGain : 30;
            int extraDays = balance != null ? balance.extraDaysOnWrongAccusation : 2;
            MaxDays += extraDays;
            ModifyKillerAggro(aggroGain);
            Notify($"Wrong accusation! Innocent arrested. Killer Aggro +{aggroGain}, +{extraDays} days.");
        }

        public void TriggerGameEnd(GameEndReason reason)
        {
            if (IsGameEnded) return;
            EndReason = reason;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            int score = _collectedClues.Count * 250 + (reason == GameEndReason.Won ? 500 : 0);
            PlayerPrefs.SetInt(UI.UIManager.LastScorePrefKey, score);
            PlayerPrefs.SetFloat(UI.UIManager.LastTimeSecondsPrefKey, Time.timeSinceLevelLoad);
            PlayerPrefs.Save();

            LastEndSummary = reason switch
            {
                GameEndReason.Won => $"CASE SOLVED! You exposed Resident 2 and survived (Energy {Energy}, Aggro {KillerAggro}).",
                GameEndReason.Arrested => "ARRESTED: Police Suspicion reached 100%.",
                GameEndReason.KilledOnFloor2 => "KILLED: Resident 2 caught you on Floor 2 at 100% Aggro.",
                GameEndReason.SecondWrongAccusation => "CASE CLOSED: Two wrong accusations cost you the investigation.",
                GameEndReason.OutOfDays => "TIME UP: You ran out of days before solving the murder.",
                GameEndReason.DiedInConfrontation => "KILLED IN CONFRONTATION: You exposed Resident 2, but lacked Energy >= 3 or had Aggro >= 70.",
                _ => "Investigation ended."
            };

            OnStateChanged?.Invoke();
            OnGameEnded?.Invoke(reason);

            SceneFlowManager flow = SceneFlowManager.Instance != null
                ? SceneFlowManager.Instance
                : FindFirstObjectByType<SceneFlowManager>();

            if (flow == null) return;

            if (reason == GameEndReason.Won)
            {
                flow.LoadLevelWonScene();
            }
            else
            {
                flow.LoadLevelLostScene();
            }
        }

        public void Notify(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                OnStatusMessage?.Invoke(message);
            }
        }

        public void DebugSetStats(int day, int money, int energy, int suspicion, int aggro)
        {
            CurrentDay = Mathf.Max(1, day);
            Money = Mathf.Max(0, money);
            Energy = Mathf.Clamp(energy, 0, Config != null ? Config.maxEnergy : 10);
            Suspicion = Mathf.Clamp(suspicion, 0, Config != null ? Config.maxSuspicion : 100);
            KillerAggro = Mathf.Clamp(aggro, 0, Config != null ? Config.maxKillerAggro : 100);
            OnStateChanged?.Invoke();
        }

        public void SaveDayStart()
        {
            GameSaveData data = new GameSaveData
            {
                day = CurrentDay,
                maxDays = MaxDays,
                slot = CurrentSlot,
                money = Money,
                energy = Energy,
                suspicion = Suspicion,
                killerAggro = KillerAggro,
                wrongAccusations = WrongAccusations,
                currentZone = CurrentZone,
                collectedClues = new List<string>(_collectedClues),
                unlockedDoors = new List<string>(_unlockedDoors)
            };

            foreach (SkillSaveEntry entry in _skills.Values)
            {
                data.skills.Add(new SkillSaveEntry { skill = entry.skill, level = entry.level, uses = entry.uses });
            }
            foreach (KeyValuePair<string, int> kv in _trust)
            {
                data.trust.Add(new StringIntPair { key = kv.Key, value = kv.Value });
            }
            foreach (KeyValuePair<string, int> kv in _inventory)
            {
                data.inventory.Add(new StringIntPair { key = kv.Key, value = kv.Value });
            }

            File.WriteAllText(SaveFilePath, JsonUtility.ToJson(data, true));
        }

        public bool LoadDayStart()
        {
            if (!File.Exists(SaveFilePath)) return false;
            string json = File.ReadAllText(SaveFilePath);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
            if (data == null) return false;

            CurrentDay = data.day;
            MaxDays = data.maxDays;
            CurrentSlot = data.slot;
            Money = data.money;
            Energy = data.energy;
            Suspicion = data.suspicion;
            KillerAggro = data.killerAggro;
            WrongAccusations = data.wrongAccusations;
            CurrentZone = data.currentZone;
            EndReason = GameEndReason.None;

            _skills.Clear();
            for (int i = 0; i < data.skills.Count; i++)
                _skills[data.skills[i].skill] = data.skills[i];

            _trust.Clear();
            for (int i = 0; i < data.trust.Count; i++)
                _trust[data.trust[i].key] = data.trust[i].value;

            _inventory.Clear();
            for (int i = 0; i < data.inventory.Count; i++)
                _inventory[data.inventory[i].key] = data.inventory[i].value;

            _collectedClues.Clear();
            for (int i = 0; i < data.collectedClues.Count; i++)
                _collectedClues.Add(data.collectedClues[i]);

            _unlockedDoors.Clear();
            for (int i = 0; i < data.unlockedDoors.Count; i++)
                _unlockedDoors.Add(data.unlockedDoors[i]);

            OnStateChanged?.Invoke();
            return true;
        }
    }
}

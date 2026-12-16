#if UNITY_EDITOR
using System.IO;
using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using DreamsOfBlood.Interaction;
using DreamsOfBlood.Investigation;
using DreamsOfBlood.Mall;
using DreamsOfBlood.UI;
using DreamsOfBlood.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DreamsOfBlood.EditorTools
{
    public static class DreamsOfBloodSetupTool
    {
        private const string ResourcesRoot = "Assets/Resources";
        private const string DataRoot = "Assets/Resources/Data";

        [MenuItem("Tools/DreamsOfBlood/Generate ScriptableObjects & Wire MainScene")]
        public static void GenerateAllAndWire()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying = false;
                EditorApplication.delayCall += GenerateAllAndWire;
                return;
            }

            GameDatabaseSO db = GenerateScriptableObjects();
            BuildingAndTexturesBuilder.BuildInMainScene();
            WireMainScene(db);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[DreamsOfBloodSetupTool] Generated ScriptableObjects and wired MainScene.");
        }

        public static GameDatabaseSO GenerateScriptableObjects()
        {
            EnsureFolder(ResourcesRoot);
            EnsureFolder(DataRoot);

            GameBalanceConfigSO cfg = LoadOrCreate<GameBalanceConfigSO>($"{DataRoot}/GameBalanceConfig.asset");
            GameDatabaseSO db = LoadOrCreate<GameDatabaseSO>($"{ResourcesRoot}/GameDatabase.asset");
            db.balanceConfig = cfg;
            db.skills.Clear();
            db.items.Clear();
            db.tenants.Clear();
            db.clues.Clear();
            db.dreams.Clear();

            // Skills
            db.skills.Add(CreateSkill("Skill_Sneaking", SkillType.Sneaking, "Sneaking", 10, false, "Stay unseen and use hiding spots."));
            db.skills.Add(CreateSkill("Skill_Interrogation", SkillType.Interrogation, "Interrogation", 10, false, "Question tenants and witnesses."));
            db.skills.Add(CreateSkill("Skill_BreakIn", SkillType.BreakIn, "Break In", 10, false, "Open locked flats."));
            db.skills.Add(CreateSkill("Skill_Bribe", SkillType.Bribe, "Bribe", 10, false, "Pay for information."));
            db.skills.Add(CreateSkill("Skill_SearchTrash", SkillType.SearchTrash, "Search Trash", 10, false, "Search police bins and trash chute."));
            db.skills.Add(CreateSkill("Skill_Dreaming", SkillType.Dreaming, "Dreaming", 0, true, "Passive dream insight."));

            // Items
            db.items.Add(CreateItem("pliers", "Pliers", 15, true, false, 10, 0, "wire", "rough_lockpick", "+10 Break in. Combines with Wire."));
            db.items.Add(CreateItem("wire", "Wire", 10, true, false, 10, 0, "pliers", "rough_lockpick", "+10 Break in. Combines with Pliers."));
            db.items.Add(CreateItem("rough_lockpick", "Rough Lockpick", 0, false, false, 20, 0, "", "", "+20 Break in (Pliers + Wire)."));
            db.items.Add(CreateItem("food", "Food", 5, true, true, 0, 3, "", "", "+3 Energy."));
            db.items.Add(CreateItem("drink", "Drink", 3, true, true, 0, 1, "", "", "+1 Energy."));

            // Tenants (Role-based names, no personal names)
            db.tenants.Add(CreateTenant("resident_2", "Resident 2", ZoneId.KillerApartment, 1, 30, false, true, true,
                "\"What do you want? Stay off Floor 2.\"",
                "\"I keep to myself. Mind your own business.\"",
                "\"Fine—I do maintenance on the building locks. Doesn't prove anything.\"",
                "\"You're no detective. Get out before I call the cops.\"",
                "\"Keep your cash. Just leave me alone.\"",
                "", "clue_shift_log", ""));

            db.tenants.Add(CreateTenant("resident_3", "Resident 3", ZoneId.PoliceStation, 2, 10, false, false, true,
                "\"I still can't believe what happened in 1B...\"",
                "\"Thanks for checking in. It's been hard sleeping here.\"",
                "\"We argued about money, yes, but I'd never hurt them!\"",
                "\"Stop accusing me! Leave!\"",
                "\"I don't need money, I just want the truth.\"",
                "\"Listen—Resident 2 had master lock tools for every flat. I'll watch Floor 2 for you (+10 Sneak).\"",
                "clue_debt_note", "clue_master_key_tip"));

            db.tenants.Add(CreateTenant("officer", "Officer", ZoneId.PoliceStation, 3, 20, true, false, true,
                "\"Move along, citizen. Active homicide investigation.\"",
                "\"Keep your head down and lock your door.\"",
                "\"Our log puts a maintenance worker on Floor 1 around midnight.\"",
                "\"Flashing a fake badge is a crime, pal.\"",
                "\"Alright... here's the incident log. You didn't get it from me.\"",
                "", "clue_police_log", ""));

            db.tenants.Add(CreateTenant("clerk", "Clerk", ZoneId.Mall, 2, 10, false, false, false,
                "\"Need tools or food? Cash only.\"",
                "\"I see everyone coming and going from the lobby.\"",
                "\"Resident 2 bought heavy wire here two days ago.\"",
                "\"I'm just a clerk, stop bothering me.\"",
                "\"Okay, Resident 2 was acting jittery near the chute last night.\"",
                "", "clue_wire_receipt", ""));

            // Clues (Real + Red Herrings)
            db.clues.Add(CreateClue("clue_lock_cylinder", "Scratched Lock Cylinder", "Forced with a maintenance tool, not a crowbar.", ClueCategory.Evidence, "resident_2", true));
            db.clues.Add(CreateClue("clue_blood_rag", "Bloodstained Maintenance Rag", "Found in Floor 2 trash chute; matches 1B.", ClueCategory.Trash, "resident_2", true));
            db.clues.Add(CreateClue("clue_sedative_vials", "Hidden Sedative Vials", "Stashed in Flat 2A drawer; matches victim's pharmacy.", ClueCategory.Evidence, "resident_2", true));
            db.clues.Add(CreateClue("clue_master_key_tip", "Master Key Testimony", "Resident 3 confirms Resident 2 had lock access to 1B.", ClueCategory.Interrogation, "resident_2", true));
            db.clues.Add(CreateClue("clue_police_log", "Police Incident Log", "Places maintenance on Floor 1 at midnight.", ClueCategory.Interrogation, "resident_2", true));
            db.clues.Add(CreateClue("clue_shift_log", "Falsified Shift Log", "Resident 2 erased their Floor 1 entry.", ClueCategory.Evidence, "resident_2", true));
            db.clues.Add(CreateClue("clue_wire_receipt", "Hardware Wire Receipt", "Resident 2 bought lockpick wire before the murder.", ClueCategory.Interrogation, "resident_2", true));

            // Red Herrings
            db.clues.Add(CreateClue("clue_debt_note", "Angry Debt Note", "A heated note about unpaid money (points to Resident 3).", ClueCategory.Evidence, "resident_3", false));
            db.clues.Add(CreateClue("clue_cash_envelope", "Unmarked Cash Envelope", "Found in police trash; suggests Officer took hush money.", ClueCategory.Trash, "officer", false));

            // Dreams
            db.dreams.Add(CreateDream("dream_1", "Rust & Keys", "A brass key turns in the dark. Red drips onto concrete behind a numbered door.", "clue_lock_cylinder", 0, "resident_2", false));
            db.dreams.Add(CreateDream("dream_2", "The Chute", "Something heavy falls down the metal shaft. Coveralls vanish into fluorescent hum.", "clue_blood_rag", 1, "resident_2", false));
            db.dreams.Add(CreateDream("dream_3", "Glass Vials", "Pharmacy bells ring underwater while labels peel off empty sedative bottles.", "clue_sedative_vials", 2, "resident_2", false));
            db.dreams.Add(CreateDream("dream_4", "Doubt", "An envelope of cash burns in a trash bin—was it a bribe, or a distraction?", "clue_cash_envelope", 1, "officer", true));

            EditorUtility.SetDirty(db);
            EditorUtility.SetDirty(cfg);
            return db;
        }

        private static void WireMainScene(GameDatabaseSO db)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainScene.unity", OpenSceneMode.Single);

            GameStateManager gsm = Object.FindFirstObjectByType<GameStateManager>();
            if (gsm == null)
            {
                GameObject go = new GameObject("GameStateManager");
                gsm = go.AddComponent<GameStateManager>();
            }
            SerializedObject gsmSo = new SerializedObject(gsm);
            gsmSo.FindProperty("database").objectReferenceValue = db;
            gsmSo.ApplyModifiedPropertiesWithoutUndo();

            if (Object.FindFirstObjectByType<GameHUDController>() == null)
            {
                GameObject hud = new GameObject("GameHUDController");
                hud.AddComponent<GameHUDController>();
            }

            // Ensure core interactables exist in MainScene if not already placed
            EnsureInteractable<BedInteractable>("Bed_Flat1A", new Vector3(0f, 0.5f, 3f), new Vector3(1.4f, 0.6f, 2f), new Color(0.25f, 0.3f, 0.45f));
            EnsureInteractable<CaseBoardInteractable>("CaseBoard_Flat1A", new Vector3(2f, 1.3f, 3f), new Vector3(1.2f, 1.0f, 0.15f), new Color(0.45f, 0.25f, 0.15f));
            EnsureInteractable<MallShopInteractable>("MallCounter_Floor0", new Vector3(6f, 1.0f, 0f), new Vector3(2.0f, 1.0f, 1.0f), new Color(0.2f, 0.45f, 0.35f));
            EnsureInteractable<HidingSpot>("HidingSpot_Floor2", new Vector3(-3f, 1.0f, 12f), new Vector3(1.0f, 2.0f, 1.0f), new Color(0.2f, 0.2f, 0.25f));

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        private static void EnsureInteractable<T>(string name, Vector3 pos, Vector3 scale, Color color) where T : Component
        {
            if (Object.FindFirstObjectByType<T>() != null) return;
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = pos;
            cube.transform.localScale = scale;
            Renderer r = cube.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial.color = color;
            cube.AddComponent<T>();
        }

        private static SkillDefinitionSO CreateSkill(string fileName, SkillType type, string display, int diff, bool passive, string desc)
        {
            SkillDefinitionSO so = LoadOrCreate<SkillDefinitionSO>($"{DataRoot}/{fileName}.asset");
            so.skillType = type;
            so.displayName = display;
            so.defaultDifficulty = diff;
            so.isPassive = passive;
            so.description = desc;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static ItemDefinitionSO CreateItem(string id, string display, int price, bool sold, bool consumable, int breakIn, int energy, string combines, string result, string desc)
        {
            ItemDefinitionSO so = LoadOrCreate<ItemDefinitionSO>($"{DataRoot}/Item_{id}.asset");
            so.itemId = id;
            so.displayName = display;
            so.price = price;
            so.soldInMall = sold;
            so.isConsumable = consumable;
            so.breakInBonus = breakIn;
            so.energyRestore = energy;
            so.combinesWithItemId = combines;
            so.combinedResultItemId = result;
            so.description = desc;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static TenantDefinitionSO CreateTenant(string id, string role, ZoneId zone, int alert, int diff, bool police, bool killer, bool suspect,
            string greet, string friendly, string detOk, string detFail, string bribeOk, string secretLine, string grantedClue, string secretClue)
        {
            TenantDefinitionSO so = LoadOrCreate<TenantDefinitionSO>($"{DataRoot}/Tenant_{id}.asset");
            so.tenantId = id;
            so.roleTitle = role;
            so.homeZone = zone;
            so.alertness = alert;
            so.interrogationDifficulty = diff;
            so.isPolice = police;
            so.isKiller = killer;
            so.isSuspect = suspect;
            so.greetingLine = greet;
            so.friendlyChatLine = friendly;
            so.detectiveSuccessLine = detOk;
            so.detectiveFailLine = detFail;
            so.bribeSuccessLine = bribeOk;
            so.secretRevealLine = secretLine;
            so.grantedClueId = grantedClue;
            so.secretClueId = secretClue;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static ClueDefinitionSO CreateClue(string id, string title, string desc, ClueCategory cat, string suspectId, bool isTrue)
        {
            ClueDefinitionSO so = LoadOrCreate<ClueDefinitionSO>($"{DataRoot}/Clue_{id}.asset");
            so.clueId = id;
            so.title = title;
            so.description = desc;
            so.category = cat;
            so.linkedSuspectId = suspectId;
            so.isTrueClue = isTrue;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static DreamDefinitionSO CreateDream(string id, string title, string text, string hintClue, int minClues, string suspectId, bool castsDoubt)
        {
            DreamDefinitionSO so = LoadOrCreate<DreamDefinitionSO>($"{DataRoot}/Dream_{id}.asset");
            so.dreamId = id;
            so.title = title;
            so.surrealText = text;
            so.hintedClueId = hintClue;
            so.minCluesRequired = minClues;
            so.supportsSuspectId = suspectId;
            so.castsDoubt = castsDoubt;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(folderName))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }
    }
}
#endif

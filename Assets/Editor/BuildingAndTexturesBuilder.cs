#if UNITY_EDITOR
using System.IO;
using DreamsOfBlood.Core;
using DreamsOfBlood.Interaction;
using DreamsOfBlood.Investigation;
using DreamsOfBlood.Mall;
using DreamsOfBlood.Player;
using DreamsOfBlood.UI;
using DreamsOfBlood.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DreamsOfBlood.EditorTools
{
    [InitializeOnLoad]
    public static class BuildingAndTexturesBuilder
    {
        private const string TexDir = "Assets/Textures";
        private const string MatDir = "Assets/Materials";
        private const string BuildingRootName = "Block9C_Building";

        static BuildingAndTexturesBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                    EditorSceneManager.GetActiveScene().name == "MainScene" &&
                    GameObject.Find("SW_Ramp_F0_to_F1") == null)
                {
                    BuildInMainScene();
                }
            };
        }

        private const float FloorHeight = 4.0f;
        private const float CorridorMinX = -14.0f;
        private const float CorridorMaxX = 18.0f;
        private const float CorridorHalfZ = 1.5f; // Z: -1.5 .. +1.5 (3m wide, 32m long)
        private const float WingDepth = 5.0f;     // South: -6.5..-1.5, North: +1.5..+6.5

        [MenuItem("Tools/DreamsOfBlood/Build Coherent 3D Building & Textures")]
        public static void BuildInMainScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying = false;
                EditorApplication.delayCall += BuildInMainScene;
                return;
            }

            EnsureDir(TexDir);
            EnsureDir(MatDir);

            // Procedural textures & URP Lit materials
            Material wallMat = CreateTexturedMaterial("Mat_ConcreteWall", GenerateNoiseTexture("Tex_ConcreteWall", new Color(0.30f, 0.31f, 0.32f), 0.08f, true));
            Material corridorWallMat = CreateTexturedMaterial("Mat_CorridorWall", GenerateNoiseTexture("Tex_CorridorWall", new Color(0.26f, 0.27f, 0.25f), 0.06f, false));
            Material corridorFloorMat = CreateTexturedMaterial("Mat_CorridorFloor", GenerateTileTexture("Tex_CorridorFloor", new Color(0.20f, 0.20f, 0.22f), new Color(0.14f, 0.14f, 0.16f), 6));
            Material runnerCarpetMat = CreateTexturedMaterial("Mat_RunnerCarpet", GenerateNoiseTexture("Tex_RunnerCarpet", new Color(0.28f, 0.12f, 0.12f), 0.05f, false));
            Material woodMat = CreateTexturedMaterial("Mat_DarkWood", GenerateWoodTexture("Tex_DarkWood", new Color(0.30f, 0.19f, 0.12f), new Color(0.18f, 0.11f, 0.07f)));
            Material metalMat = CreateTexturedMaterial("Mat_RustedMetal", GenerateNoiseTexture("Tex_RustedMetal", new Color(0.25f, 0.26f, 0.28f), 0.10f, false), 0.65f, 0.35f);
            Material policeTileMat = CreateTexturedMaterial("Mat_PoliceTile", GenerateTileTexture("Tex_PoliceTile", new Color(0.23f, 0.27f, 0.33f), new Color(0.16f, 0.19f, 0.24f), 6));
            Material mallTileMat = CreateTexturedMaterial("Mat_MallTile", GenerateTileTexture("Tex_MallTile", new Color(0.36f, 0.35f, 0.30f), new Color(0.26f, 0.25f, 0.21f), 8));
            Material carpetMat = CreateTexturedMaterial("Mat_WornCarpet", GenerateNoiseTexture("Tex_WornCarpet", new Color(0.25f, 0.19f, 0.18f), 0.06f, false));
            Material glassMat = CreateTexturedMaterial("Mat_DarkWindow", GenerateNoiseTexture("Tex_DarkWindow", new Color(0.05f, 0.08f, 0.12f), 0.03f, false), 0.1f, 0.85f);
            Material asphaltMat = CreateTexturedMaterial("Mat_Asphalt", GenerateNoiseTexture("Tex_Asphalt", new Color(0.09f, 0.09f, 0.10f), 0.04f, false));
            Material lightStripMat = CreateEmissiveMaterial("Mat_FluorescentStrip", new Color(0.85f, 0.90f, 0.82f));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene("Assets/Scenes/MainScene.unity", OpenSceneMode.Single);

            GameObject oldRoot = GameObject.Find(BuildingRootName);
            if (oldRoot != null) Object.DestroyImmediate(oldRoot);

            GameObject root = new GameObject(BuildingRootName);
            DeactivateLegacyGeometry(root);

            // Moody dark atmosphere
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.12f, 0.13f, 0.16f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.04f, 0.05f, 0.06f);
            RenderSettings.fogDensity = 0.025f;

            // Outside dark street & distant streetlamps (visible through windows)
            BuildExteriorStreet(root.transform, asphaltMat, metalMat);

            // Stairwell on West side (X: -18..-14)
            BuildStairwell(root.transform, wallMat, metalMat, lightStripMat);

            // 4 Floors with long central corridors
            BuildFloor0(root.transform, wallMat, corridorWallMat, corridorFloorMat, policeTileMat, mallTileMat, woodMat, metalMat, lightStripMat);
            BuildFloor1(root.transform, wallMat, corridorWallMat, corridorFloorMat, runnerCarpetMat, carpetMat, woodMat, metalMat, glassMat, lightStripMat);
            BuildFloor2(root.transform, wallMat, corridorWallMat, corridorFloorMat, runnerCarpetMat, carpetMat, woodMat, metalMat, lightStripMat);
            BuildFloor3(root.transform, wallMat, corridorWallMat, corridorFloorMat, runnerCarpetMat, carpetMat, woodMat, metalMat, glassMat, lightStripMat);

            WirePlayerAndZones(root.transform);

            if (Object.FindFirstObjectByType<GameStateManager>() == null)
            {
                new GameObject("GameStateManager").AddComponent<GameStateManager>();
            }
            if (Object.FindFirstObjectByType<GameHUDController>() == null)
            {
                new GameObject("GameHUDController").AddComponent<GameHUDController>();
            }

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[BuildingAndTexturesBuilder] Built coherent Block 9-C apartment building with long corridors and textures.");
        }

        private static void BuildExteriorStreet(Transform parent, Material asphalt, Material metal)
        {
            Transform ext = new GameObject("Exterior_Street").transform;
            ext.SetParent(parent);

            CreateBox("Street_Ground", ext, new Vector3(0f, -0.25f, -16f), new Vector3(50f, 0.2f, 20f), asphalt);
            CreateBox("StreetLamp_1", ext, new Vector3(-8f, 3.0f, -12f), new Vector3(0.2f, 6.0f, 0.2f), metal);
            CreateRoomLight("StreetLamp_Light1", ext, new Vector3(-8f, 5.5f, -11.5f), new Color(0.95f, 0.72f, 0.40f), 18f, 15f);
            CreateBox("StreetLamp_2", ext, new Vector3(8f, 3.0f, -12f), new Vector3(0.2f, 6.0f, 0.2f), metal);
            CreateRoomLight("StreetLamp_Light2", ext, new Vector3(8f, 5.5f, -11.5f), new Color(0.95f, 0.72f, 0.40f), 18f, 15f);
        }

        private static void BuildStairwell(Transform parent, Material wall, Material metal, Material strip)
        {
            Transform sw = new GameObject("Stairwell_West").transform;
            sw.SetParent(parent);

            // Outer stairwell shell (X: -18..-14, Z: -6.5..+6.5, height 0..16)
            CreateBox("SW_WestWall", sw, new Vector3(-18.1f, 8f, 0f), new Vector3(0.25f, 16.4f, 13.2f), wall);
            CreateBox("SW_NorthWall", sw, new Vector3(-16f, 8f, 6.6f), new Vector3(4.2f, 16.4f, 0.25f), wall);
            CreateBox("SW_SouthWall", sw, new Vector3(-16f, 8f, -6.6f), new Vector3(4.2f, 16.4f, 0.25f), wall);
            CreateBox("SW_BaseSlab", sw, new Vector3(-16f, -0.1f, 0f), new Vector3(4.2f, 0.2f, 13.2f), metal);
            CreateBox("SW_RoofSlab", sw, new Vector3(-16f, 16.1f, 0f), new Vector3(4.2f, 0.2f, 13.2f), wall);
            CreateBox("SW_EastWall_S", sw, new Vector3(-14.0f, 8f, -4.0f), new Vector3(0.25f, 16.4f, 5.0f), wall);
            CreateBox("SW_EastWall_N", sw, new Vector3(-14.0f, 8f, 4.0f), new Vector3(0.25f, 16.4f, 5.0f), wall);

            for (int f = 0; f < 3; f++)
            {
                float y0 = f * FloorHeight;
                float y1 = (f + 1) * FloorHeight;

                // Walkable ramp on west half (X: -17.6..-15.8), rising from Z=+1.5 (y0) to Z=-4.0 (y1)
                GameObject ramp = CreateBox($"SW_Ramp_F{f}_to_F{f + 1}", sw, new Vector3(-16.7f, y0 + 1.9f, -1.25f), new Vector3(1.8f, 0.22f, 6.85f), metal);
                ramp.transform.rotation = Quaternion.Euler(36.03f, 0f, 0f);

                // Top landing at y1 (Z: -6.5..-4.0, X: -18..-14)
                CreateBox($"SW_LandingTop_F{f + 1}", sw, new Vector3(-16.0f, y1 - 0.1f, -5.25f), new Vector3(4.0f, 0.2f, 2.5f), metal);

                // East walkway at y1 (Z: -4.0..+6.5, X: -15.6..-14.0) connecting landing to corridor & next ramp
                CreateBox($"SW_WalkwayEast_F{f + 1}", sw, new Vector3(-14.8f, y1 - 0.1f, 1.25f), new Vector3(1.6f, 0.2f, 10.5f), metal);

                // North landing at y1 (Z: +1.5..+6.5, X: -18..-15.6) to step onto next ramp
                CreateBox($"SW_LandingNorth_F{f + 1}", sw, new Vector3(-16.8f, y1 - 0.1f, 4.0f), new Vector3(2.4f, 0.2f, 5.0f), metal);

                // Stairwell light
                CreateBox($"SW_Strip_{f}", sw, new Vector3(-16f, y1 - 0.25f, 0f), new Vector3(0.4f, 0.08f, 1.4f), strip);
                CreateRoomLight($"SW_Light_{f}", sw, new Vector3(-16f, y1 - 0.6f, 0f), new Color(0.75f, 0.80f, 0.75f), 10f, 8f);
            }
        }

        private static void BuildCorridorShell(Transform parent, string tag, float y, Material wall, Material corrWall, Material corrFloor, Material runner, Material strip, Color lightColor, float lightIntensity)
        {
            float len = CorridorMaxX - CorridorMinX; // 32m
            float midX = (CorridorMinX + CorridorMaxX) * 0.5f; // +2.0

            // Corridor floor + optional carpet runner
            CreateBox($"{tag}_CorrFloor", parent, new Vector3(midX, y - 0.1f, 0f), new Vector3(len, 0.2f, CorridorHalfZ * 2f), corrFloor);
            if (runner != null)
            {
                CreateBox($"{tag}_Runner", parent, new Vector3(midX, y + 0.01f, 0f), new Vector3(len - 1f, 0.02f, 1.4f), runner);
            }

            // East end wall of corridor
            CreateBox($"{tag}_EastEndWall", parent, new Vector3(CorridorMaxX, y + 2f, 0f), new Vector3(0.25f, FloorHeight, 13.2f), wall);

            // Overhead ceiling lights spaced along the long corridor
            for (float lx = -10f; lx <= 14f; lx += 8f)
            {
                CreateBox($"{tag}_Strip_{lx}", parent, new Vector3(lx, y + 3.78f, 0f), new Vector3(1.6f, 0.06f, 0.35f), strip);
                CreateRoomLight($"{tag}_CorrLight_{lx}", parent, new Vector3(lx, y + 3.4f, 0f), lightColor, 11f, lightIntensity);
            }
        }

        private static void BuildFloor0(Transform parent, Material wall, Material corrWall, Material corrFloor, Material policeFloor, Material mallFloor, Material wood, Material metal, Material strip)
        {
            Transform f0 = new GameObject("Floor0_Lobby_Police_Mall").transform;
            f0.SetParent(parent);
            float y = 0f;

            BuildCorridorShell(f0, "F0", y, wall, corrWall, corrFloor, null, strip, new Color(0.82f, 0.86f, 0.90f), 10f);

            // North Wall along Z=+1.5 with doorway to Police Station at X=-8
            CreateCorridorWallWithDoor("F0_NorthWall", f0, y, CorridorHalfZ, -8f, corrWall);
            // South Wall along Z=-1.5 with doorway to Mall at X=+6
            CreateCorridorWallWithDoor("F0_SouthWall", f0, y, -CorridorHalfZ, 6f, corrWall);

            // --- Police Station (North, X: -14..+2, Z: +1.5..+6.5) ---
            CreateRoomBox("PoliceStation", f0, -14f, 2f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, policeFloor, false);
            CreateBox("Police_Desk", f0, new Vector3(-8f, y + 0.5f, 4.3f), new Vector3(3.6f, 1.0f, 1.0f), wood);
            CreateNPC("NPC_Officer", f0, new Vector3(-8f, y + 1.0f, 5.4f), "officer", "Officer", new Color(0.15f, 0.25f, 0.48f));
            CreateContainer("PoliceTrashBins", f0, new Vector3(-1.5f, y + 0.5f, 5.6f), new Vector3(1.4f, 1.0f, 0.9f), metal, "Police Trash Bins", true, 10, "clue_cash_envelope");
            CreateRoomLight("Light_Police", f0, new Vector3(-6f, y + 3.4f, 4.0f), new Color(0.65f, 0.80f, 1.0f), 14f, 12f);

            // --- Corner Mall (South, X: 0..+18, Z: -6.5..-1.5) ---
            CreateRoomBox("CornerMall", f0, 0f, 18f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, mallFloor, false);
            GameObject counter = CreateBox("MallCounter", f0, new Vector3(6f, y + 0.5f, -4.2f), new Vector3(3.6f, 1.0f, 1.0f), wood);
            counter.AddComponent<MallShopInteractable>();
            CreateNPC("NPC_Clerk", f0, new Vector3(6f, y + 1.0f, -5.3f), "clerk", "Clerk", new Color(0.25f, 0.42f, 0.28f));
            CreateBox("MallShelf_A", f0, new Vector3(12f, y + 1.1f, -4.0f), new Vector3(0.8f, 2.2f, 3.2f), metal);
            CreateBox("MallShelf_B", f0, new Vector3(15f, y + 1.1f, -4.0f), new Vector3(0.8f, 2.2f, 3.2f), metal);
            CreateRoomLight("Light_Mall", f0, new Vector3(9f, y + 3.4f, -4.0f), new Color(0.95f, 0.92f, 0.70f), 14f, 12f);

            CreateElevatorButton("Elevator_F0", f0, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.VictimApartment, "Elevator: Go to Floor 1");
        }

        private static void BuildFloor1(Transform parent, Material wall, Material corrWall, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material glass, Material strip)
        {
            Transform f1 = new GameObject("Floor1_PlayerAndVictim").transform;
            f1.SetParent(parent);
            float y = 4f;

            BuildCorridorShell(f1, "F1", y, wall, corrWall, corrFloor, runner, strip, new Color(0.85f, 0.78f, 0.62f), 8f);

            // South Wall along Z=-1.5 with doorway to Flat 1A at X=-7
            CreateCorridorWallWithDoor("F1_SouthWall", f1, y, -CorridorHalfZ, -7f, corrWall);
            // North Wall along Z=+1.5 with doorway to Victim's Flat 1B at X=+8
            CreateCorridorWallWithDoor("F1_NorthWall", f1, y, CorridorHalfZ, 8f, corrWall);

            // --- Player's Flat 1A (South, X: -12..-2, Z: -6.5..-1.5) ---
            CreateRoomBox("Flat1A", f1, -12f, -2f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, true);
            CreateLockedDoor("Door_Flat1A", f1, new Vector3(-7f, y + 1.15f, -CorridorHalfZ), wood, "door_flat1a", "Flat 1A (Your Flat)", "player", 0, 0, false);
            GameObject bed = CreateBox("Bed_Flat1A", f1, new Vector3(-10.5f, y + 0.35f, -5.0f), new Vector3(1.5f, 0.7f, 2.2f), wood);
            bed.AddComponent<BedInteractable>();
            GameObject board = CreateBox("CaseBoard_Flat1A", f1, new Vector3(-4.2f, y + 1.5f, -1.7f), new Vector3(1.8f, 1.1f, 0.15f), wood);
            board.AddComponent<CaseBoardInteractable>();
            CreateBox("Desk_Flat1A", f1, new Vector3(-4.2f, y + 0.45f, -5.6f), new Vector3(1.8f, 0.9f, 0.9f), wood);
            CreateBox("Window_Flat1A", f1, new Vector3(-7.0f, y + 1.7f, -6.35f), new Vector3(2.4f, 1.4f, 0.1f), glass);
            CreateRoomLight("Light_Flat1A", f1, new Vector3(-7.0f, y + 3.4f, -4.0f), new Color(0.90f, 0.78f, 0.60f), 11f, 10f);

            // --- Victim's Flat 1B (North, X: +4..+14, Z: +1.5..+6.5) ---
            CreateRoomBox("Flat1B", f1, 4f, 14f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, carpet, false);
            CreateLockedDoor("Door_Flat1B", f1, new Vector3(8f, y + 1.15f, CorridorHalfZ), wood, "door_flat1b", "Victim's Flat (1B)", "victim", 10, 3, true);
            CreateClueObj("Clue_LockCylinder", f1, new Vector3(8.5f, y + 0.9f, 2.3f), metal, "clue_lock_cylinder", "Scratched Lock Cylinder", ClueSource.VictimApartment);
            CreateContainer("Drawer_Flat1B", f1, new Vector3(12.5f, y + 0.5f, 5.5f), new Vector3(1.4f, 1.0f, 0.8f), wood, "Victim's Desk Drawer", false, 10, "clue_debt_note");
            CreateBox("Bed_Flat1B", f1, new Vector3(5.5f, y + 0.35f, 5.0f), new Vector3(1.5f, 0.7f, 2.2f), wood);
            CreateRoomLight("Light_Flat1B", f1, new Vector3(9f, y + 3.4f, 4.0f), new Color(0.58f, 0.75f, 0.88f), 11f, 10f);

            CreateElevatorButton("Elevator_F1", f1, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.KillerApartment, "Elevator: Go to Floor 2");
        }

        private static void BuildFloor2(Transform parent, Material wall, Material corrWall, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material strip)
        {
            Transform f2 = new GameObject("Floor2_KillerAndChute").transform;
            f2.SetParent(parent);
            float y = 8f;

            BuildCorridorShell(f2, "F2", y, wall, corrWall, corrFloor, runner, strip, new Color(0.85f, 0.50f, 0.40f), 7f);

            // South Wall along Z=-1.5 with doorway to Utility/Chute at X=-9
            CreateCorridorWallWithDoor("F2_SouthWall", f2, y, -CorridorHalfZ, -9f, corrWall);
            // North Wall along Z=+1.5 with doorway to Killer's Flat 2A at X=+8
            CreateCorridorWallWithDoor("F2_NorthWall", f2, y, CorridorHalfZ, 8f, corrWall);

            // --- Utility & Trash Chute Alcove (South, X: -13..-5, Z: -6.5..-1.5) ---
            CreateRoomBox("Utility_F2", f2, -13f, -5f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, corrFloor, false);
            CreateContainer("TrashChute_F2", f2, new Vector3(-6.2f, y + 0.9f, -5.5f), new Vector3(1.2f, 1.8f, 0.9f), metal, "Trash Chute", true, 10, "clue_blood_rag");
            GameObject closet = CreateBox("HidingCloset_F2", f2, new Vector3(-11.5f, y + 1.1f, -5.5f), new Vector3(1.2f, 2.2f, 1.2f), wood);
            closet.AddComponent<HidingSpot>();
            CreateRoomLight("Light_Utility_F2", f2, new Vector3(-9f, y + 3.4f, -4.0f), new Color(0.80f, 0.55f, 0.45f), 10f, 9f);

            // --- Killer's Flat 2A (North, X: +4..+14, Z: +1.5..+6.5) ---
            CreateRoomBox("Flat2A", f2, 4f, 14f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, carpet, false);
            CreateLockedDoor("Door_Flat2A", f2, new Vector3(8f, y + 1.15f, CorridorHalfZ), metal, "door_flat2a", "Resident 2's Flat (2A)", "resident_2", 30, 1, true);
            CreateNPC("NPC_Resident2", f2, new Vector3(9.5f, y + 1.0f, 4.5f), "resident_2", "Resident 2", new Color(0.48f, 0.12f, 0.12f));
            CreateContainer("Drawer_Flat2A", f2, new Vector3(12.5f, y + 0.5f, 5.5f), new Vector3(1.4f, 1.0f, 0.8f), wood, "Locked Cabinet (2A)", false, 10, "clue_sedative_vials");
            CreateBox("Workbench_2A", f2, new Vector3(5.5f, y + 0.5f, 5.5f), new Vector3(2.0f, 1.0f, 0.9f), metal);
            CreateRoomLight("Light_Flat2A", f2, new Vector3(9f, y + 3.4f, 4.0f), new Color(0.95f, 0.30f, 0.25f), 11f, 10f);

            CreateElevatorButton("Elevator_F2", f2, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.PoliceStation, "Elevator: Go to Floor 3");
        }

        private static void BuildFloor3(Transform parent, Material wall, Material corrWall, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material glass, Material strip)
        {
            Transform f3 = new GameObject("Floor3_Resident3").transform;
            f3.SetParent(parent);
            float y = 12f;

            BuildCorridorShell(f3, "F3", y, wall, corrWall, corrFloor, runner, strip, new Color(0.80f, 0.82f, 0.90f), 8f);

            // Building roof slab over Floor 3 corridor + wings
            CreateBox("F3_RoofSlab", f3, new Vector3(2f, y + 4.1f, 0f), new Vector3(32f, 0.2f, 13.2f), wall);

            // South Wall along Z=-1.5 with doorway to Flat 3A at X=+7
            CreateCorridorWallWithDoor("F3_SouthWall", f3, y, -CorridorHalfZ, 7f, corrWall);
            // Solid North Wall on Floor 3
            CreateBox("F3_NorthWall", f3, new Vector3(2f, y + 2f, CorridorHalfZ), new Vector3(32f, FloorHeight, 0.25f), corrWall);

            // --- Flat 3A (South, X: +2..+12, Z: -6.5..-1.5) ---
            CreateRoomBox("Flat3A", f3, 2f, 12f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, true);
            CreateLockedDoor("Door_Flat3A", f3, new Vector3(7f, y + 1.15f, -CorridorHalfZ), wood, "door_flat3a", "Resident 3's Flat (3A)", "resident_3", 10, 2, true);
            CreateNPC("NPC_Resident3", f3, new Vector3(7f, y + 1.0f, -4.5f), "resident_3", "Resident 3", new Color(0.28f, 0.36f, 0.48f));
            CreateBox("Table_Flat3A", f3, new Vector3(4f, y + 0.45f, -5.0f), new Vector3(1.6f, 0.9f, 1.0f), wood);
            CreateBox("Window_Flat3A", f3, new Vector3(7f, y + 1.7f, -6.35f), new Vector3(2.4f, 1.4f, 0.1f), glass);
            CreateRoomLight("Light_Flat3A", f3, new Vector3(7f, y + 3.4f, -4.0f), new Color(0.85f, 0.88f, 0.96f), 11f, 10f);

            CreateElevatorButton("Elevator_F3", f3, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.Mall, "Elevator: Go to Floor 0");
        }

        private static void CreateCorridorWallWithDoor(string name, Transform parent, float y, float z, float doorX, Material mat)
        {
            float doorHalfW = 0.95f; // 1.9m wide doorway
            float leftLen = (doorX - doorHalfW) - CorridorMinX;
            if (leftLen > 0.1f)
            {
                CreateBox($"{name}_L", parent, new Vector3(CorridorMinX + leftLen * 0.5f, y + 2f, z), new Vector3(leftLen, FloorHeight, 0.25f), mat);
            }

            float rightLen = CorridorMaxX - (doorX + doorHalfW);
            if (rightLen > 0.1f)
            {
                CreateBox($"{name}_R", parent, new Vector3(doorX + doorHalfW + rightLen * 0.5f, y + 2f, z), new Vector3(rightLen, FloorHeight, 0.25f), mat);
            }

            // Header above doorway (2.3m to 4.0m)
            CreateBox($"{name}_Header", parent, new Vector3(doorX, y + 3.15f, z), new Vector3(doorHalfW * 2f, 1.7f, 0.25f), mat);
        }

        private static void CreateRoomBox(string name, Transform parent, float minX, float maxX, float y, float minZ, float maxZ, Material wallMat, Material floorMat, bool withSouthWindow)
        {
            float w = maxX - minX;
            float d = maxZ - minZ;
            float cx = (minX + maxX) * 0.5f;
            float cz = (minZ + maxZ) * 0.5f;

            CreateBox($"{name}_Floor", parent, new Vector3(cx, y - 0.1f, cz), new Vector3(w, 0.2f, d), floorMat);
            CreateBox($"{name}_Ceiling", parent, new Vector3(cx, y + 3.9f, cz), new Vector3(w, 0.2f, d), wallMat);
            CreateBox($"{name}_WallW", parent, new Vector3(minX, y + 2f, cz), new Vector3(0.25f, FloorHeight, d), wallMat);
            CreateBox($"{name}_WallE", parent, new Vector3(maxX, y + 2f, cz), new Vector3(0.25f, FloorHeight, d), wallMat);

            if (minZ < 0f)
            {
                if (withSouthWindow)
                {
                    // Window cutout in middle 2.4m of south wall
                    float sideW = (w - 2.4f) * 0.5f;
                    CreateBox($"{name}_ExtS_L", parent, new Vector3(minX + sideW * 0.5f, y + 2f, minZ), new Vector3(sideW, FloorHeight, 0.25f), wallMat);
                    CreateBox($"{name}_ExtS_R", parent, new Vector3(maxX - sideW * 0.5f, y + 2f, minZ), new Vector3(sideW, FloorHeight, 0.25f), wallMat);
                    CreateBox($"{name}_ExtS_Bot", parent, new Vector3(cx, y + 0.5f, minZ), new Vector3(2.4f, 1.0f, 0.25f), wallMat);
                    CreateBox($"{name}_ExtS_Top", parent, new Vector3(cx, y + 3.2f, minZ), new Vector3(2.4f, 1.6f, 0.25f), wallMat);
                }
                else
                {
                    CreateBox($"{name}_ExtS", parent, new Vector3(cx, y + 2f, minZ), new Vector3(w, FloorHeight, 0.25f), wallMat);
                }
            }
            else
            {
                CreateBox($"{name}_ExtN", parent, new Vector3(cx, y + 2f, maxZ), new Vector3(w, FloorHeight, 0.25f), wallMat);
            }
        }

        private static void WirePlayerAndZones(Transform buildingRoot)
        {
            Transform anchorsRoot = new GameObject("ZoneAnchors").transform;
            anchorsRoot.SetParent(buildingRoot);

            Transform aMall = CreateAnchor("Anchor_Mall", anchorsRoot, new Vector3(6f, 0.2f, 0f));
            Transform aVictim = CreateAnchor("Anchor_Victim1B", anchorsRoot, new Vector3(-7f, 4.2f, 0f));
            Transform aKiller = CreateAnchor("Anchor_Killer2A", anchorsRoot, new Vector3(-9f, 8.2f, 0f));
            Transform aFloor3 = CreateAnchor("Anchor_Floor3", anchorsRoot, new Vector3(7f, 12.2f, 0f));

            PlayerController player = Object.FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                // Spawn cleanly inside Player's Flat 1A
                player.transform.position = new Vector3(-7.0f, 4.2f, -3.5f);
                player.transform.rotation = Quaternion.identity;
            }

            ZoneRegistry registry = Object.FindFirstObjectByType<ZoneRegistry>();
            if (registry != null)
            {
                SerializedObject so = new SerializedObject(registry);
                if (player != null) so.FindProperty("playerRoot").objectReferenceValue = player.transform;
                SerializedProperty anchorsProp = so.FindProperty("anchors");
                anchorsProp.arraySize = 4;
                SetAnchor(anchorsProp.GetArrayElementAtIndex(0), ZoneId.Mall, aMall);
                SetAnchor(anchorsProp.GetArrayElementAtIndex(1), ZoneId.VictimApartment, aVictim);
                SetAnchor(anchorsProp.GetArrayElementAtIndex(2), ZoneId.KillerApartment, aKiller);
                SetAnchor(anchorsProp.GetArrayElementAtIndex(3), ZoneId.PoliceStation, aFloor3);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetAnchor(SerializedProperty prop, ZoneId zone, Transform anchor)
        {
            prop.FindPropertyRelative("zone").enumValueIndex = (int)zone;
            prop.FindPropertyRelative("anchor").objectReferenceValue = anchor;
        }

        private static Transform CreateAnchor(string name, Transform parent, Vector3 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            return go.transform;
        }

        private static void CreateLockedDoor(string name, Transform parent, Vector3 pos, Material mat, string id, string label, string ownerId, int diff, int alertness, bool locked)
        {
            GameObject go = CreateBox(name, parent, pos, new Vector3(1.85f, 2.3f, 0.14f), mat);
            LockedDoor door = go.AddComponent<LockedDoor>();
            SerializedObject so = new SerializedObject(door);
            so.FindProperty("doorId").stringValue = id;
            so.FindProperty("doorLabel").stringValue = label;
            so.FindProperty("ownerTenantId").stringValue = ownerId;
            so.FindProperty("lockDifficulty").intValue = diff;
            so.FindProperty("tenantAlertness").intValue = alertness;
            so.FindProperty("startsLocked").boolValue = locked;
            so.FindProperty("openOffset").vector3Value = new Vector3(1.75f, 0f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateNPC(string name, Transform parent, Vector3 pos, string tenantId, string fallbackTitle, Color tint)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            Material mat = CreateTexturedMaterial($"Mat_{name}", GenerateNoiseTexture($"Tex_{name}", tint, 0.05f, false));
            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            TenantNPC npc = go.AddComponent<TenantNPC>();
            SerializedObject so = new SerializedObject(npc);
            so.FindProperty("tenantId").stringValue = tenantId;
            so.FindProperty("fallbackTitle").stringValue = fallbackTitle;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateContainer(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, string label, bool isTrash, int diff, string clueId)
        {
            GameObject go = CreateBox(name, parent, pos, scale, mat);
            SearchableContainer sc = go.AddComponent<SearchableContainer>();
            SerializedObject so = new SerializedObject(sc);
            so.FindProperty("containerName").stringValue = label;
            so.FindProperty("isTrashContainer").boolValue = isTrash;
            so.FindProperty("searchDifficulty").intValue = diff;
            so.FindProperty("rewardClueId").stringValue = clueId;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateClueObj(string name, Transform parent, Vector3 pos, Material mat, string clueId, string title, ClueSource source)
        {
            GameObject go = CreateBox(name, parent, pos, new Vector3(0.35f, 0.25f, 0.35f), mat);
            ClueItem item = go.AddComponent<ClueItem>();
            SerializedObject so = new SerializedObject(item);
            so.FindProperty("clueId").stringValue = clueId;
            so.FindProperty("clueTitle").stringValue = title;
            so.FindProperty("sourceApartment").enumValueIndex = (int)source;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateElevatorButton(string name, Transform parent, Vector3 pos, Material mat, ZoneId target, string prompt)
        {
            GameObject go = CreateBox(name, parent, pos, new Vector3(0.35f, 0.7f, 0.2f), mat);
            TeleportPoint tp = go.AddComponent<TeleportPoint>();
            SerializedObject so = new SerializedObject(tp);
            so.FindProperty("targetZone").enumValueIndex = (int)target;
            so.FindProperty("prompt").stringValue = prompt;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            if (mat != null)
            {
                Renderer r = go.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = mat;
            }
            return go;
        }

        private static void CreateRoomLight(string name, Transform parent, Vector3 pos, Color color, float range, float intensity)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.Soft;
        }

        private static Material CreateTexturedMaterial(string matName, Texture2D tex, float metallic = 0f, float smoothness = 0.25f)
        {
            string path = $"{MatDir}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateEmissiveMaterial(string matName, Color emission)
        {
            string path = $"{MatDir}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", emission);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission * 1.6f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Texture2D GenerateNoiseTexture(string name, Color baseColor, float variance, bool brickLines)
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.14f, y * 0.14f) * 2f - 1f;
                    Color c = baseColor + new Color(n * variance, n * variance, n * variance, 0f);
                    if (brickLines && (y % 32 == 0 || ((x + (y / 32) * 32) % 64 == 0)))
                    {
                        c *= 0.72f;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            return SaveTextureAsset(name, tex);
        }

        private static Texture2D GenerateTileTexture(string name, Color tileA, Color tileB, int gridCount)
        {
            const int size = 128;
            int step = size / gridCount;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool alt = ((x / step) + (y / step)) % 2 == 0;
                    Color c = alt ? tileA : tileB;
                    if (x % step == 0 || y % step == 0) c *= 0.6f;
                    tex.SetPixel(x, y, c);
                }
            }
            return SaveTextureAsset(name, tex);
        }

        private static Texture2D GenerateWoodTexture(string name, Color lightWood, Color darkWood)
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float grain = Mathf.PerlinNoise(x * 0.05f, y * 0.35f);
                    Color c = Color.Lerp(darkWood, lightWood, grain);
                    if (y % 32 == 0) c *= 0.75f;
                    tex.SetPixel(x, y, c);
                }
            }
            return SaveTextureAsset(name, tex);
        }

        private static Texture2D SaveTextureAsset(string name, Texture2D tex)
        {
            tex.Apply();
            string path = $"{TexDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void DeactivateLegacyGeometry(GameObject keepRoot)
        {
            GameObject[] roots = EditorSceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject go = roots[i];
                if (go == keepRoot) continue;
                if (go.GetComponentInChildren<PlayerController>(true) != null) continue;
                if (go.GetComponentInChildren<SceneFlowManager>(true) != null) continue;
                if (go.GetComponentInChildren<CaseManager>(true) != null) continue;
                if (go.GetComponentInChildren<ZoneRegistry>(true) != null) continue;
                if (go.GetComponentInChildren<GameStateManager>(true) != null) continue;
                if (go.GetComponentInChildren<GameHUDController>(true) != null) continue;
                if (go.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true) != null) continue;
                go.SetActive(false);
            }
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }
    }
}
#endif

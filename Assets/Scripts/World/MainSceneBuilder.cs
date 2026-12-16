using DreamsOfBlood.Core;
using DreamsOfBlood.Interaction;
using DreamsOfBlood.Investigation;
using DreamsOfBlood.Mall;
using DreamsOfBlood.Player;
using DreamsOfBlood.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace DreamsOfBlood.World
{
    public static class MainSceneBuilder
    {
        public const string BuildingRootName = "Block9C_Building";

        private const float FloorHeight = 4.0f;
        private const float CorridorMinX = -14.0f;
        private const float CorridorMaxX = 18.0f;
        private const float CorridorHalfZ = 1.5f;
        private const float WingDepth = 5.0f;

        public static void EnsureBuiltAtRuntime()
        {
            if (GameObject.Find("Block9C_RemasterV6") != null)
            {
                return;
            }

            GameObject oldRoot = GameObject.Find(BuildingRootName);
            if (oldRoot != null)
            {
                Object.Destroy(oldRoot);
            }

            BuildBuilding();
        }

        public static GameObject BuildBuilding()
        {
            Material wallMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.29f, 0.30f, 0.31f), 0.08f, true), 0f, 0.22f);
            Material corrWallMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.24f, 0.25f, 0.23f), 0.06f, false), 0f, 0.25f);
            Material trimMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.14f, 0.14f, 0.15f), 0.03f, false), 0.2f, 0.35f);
            Material corrFloorMat = CreateRuntimeMaterial(GenerateTileTex(new Color(0.19f, 0.19f, 0.21f), new Color(0.13f, 0.13f, 0.15f), 6), 0f, 0.32f);
            Material runnerMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.28f, 0.10f, 0.10f), 0.05f, false), 0f, 0.15f);
            Material woodMat = CreateRuntimeMaterial(GenerateWoodTex(new Color(0.30f, 0.19f, 0.12f), new Color(0.18f, 0.11f, 0.07f)), 0f, 0.30f);
            Material metalMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.24f, 0.25f, 0.27f), 0.10f, false), 0.65f, 0.35f);
            Material policeFloorMat = CreateRuntimeMaterial(GenerateTileTex(new Color(0.22f, 0.26f, 0.32f), new Color(0.15f, 0.18f, 0.23f), 6), 0f, 0.35f);
            Material mallFloorMat = CreateRuntimeMaterial(GenerateTileTex(new Color(0.35f, 0.34f, 0.29f), new Color(0.25f, 0.24f, 0.20f), 8), 0f, 0.35f);
            Material carpetMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.24f, 0.18f, 0.17f), 0.06f, false), 0f, 0.15f);
            Material glassMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.05f, 0.08f, 0.12f), 0.03f, false), 0.1f, 0.85f);
            Material asphaltMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.08f, 0.08f, 0.09f), 0.04f, false), 0f, 0.20f);
            Material bloodMat = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.32f, 0.02f, 0.02f), 0.04f, false), 0.1f, 0.75f);
            Material stripMat = CreateEmissiveMaterial(new Color(0.85f, 0.90f, 0.82f));
            Material tapeMat = CreateEmissiveMaterial(new Color(0.85f, 0.68f, 0.08f));

            GameObject root = new GameObject(BuildingRootName);
            new GameObject("Block9C_RemasterV6").transform.SetParent(root.transform);
            DeactivateLegacyGeometry(root);
            RemasterPostFX.EnsurePostProcessing(root.transform);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.12f, 0.13f, 0.16f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.04f, 0.05f, 0.06f);
            RenderSettings.fogDensity = 0.024f;

            BuildExteriorStreet(root.transform, asphaltMat, metalMat);
            BuildStairwell(root.transform, wallMat, metalMat, stripMat);
            BuildFloor0(root.transform, wallMat, corrWallMat, trimMat, corrFloorMat, policeFloorMat, mallFloorMat, woodMat, metalMat, stripMat);
            BuildFloor1(root.transform, wallMat, corrWallMat, trimMat, corrFloorMat, runnerMat, carpetMat, woodMat, metalMat, glassMat, stripMat, tapeMat, bloodMat);
            BuildFloor2(root.transform, wallMat, corrWallMat, trimMat, corrFloorMat, runnerMat, carpetMat, woodMat, metalMat, stripMat);
            BuildFloor3(root.transform, wallMat, corrWallMat, trimMat, corrFloorMat, runnerMat, carpetMat, woodMat, metalMat, glassMat, stripMat);

            WirePlayerAndZones(root.transform);
            return root;
        }

        private static void BuildExteriorStreet(Transform parent, Material asphalt, Material metal)
        {
            Transform ext = new GameObject("Exterior_Street").transform;
            ext.SetParent(parent);

            CreateBox("Street_Ground", ext, new Vector3(0f, -0.25f, -16f), new Vector3(52f, 0.2f, 22f), asphalt);
            CreateBox("StreetLamp_1", ext, new Vector3(-8f, 3.0f, -12f), new Vector3(0.2f, 6.0f, 0.2f), metal);
            CreateRoomLight("StreetLamp_Light1", ext, new Vector3(-8f, 5.5f, -11.5f), new Color(0.95f, 0.72f, 0.40f), 18f, 15f);
            CreateBox("StreetLamp_2", ext, new Vector3(8f, 3.0f, -12f), new Vector3(0.2f, 6.0f, 0.2f), metal);
            CreateRoomLight("StreetLamp_Light2", ext, new Vector3(8f, 5.5f, -11.5f), new Color(0.95f, 0.72f, 0.40f), 18f, 15f);
        }

        private static void BuildStairwell(Transform parent, Material wall, Material metal, Material strip)
        {
            Transform sw = new GameObject("Stairwell_West").transform;
            sw.SetParent(parent);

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

                GameObject ramp = CreateBox($"SW_Ramp_F{f}_to_F{f + 1}", sw, new Vector3(-16.7f, y0 + 1.9f, -1.25f), new Vector3(1.8f, 0.22f, 6.85f), metal);
                ramp.transform.rotation = Quaternion.Euler(36.03f, 0f, 0f);

                // Guardrail along inner edge of ramp
                GameObject rail = CreateBox($"SW_Rail_{f}", sw, new Vector3(-15.82f, y0 + 2.85f, -1.25f), new Vector3(0.06f, 0.08f, 6.85f), metal);
                rail.transform.rotation = Quaternion.Euler(36.03f, 0f, 0f);

                CreateBox($"SW_LandingTop_F{f + 1}", sw, new Vector3(-16.0f, y1 - 0.1f, -5.25f), new Vector3(4.0f, 0.2f, 2.5f), metal);
                CreateBox($"SW_WalkwayEast_F{f + 1}", sw, new Vector3(-14.8f, y1 - 0.1f, 1.25f), new Vector3(1.6f, 0.2f, 10.5f), metal);
                CreateBox($"SW_LandingNorth_F{f + 1}", sw, new Vector3(-16.8f, y1 - 0.1f, 4.0f), new Vector3(2.4f, 0.2f, 5.0f), metal);

                CreateBox($"SW_Strip_{f}", sw, new Vector3(-16f, y1 - 0.25f, 0f), new Vector3(0.4f, 0.08f, 1.4f), strip);
                CreateRoomLight($"SW_Light_{f}", sw, new Vector3(-16f, y1 - 0.6f, 0f), new Color(0.75f, 0.80f, 0.75f), 10f, 8f);
            }
        }

        private static void BuildCorridorShell(Transform parent, string tag, float y, Material wall, Material trim, Material corrFloor, Material runner, Material strip, Color lightColor, float lightIntensity, bool flicker = false)
        {
            float len = CorridorMaxX - CorridorMinX;
            float midX = (CorridorMinX + CorridorMaxX) * 0.5f;

            CreateBox($"{tag}_CorrFloor", parent, new Vector3(midX, y - 0.1f, 0f), new Vector3(len, 0.2f, CorridorHalfZ * 2f), corrFloor);
            if (runner != null)
            {
                GameObject r = CreateBox($"{tag}_Runner", parent, new Vector3(midX, y + 0.01f, 0f), new Vector3(len - 1f, 0.02f, 1.4f), runner);
                Object.Destroy(r.GetComponent<Collider>());
            }

            CreateBox($"{tag}_EastEndWall", parent, new Vector3(CorridorMaxX, y + 2f, 0f), new Vector3(0.25f, FloorHeight, 13.2f), wall);

            // Ceiling beams every 4m for brutalist depth
            for (float bx = -12f; bx <= 16f; bx += 4f)
            {
                CreateBox($"{tag}_Beam_{bx}", parent, new Vector3(bx, y + 3.82f, 0f), new Vector3(0.28f, 0.24f, CorridorHalfZ * 2f), trim);
            }

            for (float lx = -10f; lx <= 14f; lx += 8f)
            {
                CreateBox($"{tag}_Strip_{lx}", parent, new Vector3(lx, y + 3.74f, 0f), new Vector3(1.6f, 0.06f, 0.35f), strip);
                CreateRoomLight($"{tag}_CorrLight_{lx}", parent, new Vector3(lx, y + 3.35f, 0f), lightColor, 11f, lightIntensity, flicker);
            }
        }

        private static void BuildFloor0(Transform parent, Material wall, Material corrWall, Material trim, Material corrFloor, Material policeFloor, Material mallFloor, Material wood, Material metal, Material strip)
        {
            Transform f0 = new GameObject("Floor0_Lobby_Police_Mall").transform;
            f0.SetParent(parent);
            float y = 0f;

            BuildCorridorShell(f0, "F0", y, wall, trim, corrFloor, null, strip, new Color(0.82f, 0.86f, 0.90f), 10f);
            CreateCorridorWallWithDoor("F0_NorthWall", f0, y, CorridorHalfZ, -8f, corrWall, trim);
            CreateSign("Sign_Police", f0, new Vector3(-8f, y + 2.65f, CorridorHalfZ - 0.16f), "POLICE STATION", 0f);
            CreateCorridorWallWithDoor("F0_SouthWall", f0, y, -CorridorHalfZ, 6f, corrWall, trim);
            CreateSign("Sign_Mall", f0, new Vector3(6f, y + 2.65f, -CorridorHalfZ + 0.16f), "CORNER MALL", 180f);

            CreateRoomBox("PoliceStation", f0, -14f, 2f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, policeFloor, false);
            CreateBox("Police_Desk", f0, new Vector3(-8f, y + 0.5f, 4.3f), new Vector3(3.6f, 1.0f, 1.0f), wood);
            CreateBox("Police_FilingCab", f0, new Vector3(-12.5f, y + 0.9f, 5.6f), new Vector3(1.2f, 1.8f, 0.8f), metal);
            CreateNPC("NPC_Officer", f0, new Vector3(-8f, y + 1.0f, 5.4f), "officer", "Officer", new Color(0.14f, 0.24f, 0.48f));
            CreateContainer("PoliceTrashBins", f0, new Vector3(-1.5f, y + 0.5f, 5.6f), new Vector3(1.4f, 1.0f, 0.9f), metal, "Police Trash Bins", true, 10, "clue_cash_envelope");
            CreateRoomLight("Light_Police", f0, new Vector3(-6f, y + 3.4f, 4.0f), new Color(0.65f, 0.80f, 1.0f), 14f, 12f);

            CreateRoomBox("CornerMall", f0, 0f, 18f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, mallFloor, false);
            GameObject counter = CreateBox("MallCounter", f0, new Vector3(6f, y + 0.5f, -4.2f), new Vector3(3.6f, 1.0f, 1.0f), wood);
            counter.AddComponent<MallShopInteractable>();
            CreateBox("Mall_Register", f0, new Vector3(6.8f, y + 1.15f, -4.2f), new Vector3(0.45f, 0.3f, 0.4f), metal);
            CreateNPC("NPC_Clerk", f0, new Vector3(6f, y + 1.0f, -5.3f), "clerk", "Clerk", new Color(0.24f, 0.42f, 0.28f));
            CreateBox("MallShelf_A", f0, new Vector3(12f, y + 1.1f, -4.0f), new Vector3(0.8f, 2.2f, 3.2f), metal);
            CreateBox("MallShelf_B", f0, new Vector3(15f, y + 1.1f, -4.0f), new Vector3(0.8f, 2.2f, 3.2f), metal);
            CreateBox("MallBox_1", f0, new Vector3(12f, y + 2.35f, -3.5f), new Vector3(0.45f, 0.3f, 0.5f), wood);
            CreateBox("MallBox_2", f0, new Vector3(15f, y + 2.35f, -4.4f), new Vector3(0.5f, 0.3f, 0.45f), strip);
            CreateRoomLight("Light_Mall", f0, new Vector3(9f, y + 3.4f, -4.0f), new Color(0.95f, 0.92f, 0.70f), 14f, 12f);

            CreateElevatorButton("Elevator_F0", f0, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.VictimApartment, "Elevator: Go to Floor 1");
            CreateSign("Sign_Floor0", f0, new Vector3(-13.8f, y + 2.4f, 0f), "FLOOR 0\nLOBBY", -90f);
        }

        private static void BuildFloor1(Transform parent, Material wall, Material corrWall, Material trim, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material glass, Material strip, Material tapeMat, Material bloodMat)
        {
            Transform f1 = new GameObject("Floor1_PlayerAndVictim").transform;
            f1.SetParent(parent);
            float y = 4f;

            BuildCorridorShell(f1, "F1", y, wall, trim, corrFloor, runner, strip, new Color(0.85f, 0.78f, 0.62f), 8f);
            CreateCorridorWallWithTwoDoors("F1_SouthWall", f1, y, -CorridorHalfZ, -8f, 6f, corrWall, trim);
            CreateSign("Sign_Flat1A", f1, new Vector3(-8f, y + 2.65f, -CorridorHalfZ + 0.16f), "FLAT 1A", 180f);
            CreateSign("Sign_Flat1C", f1, new Vector3(6f, y + 2.65f, -CorridorHalfZ + 0.16f), "FLAT 1C", 180f);
            CreateCorridorWallWithDoor("F1_NorthWall", f1, y, CorridorHalfZ, 8f, corrWall, trim);
            CreateSign("Sign_Flat1B", f1, new Vector3(8f, y + 2.65f, CorridorHalfZ - 0.16f), "FLAT 1B", 0f);

            // Flat 1A (Player's Flat)
            CreateRoomBox("Flat1A", f1, -13f, -3f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, true);
            CreateLockedDoor("Door_Flat1A", f1, new Vector3(-8f, y + 1.15f, -CorridorHalfZ), wood, "door_flat1a", "Flat 1A (Your Flat)", "player", 0, 0, false);
            GameObject bed = CreateBox("Bed_Flat1A", f1, new Vector3(-11.5f, y + 0.35f, -5.0f), new Vector3(1.5f, 0.7f, 2.2f), wood);
            bed.AddComponent<BedInteractable>();
            CreateBox("Bed_Pillow_1A", f1, new Vector3(-11.5f, y + 0.76f, -5.7f), new Vector3(1.0f, 0.14f, 0.5f), strip);
            GameObject board = CreateBox("CaseBoard_Flat1A", f1, new Vector3(-5.2f, y + 1.5f, -1.7f), new Vector3(1.8f, 1.1f, 0.15f), wood);
            board.AddComponent<CaseBoardInteractable>();
            CreateBox("Board_Card1", f1, new Vector3(-5.6f, y + 1.65f, -1.80f), new Vector3(0.32f, 0.24f, 0.03f), strip);
            CreateBox("Board_Card2", f1, new Vector3(-5.1f, y + 1.40f, -1.80f), new Vector3(0.32f, 0.24f, 0.03f), strip);
            CreateBox("Board_Card3", f1, new Vector3(-4.7f, y + 1.68f, -1.80f), new Vector3(0.32f, 0.24f, 0.03f), runner);
            CreateBox("Desk_Flat1A", f1, new Vector3(-5.2f, y + 0.45f, -5.6f), new Vector3(1.8f, 0.9f, 0.9f), wood);
            CreateBox("Window_Flat1A", f1, new Vector3(-8.0f, y + 1.7f, -6.35f), new Vector3(2.4f, 1.4f, 0.1f), glass);
            CreateRoomLight("Light_Flat1A", f1, new Vector3(-8.0f, y + 3.4f, -4.0f), new Color(0.90f, 0.78f, 0.60f), 11f, 10f);

            // Flat 1C (Resident 1)
            CreateRoomBox("Flat1C", f1, 1f, 11f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, true);
            CreateLockedDoor("Door_Flat1C", f1, new Vector3(6f, y + 1.15f, -CorridorHalfZ), wood, "door_flat1c", "Resident 1's Flat (1C)", "resident_1", 10, 2, true);
            CreateNPC("NPC_Resident1", f1, new Vector3(6f, y + 1.0f, -4.5f), "resident_1", "Resident 1", new Color(0.35f, 0.32f, 0.22f));
            CreateBox("Table_Flat1C", f1, new Vector3(3f, y + 0.45f, -5.0f), new Vector3(1.5f, 0.9f, 1.0f), wood);
            CreateRoomLight("Light_Flat1C", f1, new Vector3(6f, y + 3.4f, -4.0f), new Color(0.85f, 0.80f, 0.65f), 11f, 10f);

            // Flat 1B (Victim's Crime Scene)
            CreateRoomBox("Flat1B", f1, 4f, 14f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, carpet, false);
            CreateLockedDoor("Door_Flat1B", f1, new Vector3(8f, y + 1.15f, CorridorHalfZ), wood, "door_flat1b", "Victim's Flat (1B)", "victim", 10, 3, true);
            GameObject tape = CreateBox("PoliceTape_1B", f1, new Vector3(8f, y + 2.05f, CorridorHalfZ - 0.14f), new Vector3(2.0f, 0.12f, 0.04f), tapeMat);
            Object.Destroy(tape.GetComponent<Collider>());
            GameObject blood = CreateBox("BloodPool_1B", f1, new Vector3(9.2f, y + 0.01f, 3.8f), new Vector3(1.8f, 0.02f, 1.5f), bloodMat);
            Object.Destroy(blood.GetComponent<Collider>());
            CreateClueObj("Clue_LockCylinder", f1, new Vector3(8.5f, y + 0.9f, 2.3f), metal, "clue_lock_cylinder", "Scratched Lock Cylinder", ClueSource.VictimApartment);
            CreateContainer("Drawer_Flat1B", f1, new Vector3(12.5f, y + 0.5f, 5.5f), new Vector3(1.4f, 1.0f, 0.8f), wood, "Victim's Desk Drawer", false, 10, "clue_debt_note");
            CreateBox("Bed_Flat1B", f1, new Vector3(5.5f, y + 0.35f, 5.0f), new Vector3(1.5f, 0.7f, 2.2f), wood);
            CreateRoomLight("Light_Flat1B", f1, new Vector3(9f, y + 3.4f, 4.0f), new Color(0.58f, 0.75f, 0.88f), 11f, 10f, true);

            CreateElevatorButton("Elevator_F1", f1, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.KillerApartment, "Elevator: Go to Floor 2");
            CreateSign("Sign_Floor1", f1, new Vector3(-13.8f, y + 2.4f, 0f), "FLOOR 1\n1A / 1B", -90f);
        }

        private static void BuildFloor2(Transform parent, Material wall, Material corrWall, Material trim, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material strip)
        {
            Transform f2 = new GameObject("Floor2_KillerAndChute").transform;
            f2.SetParent(parent);
            float y = 8f;

            BuildCorridorShell(f2, "F2", y, wall, trim, corrFloor, runner, strip, new Color(0.85f, 0.45f, 0.35f), 7f, true);
            CreateCorridorWallWithTwoDoors("F2_SouthWall", f2, y, -CorridorHalfZ, -9f, 6f, corrWall, trim);
            CreateSign("Sign_Chute", f2, new Vector3(-9f, y + 2.65f, -CorridorHalfZ + 0.16f), "CHUTE / CLOSET", 180f);
            CreateSign("Sign_Flat2B", f2, new Vector3(6f, y + 2.65f, -CorridorHalfZ + 0.16f), "FLAT 2B", 180f);
            CreateCorridorWallWithDoor("F2_NorthWall", f2, y, CorridorHalfZ, 8f, corrWall, trim);
            CreateSign("Sign_Flat2A", f2, new Vector3(8f, y + 2.65f, CorridorHalfZ - 0.16f), "FLAT 2A", 0f);

            CreateRoomBox("Utility_F2", f2, -13f, -5f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, corrFloor, false);
            CreateContainer("TrashChute_F2", f2, new Vector3(-6.2f, y + 0.9f, -5.5f), new Vector3(1.2f, 1.8f, 0.9f), metal, "Trash Chute", true, 10, "clue_blood_rag");
            GameObject closet = CreateBox("HidingCloset_F2", f2, new Vector3(-11.5f, y + 1.1f, -5.5f), new Vector3(1.2f, 2.2f, 1.2f), wood);
            closet.AddComponent<HidingSpot>();
            CreateRoomLight("Light_Utility_F2", f2, new Vector3(-9f, y + 3.4f, -4.0f), new Color(0.80f, 0.55f, 0.45f), 10f, 9f);

            // Flat 2B (Resident 4)
            CreateRoomBox("Flat2B", f2, 1f, 11f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, false);
            CreateLockedDoor("Door_Flat2B", f2, new Vector3(6f, y + 1.15f, -CorridorHalfZ), wood, "door_flat2b", "Resident 4's Flat (2B)", "resident_4", 20, 2, true);
            CreateNPC("NPC_Resident4", f2, new Vector3(6f, y + 1.0f, -4.5f), "resident_4", "Resident 4", new Color(0.32f, 0.28f, 0.36f));
            CreateContainer("Nightstand_2B", f2, new Vector3(9.5f, y + 0.45f, -5.5f), new Vector3(1.0f, 0.9f, 0.8f), wood, "Nightstand (2B)", false, 10, "clue_spare_key_log");
            CreateRoomLight("Light_Flat2B", f2, new Vector3(6f, y + 3.4f, -4.0f), new Color(0.80f, 0.65f, 0.55f), 11f, 10f);

            CreateRoomBox("Flat2A", f2, 4f, 14f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, carpet, false);
            CreateLockedDoor("Door_Flat2A", f2, new Vector3(8f, y + 1.15f, CorridorHalfZ), metal, "door_flat2a", "Resident 2's Flat (2A)", "resident_2", 30, 1, true);
            CreateNPC("NPC_Resident2", f2, new Vector3(9.5f, y + 1.0f, 4.5f), "resident_2", "Resident 2", new Color(0.48f, 0.12f, 0.12f));
            CreateContainer("Drawer_Flat2A", f2, new Vector3(12.5f, y + 0.5f, 5.5f), new Vector3(1.4f, 1.0f, 0.8f), wood, "Locked Cabinet (2A)", false, 10, "clue_sedative_vials");
            CreateBox("Workbench_2A", f2, new Vector3(5.5f, y + 0.5f, 5.5f), new Vector3(2.0f, 1.0f, 0.9f), metal);
            CreateRoomLight("Light_Flat2A", f2, new Vector3(9f, y + 3.4f, 4.0f), new Color(0.95f, 0.30f, 0.25f), 11f, 10f);

            CreateElevatorButton("Elevator_F2", f2, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.PoliceStation, "Elevator: Go to Floor 3");
            CreateSign("Sign_Floor2", f2, new Vector3(-13.8f, y + 2.4f, 0f), "FLOOR 2\n2A / CHUTE", -90f);
        }

        private static void BuildFloor3(Transform parent, Material wall, Material corrWall, Material trim, Material corrFloor, Material runner, Material carpet, Material wood, Material metal, Material glass, Material strip)
        {
            Transform f3 = new GameObject("Floor3_Resident3").transform;
            f3.SetParent(parent);
            float y = 12f;

            BuildCorridorShell(f3, "F3", y, wall, trim, corrFloor, runner, strip, new Color(0.80f, 0.82f, 0.90f), 8f);
            CreateBox("F3_RoofSlab", f3, new Vector3(2f, y + 4.1f, 0f), new Vector3(32f, 0.2f, 13.2f), wall);
            CreateCorridorWallWithDoor("F3_SouthWall", f3, y, -CorridorHalfZ, -7f, corrWall, trim);
            CreateSign("Sign_Flat3A", f3, new Vector3(-7f, y + 2.65f, -CorridorHalfZ + 0.16f), "FLAT 3A", 180f);
            CreateCorridorWallWithDoor("F3_NorthWall", f3, y, CorridorHalfZ, 8f, corrWall, trim);
            CreateSign("Sign_Flat3B", f3, new Vector3(8f, y + 2.65f, CorridorHalfZ - 0.16f), "FLAT 3B", 0f);

            // Flat 3A (Resident 3)
            CreateRoomBox("Flat3A", f3, -12f, -2f, y, -CorridorHalfZ - WingDepth, -CorridorHalfZ, wall, carpet, true);
            CreateLockedDoor("Door_Flat3A", f3, new Vector3(-7f, y + 1.15f, -CorridorHalfZ), wood, "door_flat3a", "Resident 3's Flat (3A)", "resident_3", 10, 2, true);
            CreateNPC("NPC_Resident3", f3, new Vector3(-7f, y + 1.0f, -4.5f), "resident_3", "Resident 3", new Color(0.28f, 0.36f, 0.48f));
            CreateContainer("Drawer_3A", f3, new Vector3(-10.5f, y + 0.45f, -5.0f), new Vector3(1.4f, 0.9f, 0.9f), wood, "Drawer (3A)", false, 10, "clue_spare_key_missing");
            CreateClueObj("Clue_Receipt3A", f3, new Vector3(-4.0f, y + 0.85f, -4.5f), metal, "clue_late_visit_3a", "Late Night Receipt (3A)", ClueSource.VictimApartment);
            CreateBox("Window_Flat3A", f3, new Vector3(-7f, y + 1.7f, -6.35f), new Vector3(2.4f, 1.4f, 0.1f), glass);
            CreateRoomLight("Light_Flat3A", f3, new Vector3(-7f, y + 3.4f, -4.0f), new Color(0.85f, 0.88f, 0.96f), 11f, 10f);

            // Flat 3B (Resident 5)
            CreateRoomBox("Flat3B", f3, 4f, 14f, y, CorridorHalfZ, CorridorHalfZ + WingDepth, wall, carpet, false);
            CreateLockedDoor("Door_Flat3B", f3, new Vector3(8f, y + 1.15f, CorridorHalfZ), wood, "door_flat3b", "Resident 5's Flat (3B)", "resident_5", 20, 2, true);
            CreateNPC("NPC_Resident5", f3, new Vector3(8f, y + 1.0f, 4.5f), "resident_5", "Resident 5", new Color(0.38f, 0.25f, 0.28f));
            CreateContainer("Closet_3B", f3, new Vector3(12.5f, y + 0.9f, 5.5f), new Vector3(1.2f, 1.8f, 0.9f), wood, "Closet (3B)", false, 10, "clue_torn_gloves");
            CreateContainer("Desk_3B", f3, new Vector3(5.2f, y + 0.45f, 5.2f), new Vector3(1.5f, 0.9f, 0.8f), wood, "Desk (3B)", false, 10, "clue_angry_note_3b");
            CreateRoomLight("Light_Flat3B", f3, new Vector3(9f, y + 3.4f, 4.0f), new Color(0.85f, 0.82f, 0.92f), 11f, 10f);

            CreateElevatorButton("Elevator_F3", f3, new Vector3(-13.8f, y + 1.3f, 1.3f), metal, ZoneId.Mall, "Elevator: Go to Floor 0");
            CreateSign("Sign_Floor3", f3, new Vector3(-13.8f, y + 2.4f, 0f), "FLOOR 3\nFLAT 3A", -90f);
        }

        private static void CreateCorridorWallWithDoor(string name, Transform parent, float y, float z, float doorX, Material mat, Material trim)
        {
            float doorHalfW = 0.95f;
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

            CreateBox($"{name}_Header", parent, new Vector3(doorX, y + 3.15f, z), new Vector3(doorHalfW * 2f, 1.7f, 0.25f), mat);

            // Door frame trim
            CreateBox($"{name}_FrameL", parent, new Vector3(doorX - doorHalfW, y + 1.15f, z), new Vector3(0.08f, 2.3f, 0.30f), trim);
            CreateBox($"{name}_FrameR", parent, new Vector3(doorX + doorHalfW, y + 1.15f, z), new Vector3(0.08f, 2.3f, 0.30f), trim);
            CreateBox($"{name}_FrameTop", parent, new Vector3(doorX, y + 2.32f, z), new Vector3(doorHalfW * 2f + 0.08f, 0.10f, 0.30f), trim);
        }

        private static void CreateCorridorWallWithTwoDoors(string name, Transform parent, float y, float z, float door1X, float door2X, Material mat, Material trim)
        {
            float doorHalfW = 0.95f;
            float leftLen = (door1X - doorHalfW) - CorridorMinX;
            if (leftLen > 0.1f)
            {
                CreateBox($"{name}_L", parent, new Vector3(CorridorMinX + leftLen * 0.5f, y + 2f, z), new Vector3(leftLen, FloorHeight, 0.25f), mat);
            }

            float midLen = (door2X - doorHalfW) - (door1X + doorHalfW);
            if (midLen > 0.1f)
            {
                CreateBox($"{name}_M", parent, new Vector3((door1X + doorHalfW) + midLen * 0.5f, y + 2f, z), new Vector3(midLen, FloorHeight, 0.25f), mat);
            }

            float rightLen = CorridorMaxX - (door2X + doorHalfW);
            if (rightLen > 0.1f)
            {
                CreateBox($"{name}_R", parent, new Vector3((door2X + doorHalfW) + rightLen * 0.5f, y + 2f, z), new Vector3(rightLen, FloorHeight, 0.25f), mat);
            }

            float[] doors = { door1X, door2X };
            for (int i = 0; i < doors.Length; i++)
            {
                float dx = doors[i];
                CreateBox($"{name}_Header_{i}", parent, new Vector3(dx, y + 3.15f, z), new Vector3(doorHalfW * 2f, 1.7f, 0.25f), mat);
                CreateBox($"{name}_FrameL_{i}", parent, new Vector3(dx - doorHalfW, y + 1.15f, z), new Vector3(0.08f, 2.3f, 0.30f), trim);
                CreateBox($"{name}_FrameR_{i}", parent, new Vector3(dx + doorHalfW, y + 1.15f, z), new Vector3(0.08f, 2.3f, 0.30f), trim);
                CreateBox($"{name}_FrameTop_{i}", parent, new Vector3(dx, y + 2.32f, z), new Vector3(doorHalfW * 2f + 0.08f, 0.10f, 0.30f), trim);
            }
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

            PlayerController player = Object.FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                ZoneRegistry.TeleportTransform(player.transform, new Vector3(-8.0f, 4.2f, -3.5f), Quaternion.identity);
            }

            ZoneRegistry registry = Object.FindAnyObjectByType<ZoneRegistry>();
            if (registry != null)
            {
                registry.ConfigureAnchors(player != null ? player.transform : null, new[]
                {
                    new ZoneAnchor { zone = ZoneId.Mall, anchor = aMall },
                    new ZoneAnchor { zone = ZoneId.VictimApartment, anchor = aVictim },
                    new ZoneAnchor { zone = ZoneId.KillerApartment, anchor = aKiller },
                    new ZoneAnchor { zone = ZoneId.PoliceStation, anchor = aFloor3 }
                });
            }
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
            go.AddComponent<LockedDoor>().Configure(id, label, ownerId, diff, alertness, locked, new Vector3(1.75f, 0f, 0f));
        }

        private static void CreateNPC(string name, Transform parent, Vector3 pos, string tenantId, string fallbackTitle, Color tint)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            Material mat = CreateRuntimeMaterial(GenerateNoiseTex(tint, 0.05f, false), 0f, 0.3f);
            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;

            // Head & Shoulders silhouette for instant readability
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = $"{name}_Head";
            head.transform.SetParent(go.transform);
            head.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            Object.Destroy(head.GetComponent<Collider>());
            Renderer hr = head.GetComponent<Renderer>();
            if (hr != null) hr.sharedMaterial = CreateRuntimeMaterial(GenerateNoiseTex(new Color(0.62f, 0.52f, 0.45f), 0.03f, false), 0f, 0.2f);

            go.AddComponent<TenantNPC>().Configure(tenantId, fallbackTitle);
        }

        private static void CreateContainer(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, string label, bool isTrash, int diff, string clueId)
        {
            GameObject go = CreateBox(name, parent, pos, scale, mat);
            go.AddComponent<SearchableContainer>().Configure(label, isTrash, diff, clueId, true);
        }

        private static void CreateClueObj(string name, Transform parent, Vector3 pos, Material mat, string clueId, string title, ClueSource source)
        {
            GameObject go = CreateBox(name, parent, pos, new Vector3(0.35f, 0.25f, 0.35f), mat);
            go.AddComponent<ClueItem>().Configure(clueId, title, source);
        }

        private static void CreateElevatorButton(string name, Transform parent, Vector3 pos, Material mat, ZoneId target, string prompt)
        {
            GameObject go = CreateBox(name, parent, pos, new Vector3(0.35f, 0.7f, 0.2f), mat);
            go.AddComponent<TeleportPoint>().Configure(target, prompt);
        }

        private static void CreateSign(string name, Transform parent, Vector3 pos, string text, float yRot)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, yRot, 0f);
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 36;
            tm.characterSize = 0.08f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.88f, 0.86f, 0.78f);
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

        private static void CreateRoomLight(string name, Transform parent, Vector3 pos, Color color, float range, float intensity, bool flicker = false)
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
            if (flicker) go.AddComponent<LightFlicker>();
        }

        private static Material CreateRuntimeMaterial(Texture2D tex, float metallic, float smoothness)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(urpLit);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            Texture2D normal = GenerateNormalFromHeight(tex, 1.8f);
            mat.EnableKeyword("_NORMALMAP");
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", 0.75f);
            return mat;
        }

        private static Texture2D GenerateNormalFromHeight(Texture2D src, float strength)
        {
            int w = src.width;
            int h = src.height;
            Texture2D norm = new Texture2D(w, h, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float l = src.GetPixel((x - 1 + w) % w, y).grayscale;
                    float r = src.GetPixel((x + 1) % w, y).grayscale;
                    float d = src.GetPixel(x, (y - 1 + h) % h).grayscale;
                    float u = src.GetPixel(x, (y + 1) % h).grayscale;
                    Vector3 n = new Vector3((l - r) * strength, (d - u) * strength, 1f).normalized;
                    norm.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }
            norm.Apply();
            return norm;
        }

        private static Material CreateEmissiveMaterial(Color emission)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(urpLit);
            mat.SetColor("_BaseColor", emission);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission * 1.6f);
            return mat;
        }

        private static Texture2D GenerateNoiseTex(Color baseColor, float variance, bool brickLines)
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.14f, y * 0.14f) * 2f - 1f;
                    Color c = baseColor + new Color(n * variance, n * variance, n * variance, 0f);
                    if (brickLines && (y % 32 == 0 || ((x + (y / 32) * 32) % 64 == 0))) c *= 0.72f;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateTileTex(Color tileA, Color tileB, int gridCount)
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
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateWoodTex(Color lightWood, Color darkWood)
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
            tex.Apply();
            return tex;
        }

        private static void DeactivateLegacyGeometry(GameObject keepRoot)
        {
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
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
                if (go.GetComponentInChildren<AudioAtmosphere>(true) != null) continue;
                if (go.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true) != null) continue;
                go.SetActive(false);
            }
        }
    }
}

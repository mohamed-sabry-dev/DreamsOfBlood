using System.Collections.Generic;
using DreamsOfBlood.Core;
using DreamsOfBlood.Data;
using DreamsOfBlood.Interaction;
using DreamsOfBlood.Player;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DreamsOfBlood.UI
{
    public class GameHUDController : MonoBehaviour
    {
        public static GameHUDController Instance { get; private set; }

        private enum ActivePanel
        {
            None = 0,
            Opening = 1,
            Mall = 2,
            Inventory = 3,
            Dialogue = 4,
            CaseBoard = 5,
            Debug = 6
        }

        [SerializeField] private bool showOpeningOnStart = true;

        private ActivePanel _panel = ActivePanel.None;
        private PlayerInteractor _interactor;
        private PlayerController _player;
        private string _statusMessage = string.Empty;
        private float _statusTimer;

        // Opening
        private int _openingStep;
        private static readonly string[] OpeningBeats =
        {
            "DAY 1 — MORNING\nYou wake up in Flat 1A. Cold coffee. An empty journal. Another grey day in Block 9-C.",
            "CORRIDOR\nPolice tape across Flat 1B. An Officer tells you there's been a homicide: \"Lock your door. Stay out of trouble.\"",
            "THE INVESTIGATION\nEveryone in Block 9-C is hiding something. Break in, question the residents, gather 3+ clues, and expose the killer."
        };

        // Dialogue
        private string _activeTenantId;
        private string _dialogueResponse = string.Empty;

        // Case Board
        private readonly HashSet<string> _selectedClues = new HashSet<string>();
        private string _selectedSuspectId = "resident_2";
        private Vector2 _caseScroll;

        // Debug
        private string _dbgDay = "1";
        private string _dbgMoney = "30";
        private string _dbgEnergy = "8";
        private string _dbgSuspicion = "0";
        private string _dbgAggro = "0";

        // Noir UI Theme
        private Texture2D _panelBgTex;
        private Texture2D _barBgTex;
        private Texture2D _energyTex;
        private Texture2D _suspTex;
        private Texture2D _aggroTex;
        private GUIStyle _panelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _labelStyle;
        private bool _stylesReady;

        public static bool HasModalOpen => Instance != null && Instance._panel != ActivePanel.None;
        public static int LastModalCloseFrame { get; private set; } = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _interactor = FindFirstObjectByType<PlayerInteractor>();
            _player = FindAnyObjectByType<PlayerController>();
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnStatusMessage += HandleStatusMessage;
            }

            if (showOpeningOnStart)
            {
                OpenPanel(ActivePanel.Opening);
                _openingStep = 0;
            }
        }

        private void OnDestroy()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnStatusMessage -= HandleStatusMessage;
            }
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (_statusTimer > 0f)
            {
                _statusTimer -= Time.unscaledDeltaTime;
                if (_statusTimer <= 0f) _statusMessage = string.Empty;
            }

            if (WasKeyPressed(Key.Escape, KeyCode.Escape) && _panel != ActivePanel.None)
            {
                ClosePanel();
                return;
            }

            if (WasKeyPressed(Key.Tab, KeyCode.Tab))
            {
                TogglePanel(ActivePanel.Inventory);
            }
            else if (WasKeyPressed(Key.B, KeyCode.B))
            {
                TogglePanel(ActivePanel.CaseBoard);
            }
            else if (WasKeyPressed(Key.F1, KeyCode.F1))
            {
                if (_panel != ActivePanel.Debug && GameStateManager.Instance != null)
                {
                    GameStateManager g = GameStateManager.Instance;
                    _dbgDay = g.CurrentDay.ToString();
                    _dbgMoney = g.Money.ToString();
                    _dbgEnergy = g.Energy.ToString();
                    _dbgSuspicion = g.Suspicion.ToString();
                    _dbgAggro = g.KillerAggro.ToString();
                }
                TogglePanel(ActivePanel.Debug);
            }
        }

        public void OpenMallPanel() => OpenPanel(ActivePanel.Mall);
        public void OpenCaseBoardPanel() => OpenPanel(ActivePanel.CaseBoard);

        public void OpenDialoguePanel(string tenantId)
        {
            _activeTenantId = tenantId;
            TenantDefinitionSO def = GameStateManager.Instance?.Database?.GetTenant(tenantId);
            _dialogueResponse = def != null ? def.greetingLine : "...";
            OpenPanel(ActivePanel.Dialogue);
        }

        private void TogglePanel(ActivePanel target)
        {
            if (_panel == target) ClosePanel();
            else OpenPanel(target);
        }

        private void OpenPanel(ActivePanel target)
        {
            _panel = target;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ClosePanel()
        {
            _panel = ActivePanel.None;
            LastModalCloseFrame = Time.frameCount;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void HandleStatusMessage(string msg)
        {
            _statusMessage = msg;
            _statusTimer = 5f;
        }

        private void OnGUI()
        {
            GameStateManager gsm = GameStateManager.Instance;
            if (gsm == null) return;

            EnsureStyles();
            DrawDangerBorder(gsm);
            DrawTopHud(gsm);
            DrawFloorMinimap();
            DrawCrosshairAndPrompt();
            DrawToast();

            switch (_panel)
            {
                case ActivePanel.Opening: DrawOpeningPanel(); break;
                case ActivePanel.Mall: DrawMallPanel(gsm); break;
                case ActivePanel.Inventory: DrawInventoryPanel(gsm); break;
                case ActivePanel.Dialogue: DrawDialoguePanel(gsm); break;
                case ActivePanel.CaseBoard: DrawCaseBoardPanel(gsm); break;
                case ActivePanel.Debug: DrawDebugPanel(gsm); break;
            }
        }

        private void EnsureStyles()
        {
            if (_stylesReady) return;
            _stylesReady = true;

            _panelBgTex = MakeSolidTex(new Color(0.06f, 0.06f, 0.08f, 0.92f));
            _barBgTex = MakeSolidTex(new Color(0.14f, 0.14f, 0.16f, 0.95f));
            _energyTex = MakeSolidTex(new Color(0.20f, 0.72f, 0.85f, 1f));
            _suspTex = MakeSolidTex(new Color(0.88f, 0.62f, 0.14f, 1f));
            _aggroTex = MakeSolidTex(new Color(0.78f, 0.14f, 0.16f, 1f));

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = _panelBgTex;
            _panelStyle.normal.textColor = new Color(0.92f, 0.90f, 0.86f);
            _panelStyle.fontStyle = FontStyle.Bold;
            _panelStyle.padding = new RectOffset(10, 10, 8, 8);

            _titleStyle = new GUIStyle(GUI.skin.label);
            _titleStyle.normal.textColor = new Color(0.95f, 0.92f, 0.86f);
            _titleStyle.fontStyle = FontStyle.Bold;

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = new Color(0.84f, 0.84f, 0.82f);
            _labelStyle.wordWrap = true;
        }

        private static Texture2D MakeSolidTex(Color c)
        {
            Texture2D t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        private void DrawDangerBorder(GameStateManager gsm)
        {
            if (gsm.KillerAggro < 70 && gsm.Suspicion < 50 && gsm.Energy > 0) return;
            Color prev = GUI.color;
            GUI.color = new Color(0.8f, 0.08f, 0.08f, 0.28f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, 6), _aggroTex);
            GUI.DrawTexture(new Rect(0, Screen.height - 6, Screen.width, 6), _aggroTex);
            GUI.color = prev;
        }

        private void DrawTopHud(GameStateManager gsm)
        {
            GUI.Box(new Rect(10, 10, Screen.width - 20, 86), "", _panelStyle);
            string crouchTag = gsm.IsCrouching ? "  |  [CROUCHING]" : "";
            string topLine = $"DAY {gsm.CurrentDay}/{gsm.MaxDays} ({gsm.CurrentSlot})   |   ${gsm.Money}   |   Clues: {gsm.CollectedClueIds.Count}   |   Noise: {gsm.CurrentNoise}{crouchTag}";
            GUI.Label(new Rect(22, 16, Screen.width - 44, 22), topLine, _titleStyle);

            // Stat Bars
            DrawStatBar(new Rect(22, 40, 180, 16), "Energy", gsm.Energy, 10, _energyTex);
            DrawStatBar(new Rect(216, 40, 200, 16), "Suspicion", gsm.Suspicion, 100, _suspTex);
            DrawStatBar(new Rect(430, 40, 200, 16), "Killer Aggro", gsm.KillerAggro, 100, _aggroTex);

            int minStrong = gsm.Config != null ? gsm.Config.minCluesForStrongTheory : 3;
            string objective = gsm.CollectedClueIds.Count >= minStrong
                ? "Objective: Ready to accuse — open Case Board [B] (or in Flat 1A) to link 3+ clues."
                : "Objective: Break into Flat 1B (Floor 1), question NPCs, search Police Trash / Chute & collect 3+ clues.";
            GUI.Label(new Rect(22, 60, Screen.width - 44, 18), objective, _labelStyle);
            GUI.Label(new Rect(22, 76, Screen.width - 44, 18), "WASD: Move  |  C: Crouch  |  E: Interact  |  Tab: Inventory/Skills  |  B: Case Board  |  M: Fast Travel  |  F1: Debug  |  Esc: Pause", _labelStyle);
        }

        private void DrawStatBar(Rect r, string label, int value, int max, Texture2D fillTex)
        {
            GUI.DrawTexture(r, _barBgTex);
            float pct = max > 0 ? Mathf.Clamp01((float)value / max) : 0f;
            if (pct > 0f)
            {
                GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * pct, r.height - 2), fillTex);
            }
            GUI.Label(new Rect(r.x + 6, r.y - 1, r.width - 12, 18), $"{label}: {value}/{max}", _titleStyle);
        }

        private void DrawFloorMinimap()
        {
            if (_player == null) return;

            float mapW = 210f;
            float mapH = 92f;
            Rect box = new Rect(Screen.width - mapW - 14f, 104f, mapW, mapH);
            GUI.Box(box, "", _panelStyle);

            Vector3 p = _player.transform.position;
            int floor = Mathf.Clamp(Mathf.FloorToInt((p.y + 1.0f) / 4.0f), 0, 3);
            string floorName = floor switch
            {
                0 => "F0: Police (N) / Mall (S)",
                1 => "F1: 1A, 1C (S) / 1B (N)",
                2 => "F2: Chute, 2B (S) / 2A (N)",
                _ => "F3: 3A (S) / 3B (N)"
            };
            GUI.Label(new Rect(box.x + 8, box.y + 4, mapW - 16, 18), floorName, _titleStyle);

            // Draw corridor band (X: -18..18, Z: -6.5..6.5)
            Rect mapArea = new Rect(box.x + 12, box.y + 26, mapW - 24, mapH - 36);
            GUI.DrawTexture(mapArea, _barBgTex);
            Rect corrBand = new Rect(mapArea.x + 20, mapArea.y + mapArea.height * 0.36f, mapArea.width - 24, mapArea.height * 0.28f);
            GUI.DrawTexture(corrBand, _panelBgTex);

            float nx = Mathf.InverseLerp(-18f, 18f, p.x);
            float nz = Mathf.InverseLerp(6.5f, -6.5f, p.z);
            float px = mapArea.x + nx * (mapArea.width - 8);
            float py = mapArea.y + nz * (mapArea.height - 8);
            GUI.DrawTexture(new Rect(px, py, 8, 8), _energyTex);
        }

        private void DrawCrosshairAndPrompt()
        {
            if (_panel != ActivePanel.None) return;

            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;
            GUI.Box(new Rect(cx - 3, cy - 3, 6, 6), "");

            if (_interactor != null && !string.IsNullOrEmpty(_interactor.CurrentPrompt))
            {
                string prompt = $"[E] {_interactor.CurrentPrompt}";
                GUI.Box(new Rect(cx - 210, cy + 18, 420, 32), prompt, _panelStyle);
            }
        }

        private void DrawToast()
        {
            if (string.IsNullOrEmpty(_statusMessage)) return;
            GUI.Box(new Rect(Screen.width * 0.5f - 300, Screen.height - 58, 600, 38), _statusMessage, _panelStyle);
        }

        private void DrawOpeningPanel()
        {
            Rect box = CenteredRect(560, 240);
            GUI.Box(box, "DREAMS OF BLOOD — PROLOGUE", _panelStyle);
            GUI.Label(new Rect(box.x + 20, box.y + 44, box.width - 40, 126), OpeningBeats[_openingStep], _labelStyle);

            if (GUI.Button(new Rect(box.x + 20, box.y + 185, 120, 35), "Skip"))
            {
                ClosePanel();
            }

            string nextLabel = _openingStep < OpeningBeats.Length - 1 ? "Next" : "Begin Day 1";
            if (GUI.Button(new Rect(box.x + box.width - 150, box.y + 185, 130, 35), nextLabel))
            {
                _openingStep++;
                if (_openingStep >= OpeningBeats.Length)
                {
                    ClosePanel();
                }
            }
        }

        private void DrawMallPanel(GameStateManager gsm)
        {
            Rect box = CenteredRect(520, 360);
            GUI.Box(box, $"FLOOR 0 — MALL COUNTER (Money: ${gsm.Money})", _panelStyle);

            float y = box.y + 40;
            if (gsm.Database != null)
            {
                for (int i = 0; i < gsm.Database.items.Count; i++)
                {
                    ItemDefinitionSO item = gsm.Database.items[i];
                    if (item == null || !item.soldInMall) continue;

                    GUI.Label(new Rect(box.x + 20, y, 320, 28), $"{item.displayName} (${item.price}) — {item.description}");
                    if (GUI.Button(new Rect(box.x + 360, y, 130, 26), "Buy"))
                    {
                        if (gsm.TrySpendMoney(item.price))
                        {
                            gsm.AddItem(item.itemId, 1);
                            gsm.AdvanceActionSlot(false);
                            gsm.Notify($"Bought {item.displayName} for ${item.price}.");
                        }
                        else
                        {
                            gsm.Notify("Not enough money.");
                        }
                    }
                    y += 38;
                }
            }

            if (gsm.GetItemCount("pliers") > 0 && gsm.GetItemCount("wire") > 0)
            {
                if (GUI.Button(new Rect(box.x + 20, y + 10, 260, 32), "Combine Pliers + Wire -> Lockpick"))
                {
                    gsm.TryCombineItems("pliers", "wire");
                }
            }

            if (GUI.Button(new Rect(box.x + box.width - 120, box.y + box.height - 45, 100, 30), "Close"))
            {
                ClosePanel();
            }
        }

        private void DrawInventoryPanel(GameStateManager gsm)
        {
            Rect box = CenteredRect(560, 420);
            GUI.Box(box, "INVENTORY & SKILLS", _panelStyle);

            float y = box.y + 38;
            GUI.Label(new Rect(box.x + 20, y, 240, 22), "<b>Items:</b>");
            y += 24;
            if (gsm.Database != null)
            {
                for (int i = 0; i < gsm.Database.items.Count; i++)
                {
                    ItemDefinitionSO item = gsm.Database.items[i];
                    if (item == null) continue;
                    int count = gsm.GetItemCount(item.itemId);
                    if (count <= 0) continue;

                    GUI.Label(new Rect(box.x + 20, y, 250, 24), $"{item.displayName} x{count}");
                    if (item.isConsumable && GUI.Button(new Rect(box.x + 280, y, 90, 22), "Use"))
                    {
                        gsm.UseConsumable(item.itemId);
                    }
                    y += 28;
                }
            }

            if (gsm.GetItemCount("pliers") > 0 && gsm.GetItemCount("wire") > 0)
            {
                if (GUI.Button(new Rect(box.x + 20, y, 250, 28), "Combine Pliers + Wire -> Lockpick"))
                {
                    gsm.TryCombineItems("pliers", "wire");
                }
            }

            float sy = box.y + 38;
            GUI.Label(new Rect(box.x + 390, sy, 150, 22), "<b>Skills:</b>");
            sy += 24;
            foreach (SkillType st in System.Enum.GetValues(typeof(SkillType)))
            {
                GUI.Label(new Rect(box.x + 390, sy, 160, 22), $"{st}: Lv {gsm.GetSkillLevel(st)} ({gsm.GetSkillUses(st)} uses)");
                sy += 24;
            }

            if (GUI.Button(new Rect(box.x + box.width - 120, box.y + box.height - 45, 100, 30), "Close"))
            {
                ClosePanel();
            }
        }

        private void DrawDialoguePanel(GameStateManager gsm)
        {
            TenantDefinitionSO tenant = gsm.Database?.GetTenant(_activeTenantId);
            if (tenant == null)
            {
                ClosePanel();
                return;
            }

            int trust = gsm.GetTrust(tenant.tenantId);
            Rect box = CenteredRect(580, 360);
            GUI.Box(box, $"{tenant.roleTitle} (Trust: {trust})", _panelStyle);
            GUI.Label(new Rect(box.x + 20, box.y + 44, box.width - 40, 116), _dialogueResponse, _labelStyle);

            float by = box.y + 180;
            if (GUI.Button(new Rect(box.x + 20, by, 170, 34), "Friendly Chat (+Trust)"))
            {
                int gain = gsm.Config != null ? gsm.Config.friendlyChatTrustGain : 1;
                gsm.ModifyTrust(tenant.tenantId, gain);
                gsm.AdvanceActionSlot(false);
                _dialogueResponse = tenant.friendlyChatLine;
                CheckResident3Secret(gsm, tenant);
            }

            if (GUI.Button(new Rect(box.x + 205, by, 180, 34), $"Pose as Detective (Diff {tenant.interrogationDifficulty})"))
            {
                gsm.MarkInvestigated();
                bool ok = gsm.RollSkillCheck(SkillType.Interrogation, tenant.interrogationDifficulty, 0, out int chance, out int roll);
                if (ok)
                {
                    _dialogueResponse = $"{tenant.detectiveSuccessLine} (Roll {roll} <= {chance}%)";
                    if (!string.IsNullOrEmpty(tenant.grantedClueId)) gsm.AddClue(tenant.grantedClueId);
                }
                else
                {
                    int loss = gsm.Config != null ? gsm.Config.failedCheckTrustLoss : 1;
                    gsm.ModifyTrust(tenant.tenantId, -loss);
                    _dialogueResponse = $"{tenant.detectiveFailLine} (Roll {roll} > {chance}%, Trust -{loss})";
                }
            }

            int bribeCost = tenant.isPolice
                ? (gsm.Config != null ? gsm.Config.copBribeCost : 20)
                : (gsm.Config != null ? gsm.Config.tenantBribeCost : 10);

            if (GUI.Button(new Rect(box.x + 395, by, 165, 34), $"Bribe (${bribeCost})"))
            {
                if (!gsm.TrySpendMoney(bribeCost))
                {
                    _dialogueResponse = $"You need ${bribeCost} to bribe {tenant.roleTitle}.";
                }
                else
                {
                    gsm.MarkInvestigated();
                    int diff = gsm.Config != null ? gsm.Config.defaultBribeDifficulty : 10;
                    bool ok = gsm.RollSkillCheck(SkillType.Bribe, diff, 0, out int chance, out int roll);
                    if (ok)
                    {
                        _dialogueResponse = $"{tenant.bribeSuccessLine} (Roll {roll} <= {chance}%)";
                        if (!string.IsNullOrEmpty(tenant.grantedClueId)) gsm.AddClue(tenant.grantedClueId);
                    }
                    else
                    {
                        int loss = gsm.Config != null ? gsm.Config.failedCheckTrustLoss : 1;
                        gsm.ModifyTrust(tenant.tenantId, -loss);
                        _dialogueResponse = $"They pocketed your ${bribeCost} and said nothing! (Roll {roll} > {chance}%, Trust -{loss})";
                    }
                }
            }

            if (GUI.Button(new Rect(box.x + box.width - 120, box.y + box.height - 45, 100, 30), "Leave"))
            {
                ClosePanel();
            }
        }

        private void CheckResident3Secret(GameStateManager gsm, TenantDefinitionSO tenant)
        {
            int threshold = gsm.Config != null ? gsm.Config.resident3LookoutTrustThreshold : 3;
            if (tenant.tenantId == "resident_3" && gsm.GetTrust(tenant.tenantId) >= threshold)
            {
                if (!string.IsNullOrEmpty(tenant.secretClueId)) gsm.AddClue(tenant.secretClueId);
                if (!string.IsNullOrEmpty(tenant.secretRevealLine)) _dialogueResponse = tenant.secretRevealLine;
            }
        }

        private void DrawCaseBoardPanel(GameStateManager gsm)
        {
            Rect box = CenteredRect(660, 470);
            GUI.Box(box, "CASE BOARD — LINK CLUES & ACCUSE", _panelStyle);

            GUI.Label(new Rect(box.x + 20, box.y + 34, box.width - 40, 24), "Select clues (2 = Theory, 3+ pointing to one suspect = Strong Theory):", _labelStyle);

            _caseScroll = GUI.BeginScrollView(new Rect(box.x + 20, box.y + 60, box.width - 40, 230), _caseScroll, new Rect(0, 0, box.width - 70, Mathf.Max(220, gsm.CollectedClueIds.Count * 32)));
            if (gsm.CollectedClueIds.Count == 0)
            {
                GUI.Label(new Rect(10, 10, box.width - 90, 40), "No clues collected yet. Search Flat 1B (Floor 1), Police Trash (Floor 0), Trash Chute (Floor 2), or question NPCs.");
            }
            float y = 5;
            foreach (string clueId in gsm.CollectedClueIds)
            {
                ClueDefinitionSO clue = gsm.Database?.GetClue(clueId);
                string label = clue != null
                    ? $"[{clue.category}] {clue.title} (-> {clue.linkedSuspectId}): {clue.description}"
                    : clueId;

                bool selected = _selectedClues.Contains(clueId);
                bool next = GUI.Toggle(new Rect(5, y, box.width - 80, 26), selected, label);
                if (next && !selected) _selectedClues.Add(clueId);
                else if (!next && selected) _selectedClues.Remove(clueId);
                y += 30;
            }
            GUI.EndScrollView();

            int matchingCount = CountMatchingSelectedClues(gsm, _selectedSuspectId);
            int minTheory = gsm.Config != null ? gsm.Config.minCluesForTheory : 2;
            int minStrong = gsm.Config != null ? gsm.Config.minCluesForStrongTheory : 3;

            string theoryStatus = matchingCount >= minStrong
                ? $"STRONG THEORY against {_selectedSuspectId} ({matchingCount} clues) — READY TO ACCUSE"
                : (matchingCount >= minTheory ? $"Theory against {_selectedSuspectId} ({matchingCount}/{minStrong} clues)" : $"Select {minStrong}+ clues pointing to a suspect");

            GUI.Label(new Rect(box.x + 20, box.y + 300, box.width - 40, 24), theoryStatus);

            float sx = box.x + 20;
            if (gsm.Database != null)
            {
                for (int i = 0; i < gsm.Database.tenants.Count; i++)
                {
                    TenantDefinitionSO t = gsm.Database.tenants[i];
                    if (t == null || !t.isSuspect) continue;
                    string btnLabel = _selectedSuspectId == t.tenantId ? $"* {t.roleTitle} *" : t.roleTitle;
                    if (GUI.Button(new Rect(sx, box.y + 335, 145, 32), btnLabel))
                    {
                        _selectedSuspectId = t.tenantId;
                    }
                    sx += 155;
                }
            }

            GUI.enabled = matchingCount >= minStrong;
            if (GUI.Button(new Rect(box.x + 20, box.y + 410, 220, 40), "ACCUSE SUSPECT"))
            {
                ClosePanel();
                gsm.AccuseSuspect(_selectedSuspectId);
            }
            GUI.enabled = true;

            if (GUI.Button(new Rect(box.x + box.width - 120, box.y + 415, 100, 32), "Close"))
            {
                ClosePanel();
            }
        }

        private int CountMatchingSelectedClues(GameStateManager gsm, string suspectId)
        {
            if (gsm.Database == null) return 0;
            int count = 0;
            foreach (string id in _selectedClues)
            {
                ClueDefinitionSO c = gsm.Database.GetClue(id);
                if (c != null && c.linkedSuspectId == suspectId) count++;
            }
            return count;
        }

        private void DrawDebugPanel(GameStateManager gsm)
        {
            Rect box = CenteredRect(420, 340);
            GUI.Box(box, "DEBUG PANEL (F1)", _panelStyle);

            GUI.Label(new Rect(box.x + 20, box.y + 35, 100, 24), "Day:");
            _dbgDay = GUI.TextField(new Rect(box.x + 130, box.y + 35, 80, 24), _dbgDay);

            GUI.Label(new Rect(box.x + 20, box.y + 65, 100, 24), "Money:");
            _dbgMoney = GUI.TextField(new Rect(box.x + 130, box.y + 65, 80, 24), _dbgMoney);

            GUI.Label(new Rect(box.x + 20, box.y + 95, 100, 24), "Energy:");
            _dbgEnergy = GUI.TextField(new Rect(box.x + 130, box.y + 95, 80, 24), _dbgEnergy);

            GUI.Label(new Rect(box.x + 20, box.y + 125, 100, 24), "Suspicion:");
            _dbgSuspicion = GUI.TextField(new Rect(box.x + 130, box.y + 125, 80, 24), _dbgSuspicion);

            GUI.Label(new Rect(box.x + 20, box.y + 155, 100, 24), "Killer Aggro:");
            _dbgAggro = GUI.TextField(new Rect(box.x + 130, box.y + 155, 80, 24), _dbgAggro);

            if (GUI.Button(new Rect(box.x + 20, box.y + 195, 160, 30), "Apply Stats"))
            {
                int.TryParse(_dbgDay, out int d);
                int.TryParse(_dbgMoney, out int m);
                int.TryParse(_dbgEnergy, out int e);
                int.TryParse(_dbgSuspicion, out int s);
                int.TryParse(_dbgAggro, out int a);
                gsm.DebugSetStats(d, m, e, s, a);
            }

            if (GUI.Button(new Rect(box.x + 200, box.y + 195, 190, 30), "Grant All Clues"))
            {
                if (gsm.Database != null)
                {
                    for (int i = 0; i < gsm.Database.clues.Count; i++)
                    {
                        if (gsm.Database.clues[i] != null) gsm.AddClue(gsm.Database.clues[i].clueId);
                    }
                }
            }

            if (GUI.Button(new Rect(box.x + 20, box.y + 235, 160, 30), "Save Day Start")) gsm.SaveDayStart();
            if (GUI.Button(new Rect(box.x + 200, box.y + 235, 190, 30), "Load Day Start")) gsm.LoadDayStart();

            if (GUI.Button(new Rect(box.x + box.width - 120, box.y + box.height - 45, 100, 30), "Close"))
            {
                ClosePanel();
            }
        }

        private static Rect CenteredRect(float w, float h)
        {
            return new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        }

        private static bool WasKeyPressed(Key newKey, KeyCode legacyKey)
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current[newKey].wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(legacyKey);
#else
            return false;
#endif
        }
    }
}

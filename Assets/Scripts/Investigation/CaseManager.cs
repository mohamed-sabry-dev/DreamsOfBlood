using System;
using System.Collections.Generic;
using DreamsOfBlood.Core;
using DreamsOfBlood.UI;
using UnityEngine;

namespace DreamsOfBlood.Investigation
{
    public class CaseManager : MonoBehaviour
    {
        public static CaseManager Instance { get; private set; }

        [SerializeField] private int requiredClueCount = 4;
        [SerializeField] private int pointsPerClue = 250;
        [SerializeField] private List<string> collectedClueIds = new List<string>();

        private readonly HashSet<string> _collectedSet = new HashSet<string>();
        private float _startTime;
        private bool _caseResolved;

        public int CollectedCount => _collectedSet.Count;
        public int RequiredClueCount => requiredClueCount;
        public int VictimCluesFound { get; private set; }
        public int KillerCluesFound { get; private set; }
        public bool HasEnoughEvidence => _collectedSet.Count >= requiredClueCount;

        public event Action<ClueItem> OnClueCollected;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            _startTime = Time.time;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public bool CollectClue(ClueItem clue)
        {
            if (clue == null || string.IsNullOrWhiteSpace(clue.ClueId) || !_collectedSet.Add(clue.ClueId))
            {
                return false;
            }

            collectedClueIds.Add(clue.ClueId);
            if (clue.SourceApartment == ClueSource.VictimApartment)
            {
                VictimCluesFound++;
            }
            else
            {
                KillerCluesFound++;
            }

            GameStateManager.Instance?.AddClue(clue.ClueId);
            OnClueCollected?.Invoke(clue);
            return true;
        }

        public bool CollectClueById(string clueId)
        {
            if (string.IsNullOrWhiteSpace(clueId) || !_collectedSet.Add(clueId))
            {
                return false;
            }

            collectedClueIds.Add(clueId);
            GameStateManager.Instance?.AddClue(clueId);
            OnClueCollected?.Invoke(null);
            return true;
        }

        public void SubmitCase(bool validAccusation = true)
        {
            if (_caseResolved)
            {
                return;
            }

            _caseResolved = true;
            float elapsed = Mathf.Max(0f, Time.time - _startTime);
            int score = _collectedSet.Count * pointsPerClue;

            PlayerPrefs.SetInt(UIManager.LastScorePrefKey, score);
            PlayerPrefs.SetFloat(UIManager.LastTimeSecondsPrefKey, elapsed);
            PlayerPrefs.Save();

            SceneFlowManager flow = SceneFlowManager.Instance != null
                ? SceneFlowManager.Instance
                : FindFirstObjectByType<SceneFlowManager>();

            if (flow == null)
            {
                return;
            }

            if (validAccusation && HasEnoughEvidence)
            {
                flow.LoadLevelWonScene();
            }
            else
            {
                flow.LoadLevelLostScene();
            }
        }
    }
}

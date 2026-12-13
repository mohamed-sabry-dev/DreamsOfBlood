using System;
using UnityEngine;

namespace DreamsOfBlood.Mall
{
    public enum MallItemId
    {
        Flashlight = 0,
        Lockpick = 1,
        ForensicKit = 2,
        CameraFilm = 3
    }

    public class MallPurchases : MonoBehaviour
    {
        public static MallPurchases Instance { get; private set; }

        [SerializeField] private bool hasFlashlight;
        [SerializeField] private bool hasLockpick;
        [SerializeField] private bool hasForensicKit;
        [SerializeField] private bool hasCameraFilm;

        public event Action<MallItemId> OnItemPurchased;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public bool HasItem(MallItemId item)
        {
            switch (item)
            {
                case MallItemId.Flashlight: return hasFlashlight;
                case MallItemId.Lockpick: return hasLockpick;
                case MallItemId.ForensicKit: return hasForensicKit;
                case MallItemId.CameraFilm: return hasCameraFilm;
                default: return false;
            }
        }

        public bool Buy(MallItemId item)
        {
            if (HasItem(item))
            {
                return false;
            }

            SetFlag(item, true);
            OnItemPurchased?.Invoke(item);
            return true;
        }

        public void ResetAll()
        {
            hasFlashlight = false;
            hasLockpick = false;
            hasForensicKit = false;
            hasCameraFilm = false;
        }

        private void SetFlag(MallItemId item, bool value)
        {
            switch (item)
            {
                case MallItemId.Flashlight: hasFlashlight = value; break;
                case MallItemId.Lockpick: hasLockpick = value; break;
                case MallItemId.ForensicKit: hasForensicKit = value; break;
                case MallItemId.CameraFilm: hasCameraFilm = value; break;
            }
        }
    }
}

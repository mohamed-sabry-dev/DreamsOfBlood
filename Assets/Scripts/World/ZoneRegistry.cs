using System;
using DreamsOfBlood.Core;
using UnityEngine;

namespace DreamsOfBlood.World
{
    public enum ZoneId
    {
        Mall = 0,
        VictimApartment = 1,
        KillerApartment = 2,
        PoliceStation = 3
    }

    [Serializable]
    public struct ZoneAnchor
    {
        public ZoneId zone;
        public Transform anchor;
    }

    public class ZoneRegistry : MonoBehaviour
    {
        public static ZoneRegistry Instance { get; private set; }
        public static ZoneId? PendingZone { get; private set; }

        [SerializeField] private Transform playerRoot;
        [SerializeField] private ZoneAnchor[] anchors = Array.Empty<ZoneAnchor>();

        public static void SetPendingZone(ZoneId zone)
        {
            PendingZone = zone;
        }

        public void ConfigureAnchors(Transform player, ZoneAnchor[] newAnchors)
        {
            playerRoot = player;
            anchors = newAnchors ?? Array.Empty<ZoneAnchor>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (PendingZone.HasValue)
            {
                ZoneId zone = PendingZone.Value;
                PendingZone = null;
                TeleportPlayer(zone);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public Transform GetAnchor(ZoneId zone)
        {
            for (int i = 0; i < anchors.Length; i++)
            {
                if (anchors[i].zone == zone)
                {
                    return anchors[i].anchor;
                }
            }
            return null;
        }

        public bool TeleportPlayer(ZoneId zone)
        {
            Transform anchor = GetAnchor(zone);
            Transform target = ResolvePlayer();
            if (anchor == null || target == null)
            {
                return false;
            }

            TeleportTransform(target, anchor.position, anchor.rotation);
            GameStateManager.Instance?.SetCurrentZone(zone);
            return true;
        }

        public static bool TeleportActivePlayer(ZoneId zone)
        {
            if (Instance != null)
            {
                return Instance.TeleportPlayer(zone);
            }

            ZoneRegistry registry = FindFirstObjectByType<ZoneRegistry>();
            return registry != null && registry.TeleportPlayer(zone);
        }

        public static void TeleportTransform(Transform target, Vector3 position, Quaternion rotation)
        {
            if (target == null)
            {
                return;
            }

            CharacterController cc = target.GetComponent<CharacterController>();
            bool wasEnabled = cc != null && cc.enabled;
            if (wasEnabled)
            {
                cc.enabled = false;
            }

            target.SetPositionAndRotation(position, rotation);
            Physics.SyncTransforms();

            if (wasEnabled)
            {
                cc.enabled = true;
            }
        }

        private Transform ResolvePlayer()
        {
            if (playerRoot != null)
            {
                return playerRoot;
            }

            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null)
            {
                playerRoot = tagged.transform;
                return playerRoot;
            }

            Player.PlayerController pc = FindFirstObjectByType<Player.PlayerController>();
            if (pc != null)
            {
                playerRoot = pc.transform;
            }
            return playerRoot;
        }
    }
}

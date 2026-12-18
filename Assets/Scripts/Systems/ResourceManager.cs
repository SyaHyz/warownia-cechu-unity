using System;
using System.Collections.Generic;
using UnityEngine;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Systems
{
    [Serializable]
    public struct ResourceAmount
    {
        public ResourceType type;
        public int amount;
    }

    /// <summary>
    /// Settlement-wide Resource Manager for all raw and processed resources (Tier 1-3).
    /// Non-invasively mirrors Wood with existing VillageGameManager.storedWood so current TestWioska mechanics keep working seamlessly.
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        public int startingGold = 50;

        private readonly Dictionary<ResourceType, int> _stock = new Dictionary<ResourceType, int>();
        private int _lastSyncedVillageWood = -1;

        private void Awake()
        {
            foreach (ResourceType rt in Enum.GetValues(typeof(ResourceType)))
            {
                _stock[rt] = 0;
            }
            _stock[ResourceType.Gold] = startingGold;
        }

        private void LateUpdate()
        {
            // Keep ResourceType.Wood transparently synced with legacy VillageGameManager.storedWood
            VillageGameManager vgm = VillageGameManager.Instance;
            if (vgm != null && vgm.storedWood != _lastSyncedVillageWood)
            {
                int prev = Get(ResourceType.Wood);
                _stock[ResourceType.Wood] = vgm.storedWood;
                _lastSyncedVillageWood = vgm.storedWood;
                int delta = vgm.storedWood - prev;
                if (delta != 0)
                {
                    WarowniaEventBus.RaiseResourceChanged(ResourceType.Wood, vgm.storedWood, delta);
                }
            }
        }

        public int Get(ResourceType type)
        {
            if (type == ResourceType.Wood && VillageGameManager.Instance != null) return VillageGameManager.Instance.storedWood;
            return _stock.TryGetValue(type, out int val) ? val : 0;
        }

        public void Add(ResourceType type, int amount)
        {
            if (amount <= 0) return;

            if (type == ResourceType.Wood && VillageGameManager.Instance != null)
            {
                VillageGameManager.Instance.AddStoredWood(amount);
                _lastSyncedVillageWood = VillageGameManager.Instance.storedWood;
                _stock[ResourceType.Wood] = _lastSyncedVillageWood;
                WarowniaEventBus.RaiseResourceChanged(ResourceType.Wood, _lastSyncedVillageWood, amount);
                return;
            }

            int next = Get(type) + amount;
            _stock[type] = next;
            WarowniaEventBus.RaiseResourceChanged(type, next, amount);
        }

        public bool HasEnough(ResourceAmount[] costs)
        {
            if (costs == null) return true;
            for (int i = 0; i < costs.Length; i++)
            {
                if (Get(costs[i].type) < costs[i].amount) return false;
            }
            return true;
        }

        public bool TryConsume(ResourceType type, int amount)
        {
            if (amount <= 0) return true;
            if (Get(type) < amount) return false;

            if (type == ResourceType.Wood && VillageGameManager.Instance != null)
            {
                if (!VillageGameManager.Instance.ConsumeStoredWood(amount)) return false;
                _lastSyncedVillageWood = VillageGameManager.Instance.storedWood;
                _stock[ResourceType.Wood] = _lastSyncedVillageWood;
                WarowniaEventBus.RaiseResourceChanged(ResourceType.Wood, _lastSyncedVillageWood, -amount);
                return true;
            }

            int next = Get(type) - amount;
            _stock[type] = next;
            WarowniaEventBus.RaiseResourceChanged(type, next, -amount);
            return true;
        }

        public bool TryConsumeAll(ResourceAmount[] costs)
        {
            if (!HasEnough(costs)) return false;
            if (costs == null) return true;
            for (int i = 0; i < costs.Length; i++)
            {
                TryConsume(costs[i].type, costs[i].amount);
            }
            return true;
        }

        public List<ResourceAmount> ExportSnapshot()
        {
            var list = new List<ResourceAmount>();
            foreach (var kv in _stock)
            {
                if (kv.Value > 0) list.Add(new ResourceAmount { type = kv.Key, amount = kv.Value });
            }
            return list;
        }

        public void ImportSnapshot(List<ResourceAmount> entries)
        {
            if (entries == null) return;
            foreach (var e in entries)
            {
                _stock[e.type] = Mathf.Max(0, e.amount);
                WarowniaEventBus.RaiseResourceChanged(e.type, _stock[e.type], 0);
            }
        }
    }
}

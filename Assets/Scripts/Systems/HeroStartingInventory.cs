using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Systems
{
    [Serializable]
    public class WarowniaSaveData
    {
        public int version = 1;
        public HeroClassId chosenClass = HeroClassId.Witcher;
        public List<ResourceAmount> resources = new List<ResourceAmount>();
        public List<string> equippedItems = new List<string>();
    }

    /// <summary>
    /// Listens to HeroClassSelectionController.OnClassConfirmed, equips the chosen class's
    /// 4 starting items, computes class machine-synergy multipliers, and supports JSON Save/Load.
    /// </summary>
    public class HeroStartingInventory : MonoBehaviour
    {
        public HeroClassData ActiveClassData { get; private set; }
        public IReadOnlyList<StartingEquipmentItem> StartingGear => _gear;

        private readonly List<StartingEquipmentItem> _gear = new List<StartingEquipmentItem>(4);

        private string SavePath => Path.Combine(Application.persistentDataPath, "warownia_save.json");

        private void OnEnable()
        {
            HeroClassSelectionController.OnClassConfirmed += HandleClassConfirmed;
        }

        private void OnDisable()
        {
            HeroClassSelectionController.OnClassConfirmed -= HandleClassConfirmed;
        }

        private void HandleClassConfirmed(HeroClassData data)
        {
            if (data == null) return;
            ActiveClassData = data;
            _gear.Clear();
            if (data.startingEquipment != null)
            {
                for (int i = 0; i < data.startingEquipment.Length; i++)
                {
                    _gear.Add(data.startingEquipment[i]);
                }
            }
            WarowniaEventBus.RaiseInventoryChanged();
        }

        /// <summary>
        /// Returns speed multiplier for Witcher-Create machines based on the active Hero Class synergy.
        /// </summary>
        public float GetMachineSpeedMultiplier(MachineCategory category)
        {
            if (ActiveClassData == null) return 1.0f;
            switch (ActiveClassData.classId)
            {
                case HeroClassId.Witcher:
                    return category == MachineCategory.Alchemy ? 1.35f : 1.0f;
                case HeroClassId.Sorceress:
                    return 1.25f; // Arcane efficiency aura across settlement machines
                case HeroClassId.Scout:
                    return category == MachineCategory.Lumber ? 1.25f : 1.0f;
                case HeroClassId.Knight:
                    return category == MachineCategory.Metallurgy ? 1.25f : 1.0f;
                default:
                    return 1.0f;
            }
        }

        public void SaveGame(ResourceManager resources)
        {
            WarowniaSaveData save = new WarowniaSaveData
            {
                chosenClass = ActiveClassData != null ? ActiveClassData.classId : HeroClassId.Witcher,
                resources = resources != null ? resources.ExportSnapshot() : new List<ResourceAmount>()
            };
            for (int i = 0; i < _gear.Count; i++)
            {
                save.equippedItems.Add(_gear[i].itemName);
            }
            File.WriteAllText(SavePath, JsonUtility.ToJson(save, true));
        }

        public bool TryLoadGame(ResourceManager resources, HeroClassSelectionController classCtrl)
        {
            if (!File.Exists(SavePath)) return false;
            string json = File.ReadAllText(SavePath);
            WarowniaSaveData save = JsonUtility.FromJson<WarowniaSaveData>(json);
            if (save == null) return false;

            if (resources != null) resources.ImportSnapshot(save.resources);
            if (classCtrl != null) classCtrl.ApplyClassById(save.chosenClass);
            return true;
        }
    }
}

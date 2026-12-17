using System;
using UnityEngine;
using WarowniaCechu.Systems;

namespace WarowniaCechu.Core
{
    /// <summary>
    /// Central decoupled Event Bus connecting all Corporation departments
    /// (Resources, Kinetic Machines, Starting Inventory, NPCs, Day/Night & Winter)
    /// without coupling scripts across folders.
    /// </summary>
    public static class WarowniaEventBus
    {
        public static event Action<ResourceType, int, int> OnResourceChanged;      // (type, newAmount, delta)
        public static event Action<int, int> OnKineticNetworkChanged;              // (producedSU, consumedSU)
        public static event Action<string, ResourceType, int> OnMachineProcessed;  // (machineId, outputType, amount)
        public static event Action OnInventoryChanged;
        public static event Action<bool, int> OnTimeOfDayChanged;                  // (isNight, dayNumber)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnResourceChanged = null;
            OnKineticNetworkChanged = null;
            OnMachineProcessed = null;
            OnInventoryChanged = null;
            OnTimeOfDayChanged = null;
        }

        public static void RaiseResourceChanged(ResourceType type, int newAmount, int delta)
            => OnResourceChanged?.Invoke(type, newAmount, delta);

        public static void RaiseKineticNetworkChanged(int producedSu, int consumedSu)
            => OnKineticNetworkChanged?.Invoke(producedSu, consumedSu);

        public static void RaiseMachineProcessed(string machineId, ResourceType output, int amount)
            => OnMachineProcessed?.Invoke(machineId, output, amount);

        public static void RaiseInventoryChanged()
            => OnInventoryChanged?.Invoke();

        public static void RaiseTimeOfDayChanged(bool isNight, int dayNumber)
            => OnTimeOfDayChanged?.Invoke(isNight, dayNumber);
    }
}

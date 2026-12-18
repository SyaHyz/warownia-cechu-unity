using System.Collections.Generic;
using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.Systems
{
    /// <summary>A node of the mechanical drive network (water wheel produces SU, machines consume SU).</summary>
    public interface IKineticNode
    {
        int ProducedSu { get; }
        int DemandSu { get; }
    }

    /// <summary>
    /// Settlement-wide kinetic network ("Siła Uciągu", SU). Stage 2 = one shared network:
    /// every built generator feeds every working machine; if demand exceeds supply, all machines slow down proportionally.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class KineticNetwork
    {
        private static readonly List<IKineticNode> Nodes = new List<IKineticNode>();
        private static int _lastFrame = -1;
        private static int _lastProduced = -1;
        private static int _lastDemand = -1;

        public static int Produced { get; private set; }
        public static int Demand { get; private set; }

        /// <summary>0..1 share of the requested power that the network can deliver right now.</summary>
        public static float Satisfaction
        {
            get
            {
                if (Produced <= 0) return 0f;
                if (Demand <= 0) return 1f;
                return Mathf.Clamp01(Produced / (float)Demand);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Nodes.Clear();
            _lastFrame = -1;
            _lastProduced = -1;
            _lastDemand = -1;
            Produced = 0;
            Demand = 0;
        }

        public static void Register(IKineticNode node)
        {
            if (node != null && !Nodes.Contains(node)) Nodes.Add(node);
            _lastFrame = -1;
        }

        public static void Unregister(IKineticNode node)
        {
            Nodes.Remove(node);
            _lastFrame = -1;
        }

        public static void EnsureFresh()
        {
            if (_lastFrame == Time.frameCount) return;
            _lastFrame = Time.frameCount;

            int produced = 0;
            int demand = 0;
            for (int i = 0; i < Nodes.Count; i++)
            {
                produced += Nodes[i].ProducedSu;
                demand += Nodes[i].DemandSu;
            }
            Produced = produced;
            Demand = demand;

            if (produced != _lastProduced || demand != _lastDemand)
            {
                _lastProduced = produced;
                _lastDemand = demand;
                WarowniaEventBus.RaiseKineticNetworkChanged(produced, demand);
            }
        }
    }
}

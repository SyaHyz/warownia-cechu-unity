using UnityEngine;

namespace WarowniaCechu.Systems
{
    /// <summary>
    /// Water wheel: produces SU as soon as it is fully built (component is enabled by MachineBuildSite when the 3rd stage is paid).
    /// The wheel sprite (this transform) spins; splash particles run while producing.
    /// </summary>
    public class WaterwheelGenerator : MonoBehaviour, IKineticNode
    {
        public int suOutput = 32;
        public float rotationDegPerSecond = 38f;
        public ParticleSystem splashFx;

        public int ProducedSu => enabled ? suOutput : 0;
        public int DemandSu => 0;

        private void OnEnable()
        {
            KineticNetwork.Register(this);
            if (splashFx != null) splashFx.Play();
        }

        private void OnDisable()
        {
            KineticNetwork.Unregister(this);
            if (splashFx != null) splashFx.Stop();
        }

        private void Update()
        {
            transform.Rotate(0f, 0f, -rotationDegPerSecond * Time.deltaTime);
        }
    }
}

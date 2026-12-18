using UnityEngine;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Systems
{
    /// <summary>
    /// Automatic processing machine (sawmill, charcoal kiln, ...). Pulls inputs from the settlement storage (ResourceManager),
    /// needs kinetic power (SU) if the recipe asks for it, animates its parts and pushes outputs back to the stock.
    /// [E] nearby toggles the machine on/off. Starts DISABLED and is enabled by MachineBuildSite when fully built.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class ProcessingMachine : MonoBehaviour, IKineticNode
    {
        public string machineName = "Tartak";
        public MachineRecipeData recipe;
        public bool switchedOn = true;
        public float interactRadius = 2.5f;
        public Transform promptAnchor;

        [Header("Animowane części")]
        public Transform sawFrame;
        public float sawAmplitude = 0.10f;
        public float sawSpeed = 9f;
        public Transform[] gears;
        public float gearDegPerSecond = 150f;
        public ParticleSystem workFx;

        public int ProducedSu => 0;
        public int DemandSu => (switchedOn && recipe != null && (_cycleActive || CanStart())) ? recipe.requiredSu : 0;
        public float Progress01 => (recipe != null && recipe.processSeconds > 0f) ? Mathf.Clamp01(_progress / recipe.processSeconds) : 0f;

        private ResourceManager _rm;
        private HeroStartingInventory _inv;
        private VillageHeroController _hero;
        private bool _cycleActive;
        private float _progress;
        private float _activity;
        private float _sawPhase;
        private Vector3 _sawBase;

        private void OnEnable()
        {
            KineticNetwork.Register(this);
        }

        private void OnDisable()
        {
            KineticNetwork.Unregister(this);
            if (workFx != null)
            {
                var em = workFx.emission;
                em.enabled = false;
            }
        }

        private void Start()
        {
            _rm = FindAnyObjectByType<ResourceManager>();
            _inv = FindAnyObjectByType<HeroStartingInventory>();
            _hero = FindAnyObjectByType<VillageHeroController>();
            if (sawFrame != null) _sawBase = sawFrame.localPosition;
            if (workFx != null)
            {
                workFx.Play();
                var em = workFx.emission;
                em.enabled = false;
            }
        }

        private bool CanStart()
        {
            if (recipe == null) return false;
            if (_rm == null) _rm = FindAnyObjectByType<ResourceManager>();
            return _rm != null && _rm.HasEnough(recipe.inputs);
        }

        private void Update()
        {
            if (recipe == null) return;
            KineticNetwork.EnsureFresh();

            float power = recipe.requiredSu <= 0 ? 1f : KineticNetwork.Satisfaction;

            if (switchedOn && !_cycleActive && power > 0f && CanStart())
            {
                if (_rm.TryConsumeAll(recipe.inputs))
                {
                    _cycleActive = true;
                    _progress = 0f;
                }
            }

            float target = (switchedOn && _cycleActive && power > 0f) ? power : 0f;
            _activity = Mathf.MoveTowards(_activity, target, Time.deltaTime * 2.5f);

            if (_cycleActive && switchedOn)
            {
                float mult = _inv != null ? _inv.GetMachineSpeedMultiplier(recipe.category) : 1f;
                _progress += Time.deltaTime * power * mult;
                if (_progress >= recipe.processSeconds) FinishCycle();
            }

            Animate();
            HandleInteraction();
        }

        private void FinishCycle()
        {
            _cycleActive = false;
            _progress = 0f;
            Vector3 popup = (promptAnchor != null ? promptAnchor.position : transform.position + Vector3.up * 2f);
            if (recipe.outputs != null)
            {
                for (int i = 0; i < recipe.outputs.Length; i++)
                {
                    ResourceAmount o = recipe.outputs[i];
                    _rm.Add(o.type, o.amount);
                    WarowniaEventBus.RaiseMachineProcessed(recipe.recipeId, o.type, o.amount);
                    FloatingWorldText.Spawn(popup + new Vector3(0f, 0.35f * i, 0f), $"+{o.amount} {ResourceNamesPl.Get(o.type)}", new Color(0.98f, 0.9f, 0.62f, 1f));
                }
            }
        }

        private void Animate()
        {
            if (sawFrame != null)
            {
                _sawPhase += Time.deltaTime * sawSpeed * _activity;
                sawFrame.localPosition = _sawBase + new Vector3(0f, Mathf.Sin(_sawPhase) * sawAmplitude, 0f);
            }
            if (gears != null)
            {
                for (int i = 0; i < gears.Length; i++)
                {
                    if (gears[i] == null) continue;
                    float dir = (i % 2 == 0) ? -1f : 1f;
                    gears[i].Rotate(0f, 0f, dir * gearDegPerSecond * _activity * Time.deltaTime);
                }
            }
            if (workFx != null)
            {
                var em = workFx.emission;
                em.enabled = _activity > 0.05f;
            }
        }

        private void HandleInteraction()
        {
            if (_hero == null) _hero = FindAnyObjectByType<VillageHeroController>();
            if (_hero == null || !_hero.enabled) return;
            if (Vector2.Distance(_hero.transform.position, transform.position) > interactRadius) return;

            VillageHudController hud = VillageHudController.Instance;
            Vector3 anchor = promptAnchor != null ? promptAnchor.position : transform.position + Vector3.up * 2f;
            if (hud != null) hud.ShowPrompt(anchor, BuildStatusText());

            if (Input.GetKeyDown(KeyCode.E) && !_hero.IsBusy)
            {
                switchedOn = !switchedOn;
            }
        }

        private string BuildStatusText()
        {
            if (!switchedOn) return $"[E] Uruchom: {machineName}";
            if (recipe.requiredSu > 0 && KineticNetwork.Satisfaction <= 0f) return $"{machineName}: brak napędu";
            if (!_cycleActive && !CanStart()) return $"{machineName}: brak surowców";
            int pct = Mathf.RoundToInt(Progress01 * 100f);
            return $"[E] Stop: {machineName} {pct}%";
        }
    }
}

using System;
using UnityEngine;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Systems
{
    [Serializable]
    public class BuildStageVisual
    {
        public Sprite sprite;
        public Vector3 localScale = Vector3.one;
        public Color tint = Color.white;
    }

    /// <summary>
    /// 3-stage construction site for a machine (water wheel, sawmill, kiln).
    /// Hero presses [E] nearby to pay <see cref="woodPerStage"/> wood per stage (carried wood first, then storage).
    /// When the 3rd stage is paid, the finished sprite appears and all animated parts / machine components are switched on.
    /// Does not touch the existing ConstructionSite / hero code: it only reads hero position + busy flag.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class MachineBuildSite : MonoBehaviour
    {
        public string machineName = "Maszyna";
        public int woodPerStage = 2;
        public float interactRadius = 2.5f;
        public Transform promptAnchor;

        public SpriteRenderer body;
        [Tooltip("Visual for 0, 1 and 2 paid stages")]
        public BuildStageVisual[] stages = new BuildStageVisual[3];
        public Sprite completedSprite;
        public Vector3 completedScale = Vector3.one;

        public Behaviour[] enableOnComplete;
        public GameObject[] activateOnComplete;

        public int StagesDone { get; private set; }
        public bool IsComplete => StagesDone >= 3;

        private VillageHeroController _hero;

        private void Start()
        {
            _hero = FindAnyObjectByType<VillageHeroController>();
            ApplyVisual();
        }

        private void Update()
        {
            if (IsComplete) return;
            if (_hero == null) _hero = FindAnyObjectByType<VillageHeroController>();
            if (_hero == null || !_hero.enabled) return;

            float dist = Vector2.Distance(_hero.transform.position, transform.position);
            if (dist > interactRadius) return;

            VillageGameManager gm = VillageGameManager.Instance;
            VillageHudController hud = VillageHudController.Instance;
            if (gm == null) return;

            int available = gm.heroCarriedWood + gm.storedWood;
            Vector3 anchor = promptAnchor != null ? promptAnchor.position : transform.position + Vector3.up * 2f;
            bool canPay = available >= woodPerStage;

            if (hud != null)
            {
                hud.ShowPrompt(anchor, canPay
                    ? $"[E] Buduj: {machineName} ({StagesDone}/3)"
                    : $"{machineName} {StagesDone}/3: brak drewna ({available}/{woodPerStage})");
            }

            if (Input.GetKeyDown(KeyCode.E) && !_hero.IsBusy && canPay)
            {
                if (gm.ConsumeWoodForBuild(woodPerStage))
                {
                    StagesDone++;
                    gm.SpawnDust(transform.position + new Vector3(0f, 0.3f, 0f));
                    ApplyVisual();
                    if (IsComplete) Complete();
                }
            }
        }

        private void ApplyVisual()
        {
            if (body == null) return;
            if (IsComplete)
            {
                body.sprite = completedSprite;
                body.transform.localScale = completedScale;
                body.color = Color.white;
                return;
            }
            int idx = Mathf.Clamp(StagesDone, 0, stages.Length - 1);
            BuildStageVisual v = stages[idx];
            if (v == null) return;
            if (v.sprite != null) body.sprite = v.sprite;
            body.transform.localScale = v.localScale;
            body.color = v.tint;
        }

        private void Complete()
        {
            if (enableOnComplete != null)
            {
                for (int i = 0; i < enableOnComplete.Length; i++)
                    if (enableOnComplete[i] != null) enableOnComplete[i].enabled = true;
            }
            if (activateOnComplete != null)
            {
                for (int i = 0; i < activateOnComplete.Length; i++)
                    if (activateOnComplete[i] != null) activateOnComplete[i].SetActive(true);
            }
            VillageGameManager.Instance?.SpawnDust(transform.position + new Vector3(0.4f, 0.4f, 0f));
            VillageGameManager.Instance?.SpawnDust(transform.position + new Vector3(-0.4f, 0.2f, 0f));
            FloatingWorldText.Spawn(transform.position + new Vector3(0f, 2.2f, 0f), $"{machineName} gotowe!", new Color(1f, 0.86f, 0.5f, 1f));
        }
    }
}

using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// 3-stage construction site built strictly from Tiny Swords sprites:
    /// Stage 0 (0/3): cleared plot with Wood Resource + Tool_01 mallet + Rock markers
    /// Stage 1 (1/3): House3 + stacked wood + mallet
    /// Stage 2 (2/3): House2 + wood log
    /// Stage 3 (3/3): Completed House1 + spawns autonomous WorkerPawn!
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ConstructionSite : MonoBehaviour
    {
        public int woodRequired = 3;
        public int woodDeposited = 0;
        public float interactRadius = 2.5f;

        public GameObject stage0Visual;
        public GameObject stage1Visual;
        public GameObject stage2Visual;
        public GameObject stage3Visual;

        public GameObject workerPrefab;
        public Vector3 workerSpawnOffset = new Vector3(0f, -1.55f, 0f);

        private bool _workerSpawned;
        private VillageWorkerAI _spawnedWorker;

        public bool IsComplete => woodDeposited >= woodRequired;
        public VillageWorkerAI SpawnedWorker => _spawnedWorker;

        private void Awake()
        {
            RefreshStageVisuals();
        }

        public bool TryDepositWood()
        {
            if (IsComplete || VillageGameManager.Instance == null) return false;
            if (!VillageGameManager.Instance.ConsumeWoodForBuild(1)) return false;

            woodDeposited++;
            RefreshStageVisuals();
            VillageGameManager.Instance.SpawnDust(transform.position + new Vector3(0f, -0.2f, 0f));

            if (IsComplete && !_workerSpawned)
            {
                SpawnWorker();
            }
            return true;
        }

        private void SpawnWorker()
        {
            _workerSpawned = true;
            if (workerPrefab == null) return;
            Vector3 spawnPos = transform.position + workerSpawnOffset;
            GameObject go = Instantiate(workerPrefab, spawnPos, Quaternion.identity);
            go.name = "WorkerPawn";
            _spawnedWorker = go.GetComponent<VillageWorkerAI>();
            VillageGameManager.Instance?.SpawnDust(spawnPos);
        }

        public void RefreshStageVisuals()
        {
            int stage = Mathf.Clamp(woodDeposited, 0, 3);
            if (stage0Visual != null) stage0Visual.SetActive(stage == 0);
            if (stage1Visual != null) stage1Visual.SetActive(stage == 1);
            if (stage2Visual != null) stage2Visual.SetActive(stage == 2);
            if (stage3Visual != null) stage3Visual.SetActive(stage >= 3);
        }

        public string GetPromptLabel()
        {
            if (IsComplete) return "";
            int available = VillageGameManager.Instance != null
                ? VillageGameManager.Instance.heroCarriedWood + VillageGameManager.Instance.storedWood
                : 0;
            return available > 0
                ? $"[E] Buduj chatę ({woodDeposited}/{woodRequired})"
                : $"Potrzeba drewna ({woodDeposited}/{woodRequired})";
        }
    }
}

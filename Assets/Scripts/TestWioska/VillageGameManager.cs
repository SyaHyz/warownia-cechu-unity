using System;
using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.TestWioska
{
    public class VillageGameManager : MonoBehaviour
    {
        public static VillageGameManager Instance { get; private set; }

        public int storedWood = 0;
        public int heroCarriedWood = 0;
        public GameObject dustPuffPrefab;

        public event Action OnWoodChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddHeroCarriedWood(int amount)
        {
            heroCarriedWood = Mathf.Max(0, heroCarriedWood + amount);
            OnWoodChanged?.Invoke();
        }

        public int DepositHeroWoodToStorage()
        {
            if (heroCarriedWood <= 0) return 0;
            int amt = heroCarriedWood;
            heroCarriedWood = 0;
            storedWood += amt;
            ProceduralAudio.Instance?.PlayCoin();
            OnWoodChanged?.Invoke();
            return amt;
        }

        public void AddStoredWood(int amount)
        {
            storedWood = Mathf.Max(0, storedWood + amount);
            ProceduralAudio.Instance?.PlayCoin();
            OnWoodChanged?.Invoke();
        }

        public bool ConsumeWoodForBuild(int amount)
        {
            if (heroCarriedWood + storedWood < amount) return false;

            int fromHero = Mathf.Min(heroCarriedWood, amount);
            heroCarriedWood -= fromHero;
            int remaining = amount - fromHero;
            if (remaining > 0) storedWood -= remaining;

            ProceduralAudio.Instance?.PlayBuild();
            OnWoodChanged?.Invoke();
            return true;
        }

        public bool ConsumeStoredWood(int amount)
        {
            // Used by automated machines: takes ONLY from storage (never from the wood the hero is carrying), silently.
            if (amount <= 0) return true;
            if (storedWood < amount) return false;
            storedWood -= amount;
            OnWoodChanged?.Invoke();
            return true;
        }

        public void SpawnDust(Vector3 worldPos)
        {
            if (dustPuffPrefab == null) return;
            GameObject fx = Instantiate(dustPuffPrefab, worldPos, Quaternion.identity);
            SpriteRenderer sr = fx.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 8500;
        }
    }
}

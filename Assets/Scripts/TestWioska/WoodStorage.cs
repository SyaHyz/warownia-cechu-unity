using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(VillageYSort))]
    public class WoodStorage : MonoBehaviour
    {
        public Vector3 dropOffset = new Vector3(0f, -1.65f, 0f);
        public float interactRadius = 2.6f;

        public Vector3 DropWorldPosition => transform.position + dropOffset;

        public int DepositFromHero()
        {
            if (VillageGameManager.Instance == null) return 0;
            int deposited = VillageGameManager.Instance.DepositHeroWoodToStorage();
            if (deposited > 0)
            {
                VillageGameManager.Instance.SpawnDust(DropWorldPosition + new Vector3(0f, 0.3f, 0f));
            }
            return deposited;
        }

        public void DepositFromWorker(int amount)
        {
            if (VillageGameManager.Instance == null) return;
            VillageGameManager.Instance.AddStoredWood(amount);
            VillageGameManager.Instance.SpawnDust(DropWorldPosition + new Vector3(0f, 0.3f, 0f));
        }
    }
}

using UnityEngine;

namespace WarowniaCechu.Systems
{
    public enum MachineCategory
    {
        Lumber     = 0, // Tartak, Mielerz
        Food       = 1, // Młyn Wiatrakowy, Piec
        Metallurgy = 2, // Kruszarka, Dymarka, Kuźnia
        Alchemy    = 3  // Moździerz, Alembik
    }

    /// <summary>
    /// Data-driven ScriptableObject for any medieval "Witcher Create" processing machine recipe
    /// (e.g. Sawmill: 1 Wood -> 2 Planks, 5s, -12 SU; Charcoal Kiln: 2 Wood -> 2 Charcoal, 10s, 0 SU).
    /// </summary>
    [CreateAssetMenu(fileName = "Recipe_", menuName = "Warownia Cechu/Przepis Maszyny", order = 2)]
    public class MachineRecipeData : ScriptableObject
    {
        public string recipeId;
        public string displayNamePl;
        public MachineCategory category;

        [Header("Napęd Mechaniczny (SU — Siła Uciągu)")]
        [Min(0)] public int requiredSu = 12;
        [Min(0.5f)] public float processSeconds = 5f;

        [Header("Wejście -> Wyjście")]
        public ResourceAmount[] inputs;
        public ResourceAmount[] outputs;
    }
}

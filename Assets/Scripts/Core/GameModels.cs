using System;

namespace WarowniaCechu.Core
{
    [Serializable]
    public class GameStateData
    {
        public int version = 4;
        public int gold = 120;      // Oreny
        public int wood = 0;        // Drewno
        public int wheat = 0;       // Zboże

        public float heroWorldX = 0.55f;
        public float heroWorldY = -0.15f;

        public bool soundEnabled = true;
        public bool musicEnabled = true;
    }
}

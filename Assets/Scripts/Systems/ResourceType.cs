namespace WarowniaCechu.Systems
{
    /// <summary>
    /// Canonical resources for Warownia Cechu ("Witcher Create" processing chains, Tier 1-3).
    /// </summary>
    public enum ResourceType
    {
        Gold        = 0,  // Oreny
        Wood        = 1,  // Drewno (kłody)
        Planks      = 2,  // Deski (Tartak wodny)
        Charcoal    = 3,  // Węgiel drzewny (Mielerz)
        Wheat       = 4,  // Pszenica (Pole)
        Flour       = 5,  // Mąka (Młyn / Wiatrak)
        Bread       = 6,  // Chleb / Zapasy (Piec / Karczma)
        Stone       = 7,  // Kamień
        IronOre     = 8,  // Ruda żelaza / srebra
        CrushedOre  = 9,  // Kruszona ruda (Kruszarka wodna)
        SteelIngot  = 10, // Sztaba stali (Dymarka)
        SilverIngot = 11, // Sztaba srebra (Dymarka)
        Herbs       = 12, // Zioła
        HerbExtract = 13, // Miazga ziołowa (Moździerz wodny)
        Elixir      = 14  // Eliksiry / Oleje / Petardy (Alembik)
    }

    public static class ResourceNamesPl
    {
        public static string Get(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Gold:        return "Oreny";
                case ResourceType.Wood:        return "Drewno";
                case ResourceType.Planks:      return "Deski";
                case ResourceType.Charcoal:    return "Węgiel drzewny";
                case ResourceType.Wheat:       return "Pszenica";
                case ResourceType.Flour:       return "Mąka";
                case ResourceType.Bread:       return "Zapasy (Chleb)";
                case ResourceType.Stone:       return "Kamień";
                case ResourceType.IronOre:     return "Ruda";
                case ResourceType.CrushedOre:  return "Kruszona ruda";
                case ResourceType.SteelIngot:  return "Sztaba stali";
                case ResourceType.SilverIngot: return "Sztaba srebra";
                case ResourceType.Herbs:       return "Zioła";
                case ResourceType.HerbExtract: return "Ekstrakt ziół";
                case ResourceType.Elixir:      return "Eliksiry";
                default:                       return type.ToString();
            }
        }
    }
}

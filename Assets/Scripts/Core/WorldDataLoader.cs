using UnityEngine;

namespace WarowniaCechu.Core
{
    public static class WorldDataLoader
    {
        private static WorldDataContainer _cached;

        public static WorldDataContainer Load()
        {
            if (_cached != null) return _cached;

            TextAsset jsonAsset = Resources.Load<TextAsset>("world_data");
            if (jsonAsset == null)
            {
                Debug.LogError("[Warownia Cechu] Brak pliku Assets/Resources/world_data.json!");
                return new WorldDataContainer();
            }

            _cached = JsonUtility.FromJson<WorldDataContainer>(jsonAsset.text);
            return _cached;
        }
    }
}

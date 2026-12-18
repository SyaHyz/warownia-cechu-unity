using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Systems
{
    /// <summary>
    /// Compact Polish HUD for the machine economy (built at runtime under the existing VillageHUD canvas):
    /// - top-left under the wood counter: Deski / Węgiel / Napęd (SU),
    /// - bottom-centre: 4 starting-equipment slots of the chosen hero class.
    /// Sits BELOW the class-selection overlay in the sibling order.
    /// </summary>
    public class MachineHudController : MonoBehaviour
    {
        private Text _statsText;
        private readonly List<Image> _slotIcons = new List<Image>();
        private readonly List<Text> _slotLabels = new List<Text>();
        private ResourceManager _rm;
        private HeroStartingInventory _inv;
        private float _nextRefresh;
        private Font _font;

        private void Start()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _rm = FindAnyObjectByType<ResourceManager>();
            _inv = FindAnyObjectByType<HeroStartingInventory>();
            BuildStatsPanel();
            BuildEquipmentBar();
            RefreshEquipment();
            RefreshStats();
        }

        private void OnEnable()
        {
            WarowniaEventBus.OnInventoryChanged += RefreshEquipment;
        }

        private void OnDisable()
        {
            WarowniaEventBus.OnInventoryChanged -= RefreshEquipment;
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + 0.2f;
            KineticNetwork.EnsureFresh();
            RefreshStats();
        }

        private void RefreshStats()
        {
            if (_statsText == null) return;
            if (_rm == null) _rm = FindAnyObjectByType<ResourceManager>();
            int planks = _rm != null ? _rm.Get(ResourceType.Planks) : 0;
            int coal = _rm != null ? _rm.Get(ResourceType.Charcoal) : 0;
            _statsText.text = $"Deski: {planks}    Węgiel: {coal}\nNapęd: {KineticNetwork.Produced} / {KineticNetwork.Demand} SU";
        }

        private void RefreshEquipment()
        {
            if (_inv == null) _inv = FindAnyObjectByType<HeroStartingInventory>();
            if (_inv == null) return;
            for (int i = 0; i < _slotIcons.Count; i++)
            {
                bool has = i < _inv.StartingGear.Count && _inv.StartingGear[i].icon != null;
                _slotIcons[i].enabled = has;
                if (has) _slotIcons[i].sprite = _inv.StartingGear[i].icon;
                _slotLabels[i].text = i < _inv.StartingGear.Count ? _inv.StartingGear[i].itemName.Replace("\n", " ") : "";
            }
        }

        private void BuildStatsPanel()
        {
            GameObject panel = MakePanel("MachineStatsPanel", transform, new Color(0.24f, 0.17f, 0.11f, 0.92f));
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -104f);
            rt.sizeDelta = new Vector2(400f, 84f);
            panel.transform.SetSiblingIndex(0);

            GameObject txt = new GameObject("StatsText", typeof(RectTransform), typeof(Text), typeof(Outline));
            txt.transform.SetParent(panel.transform, false);
            RectTransform trt = txt.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(14f, 4f);
            trt.offsetMax = new Vector2(-14f, -4f);
            _statsText = txt.GetComponent<Text>();
            _statsText.font = _font;
            _statsText.fontSize = 24;
            _statsText.fontStyle = FontStyle.Bold;
            _statsText.alignment = TextAnchor.MiddleLeft;
            _statsText.color = new Color(0.98f, 0.93f, 0.8f, 1f);
            Outline ol = txt.GetComponent<Outline>();
            ol.effectColor = new Color(0.08f, 0.05f, 0.03f, 1f);
            ol.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private void BuildEquipmentBar()
        {
            GameObject bar = MakePanel("StartingEquipmentBar", transform, new Color(0.2f, 0.14f, 0.1f, 0.88f));
            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 16f);
            rt.sizeDelta = new Vector2(4 * 104f + 24f, 108f);
            bar.transform.SetSiblingIndex(0);

            for (int i = 0; i < 4; i++)
            {
                GameObject slot = MakePanel($"Slot_{i}", bar.transform, new Color(0.78f, 0.68f, 0.5f, 1f));
                RectTransform srt = slot.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0f, 0.5f);
                srt.anchorMax = new Vector2(0f, 0.5f);
                srt.pivot = new Vector2(0f, 0.5f);
                srt.anchoredPosition = new Vector2(14f + i * 104f, 10f);
                srt.sizeDelta = new Vector2(80f, 80f);

                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(slot.transform, false);
                RectTransform irt = ic.GetComponent<RectTransform>();
                irt.anchorMin = Vector2.zero;
                irt.anchorMax = Vector2.one;
                irt.offsetMin = new Vector2(6f, 6f);
                irt.offsetMax = new Vector2(-6f, -6f);
                Image img = ic.GetComponent<Image>();
                img.preserveAspect = true;
                img.enabled = false;
                _slotIcons.Add(img);

                GameObject lb = new GameObject("Label", typeof(RectTransform), typeof(Text));
                lb.transform.SetParent(bar.transform, false);
                RectTransform lrt = lb.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0f, 0f);
                lrt.anchorMax = new Vector2(0f, 0f);
                lrt.pivot = new Vector2(0f, 0f);
                lrt.anchoredPosition = new Vector2(10f + i * 104f, 2f);
                lrt.sizeDelta = new Vector2(92f, 18f);
                Text t = lb.GetComponent<Text>();
                t.font = _font;
                t.fontSize = 13;
                t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter;
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.color = new Color(0.96f, 0.9f, 0.76f, 1f);
                _slotLabels.Add(t);
            }
        }

        private static GameObject MakePanel(string name, Transform parent, Color fill)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = fill;
            Outline ol = go.GetComponent<Outline>();
            ol.effectColor = new Color(0.08f, 0.05f, 0.03f, 1f);
            ol.effectDistance = new Vector2(2f, -2f);
            return go;
        }
    }
}

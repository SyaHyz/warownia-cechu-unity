using System;
using UnityEngine;
using UnityEngine.UI;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// uGUI view component for a single Gwent/Witcher-style parchment class card
    /// on the Hero Class Selection screen.
    /// </summary>
    public class HeroClassCardView : MonoBehaviour
    {
        public HeroClassData classData;
        public Button cardButton;
        public Image selectionGlowBorder;
        public Image bannerImage;
        public Image crestImage;
        public Image portraitImage;
        public Text titleText;
        public Text factionText;
        public Text[] statLabels;
        public Image[] statDiamonds; // 4 rows x 5 diamonds = 20 images (row * 5 + col)
        public Text traitTitleText;
        public Text traitBodyText;
        public Text settlementTitleText;
        public Text settlementBodyText;
        public Image settlementPreviewImage;

        private Action<HeroClassData> _onClick;

        public void Bind(HeroClassData data, Sprite filledDiamond, Sprite emptyDiamond, Action<HeroClassData> onClick)
        {
            classData = data;
            _onClick = onClick;

            if (cardButton != null)
            {
                cardButton.onClick.RemoveAllListeners();
                cardButton.onClick.AddListener(() => _onClick?.Invoke(classData));
            }

            if (data == null) return;

            if (bannerImage != null) bannerImage.color = data.primaryColor;
            if (crestImage != null && data.crestSprite != null)
            {
                crestImage.sprite = data.crestSprite;
                crestImage.preserveAspect = true;
            }
            if (portraitImage != null && data.portraitSprite != null)
            {
                portraitImage.sprite = data.portraitSprite;
                portraitImage.preserveAspect = false;
            }
            if (titleText != null)
            {
                titleText.text = data.displayName.ToUpperInvariant();
                titleText.color = Color.Lerp(data.primaryColor, new Color(0.14f, 0.08f, 0.06f, 1f), 0.35f);
            }
            if (factionText != null) factionText.text = data.factionName;

            if (data.stats != null && statLabels != null && statDiamonds != null)
            {
                for (int r = 0; r < Math.Min(4, data.stats.Length); r++)
                {
                    if (r < statLabels.Length && statLabels[r] != null)
                        statLabels[r].text = data.stats[r].statName + ":";

                    int val = Mathf.Clamp(data.stats[r].value, 0, 5);
                    for (int c = 0; c < 5; c++)
                    {
                        int idx = r * 5 + c;
                        if (idx >= statDiamonds.Length || statDiamonds[idx] == null) continue;
                        bool filled = c < val;
                        statDiamonds[idx].sprite = filled ? filledDiamond : emptyDiamond;
                        statDiamonds[idx].color = filled ? data.primaryColor : new Color(0.45f, 0.38f, 0.30f, 0.65f);
                    }
                }
            }

            if (traitTitleText != null) traitTitleText.text = $"Cecha: {data.traitTitle}";
            if (traitBodyText != null) traitBodyText.text = data.traitSummary;
            if (settlementTitleText != null) settlementTitleText.text = $"Styl osady: {data.settlementStyleName}";
            if (settlementBodyText != null) settlementBodyText.text = data.settlementStyleSubtitle;

            if (settlementPreviewImage != null && data.completedHouseSprite != null)
            {
                settlementPreviewImage.sprite = data.completedHouseSprite;
                settlementPreviewImage.preserveAspect = true;
            }
        }

        public void SetSelected(bool selected)
        {
            if (selectionGlowBorder != null)
            {
                selectionGlowBorder.enabled = selected;
                if (classData != null)
                {
                    selectionGlowBorder.color = Color.Lerp(classData.highlightColor, new Color(0.98f, 0.78f, 0.40f, 1f), 0.45f);
                }
            }

            transform.localScale = selected ? new Vector3(1.035f, 1.035f, 1f) : Vector3.one;
        }
    }
}

using UnityEngine;

namespace WarowniaCechu.World
{
    /// <summary>
    /// Builds crisp comic-ink runtime sprites for the Witcher hero, quest markers, banners, and pickups.
    /// </summary>
    public static class ProceduralSprites
    {
        public static Sprite CreateWitcherSprite(Color cloakColor, Color trimColor)
        {
            const int w = 64;
            const int h = 80;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.08f, 0.06f, 0.05f, 1f);
            Color steel = new Color(0.84f, 0.87f, 0.91f, 1f);
            Color silver = new Color(0.93f, 0.78f, 0.45f, 1f);
            Color skin = new Color(0.90f, 0.80f, 0.69f, 1f);
            Color hair = new Color(0.92f, 0.90f, 0.86f, 1f);
            Color boots = new Color(0.15f, 0.11f, 0.08f, 1f);

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, clear);

            // Ground shadow
            DrawEllipse(tex, 32, 9, 16, 6, new Color(0.05f, 0.04f, 0.03f, 0.45f));

            // Crossed swords behind back
            DrawLine(tex, 20, 68, 44, 34, 4, ink);
            DrawLine(tex, 20, 68, 44, 34, 2, steel);
            DrawLine(tex, 44, 68, 20, 34, 4, ink);
            DrawLine(tex, 44, 68, 20, 34, 2, silver);

            // Boots
            DrawRect(tex, 23, 10, 7, 12, boots, ink);
            DrawRect(tex, 34, 10, 7, 12, boots, ink);

            // Hooded Witcher cloak trapezoid
            for (int y = 18; y <= 50; y++)
            {
                float t = (y - 18f) / 32f;
                int halfW = Mathf.RoundToInt(Mathf.Lerp(15f, 10f, t));
                for (int x = 32 - halfW; x <= 32 + halfW; x++)
                {
                    bool border = x <= 32 - halfW + 1 || x >= 32 + halfW - 1 || y <= 19 || y >= 49;
                    bool trim = y >= 21 && y <= 23 && !border;
                    tex.SetPixel(x, y, border ? ink : (trim ? trimColor : cloakColor));
                }
            }

            // Head + white hair
            DrawCircle(tex, 32, 57, 9, ink);
            DrawCircle(tex, 32, 57, 7, skin);
            for (int y = 57; y <= 67; y++)
                for (int x = 22; x <= 42; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(32, 59));
                    if (d <= 8.8f && d >= 6.8f) tex.SetPixel(x, y, ink);
                    else if (d < 6.8f) tex.SetPixel(x, y, hair);
                }

            // Golden medallion glint
            DrawCircle(tex, 34, 45, 2, silver);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.12f), 64f);
        }

        public static Sprite CreateDiamondMarkerSprite(Color fill, Color border)
        {
            const int s = 48;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            int half = s / 2;

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    int manhattan = Mathf.Abs(x - half) + Mathf.Abs(y - half);
                    if (manhattan <= half - 2 && manhattan >= half - 6)
                        tex.SetPixel(x, y, border);
                    else if (manhattan < half - 6)
                        tex.SetPixel(x, y, fill);
                    else
                        tex.SetPixel(x, y, clear);
                }
            }
            // Golden exclamation mark in center
            DrawRect(tex, half - 2, half - 1, 5, 11, border, border);
            DrawRect(tex, half - 2, half - 8, 5, 4, border, border);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateBannerSprite(Color clothColor)
        {
            const int w = 48;
            const int h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.08f, 0.06f, 0.05f, 1f);
            Color gold = new Color(0.95f, 0.80f, 0.45f, 1f);

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, clear);

            // Pole
            DrawRect(tex, 10, 4, 4, 54, gold, ink);

            // Pennant cloth
            for (int y = 30; y <= 55; y++)
            {
                int notch = Mathf.Abs(y - 42);
                int maxX = 36 + notch / 2;
                for (int x = 14; x <= Mathf.Min(w - 2, maxX); x++)
                {
                    bool edge = y == 30 || y == 55 || x >= maxX - 1;
                    tex.SetPixel(x, y, edge ? ink : clothColor);
                }
            }
            DrawCircle(tex, 24, 42, 3, gold);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.25f, 0.08f), 64f);
        }

        public static Sprite CreatePickupSprite(string kind)
        {
            const int s = 44;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.08f, 0.06f, 0.05f, 1f);

            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    tex.SetPixel(x, y, clear);

            Color main = kind switch
            {
                "gold" => new Color(0.84f, 0.62f, 0.22f, 1f),
                "supplies" => new Color(0.45f, 0.68f, 0.42f, 1f),
                "recruits" => new Color(0.35f, 0.56f, 0.78f, 1f),
                _ => new Color(0.75f, 0.48f, 0.22f, 1f)
            };
            Color accent = new Color(0.98f, 0.87f, 0.50f, 1f);

            // Soft glow halo
            DrawCircle(tex, 22, 22, 20, new Color(main.r, main.g, main.b, 0.28f));
            DrawCircle(tex, 22, 22, 13, ink);
            DrawCircle(tex, 22, 22, 10, main);
            DrawCircle(tex, 22, 22, 5, accent);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateEncounterSprite(string kind)
        {
            const int s = 56;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.08f, 0.05f, 0.04f, 1f);
            Color gold = new Color(0.98f, 0.85f, 0.48f, 1f);

            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    tex.SetPixel(x, y, clear);

            Color core = kind switch
            {
                "monster" => new Color(0.82f, 0.24f, 0.22f, 1f),
                "merchant" => new Color(0.90f, 0.68f, 0.20f, 1f),
                "bard" => new Color(0.56f, 0.38f, 0.82f, 1f),
                _ => new Color(0.28f, 0.72f, 0.52f, 1f)
            };

            // Outer pulsing aura + ornate hexagonal/circular medallion
            DrawCircle(tex, 28, 28, 25, new Color(core.r, core.g, core.b, 0.25f));
            DrawCircle(tex, 28, 28, 18, ink);
            DrawCircle(tex, 28, 28, 15, gold);
            DrawCircle(tex, 28, 28, 12, core);

            // Center emblem (crossed slash / star)
            DrawLine(tex, 22, 22, 34, 34, 2, gold);
            DrawLine(tex, 34, 22, 22, 34, 2, gold);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateCoinIcon()
        {
            const int s = 48;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.12f, 0.08f, 0.04f, 1f);
            Color goldDark = new Color(0.72f, 0.50f, 0.14f, 1f);
            Color goldMid = new Color(0.95f, 0.76f, 0.28f, 1f);
            Color goldHi = new Color(1.0f, 0.92f, 0.58f, 1f);
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) tex.SetPixel(x, y, clear);

            DrawCircle(tex, 24, 24, 20, ink);
            DrawCircle(tex, 24, 24, 17, goldDark);
            DrawCircle(tex, 23, 25, 14, goldMid);
            DrawCircle(tex, 22, 26, 9, goldHi);
            DrawCircle(tex, 24, 24, 6, goldDark);
            DrawRect(tex, 22, 19, 4, 10, goldHi, goldHi);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 48f);
        }

        public static Sprite CreateWoodIcon()
        {
            const int s = 48;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.11f, 0.07f, 0.04f, 1f);
            Color bark = new Color(0.42f, 0.25f, 0.13f, 1f);
            Color barkHi = new Color(0.56f, 0.36f, 0.20f, 1f);
            Color cut = new Color(0.84f, 0.68f, 0.44f, 1f);
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) tex.SetPixel(x, y, clear);

            // Stacked timber logs
            DrawLine(tex, 10, 16, 36, 16, 8, ink);
            DrawLine(tex, 10, 16, 36, 16, 6, bark);
            DrawLine(tex, 12, 18, 34, 18, 2, barkHi);
            DrawCircle(tex, 10, 16, 6, ink);
            DrawCircle(tex, 10, 16, 4, cut);

            DrawLine(tex, 14, 30, 38, 30, 8, ink);
            DrawLine(tex, 14, 30, 38, 30, 6, bark);
            DrawLine(tex, 16, 32, 36, 32, 2, barkHi);
            DrawCircle(tex, 14, 30, 6, ink);
            DrawCircle(tex, 14, 30, 4, cut);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 48f);
        }

        public static Sprite CreateWheatIcon()
        {
            const int s = 48;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            Color ink = new Color(0.14f, 0.09f, 0.04f, 1f);
            Color stalk = new Color(0.76f, 0.56f, 0.18f, 1f);
            Color grain = new Color(0.96f, 0.80f, 0.30f, 1f);
            Color tie = new Color(0.58f, 0.22f, 0.14f, 1f);
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) tex.SetPixel(x, y, clear);

            // Three wheat stalks bundled
            DrawLine(tex, 24, 8, 24, 39, 3, ink);
            DrawLine(tex, 24, 8, 24, 39, 1, stalk);
            DrawLine(tex, 18, 10, 14, 34, 3, ink);
            DrawLine(tex, 18, 10, 14, 34, 1, stalk);
            DrawLine(tex, 30, 10, 34, 34, 3, ink);
            DrawLine(tex, 30, 10, 34, 34, 1, stalk);

            // Golden wheat heads
            DrawEllipse(tex, 24, 36, 5, 8, ink);
            DrawEllipse(tex, 24, 36, 3, 6, grain);
            DrawEllipse(tex, 14, 32, 4, 7, ink);
            DrawEllipse(tex, 14, 32, 2, 5, grain);
            DrawEllipse(tex, 34, 32, 4, 7, ink);
            DrawEllipse(tex, 34, 32, 2, 5, grain);

            // Red twine band
            DrawRect(tex, 16, 17, 16, 5, tie, ink);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 48f);
        }

        public static Sprite CreateSoftGlowSprite()
        {
            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float half = s * 0.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                    float a = Mathf.Clamp01(1f - d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }

        private static void DrawCircle(Texture2D tex, int cx, int cy, int r, Color col)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if (x >= 0 && y >= 0 && x < tex.width && y < tex.height)
                        if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                            tex.SetPixel(x, y, col);
        }

        private static void DrawEllipse(Texture2D tex, int cx, int cy, int rx, int ry, Color col)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
                for (int x = cx - rx; x <= cx + rx; x++)
                    if (x >= 0 && y >= 0 && x < tex.width && y < tex.height)
                    {
                        float nx = (x - cx) / (float)rx;
                        float ny = (y - cy) / (float)ry;
                        if (nx * nx + ny * ny <= 1f) tex.SetPixel(x, y, col);
                    }
        }

        private static void DrawRect(Texture2D tex, int x0, int y0, int w, int h, Color fill, Color border)
        {
            for (int y = y0; y < y0 + h; y++)
                for (int x = x0; x < x0 + w; x++)
                    if (x >= 0 && y >= 0 && x < tex.width && y < tex.height)
                    {
                        bool b = x == x0 || y == y0 || x == x0 + w - 1 || y == y0 + h - 1;
                        tex.SetPixel(x, y, b ? border : fill);
                    }
        }

        private static void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, int radius, Color col)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : i / (float)steps;
                int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                DrawCircle(tex, x, y, radius, col);
            }
        }
    }
}

using UnityEngine;

namespace StormSurvival
{
    internal static class StormIntroIllustrations
    {
        internal enum Subject
        {
            Pickaxe,
            TimberAndStone,
            Generator,
            FuelCup,
            Torch,
            Wolf
        }

        private static readonly Color32 Outline = new Color32(16, 30, 27, 255);
        private static readonly Color32 Shade = new Color32(48, 67, 62, 255);
        private static readonly Color32 DeepTeal = new Color32(69, 107, 94, 255);
        private static readonly Color32 Teal = new Color32(117, 154, 137, 255);
        private static readonly Color32 Silver = new Color32(168, 192, 177, 255);
        private static readonly Color32 Bone = new Color32(229, 225, 196, 255);
        private static readonly Color32 Bark = new Color32(99, 71, 48, 255);
        private static readonly Color32 Wood = new Color32(163, 114, 65, 255);
        private static readonly Color32 Sand = new Color32(221, 173, 105, 255);
        private static readonly Color32 Gold = new Color32(247, 192, 104, 255);
        private static readonly Color32 Ember = new Color32(190, 93, 59, 255);
        private static readonly Color32 Shadow = new Color32(21, 37, 32, 115);

        internal static Texture2D Create(Subject subject)
        {
            var plate = new Plate();
            switch (subject)
            {
                case Subject.Pickaxe: DrawPickaxe(plate); break;
                case Subject.TimberAndStone: DrawMaterials(plate); break;
                case Subject.Generator: DrawGenerator(plate); break;
                case Subject.FuelCup: DrawCup(plate); break;
                case Subject.Torch: DrawTorch(plate); break;
                case Subject.Wolf: DrawWolf(plate); break;
            }
            return plate.CreateTexture(subject + " field guide illustration");
        }

        private static void DrawPickaxe(Plate p)
        {
            p.Ellipse(Shadow, 73, 13, 50, 6);
            p.Stroke(Outline, 15, 46, 18, 95, 76);
            p.Stroke(Bark, 11, 46, 18, 95, 76);
            p.Stroke(Wood, 7, 44, 19, 93, 77);
            p.Stroke(Sand, 1.6f, 47, 25, 86, 72);
            p.Stroke(Bone, 1.05f, 65, 42, 76, 54);
            p.Stroke(Shade, 2, 42, 21, 48, 16);
            p.Stroke(Shade, 2, 46, 25, 52, 20);
            p.Stroke(Shade, 2, 50, 29, 56, 24);

            p.Polygon(Outline, 34, 66, 48, 81, 62, 91, 81, 97, 98, 94, 115, 87, 127, 74, 132, 55,
                116, 68, 96, 77, 78, 81, 58, 74, 44, 68);
            p.Polygon(Teal, 38, 68, 53, 82, 67, 91, 81, 94, 96, 92, 115, 84, 125, 73, 129, 60,
                115, 71, 97, 79, 76, 84, 57, 76);
            p.Polygon(Silver, 38, 68, 52, 81, 65, 87, 80, 91, 96, 89, 114, 82, 125, 72, 129, 60,
                116, 71, 96, 79, 77, 85, 56, 76);
            p.Polygon(Bone, 39, 68, 53, 81, 67, 90, 81, 94, 97, 92, 115, 84, 126, 72,
                113, 80, 96, 86, 80, 89, 64, 85);
            p.Stroke(Shade, 6.6f, 85, 82, 96, 75);
            p.Stroke(Silver, 2.1f, 85, 83, 96, 77);
            p.Stroke(DeepTeal, 1, 55, 79, 61, 80, 66, 85);
            p.Stroke(DeepTeal, 1, 105, 81, 111, 78);
        }

        private static void DrawMaterials(Plate p)
        {
            p.Ellipse(Shadow, 72, 17, 62, 7);
            Log(p, 99, 52, 39, 77, 13);
            Log(p, 67, 37, 18, 60, 14);
            Log(p, 95, 32, 47, 53, 16);
            Rock(p, 91, 22, 1f);
            Rock(p, 115, 19, .65f);
            Rock(p, 125, 24, .4f);
        }

        private static void Log(Plate p, float x, float y, float tailX, float tailY, float radius)
        {
            p.Stroke(Outline, radius * 2 + 3f, x, y, tailX, tailY);
            p.Stroke(Bark, radius * 2, x, y, tailX, tailY);
            p.Stroke(Wood, radius * .48f, x - 2, y + radius * .61f, tailX - 2, tailY + radius * .61f);
            p.Stroke(Sand, 1, x - 6, y + radius * .91f, tailX - 4, tailY + radius * .90f);
            p.Stroke(Outline, 1.2f, x - 3, y - radius * .60f, tailX + 4, tailY - radius * .60f);
            p.Stroke(Outline, 1, x - 11, y - radius * .10f, tailX + 9, tailY - radius * .10f);
            p.Ellipse(Outline, x, y, radius * .77f + 1f, radius + 1f);
            p.Ellipse(Sand, x, y, radius * .77f, radius);
            p.Ellipse(Wood, x - .8f, y, radius * .54f, radius * .74f);
            p.Ellipse(Sand, x - .5f, y, radius * .44f, radius * .61f);
            p.Ellipse(Wood, x - 1.6f, y + 1, radius * .27f, radius * .39f);
            p.Ellipse(Sand, x - 1.7f, y + 1.1f, radius * .20f, radius * .28f);
            p.Stroke(Bark, 1.1f, x + radius * .73f, y + 2, x + radius * .36f, y + 2,
                x + radius * .20f, y + 4);
        }

        private static void Rock(Plate p, float x, float y, float scale)
        {
            p.TransformedPolygon(Outline, x, y, scale, -14, -5, -19, 4, -15, 14, -3, 16, 7, 16, 16, 5, 15, -4, 3, -8);
            p.TransformedPolygon(Teal, x, y, scale, -13, -4, -17, 4, -14, 12, -3, 14, 6, 14, 14, 5, 13, -3, 3, -6);
            p.TransformedPolygon(Silver, x, y, scale, -13, 12, -3, 14, 6, 14, 14, 5, 0, 4, -8, 5);
            p.TransformedPolygon(DeepTeal, x, y, scale, -17, 4, -8, 5, 0, 4, 3, -6, -13, -4);
            p.TransformedPolygon(Shade, x, y, scale, 0, 4, 14, 5, 13, -3, 3, -6);
        }

        private static void DrawGenerator(Plate p)
        {
            p.Ellipse(Shadow, 72, 14, 57, 8);
            p.Stroke(Outline, 8, 39, 20, 27, 32, 27, 79, 38, 89, 100, 89, 119, 74, 119, 28, 106, 19, 39, 20);
            p.Stroke(Silver, 5, 39, 20, 27, 32, 27, 79, 38, 89, 100, 89, 119, 74, 119, 28, 106, 19, 39, 20);
            p.Polygon(Outline, 35, 49, 35, 76, 44, 82, 100, 82, 111, 73, 111, 49);
            p.Polygon(DeepTeal, 38, 50, 38, 74, 47, 79, 99, 79, 109, 73, 109, 52);
            p.Polygon(Teal, 39, 74, 47, 79, 99, 79, 108, 73, 49, 73);
            p.Polygon(Shade, 94, 72, 109, 73, 109, 52, 94, 50);
            p.Stroke(Silver, 1.2f, 46, 74, 88, 74);
            p.Ellipse(Outline, 65, 79, 8, 3.8f);
            p.Ellipse(Bone, 65, 80, 6.3f, 2.5f);
            p.Polygon(Outline, 39, 47, 53, 53, 101, 53, 111, 45, 111, 28, 100, 23, 49, 23, 39, 31);
            p.Polygon(DeepTeal, 41, 46, 54, 50, 101, 50, 109, 45, 109, 30, 99, 25, 49, 25, 41, 32);
            p.Ellipse(Outline, 58, 38, 15, 15);
            p.Ellipse(Silver, 58, 38, 12.9f, 12.9f);
            p.Ellipse(Shade, 58, 38, 10.8f, 10.8f);
            p.Ellipse(DeepTeal, 58, 38, 4.5f, 4.5f);
            p.Stroke(Silver, 1.3f, 55, 39, 58, 43, 62, 41);
            p.Polygon(Outline, 91, 28, 91, 49, 108, 47, 108, 29);
            p.Polygon(Shade, 93, 30, 93, 47, 106, 45, 106, 31);
            p.Ellipse(Gold, 100, 41, 2.7f, 2.7f);
            p.Ellipse(Teal, 100, 35, 2.8f, 2.4f);
            p.Stroke(Teal, 3, 79, 46, 85, 46);
            p.Stroke(Teal, 3, 79, 42, 85, 42);
            p.Stroke(Teal, 3, 79, 38, 85, 38);
            p.Stroke(Teal, 3, 79, 34, 85, 34);
            p.Stroke(Outline, 7, 25, 23, 36, 15, 102, 15, 121, 24);
            p.Stroke(Silver, 3, 25, 23, 36, 15, 102, 15, 121, 24);
            p.Stroke(Bone, 2, 28, 79, 38, 89, 100, 89, 111, 82);
        }

        private static void DrawCup(Plate p)
        {
            p.Ellipse(Shadow, 72, 19, 47, 8);
            p.Stroke(Outline, 14, 96, 70, 112, 66, 118, 57, 117, 47, 106, 39, 97, 39);
            p.Stroke(DeepTeal, 10, 96, 70, 112, 66, 118, 57, 117, 47, 106, 39, 97, 39);
            p.Stroke(Silver, 2.3f, 100, 72, 114, 65, 121, 56, 119, 47);
            p.Polygon(Outline, 34, 74, 38, 32, 45, 23, 61, 19, 79, 19, 94, 23, 102, 34, 106, 73);
            p.Polygon(Teal, 38, 73, 41, 32, 47, 25, 61, 21, 79, 21, 93, 25, 99, 35, 102, 74);
            p.Polygon(DeepTeal, 83, 63, 102, 74, 99, 35, 93, 25, 79, 21, 73, 24, 82, 38);
            p.Polygon(Silver, 44, 62, 54, 59, 55, 25, 48, 27, 44, 33);
            p.Ellipse(Outline, 70, 73, 36, 14);
            p.Ellipse(Bone, 70, 74, 33.8f, 11.8f);
            p.Ellipse(Shade, 70, 74, 31, 8.4f);
            p.Ellipse(Wood, 70, 72, 28.1f, 5.4f);
            p.Ellipse(Sand, 64, 73, 14.4f, 1.8f);
            p.Stroke(Bone, 1.8f, 39, 72, 46, 65, 61, 63, 80, 63, 96, 67);
            p.Polygon(Gold, 69, 55, 65, 46, 62, 40, 63, 36, 67, 33, 73, 33, 77, 36, 78, 40, 75, 46);
            p.Stroke(Bone, 1.1f, 67, 42, 65, 38, 67, 36);
        }

        private static void DrawTorch(Plate p)
        {
            p.Ellipse(Shadow, 65, 14, 40, 7);
            p.Stroke(Outline, 13, 48, 17, 77, 60);
            p.Stroke(Bark, 9.5f, 48, 17, 77, 60);
            p.Stroke(Wood, 5.3f, 46, 18, 75, 61);
            p.Stroke(Sand, 1.3f, 51, 24, 65, 46);
            p.Polygon(Outline, 65, 52, 63, 60, 74, 75, 87, 70, 89, 62, 80, 46);
            p.Polygon(DeepTeal, 67, 52, 66, 60, 75, 73, 86, 68, 86, 61, 80, 48);
            p.Stroke(Silver, 2.2f, 67, 56, 82, 55);
            p.Stroke(Silver, 2.2f, 69, 60, 84, 59);
            p.Stroke(Silver, 2.2f, 72, 64, 86, 64);
            p.Polygon(Ember, 73, 68, 65, 76, 65, 85, 71, 95, 72, 85, 79, 89, 87, 96, 91, 104,
                98, 93, 102, 83, 100, 75, 93, 67, 82, 66);
            p.Polygon(Gold, 76, 69, 71, 77, 73, 84, 76, 79, 82, 84, 88, 92, 91, 99,
                95, 88, 98, 82, 96, 75, 91, 70, 83, 67);
            p.Polygon(Bone, 80, 70, 77, 75, 81, 77, 87, 80, 88, 87, 92, 79, 92, 73, 88, 69);
            p.Ellipse(Sand, 106, 91, 1.7f, 2);
            p.Ellipse(Gold, 62, 92, 1.2f, 1.7f);
            p.Ellipse(Bone, 104, 101, 1.2f, 1.5f);
        }

        private static void DrawWolf(Plate p)
        {
            p.Ellipse(Shadow, 72, 15, 58, 7);
            p.Polygon(Outline, 14, 32, 26, 36, 36, 47, 44, 63, 57, 70, 76, 69, 94, 78, 98, 95, 105, 86,
                114, 89, 117, 77, 127, 71, 136, 67, 134, 59, 121, 55, 108, 57, 101, 50, 99, 21, 89, 17,
                82, 20, 87, 43, 76, 40, 69, 40, 64, 21, 54, 18, 45, 19, 47, 26, 51, 41, 43, 44, 31, 31, 17, 26);
            p.Polygon(Shade, 16, 31, 28, 36, 39, 48, 45, 62, 59, 67, 67, 54, 53, 47, 43, 46, 32, 32, 18, 28);
            p.Polygon(DeepTeal, 67, 46, 67, 41, 63, 23, 54, 20, 47, 21, 52, 39, 57, 48);
            p.Polygon(DeepTeal, 92, 49, 96, 42, 96, 23, 88, 19, 82, 21, 88, 39, 84, 45);
            p.Polygon(Teal, 46, 61, 57, 68, 76, 66, 94, 76, 113, 78, 124, 68, 127, 61, 110, 59,
                100, 48, 96, 24, 88, 21, 90, 43, 79, 42, 66, 40, 61, 46, 55, 34, 50, 25, 44, 25, 47, 42, 41, 47);
            p.Polygon(Silver, 46, 61, 59, 67, 76, 66, 95, 76, 112, 77, 123, 68, 115, 62, 101, 57,
                91, 54, 75, 58, 59, 55, 49, 52);
            p.Polygon(Silver, 89, 53, 99, 65, 100, 77, 97, 92, 105, 84, 113, 87, 115, 77, 121, 71, 134, 66,
                132, 61, 123, 57, 110, 59, 101, 50, 98, 39);
            p.Polygon(Teal, 93, 74, 97, 91, 105, 84, 104, 76, 117, 75, 124, 71, 133, 67, 121, 67, 110, 63);
            p.Polygon(Shade, 98, 80, 98, 89, 103, 83, 103, 78);
            p.Polygon(Bone, 103, 60, 111, 64, 121, 64, 133, 65, 132, 61, 124, 58, 112, 58);
            p.Ellipse(Outline, 131.5f, 65.7f, 3.8f, 2.4f);
            p.Polygon(Outline, 109, 73, 116, 74, 116, 70, 112, 68);
            p.Ellipse(Gold, 113, 71.7f, 1.65f, 1.3f);
            p.Stroke(DeepTeal, 1.3f, 46, 52, 52, 55, 59, 56);
            p.Stroke(DeepTeal, 1.3f, 65, 62, 76, 63, 83, 64);
            p.Stroke(DeepTeal, 1.3f, 98, 46, 100, 53, 104, 56);
        }

        private sealed class Plate
        {
            private const int Width = 144;
            private const int Height = 108;
            private const int Samples = 2;
            private readonly Color32[] pixels = new Color32[Width * Height * Samples * Samples];

            internal void Polygon(Color32 color, params float[] points)
            {
                float minX = points[0], maxX = points[0], minY = points[1], maxY = points[1];
                for (int i = 2; i < points.Length; i += 2)
                {
                    minX = Mathf.Min(minX, points[i]);
                    maxX = Mathf.Max(maxX, points[i]);
                    minY = Mathf.Min(minY, points[i + 1]);
                    maxY = Mathf.Max(maxY, points[i + 1]);
                }

                Raster(color, minX, minY, maxX, maxY, (x, y) =>
                {
                    bool inside = false;
                    for (int i = 0, previous = points.Length - 2; i < points.Length; previous = i, i += 2)
                    {
                        float y1 = points[i + 1], y2 = points[previous + 1];
                        if ((y1 > y) != (y2 > y) && x < points[i] + (points[previous] - points[i]) * (y - y1) / (y2 - y1))
                            inside = !inside;
                    }
                    return inside;
                });
            }

            internal void TransformedPolygon(Color32 color, float x, float y, float scale, params float[] points)
            {
                for (int i = 0; i < points.Length; i += 2)
                {
                    points[i] = x + points[i] * scale;
                    points[i + 1] = y + points[i + 1] * scale;
                }
                Polygon(color, points);
            }

            internal void Ellipse(Color32 color, float x, float y, float rx, float ry)
            {
                Raster(color, x - rx, y - ry, x + rx, y + ry, (px, py) =>
                {
                    float dx = (px - x) / rx, dy = (py - y) / ry;
                    return dx * dx + dy * dy <= 1f;
                });
            }

            internal void Stroke(Color32 color, float width, params float[] points)
            {
                float radius = width * .5f;
                for (int i = 0; i < points.Length - 2; i += 2)
                {
                    float x1 = points[i], y1 = points[i + 1], x2 = points[i + 2], y2 = points[i + 3];
                    float dx = x2 - x1, dy = y2 - y1;
                    float span = dx * dx + dy * dy;
                    Raster(color, Mathf.Min(x1, x2) - radius, Mathf.Min(y1, y2) - radius,
                        Mathf.Max(x1, x2) + radius, Mathf.Max(y1, y2) + radius, (x, y) =>
                        {
                            float at = Mathf.Clamp01(((x - x1) * dx + (y - y1) * dy) / span);
                            float ox = x - (x1 + dx * at), oy = y - (y1 + dy * at);
                            return ox * ox + oy * oy <= radius * radius;
                        });
                }
            }

            private void Raster(Color32 color, float minX, float minY, float maxX, float maxY, System.Func<float, float, bool> contains)
            {
                int left = Mathf.Max(0, Mathf.FloorToInt(minX * Samples));
                int bottom = Mathf.Max(0, Mathf.FloorToInt(minY * Samples));
                int right = Mathf.Min(Width * Samples, Mathf.CeilToInt(maxX * Samples));
                int top = Mathf.Min(Height * Samples, Mathf.CeilToInt(maxY * Samples));
                for (int y = bottom; y < top; y++)
                for (int x = left; x < right; x++)
                {
                    if (contains((x + .5f) / Samples, (y + .5f) / Samples))
                        pixels[y * Width * Samples + x] = color;
                }
            }

            internal Texture2D CreateTexture(string name)
            {
                var blended = new Color32[Width * Height];
                for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    int a = 0, r = 0, g = 0, b = 0;
                    for (int sy = 0; sy < Samples; sy++)
                    for (int sx = 0; sx < Samples; sx++)
                    {
                        Color32 pixel = pixels[(y * Samples + sy) * Width * Samples + x * Samples + sx];
                        a += pixel.a;
                        r += pixel.r * pixel.a;
                        g += pixel.g * pixel.a;
                        b += pixel.b * pixel.a;
                    }
                    if (a > 0) blended[y * Width + x] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / (Samples * Samples)));
                }
                var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
                {
                    name = name,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                texture.SetPixels32(blended);
                texture.Apply(false, true);
                return texture;
            }
        }
    }
}

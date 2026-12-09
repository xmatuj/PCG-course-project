using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Tao.OpenGl;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1
    {
        // ===== Текстуры из файлов (оригинал + акварелизация) =====
        private Dictionary<string, uint> texN = new Dictionary<string, uint>();
        private Dictionary<string, uint> texF = new Dictionary<string, uint>();
        private uint fractalTex = 0;

        private uint TexN(string n) { uint id; return texN.TryGetValue(n, out id) ? id : 0u; }
        private uint TexF(string n) { uint id; return texF.TryGetValue(n, out id) ? id : 0u; }
        private uint Tex(string n) { return filterEnabled ? TexF(n) : TexN(n); }

        private string FindImage(string name)
        {
            foreach (string ext in new string[] { ".jpg", ".jpeg", ".png", ".bmp" })
            {
                string p = Path.Combine(Application.StartupPath, name + ext);
                if (File.Exists(p)) return p;
            }
            return null;
        }

        private void LoadOneTexture(string key, bool repeat, bool limit512)
        {
            string path = FindImage(key);
            if (path == null) return;
            try
            {
                using (Bitmap src = new Bitmap(path))
                {
                    int w = src.Width, h = src.Height;
                    float k = limit512 ? Math.Min(1f, 512f / Math.Max(w, h)) : 1f;
                    int nw = Math.Max(2, (int)(w * k)), nh = Math.Max(2, (int)(h * k));
                    using (Bitmap small = new Bitmap(nw, nh, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics g = Graphics.FromImage(small))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.DrawImage(src, new Rectangle(0, 0, nw, nh));
                        }
                        byte[] bgra = GetBgra(small);
                        texN[key] = UploadBgra(bgra, nw, nh, repeat);
                        texF[key] = UploadBgra(WatercolorBgra(bgra, nw, nh), nw, nh, repeat);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка текстуры " + key + ": " + ex.Message); }
        }

        private void LoadAllTextures()
        {
            foreach (string name in new string[] { "grass", "brick", "wood", "sky", "water", "skin" })
                LoadOneTexture(name, true, true);

            foreach (string name in iconKeys)
                LoadOneTexture("icon_" + name, false, false);

            using (Bitmap fb = CreateFractalBitmap(256))
                fractalTex = UploadBgra(GetBgra(fb), fb.Width, fb.Height, false);
        }

        // ===== Работа с пикселями =====
        private byte[] GetBgra(Bitmap src)
        {
            int w = src.Width, h = src.Height;
            using (Bitmap c = new Bitmap(w, h, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(c)) { g.DrawImage(src, new Rectangle(0, 0, w, h)); }
                BitmapData d = c.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                byte[] raw = new byte[w * h * 4];
                Marshal.Copy(d.Scan0, raw, 0, raw.Length);
                c.UnlockBits(d);
                return raw;
            }
        }

        private uint UploadBgra(byte[] bgra, int w, int h, bool repeat)
        {
            byte[] rgba = new byte[w * h * 4];
            for (int y = 0; y < h; y++)
            {
                int sy = h - 1 - y; // переворот по Y
                for (int x = 0; x < w; x++)
                {
                    int s = (sy * w + x) * 4, o = (y * w + x) * 4;
                    rgba[o] = bgra[s + 2]; rgba[o + 1] = bgra[s + 1]; rgba[o + 2] = bgra[s]; rgba[o + 3] = bgra[s + 3];
                }
            }
            uint id;
            Gl.glGenTextures(1, out id);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, id);
            int wrap = repeat ? Gl.GL_REPEAT : Gl.GL_CLAMP;
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, wrap);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, wrap);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexImage2D(Gl.GL_TEXTURE_2D, 0, Gl.GL_RGBA, w, h, 0, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, rgba);
            return id;
        }

        // ===== Растровый фильтр «Акварелизация» (вариант 10): медиана 3x3 ×2 + постеризация + осветление =====
        private byte[] WatercolorBgra(byte[] src, int w, int h)
        {
            byte[] a = (byte[])src.Clone();
            byte[] b = new byte[a.Length];
            Median3(a, b, w, h);
            Median3(b, a, w, h);
            for (int i = 0; i < a.Length; i += 4)
                for (int c = 0; c < 3; c++)
                {
                    int v = (a[i + c] / 32) * 32 + 16;
                    v += (255 - v) / 10;
                    a[i + c] = (byte)Math.Min(255, v);
                }
            return a;
        }

        private void Median3(byte[] src, byte[] dst, int w, int h)
        {
            int[] v = new int[9];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int o = (y * w + x) * 4;
                    for (int ch = 0; ch < 3; ch++)
                    {
                        int n = 0;
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int yy = Math.Min(h - 1, Math.Max(0, y + dy));
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int xx = Math.Min(w - 1, Math.Max(0, x + dx));
                                v[n++] = src[(yy * w + xx) * 4 + ch];
                            }
                        }
                        for (int i = 1; i < 9; i++)
                        {
                            int key = v[i], j = i - 1;
                            while (j >= 0 && v[j] > key) { v[j + 1] = v[j]; j--; }
                            v[j + 1] = key;
                        }
                        dst[o + ch] = (byte)v[4];
                    }
                    dst[o + 3] = src[o + 3];
                }
        }

        // ===== Фрактал «бинарное дерево» в текстуре (рисуется программно) =====
        private Bitmap CreateFractalBitmap(int size)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush br = new LinearGradientBrush(new Rectangle(0, 0, size, size),
                    Color.FromArgb(255, 150, 200, 255), Color.FromArgb(255, 255, 250, 210), 90f))
                    g.FillRectangle(br, 0, 0, size, size);
                DrawTreeGdi(g, size / 2f, size - 4f, size * 0.24f, 0f, 0);
                using (Pen p = new Pen(Color.FromArgb(255, 80, 50, 20), 6f))
                    g.DrawRectangle(p, 3, 3, size - 6, size - 6);
            }
            return bmp;
        }

        private void DrawTreeGdi(Graphics g, float x, float y, float len, float angle, int depth)
        {
            if (depth > 7) return;
            float rad = angle * (float)Math.PI / 180f;
            float ex = x + len * (float)Math.Sin(rad), ey = y - len * (float)Math.Cos(rad);
            float k = depth / 7f;
            using (Pen p = new Pen(Color.FromArgb(255, (int)(90 - 70 * k), (int)(55 + 120 * k), (int)(25 + 10 * k)), Math.Max(1f, 6f - depth * 0.7f)))
                g.DrawLine(p, x, y, ex, ey);
            DrawTreeGdi(g, ex, ey, len * 0.72f, angle - 25f, depth + 1);
            DrawTreeGdi(g, ex, ey, len * 0.72f, angle + 25f, depth + 1);
        }

        // ===== Текст в текстуре (кириллица, подписи, HUD) =====
        private class TexInfo { public uint id; public int w, h; }
        private Dictionary<string, TexInfo> textCache = new Dictionary<string, TexInfo>();

        private TexInfo GetTextTex(string text, int width, float fontSize)
        {
            string key = width + "|" + fontSize + "|" + text;
            TexInfo ti;
            if (textCache.TryGetValue(key, out ti)) return ti;

            using (Font f = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                int h;
                using (Bitmap m = new Bitmap(1, 1))
                using (Graphics mg = Graphics.FromImage(m))
                {
                    SizeF sz = mg.MeasureString(text, f, width - 20);
                    h = (int)Math.Ceiling(sz.Height) + 16;
                }
                using (Bitmap bmp = new Bitmap(width, h, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.Transparent);
                        using (Brush bg = new SolidBrush(Color.FromArgb(150, 20, 20, 40)))
                            g.FillRectangle(bg, 0, 0, width, h);
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        using (StringFormat sf = new StringFormat())
                        {
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;
                            g.DrawString(text, f, Brushes.White, new RectangleF(10, 8, width - 20, h - 16), sf);
                        }
                    }
                    ti = new TexInfo();
                    ti.w = width; ti.h = h;
                    ti.id = UploadBgra(GetBgra(bmp), width, h, false);
                }
            }
            textCache[key] = ti;
            return ti;
        }

        private void DrawTex2D(uint id, float x, float y, float w, float h)
        {
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, id);
            Gl.glColor4f(1f, 1f, 1f, 1f);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0, 0); Gl.glVertex2f(x, y);
            Gl.glTexCoord2f(1, 0); Gl.glVertex2f(x + w, y);
            Gl.glTexCoord2f(1, 1); Gl.glVertex2f(x + w, y + h);
            Gl.glTexCoord2f(0, 1); Gl.glVertex2f(x, y + h);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_TEXTURE_2D);
        }

        // ===== Спрайт воробья (атлас из 4 кадров) =====
        private Bitmap sparrowAtlas;
        private int spriteFrameWidth = 64, spriteFrameHeight = 64, spriteFrameCount = 4, currentSpriteFrame = 0;
        private float spriteTimer = 0f;
        private const float SPRITE_FRAME_TIME = 0.15f;
        private uint[] spriteTextures, spriteTexturesWatercolor;

        private void LoadSpriteAtlas()
        {
            try
            {
                string atlasPath = Path.Combine(Application.StartupPath, "sparrow_atlas.png");
                if (!File.Exists(atlasPath))
                {
                    MessageBox.Show("Файл sparrow_atlas.png не найден рядом с .exe", "Внимание");
                    return;
                }
                sparrowAtlas = new Bitmap(atlasPath);
                spriteFrameWidth = sparrowAtlas.Width / spriteFrameCount;
                spriteFrameHeight = sparrowAtlas.Height;

                spriteTextures = new uint[spriteFrameCount];
                spriteTexturesWatercolor = new uint[spriteFrameCount];
                for (int i = 0; i < spriteFrameCount; i++)
                {
                    using (Bitmap frame = GetSpriteFrame(sparrowAtlas, i))
                    {
                        byte[] bgra = GetBgra(frame);
                        spriteTextures[i] = UploadBgra(bgra, spriteFrameWidth, spriteFrameHeight, false);
                        spriteTexturesWatercolor[i] = UploadBgra(WatercolorBgra(bgra, spriteFrameWidth, spriteFrameHeight),
                                                                 spriteFrameWidth, spriteFrameHeight, false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки атласа: " + ex.Message);
            }
        }

        private Bitmap GetSpriteFrame(Bitmap atlas, int frameIndex)
        {
            Rectangle src = new Rectangle(frameIndex * spriteFrameWidth, 0, spriteFrameWidth, spriteFrameHeight);
            Bitmap frame = new Bitmap(spriteFrameWidth, spriteFrameHeight, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(frame))
            {
                g.DrawImage(atlas, new Rectangle(0, 0, spriteFrameWidth, spriteFrameHeight), src, GraphicsUnit.Pixel);
            }
            return frame;
        }

        // ===== Звук: эффекты через MCI (звучат одновременно), фон через SoundPlayer =====
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder ret, int retLen, IntPtr hwnd);

        private readonly string[] sfxNames = { "eat", "hit", "snap", "win" };
        private HashSet<string> sfxLoaded = new HashSet<string>();
        private Dictionary<string, double> sfxLast = new Dictionary<string, double>();
        private SoundPlayer ambientPlayer;

        private void LoadSounds()
        {
            foreach (string n in sfxNames)
            {
                string p = Path.Combine(Application.StartupPath, n + ".wav");
                if (!File.Exists(p)) continue;
                mciSendString("open \"" + p + "\" type waveaudio alias sfx_" + n, null, 0, IntPtr.Zero);
                sfxLoaded.Add(n);
            }
            string a = Path.Combine(Application.StartupPath, "ambient.wav");
            if (File.Exists(a))
            {
                try { ambientPlayer = new SoundPlayer(a); ambientPlayer.Load(); }
                catch { ambientPlayer = null; }
            }
        }

        private void PlaySfx(string n)
        {
            if (!soundEnabled || !sfxLoaded.Contains(n)) return;
            double now = clock.Elapsed.TotalSeconds, last;
            if (sfxLast.TryGetValue(n, out last) && now - last < 0.25) return;
            sfxLast[n] = now;
            mciSendString("play sfx_" + n + " from 0", null, 0, IntPtr.Zero);
        }

        private void ApplyAmbient()
        {
            if (ambientPlayer == null) return;
            try
            {
                if (soundEnabled) ambientPlayer.PlayLooping();
                else ambientPlayer.Stop();
            }
            catch { }
        }

        private void CloseSounds()
        {
            foreach (string n in sfxLoaded) mciSendString("close sfx_" + n, null, 0, IntPtr.Zero);
            if (ambientPlayer != null) { try { ambientPlayer.Stop(); } catch { } }
        }
    }
}
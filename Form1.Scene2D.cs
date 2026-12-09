using System;
using System.Drawing;
using Tao.OpenGl;
using Tao.FreeGlut;
using System.Globalization;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1
    {
        // ===== 2D-векторная сцена: сплайн Безье, закраска, фрактал «бинарное дерево» =====
        private PointF[] mapPts = new PointF[] {
            new PointF(0.08f, 0.18f), new PointF(0.14f, 0.62f), new PointF(0.27f, 0.28f), new PointF(0.38f, 0.72f),
            new PointF(0.5f, 0.3f), new PointF(0.6f, 0.75f), new PointF(0.7f, 0.32f), new PointF(0.8f, 0.7f),
            new PointF(0.9f, 0.3f), new PointF(0.93f, 0.78f) };
        private float mapX, mapY, mapW, mapH;
        private float markerU = 0f;
        private int dragIdx = -1;

        private void LayoutMap()
        {
            mapX = 20f; mapY = 60f;
            mapW = AnT.Width * 0.62f; mapH = AnT.Height - 90f;
        }

        private PointF MapPx(PointF n) { return new PointF(mapX + n.X * mapW, mapY + n.Y * mapH); }

        private void SegBezier(int i, out PointF b0, out PointF b1, out PointF b2, out PointF b3)
        {
            PointF pm = MapPx(mapPts[Math.Max(i - 1, 0)]), p0 = MapPx(mapPts[i]);
            PointF p1 = MapPx(mapPts[i + 1]), pn = MapPx(mapPts[Math.Min(i + 2, mapPts.Length - 1)]);
            b0 = p0;
            b1 = new PointF(p0.X + (p1.X - pm.X) / 6f, p0.Y + (p1.Y - pm.Y) / 6f);
            b2 = new PointF(p1.X - (pn.X - p0.X) / 6f, p1.Y - (pn.Y - p0.Y) / 6f);
            b3 = p1;
        }

        private PointF Bez(PointF a, PointF b, PointF c, PointF d, float t)
        {
            float u = 1f - t;
            float k0 = u * u * u, k1 = 3 * u * u * t, k2 = 3 * u * t * t, k3 = t * t * t;
            return new PointF(k0 * a.X + k1 * b.X + k2 * c.X + k3 * d.X, k0 * a.Y + k1 * b.Y + k2 * c.Y + k3 * d.Y);
        }

        private void FillCircle(float cx, float cy, float r, float R, float G, float B)
        {
            Gl.glColor3f(R, G, B);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glVertex2f(cx, cy);
            for (int k = 0; k <= 24; k++)
            {
                float a = (float)(2.0 * Math.PI * k / 24.0);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            Gl.glEnd();
        }

        private void RingCircle(float cx, float cy, float r, float w, float R, float G, float B)
        {
            Gl.glLineWidth(w); Gl.glColor3f(R, G, B);
            Gl.glBegin(Gl.GL_LINE_LOOP);
            for (int k = 0; k < 24; k++)
            {
                float a = (float)(2.0 * Math.PI * k / 24.0);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            Gl.glEnd();
            Gl.glLineWidth(1f);
        }

        private void DrawTreeGL(float x, float y, float len, float angleDeg, int d, int maxD, float sway)
        {
            if (d >= maxD) return;
            float rad = angleDeg * (float)Math.PI / 180f;
            float ex = x + len * (float)Math.Sin(rad), ey = y + len * (float)Math.Cos(rad);
            float g = Math.Min(1f, d / 7f);
            Gl.glColor3f(0.35f * (1f - g) + 0.1f * g, 0.2f * (1f - g) + 0.65f * g, 0.1f);
            Gl.glLineWidth(Math.Max(1f, 7f - d));
            Gl.glBegin(Gl.GL_LINES);
            Gl.glVertex2f(x, y); Gl.glVertex2f(ex, ey);
            Gl.glEnd();
            float nl = len * 0.72f;
            float sw = (float)Math.Sin(animTime * 1.5f + d * 0.5f) * sway;
            DrawTreeGL(ex, ey, nl, angleDeg - 25f + sw, d + 1, maxD, sway);
            DrawTreeGL(ex, ey, nl, angleDeg + 25f + sw, d + 1, maxD, sway);
        }

        private void Draw2DVectorScene()
        {
            Begin2D();
            LayoutMap();
            float W = AnT.Width, H = AnT.Height;

            // фон окна
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glColor3f(0.93f, 0.97f, 0.9f); Gl.glVertex2f(0, 0); Gl.glVertex2f(W, 0);
            Gl.glColor3f(0.8f, 0.9f, 1f); Gl.glVertex2f(W, H); Gl.glVertex2f(0, H);
            Gl.glEnd();

            // панель карты (закрашенная область с градиентом)
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glColor3f(0.5f, 0.78f, 0.45f); Gl.glVertex2f(mapX, mapY); Gl.glVertex2f(mapX + mapW, mapY);
            Gl.glColor3f(0.75f, 0.9f, 0.6f); Gl.glVertex2f(mapX + mapW, mapY + mapH); Gl.glVertex2f(mapX, mapY + mapH);
            Gl.glEnd();
            Gl.glLineWidth(3f); Gl.glColor3f(0.2f, 0.4f, 0.2f);
            Gl.glBegin(Gl.GL_LINE_LOOP);
            Gl.glVertex2f(mapX, mapY); Gl.glVertex2f(mapX + mapW, mapY);
            Gl.glVertex2f(mapX + mapW, mapY + mapH); Gl.glVertex2f(mapX, mapY + mapH);
            Gl.glEnd();

            // пруд (закраска замкнутой области веером треугольников)
            float pcx = mapX + mapW * 0.5f, pcy = mapY + mapH * 0.5f;
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor3f(0.7f, 0.88f, 1f); Gl.glVertex2f(pcx, pcy);
            Gl.glColor3f(0.3f, 0.55f, 0.9f);
            for (int k = 0; k <= 48; k++)
            {
                float a = (float)(2.0 * Math.PI * k / 48.0);
                float r = mapH * 0.11f * (1f + 0.15f * (float)Math.Sin(3 * a + animTime));
                Gl.glVertex2f(pcx + r * 1.4f * (float)Math.Cos(a), pcy + r * (float)Math.Sin(a));
            }
            Gl.glEnd();

            // сплайн Безье (кусочный, 9 сегментов)
            int per = 24, segs = mapPts.Length - 1;
            PointF[] s = new PointF[segs * per + 1];
            for (int i = 0; i < segs; i++)
            {
                PointF b0, b1, b2, b3;
                SegBezier(i, out b0, out b1, out b2, out b3);
                for (int k = 0; k < per; k++) s[i * per + k] = Bez(b0, b1, b2, b3, k / (float)per);
                s[(i + 1) * per] = b3;
            }
            // дорожка: закрашенная лента вдоль кривой
            Gl.glColor3f(0.94f, 0.86f, 0.6f);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i < s.Length; i++)
            {
                PointF a = s[Math.Max(i - 1, 0)], b = s[Math.Min(i + 1, s.Length - 1)];
                float dx = b.X - a.X, dy = b.Y - a.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy); if (len < 1e-4f) len = 1f;
                float nx = -dy / len * 8f, ny = dx / len * 8f;
                Gl.glVertex2f(s[i].X + nx, s[i].Y + ny); Gl.glVertex2f(s[i].X - nx, s[i].Y - ny);
            }
            Gl.glEnd();
            // сама кривая
            Gl.glLineWidth(3f); Gl.glColor3f(0.8f, 0.2f, 0.2f);
            Gl.glBegin(Gl.GL_LINE_STRIP);
            for (int i = 0; i < s.Length; i++) Gl.glVertex2f(s[i].X, s[i].Y);
            Gl.glEnd();
            // управляющие отрезки
            Gl.glLineWidth(1f); Gl.glColor3f(0.4f, 0.4f, 0.4f);
            Gl.glBegin(Gl.GL_LINES);
            for (int i = 0; i < segs; i++)
            {
                PointF b0, b1, b2, b3;
                SegBezier(i, out b0, out b1, out b2, out b3);
                Gl.glVertex2f(b0.X, b0.Y); Gl.glVertex2f(b1.X, b1.Y);
                Gl.glVertex2f(b2.X, b2.Y); Gl.glVertex2f(b3.X, b3.Y);
            }
            Gl.glEnd();

            // вход и станции
            PointF e = MapPx(mapPts[0]);
            FillCircle(e.X, e.Y, 11f, 0.3f, 0.5f, 0.95f); RingCircle(e.X, e.Y, 11f, 2f, 0.1f, 0.2f, 0.5f);
            for (int i = 0; i < 9; i++)
            {
                PointF p = MapPx(mapPts[i + 1]);
                bool vis = stations[i].visited;
                float pulse = (i == stage) ? 3f * (float)Math.Sin(animTime * 5f) : 0f;
                if (vis) FillCircle(p.X, p.Y, 13f, 0.3f, 0.8f, 0.3f);
                else if (i == stage) FillCircle(p.X, p.Y, 13f + pulse, 1f, 0.85f, 0.2f);
                else FillCircle(p.X, p.Y, 13f, 0.85f, 0.85f, 0.85f);
                RingCircle(p.X, p.Y, 13f, 2f, 0.2f, 0.2f, 0.2f);
                TexInfo nt = GetTextTex(stations[i].name, 140, 16f);
                DrawTex2D(nt.id, p.X - 70f, p.Y - 16f - nt.h, 140f, nt.h);
            }
            TexInfo et = GetTextTex("Вход", 140, 16f);
            DrawTex2D(et.id, e.X - 70f, e.Y - 16f - et.h, 140f, et.h);

            // воробей-маркер на сплайне
            float u = Clamp(markerU, 0f, segs);
            int sg = Math.Min((int)Math.Floor(u), segs - 1);
            PointF q0, q1, q2, q3;
            SegBezier(sg, out q0, out q1, out q2, out q3);
            PointF mp = Bez(q0, q1, q2, q3, u - sg);
            float fl = (float)Math.Sin(animTime * 14f) * 8f;
            FillCircle(mp.X, mp.Y, 9f, 0.6f, 0.4f, 0.2f);
            Gl.glColor3f(0.45f, 0.3f, 0.15f);
            Gl.glBegin(Gl.GL_TRIANGLES);
            Gl.glVertex2f(mp.X - 4, mp.Y); Gl.glVertex2f(mp.X - 18, mp.Y + fl); Gl.glVertex2f(mp.X - 4, mp.Y + 5);
            Gl.glVertex2f(mp.X + 4, mp.Y); Gl.glVertex2f(mp.X + 18, mp.Y + fl); Gl.glVertex2f(mp.X + 4, mp.Y + 5);
            Gl.glEnd();

            // опорные точки
            for (int i = 0; i < mapPts.Length; i++)
            {
                PointF p = MapPx(mapPts[i]);
                Gl.glColor3f(0.1f, 0.1f, 0.1f);
                Gl.glBegin(Gl.GL_QUADS);
                Gl.glVertex2f(p.X - 4, p.Y - 4); Gl.glVertex2f(p.X + 4, p.Y - 4);
                Gl.glVertex2f(p.X + 4, p.Y + 4); Gl.glVertex2f(p.X - 4, p.Y + 4);
                Gl.glEnd();
            }

            // рамка (замкнутая область), заполненная фракталом «бинарное дерево»
            float fx = mapX + mapW + 30f, fw = W - fx - 20f, fy = mapY, fh = mapH;
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glColor3f(0.98f, 0.96f, 0.8f); Gl.glVertex2f(fx, fy); Gl.glVertex2f(fx + fw, fy);
            Gl.glColor3f(0.6f, 0.8f, 1f); Gl.glVertex2f(fx + fw, fy + fh); Gl.glVertex2f(fx, fy + fh);
            Gl.glEnd();
            int maxD = 1 + (int)((animTime * 0.9f) % 8f);
            DrawTreeGL(fx + fw / 2f, fy + 8f, fh * 0.2f, 0f, 0, maxD, 4f);
            Gl.glLineWidth(4f); Gl.glColor3f(0.3f, 0.2f, 0.1f);
            Gl.glBegin(Gl.GL_LINE_LOOP);
            Gl.glVertex2f(fx, fy); Gl.glVertex2f(fx + fw, fy);
            Gl.glVertex2f(fx + fw, fy + fh); Gl.glVertex2f(fx, fy + fh);
            Gl.glEnd();
            Gl.glLineWidth(1f);

            TexInfo ft = GetTextTex("Фрактал: бинарное дерево", (int)Math.Max(200f, fw), 18f);
            DrawTex2D(ft.id, fx, fy + fh + 6f, ft.w, ft.h);
            TexInfo mt = GetTextTex("Маршрут воробья (сплайн Безье). Точки можно перетаскивать мышью", (int)mapW, 18f);
            DrawTex2D(mt.id, mapX, mapY + mapH + 6f, mt.w, mt.h);

            DrawHud();
        }

        // ===== 2D-растровая сцена: спрайт по атласу, текстуры, фильтр «акварелизация» =====
        private void DrawBg(uint tex, float x, float y, float w, float h, float tu, float tv, float r, float g, float b)
        {
            if (tex != 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, tex);
                Gl.glColor3f(1f, 1f, 1f);
                Gl.glBegin(Gl.GL_QUADS);
                Gl.glTexCoord2f(0, 0); Gl.glVertex2f(x, y);
                Gl.glTexCoord2f(tu, 0); Gl.glVertex2f(x + w, y);
                Gl.glTexCoord2f(tu, tv); Gl.glVertex2f(x + w, y + h);
                Gl.glTexCoord2f(0, tv); Gl.glVertex2f(x, y + h);
                Gl.glEnd();
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Gl.glColor3f(r, g, b);
                Gl.glBegin(Gl.GL_QUADS);
                Gl.glVertex2f(x, y); Gl.glVertex2f(x + w, y); Gl.glVertex2f(x + w, y + h); Gl.glVertex2f(x, y + h);
                Gl.glEnd();
            }
        }

        private readonly string[] iconKeys = { "lion", "fox", "walrus", "elephant", "crane", "rhino", "kangaroo", "bear", "crocodile" };
        private int rasterActive = 0;

        private void Draw2DRasterScene()
        {
            Begin2D();
            float W = AnT.Width, H = AnT.Height;
            float ground = H * 0.38f;

            // фон: небо и трава (с фильтром или без — по флагу)
            DrawBg(Tex("sky"), 0, ground - 10f, W, H - ground + 10f, 1f, 1f, 0.55f, 0.78f, 1f);
            DrawBg(Tex("grass"), 0, 0, W, ground, 6f, 1.5f, 0.3f, 0.7f, 0.3f);

            float slot = W / 9f;
            float isz = Math.Min(slot * 0.85f, H * 0.2f);
            float baseY = ground * 0.5f - isz / 2f;
            float size = Math.Min(140f, H * 0.24f);

            // движение воробья слева направо, цикл 24 секунды
            float phase = (animTime / 24f) % 1f;
            float center = -size / 2f + phase * (W + size);
            float sy = ground + 25f + (float)Math.Sin(animTime * 3f) * 18f;

            // над какой иконкой сейчас воробей
            int best = -1; float bestF = 0f;
            for (int k = 0; k < 9; k++)
            {
                float f = 1f - Math.Abs(center - slot * (k + 0.5f)) / (slot * 0.5f);
                if (f > bestF) { bestF = f; best = k; }
            }
            if (best >= 0)
            {
                rasterActive = best;
                sy += best == 8 ? bestF * 90f : -bestF * 70f; // к еде — вниз, от крокодила — вверх
            }

            // иконки животных
            for (int k = 0; k < 9; k++)
            {
                float cx = slot * (k + 0.5f);
                float f = (k == best) ? bestF : 0f;
                float hop = 0f, shake = 0f, sc = 1f;
                if (f > 0f)
                {
                    hop = (float)Math.Abs(Math.Sin(animTime * 8f)) * isz * 0.3f * f;
                    sc = 1f + 0.2f * f;
                    if (k == 8) shake = (float)Math.Sin(animTime * 45f) * 7f * f;
                }
                float w = isz * sc;
                float iy = baseY + hop - (w - isz) / 2f;

                if (f > 0f) FillCircle(cx, baseY + isz / 2f + hop, w * 0.62f, 1f, 0.95f, 0.45f);

                uint id = Tex("icon_" + iconKeys[k]);
                if (id != 0) DrawTex2D(id, cx - w / 2f + shake, iy, w, w);
                else
                {
                    float[] fc = stations[k].food;
                    FillCircle(cx, baseY + isz / 2f + hop, isz / 2f, fc[0], fc[1], fc[2]);
                }

                TexInfo nt = GetTextTex(stations[k].name, (int)slot - 6, 15f);
                DrawTex2D(nt.id, cx - nt.w / 2f, baseY - nt.h - 4f, nt.w, nt.h);
            }

            // спрайт воробья (кадры атласа; оригинал или акварелизация)
            uint[] frames = filterEnabled ? spriteTexturesWatercolor : spriteTextures;
            if (frames != null && frames.Length > 0)
                DrawTex2D(frames[currentSpriteFrame % frames.Length], center - size / 2f, sy, size, size);
            else
                FillCircle(center, sy + size / 2f, 30f, 0.6f, 0.4f, 0.2f);

            // строка стихотворения
            string cap = phase < 0.03f ? "Где обедал, воробей? В зоопарке у зверей." : stations[rasterActive].line;
            TexInfo ct = GetTextTex(cap, (int)Math.Max(300f, Math.Min(W - 40f, 800f)), 24f);
            DrawTex2D(ct.id, (W - ct.w) / 2f, H - ct.h - 14f, ct.w, ct.h);

            TexInfo ht = GetTextTex("Растровая сцена. Фильтр «акварелизация»: " + (filterEnabled ? "включён" : "выключен") + " (клавиша F)",
                                    (int)Math.Min(W - 20f, 760f), 14f);
            DrawTex2D(ht.id, 10f, 6f, ht.w, ht.h);
        }
    }
}
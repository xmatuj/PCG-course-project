using System;
using Tao.OpenGl;
using Tao.FreeGlut;
using System.Globalization;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1
    {
        private bool shadowPass = false;

        // === Вспомогательные функции рисования ===
        private void Col(float r, float g, float b) { if (!shadowPass) Gl.glColor3f(r, g, b); }

        private void UseTex(uint id)
        {
            if (shadowPass) return;
            if (id == 0) { Gl.glDisable(Gl.GL_TEXTURE_2D); return; }
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, id);
            Gl.glColor3f(1f, 1f, 1f);
        }

        private void NoTex() { if (!shadowPass) Gl.glDisable(Gl.GL_TEXTURE_2D); }

        private void UseTexOrCol(string name, float r, float g, float b)
        {
            uint id = Tex(name);
            if (id != 0) UseTex(id); else { NoTex(); Col(r, g, b); }
        }

        private void Sph(float x, float y, float z, float sx, float sy, float sz)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(x, y, z);
            Gl.glScalef(sx, sy, sz);
            Glut.glutSolidSphere(1.0, 16, 14);
            Gl.glPopMatrix();
        }

        private void Box(float x, float y, float z, float sx, float sy, float sz)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(x, y, z);
            TexBox(sx, sy, sz, 1f, 1f);
            Gl.glPopMatrix();
        }

        private void TexBox(float sx, float sy, float sz, float tu, float tv)
        {
            float x = sx / 2f, y = sy / 2f, z = sz / 2f;
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glNormal3f(0, 0, 1);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-x, -y, z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(x, -y, z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(x, y, z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(-x, y, z);
            Gl.glNormal3f(0, 0, -1);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(x, -y, -z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(-x, -y, -z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(-x, y, -z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(x, y, -z);
            Gl.glNormal3f(1, 0, 0);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(x, -y, z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(x, -y, -z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(x, y, -z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(x, y, z);
            Gl.glNormal3f(-1, 0, 0);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-x, -y, -z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(-x, -y, z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(-x, y, z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(-x, y, -z);
            Gl.glNormal3f(0, 1, 0);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-x, y, z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(x, y, z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(x, y, -z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(-x, y, -z);
            Gl.glNormal3f(0, -1, 0);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-x, -y, -z); Gl.glTexCoord2f(tu, 0); Gl.glVertex3f(x, -y, -z);
            Gl.glTexCoord2f(tu, tv); Gl.glVertex3f(x, -y, z); Gl.glTexCoord2f(0, tv); Gl.glVertex3f(-x, -y, z);
            Gl.glEnd();
        }

        private void CylY(float x, float y, float z, float r, float h)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(x, y, z);
            Gl.glRotatef(-90f, 1, 0, 0);
            Glu.gluCylinder(quadric, r, r, h, 10, 1);
            Gl.glPopMatrix();
        }

        private void ConeY(float x, float y, float z, float r, float h)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(x, y, z);
            Gl.glRotatef(-90f, 1, 0, 0);
            Glut.glutSolidCone(r, h, 10, 2);
            Gl.glPopMatrix();
        }

        private void Legs4(float hx, float hz, float h, float r)
        {
            CylY(-hx, 0, -hz, r, h); CylY(hx, 0, -hz, r, h);
            CylY(-hx, 0, hz, r, h); CylY(hx, 0, hz, r, h);
        }

        private void Eyes(float x, float y, float z, float sp, float r)
        {
            Col(0.05f, 0.05f, 0.05f);
            Sph(-sp, y, z, r, r, r); Sph(sp, y, z, r, r, r);
        }

        // === 3D-сцена ===
        private void Draw3DScene()
        {
            DrawSkyBackground();

            int W = AnT.Width, H = AnT.Height;
            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            double aspect = (double)W / H;
            if (perspective) Glu.gluPerspective(45.0, aspect, 0.5, 300.0);
            else
            {
                double hh = camDist * 0.42;
                Gl.glOrtho(-hh * aspect, hh * aspect, -hh, hh, -200.0, 300.0);
            }
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();

            float tx = 0f, ty = 1f, tz = 0f;
            if (camMode == 1) { tx = bodies[SPARROW].x; ty = bodies[SPARROW].y; tz = bodies[SPARROW].z; }
            else if (camMode == 2) { tx = bodies[CROC].x; ty = 0.6f; tz = bodies[CROC].z; }
            float yr = camYaw * (float)Math.PI / 180f, pr = camPitch * (float)Math.PI / 180f;
            float cx = tx + camDist * (float)(Math.Cos(pr) * Math.Sin(yr));
            float cy = ty + camDist * (float)Math.Sin(pr);
            float cz = tz + camDist * (float)(Math.Cos(pr) * Math.Cos(yr));
            Glu.gluLookAt(cx, cy, cz, tx, ty, tz, 0, 1, 0);

            Gl.glGetDoublev(Gl.GL_MODELVIEW_MATRIX, mvMatrix);
            Gl.glGetDoublev(Gl.GL_PROJECTION_MATRIX, prMatrix);
            Gl.glGetIntegerv(Gl.GL_VIEWPORT, viewport);

            SetupLights();
            shadowPass = false;
            DrawGround();
            DrawStaticScene();
            if (shadowsEnabled) DrawShadows();
            DrawDynamicObjects();
            DrawParticles();
            DrawMarkers();
            DrawHud();
        }

        private void DrawSkyBackground()
        {
            Begin2D();
            float W = AnT.Width, H = AnT.Height;
            uint sky = Tex("sky");
            if (sky != 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, sky);
                Gl.glColor3f(1f, 1f, 1f);
                Gl.glBegin(Gl.GL_QUADS);
                Gl.glTexCoord2f(0, 0); Gl.glVertex2f(0, 0);
                Gl.glTexCoord2f(1, 0); Gl.glVertex2f(W, 0);
                Gl.glTexCoord2f(1, 1); Gl.glVertex2f(W, H);
                Gl.glTexCoord2f(0, 1); Gl.glVertex2f(0, H);
                Gl.glEnd();
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Gl.glBegin(Gl.GL_QUADS);
                Gl.glColor3f(0.8f, 0.9f, 1f); Gl.glVertex2f(0, 0); Gl.glVertex2f(W, 0);
                Gl.glColor3f(0.35f, 0.6f, 0.95f); Gl.glVertex2f(W, H); Gl.glVertex2f(0, H);
                Gl.glEnd();
            }
        }

        private void DrawGround()
        {
            UseTexOrCol("grass", 0.25f, 0.7f, 0.25f);
            Gl.glNormal3f(0, 1, 0);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-16, 0, 16);
            Gl.glTexCoord2f(8, 0); Gl.glVertex3f(16, 0, 16);
            Gl.glTexCoord2f(8, 8); Gl.glVertex3f(16, 0, -16);
            Gl.glTexCoord2f(0, 8); Gl.glVertex3f(-16, 0, -16);
            Gl.glEnd();

            UseTexOrCol("brick", 0.7f, 0.6f, 0.5f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.06f, 0);
            Gl.glRotatef(-90f, 1, 0, 0);
            Glu.gluDisk(quadric, 0, 2.8, 32, 1);
            Gl.glPopMatrix();
            NoTex();
        }

        private bool skipWalledAnimals = false;

        // Матрица проекции тени на произвольную плоскость ax+by+cz+d=0 от источника L (x,y,z,1)
        private float[] ShadowMatrix(float a, float b, float c, float d, float[] L)
        {
            float dot = a * L[0] + b * L[1] + c * L[2] + d * L[3];
            float[] m = new float[16];
            m[0] = dot - L[0] * a; m[4] = -L[0] * b; m[8] = -L[0] * c; m[12] = -L[0] * d;
            m[1] = -L[1] * a; m[5] = dot - L[1] * b; m[9] = -L[1] * c; m[13] = -L[1] * d;
            m[2] = -L[2] * a; m[6] = -L[2] * b; m[10] = dot - L[2] * c; m[14] = -L[2] * d;
            m[3] = -L[3] * a; m[7] = -L[3] * b; m[11] = -L[3] * c; m[15] = dot - L[3] * d;
            return m;
        }

        // Положение источника света в локальных координатах вольера
        private float[] ToLocal(Station s, float[] L)
        {
            float ang = s.rotY * (float)Math.PI / 180f;
            float x = L[0] - s.x, z = L[2] - s.z;
            float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
            return new float[] { cs * x - sn * z, L[1], sn * x + cs * z, 1f };
        }

        // Поверхности вольера, на которые падает тень животного (локальные координаты вольера).
        // q — четырёхугольник видимой стороны поверхности (чуть смещён внутрь вольера).
        private struct Recv
        {
            public float a, b, c, d;   // плоскость a*x + b*y + c*z + d = 0
            public float[][] q;
        }

        private static float[] V(float x, float y, float z) { return new float[] { x, y, z }; }

        private static readonly Recv[] recvs = new Recv[]
        {
        // пол
        new Recv { a = 0f, b = 1f, c = 0f, d = -0.08f,
            q = new float[][] { V(-1.5f, 0.09f, -1.5f), V(1.5f, 0.09f, -1.5f), V(1.5f, 0.09f, 1.5f), V(-1.5f, 0.09f, 1.5f) } },
        // задняя стена (z = -1.3)
        new Recv { a = 0f, b = 0f, c = 1f, d = 1.3f,
            q = new float[][] { V(-1.3f, 0.09f, -1.29f), V(1.3f, 0.09f, -1.29f), V(1.3f, 2.4f, -1.29f), V(-1.3f, 2.4f, -1.29f) } },
        // левая стена (x = -1.3)
        new Recv { a = 1f, b = 0f, c = 0f, d = 1.3f,
            q = new float[][] { V(-1.29f, 0.09f, -1.3f), V(-1.29f, 0.09f, 1.4f), V(-1.29f, 2.4f, 1.4f), V(-1.29f, 2.4f, -1.3f) } },
        // правая стена (x = +1.3)
        new Recv { a = -1f, b = 0f, c = 0f, d = 1.3f,
            q = new float[][] { V(1.29f, 0.09f, -1.3f), V(1.29f, 0.09f, 1.4f), V(1.29f, 2.4f, 1.4f), V(1.29f, 2.4f, -1.3f) } }
        };

        private void LocalQuad(Station s, float[][] q)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(s.x, 0f, s.z);
            Gl.glRotatef(s.rotY, 0, 1, 0);
            Gl.glBegin(Gl.GL_QUADS);
            for (int k = 0; k < 4; k++) Gl.glVertex3f(q[k][0], q[k][1], q[k][2]);
            Gl.glEnd();
            Gl.glPopMatrix();
        }

        private void SetColorMask(bool on)
        {
            byte v = on ? (byte)1 : (byte)0;
            Gl.glColorMask(v, v, v, v);
        }

        // Бит 0x10 трафарета — метка видимой поверхности, бит 0x01 — «здесь уже есть тень»
        private void WalledShadow(int i, Recv r, float[] Ll)
        {
            if (r.a * Ll[0] + r.b * Ll[1] + r.c * Ll[2] + r.d <= 0.05f) return; // свет за плоскостью
            Station s = stations[i];

            // 1) метка видимой части поверхности (тест глубины отсекает закрытое стенами и решётками)
            SetColorMask(false);
            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glStencilMask(0x10);
            Gl.glStencilFunc(Gl.GL_ALWAYS, 0x10, 0x10);
            Gl.glStencilOp(Gl.GL_KEEP, Gl.GL_KEEP, Gl.GL_REPLACE);
            LocalQuad(s, r.q);

            // 2) тень рисуется только внутри метки и только один раз на пиксель
            SetColorMask(true);
            Gl.glDisable(Gl.GL_DEPTH_TEST);
            Gl.glStencilMask(0x01);
            Gl.glStencilFunc(Gl.GL_EQUAL, 0x10, 0x11);
            Gl.glStencilOp(Gl.GL_KEEP, Gl.GL_KEEP, Gl.GL_INVERT);
            Gl.glPushMatrix();
            Gl.glTranslatef(s.x, 0f, s.z);
            Gl.glRotatef(s.rotY, 0, 1, 0);
            Gl.glMultMatrixf(ShadowMatrix(r.a, r.b, r.c, r.d, Ll));
            DrawAnimal(i);
            Gl.glPopMatrix();

            // 3) снять метку
            SetColorMask(false);
            Gl.glStencilMask(0x10);
            Gl.glStencilFunc(Gl.GL_ALWAYS, 0, 0x10);
            Gl.glStencilOp(Gl.GL_KEEP, Gl.GL_KEEP, Gl.GL_REPLACE);
            LocalQuad(s, r.q);

            SetColorMask(true);
            Gl.glEnable(Gl.GL_DEPTH_TEST);
        }

        private void DrawShadows()
        {
            shadowPass = true;
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glDepthMask(Gl.GL_FALSE);
            Gl.glEnable(Gl.GL_STENCIL_TEST);

            for (int li = 0; li < 2; li++)
            {
                float[] Lg = new float[] { lightPos[li][0], Math.Max(lightPos[li][1], 1f), lightPos[li][2], 1f };

                // сила тени зависит от яркости источника
                float alpha = 0.05f + 0.3f * Clamp(lightBright[li], 0.1f, 1f);
                Gl.glColor4f(0f, 0f, 0f, alpha);

                // сбросить бит «здесь уже есть тень» для нового источника
                Gl.glStencilMask(0x01);
                Gl.glClear(Gl.GL_STENCIL_BUFFER_BIT);

                // 1) тени на земле от всех объектов, кроме животных в вольерах со стенами
                Gl.glStencilMask(0x01);
                Gl.glStencilFunc(Gl.GL_EQUAL, 0, 0x01);
                Gl.glStencilOp(Gl.GL_KEEP, Gl.GL_KEEP, Gl.GL_INVERT);
                skipWalledAnimals = true;
                Gl.glPushMatrix();
                Gl.glTranslatef(0f, 0.1f, 0f);
                Gl.glMultMatrixf(ShadowMatrix(0f, 1f, 0f, 0f, Lg));
                DrawDynamicObjects();
                Gl.glPopMatrix();
                skipWalledAnimals = false;

                // 2) животные в вольерах: тень на полу и трёх стенах
                for (int i = 0; i < 8; i++)
                {
                    Station s = stations[i];
                    if (s.type != 0 && s.type != 2) continue;
                    float[] Ll = ToLocal(s, Lg);
                    foreach (Recv r in recvs) WalledShadow(i, r, Ll);
                }

                // WalledShadow меняет цвет маски и тест глубины: возвращаем перед следующим источником
                Gl.glColor4f(0f, 0f, 0f, alpha);
            }

            // полное восстановление состояния
            SetColorMask(true);
            Gl.glStencilMask(0xFF);
            Gl.glDisable(Gl.GL_STENCIL_TEST);
            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glDepthMask(Gl.GL_TRUE);
            shadowPass = false;
            if (lightingEnabled) Gl.glEnable(Gl.GL_LIGHTING);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        // === Статические объекты ===
        private void DrawStaticScene()
        {
            DrawFence();
            DrawGate();
            DrawFountain();
            for (int i = 0; i < 9; i++) DrawEnclosure(i);
        }

        private void DrawFence()
        {
            UseTexOrCol("wood", 0.55f, 0.35f, 0.15f);
            for (int k = -15; k <= 15; k += 2)
            {
                Box(k, 0.6f, -15, 0.25f, 1.2f, 0.25f); Box(k, 0.6f, 15, 0.25f, 1.2f, 0.25f);
                Box(-15, 0.6f, k, 0.25f, 1.2f, 0.25f); Box(15, 0.6f, k, 0.25f, 1.2f, 0.25f);
            }
            Box(0, 0.9f, -15, 30f, 0.12f, 0.1f); Box(0, 0.9f, 15, 30f, 0.12f, 0.1f);
            Box(-15, 0.9f, 0, 0.1f, 0.12f, 30f); Box(15, 0.9f, 0, 0.1f, 0.12f, 30f);
            Box(0, 0.45f, -15, 30f, 0.12f, 0.1f); Box(0, 0.45f, 15, 30f, 0.12f, 0.1f);
            Box(-15, 0.45f, 0, 0.1f, 0.12f, 30f); Box(15, 0.45f, 0, 0.1f, 0.12f, 30f);
            NoTex();
        }

        private void DrawGate()
        {
            UseTexOrCol("wood", 0.5f, 0.3f, 0.12f);
            Box(-2.6f, 2.9f, 15f, 0.3f, 5.8f, 0.3f);
            Box(2.6f, 2.9f, 15f, 0.3f, 5.8f, 0.3f);
            Box(0, 5.8f, 15f, 5.5f, 0.3f, 0.3f);
            NoTex();

            // табличка, заполненная фракталом «бинарное дерево»
            UseTex(fractalTex);
            Gl.glNormal3f(0, 0, 1);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-2.3f, 1.8f, 15.2f);
            Gl.glTexCoord2f(1, 0); Gl.glVertex3f(2.3f, 1.8f, 15.2f);
            Gl.glTexCoord2f(1, 1); Gl.glVertex3f(2.3f, 5.2f, 15.2f);
            Gl.glTexCoord2f(0, 1); Gl.glVertex3f(-2.3f, 5.2f, 15.2f);
            Gl.glEnd();
            NoTex();
            DrawTextQuad3D("Зоопарк", 0f, 6.5f, 15.2f, 4.6f, 1.2f, 256, 44f);
        }

        private void DrawTextQuad3D(string text, float cx, float cy, float cz, float w, float h, int px, float font)
        {
            TexInfo t = GetTextTex(text, px, font);
            UseTex(t.id);
            Gl.glNormal3f(0, 0, 1);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(cx - w / 2, cy - h / 2, cz);
            Gl.glTexCoord2f(1, 0); Gl.glVertex3f(cx + w / 2, cy - h / 2, cz);
            Gl.glTexCoord2f(1, 1); Gl.glVertex3f(cx + w / 2, cy + h / 2, cz);
            Gl.glTexCoord2f(0, 1); Gl.glVertex3f(cx - w / 2, cy + h / 2, cz);
            Gl.glEnd();
            NoTex();
        }

        private void DrawFountain()
        {
            UseTexOrCol("brick", 0.6f, 0.6f, 0.6f);
            Gl.glPushMatrix();
            Gl.glRotatef(-90f, 1, 0, 0);
            Glu.gluCylinder(quadric, 1.35, 1.35, 0.5, 24, 1);
            Gl.glTranslatef(0, 0, 0.5f);
            Glut.glutSolidTorus(0.1, 1.3, 8, 24);
            Gl.glPopMatrix();

            UseTexOrCol("water", 0.3f, 0.55f, 0.95f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.42f, 0);
            Gl.glRotatef(-90f, 1, 0, 0);
            Glu.gluDisk(quadric, 0, 1.28, 24, 1);
            Gl.glPopMatrix();

            NoTex();
            Col(0.75f, 0.75f, 0.8f);
            CylY(0, 0.4f, 0, 0.15f, 0.65f);
            Sph(0, 1.05f, 0, 0.2f, 0.2f, 0.2f);
        }

        private void DrawEnclosure(int i)
        {
            Station s = stations[i];
            Gl.glPushMatrix();
            Gl.glTranslatef(s.x, 0, s.z);
            Gl.glRotatef(s.rotY, 0, 1, 0);

            UseTexOrCol("brick", 0.6f, 0.55f, 0.5f);
            Gl.glNormal3f(0, 1, 0);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0, 0); Gl.glVertex3f(-1.5f, 0.08f, 1.5f);
            Gl.glTexCoord2f(2, 0); Gl.glVertex3f(1.5f, 0.08f, 1.5f);
            Gl.glTexCoord2f(2, 2); Gl.glVertex3f(1.5f, 0.08f, -1.5f);
            Gl.glTexCoord2f(0, 2); Gl.glVertex3f(-1.5f, 0.08f, -1.5f);
            Gl.glEnd();

            if (s.type == 0)
            {
                Gl.glPushMatrix(); Gl.glTranslatef(0, 1.2f, -1.4f); TexBox(3.0f, 2.4f, 0.2f, 2f, 1.5f); Gl.glPopMatrix();
                Gl.glPushMatrix(); Gl.glTranslatef(-1.4f, 1.2f, 0f); TexBox(0.2f, 2.4f, 2.8f, 1.5f, 1.5f); Gl.glPopMatrix();
                Gl.glPushMatrix(); Gl.glTranslatef(1.4f, 1.2f, 0f); TexBox(0.2f, 2.4f, 2.8f, 1.5f, 1.5f); Gl.glPopMatrix();
                NoTex();
                Col(0.3f, 0.3f, 0.35f);
                for (int k = -4; k <= 4; k++) CylY(k * 0.34f, 0.08f, 1.45f, 0.035f, 2.4f);
                Box(0, 2.4f, 1.45f, 3.0f, 0.1f, 0.1f);
            }
            else if (s.type == 2)
            {
                // задняя и боковые стены
                Gl.glPushMatrix(); Gl.glTranslatef(0, 1.2f, -1.4f); TexBox(3.0f, 2.4f, 0.2f, 2f, 1.5f); Gl.glPopMatrix();
                Gl.glPushMatrix(); Gl.glTranslatef(-1.4f, 1.2f, 0f); TexBox(0.2f, 2.4f, 2.8f, 1.5f, 1.5f); Gl.glPopMatrix();
                Gl.glPushMatrix(); Gl.glTranslatef(1.4f, 1.2f, 0f); TexBox(0.2f, 2.4f, 2.8f, 1.5f, 1.5f); Gl.glPopMatrix();
                // передняя деревянная ограда
                UseTexOrCol("wood", 0.55f, 0.35f, 0.15f);
                for (int r = 0; r < 2; r++)
                    Box(0, 0.45f + r * 0.5f, 1.45f, 3.0f, 0.08f, 0.07f);
                for (int k = -1; k <= 1; k++)
                    Box(k * 1.45f, 0.5f, 1.45f, 0.12f, 1.0f, 0.12f);
                NoTex();
            }
            else // бассейн / пруд
            {
                float R = s.type == 3 ? 1.8f : 1.45f;
                UseTexOrCol("water", 0.3f, 0.55f, 0.95f);
                Gl.glPushMatrix(); Gl.glTranslatef(0, 0.15f, 0); Gl.glRotatef(-90f, 1, 0, 0);
                Glu.gluDisk(quadric, 0, R, 28, 1); Gl.glPopMatrix();
                UseTexOrCol("brick", 0.6f, 0.55f, 0.5f);
                Gl.glPushMatrix(); Gl.glTranslatef(0, 0.15f, 0); Gl.glRotatef(-90f, 1, 0, 0);
                Glut.glutSolidTorus(0.12, R, 8, 28); Gl.glPopMatrix();
                NoTex();
            }
            Gl.glPopMatrix();
            DrawSign(s);
        }

        private void DrawSign(Station s)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(s.x, 0f, s.z);
            Gl.glRotatef(s.rotY, 0, 1, 0);

            NoTex();
            Col(0.4f, 0.25f, 0.1f);
            CylY(1.0f, 0f, 1.95f, 0.05f, 1.4f);            // столбик сзади
            Box(1.0f, 1.45f, 2.0f, 1.6f, 0.55f, 0.06f);    // доска
            DrawTextQuad3D(s.name, 1.0f, 1.45f, 2.04f, 1.5f, 0.5f, 256, 34f); // текст перед доской

            Gl.glPopMatrix();
        }

        // === Динамические объекты (рисуются и как тени) ===
        private void DrawDynamicObjects()
        {
            for (int i = 0; i < 8; i++)
            {
                bool walled = stations[i].type == 0 || stations[i].type == 2;
                if (!(shadowPass && skipWalledAnimals && walled))
                {
                    Gl.glPushMatrix();
                    Gl.glTranslatef(stations[i].x, 0, stations[i].z);
                    Gl.glRotatef(stations[i].rotY, 0, 1, 0);
                    DrawAnimal(i);
                    Gl.glPopMatrix();
                }
                DrawBowlAtStation(i);
            }
            DrawShowcaseBowl();
            DrawSparrow();
            DrawCrocodile();
            DrawBalls();
            if (!shadowPass) DrawClouds();
            NoTex();
        }

        private void DrawBalls()
        {
            float[][] cols = new float[][] {
                new float[] { 0.9f, 0.2f, 0.2f }, new float[] { 0.2f, 0.4f, 0.9f },
                new float[] { 0.95f, 0.85f, 0.2f }, new float[] { 0.2f, 0.75f, 0.3f } };
            for (int i = 2; i < bodies.Count; i++)
            {
                Body b = bodies[i];
                float[] c = cols[(i - 2) % cols.Length];
                Gl.glPushMatrix();
                Gl.glTranslatef(b.x, b.y, b.z);
                Gl.glScalef(1f + b.squash * 0.4f, 1f - b.squash * 0.5f, 1f + b.squash * 0.4f);
                NoTex(); Col(c[0], c[1], c[2]);
                Glut.glutSolidSphere(b.r, 24, 18);
                Gl.glPopMatrix();
            }
        }

        private void DrawClouds()
        {
            NoTex();
            Col(1f, 1f, 1f);
            for (int c = 0; c < 3; c++)
            {
                float cx = (animTime * (0.6f + 0.2f * c) + c * 17f) % 60f - 30f;
                Gl.glPushMatrix();
                Gl.glTranslatef(cx, 11f + c, -12f + c * 8f);
                Sph(0, 0, 0, 2.2f, 0.9f, 1.2f); Sph(1.6f, 0.2f, 0, 1.5f, 0.8f, 1f); Sph(-1.6f, 0.1f, 0, 1.4f, 0.7f, 1f);
                Gl.glPopMatrix();
            }
        }

        // === Миски: поверхность вращения, образующая = отрезки + кубическая кривая Безье ===
        private System.Drawing.PointF[] bowlPts, bowlNrm;

        private void InitBowlProfile()
        {
            var pts = new System.Collections.Generic.List<System.Drawing.PointF>();
            pts.Add(new System.Drawing.PointF(0f, 0f));
            pts.Add(new System.Drawing.PointF(0.5f, 0f));
            pts.Add(new System.Drawing.PointF(0.5f, 0.15f));
            float p0x = 0.5f, p0y = 0.15f, p1x = 0.2f, p1y = 0.55f, p2x = 1.4f, p2y = 0.6f, p3x = 1.0f, p3y = 1.2f;
            for (int k = 1; k <= 14; k++)
            {
                float t = k / 14f, u = 1f - t;
                float r = u * u * u * p0x + 3 * u * u * t * p1x + 3 * u * t * t * p2x + t * t * t * p3x;
                float h = u * u * u * p0y + 3 * u * u * t * p1y + 3 * u * t * t * p2y + t * t * t * p3y;
                pts.Add(new System.Drawing.PointF(r, h));
            }
            pts.Add(new System.Drawing.PointF(1.08f, 1.3f));
            bowlPts = pts.ToArray();
            int n = bowlPts.Length;
            bowlNrm = new System.Drawing.PointF[n];
            for (int i = 0; i < n; i++)
            {
                System.Drawing.PointF a = bowlPts[Math.Max(i - 1, 0)], b = bowlPts[Math.Min(i + 1, n - 1)];
                float tr = b.X - a.X, th = b.Y - a.Y;
                float len = (float)Math.Sqrt(tr * tr + th * th);
                bowlNrm[i] = new System.Drawing.PointF(th / len, -tr / len);
            }
        }

        private void DrawBowlMesh()
        {
            int slices = 28, n = bowlPts.Length;
            for (int i = 0; i < n - 1; i++)
            {
                Gl.glBegin(Gl.GL_QUAD_STRIP);
                for (int k = 0; k <= slices; k++)
                {
                    float th = (float)(2.0 * Math.PI * k / slices);
                    float c = (float)Math.Cos(th), s = (float)Math.Sin(th);
                    float u = (float)k / slices * 2f;
                    Gl.glNormal3f(bowlNrm[i].X * c, bowlNrm[i].Y, bowlNrm[i].X * s);
                    Gl.glTexCoord2f(u, i / (float)(n - 1));
                    Gl.glVertex3f(bowlPts[i].X * c, bowlPts[i].Y, bowlPts[i].X * s);
                    Gl.glNormal3f(bowlNrm[i + 1].X * c, bowlNrm[i + 1].Y, bowlNrm[i + 1].X * s);
                    Gl.glTexCoord2f(u, (i + 1) / (float)(n - 1));
                    Gl.glVertex3f(bowlPts[i + 1].X * c, bowlPts[i + 1].Y, bowlPts[i + 1].X * s);
                }
                Gl.glEnd();
            }
        }

        private void DrawBowlAtStation(int i)
        {
            Station s = stations[i];
            float pulse = (i == stage) ? 1f + 0.1f * (float)Math.Sin(animTime * 5f) : 1f;
            float sc = 0.7f * pulse;
            Gl.glPushMatrix();
            Gl.glTranslatef(s.bowlX, 0.05f, s.bowlZ);
            Gl.glRotatef(animTime * 40f, 0, 1, 0);
            Gl.glScalef(sc, sc, sc);
            UseTexOrCol("wood", 0.6f, 0.4f, 0.2f);
            if (!shadowPass && s.visited) Gl.glColor3f(0.6f, 1f, 0.6f);
            DrawBowlMesh();
            NoTex();
            if (!s.visited) { Col(s.food[0], s.food[1], s.food[2]); Sph(0, 0.95f, 0, 0.75f, 0.28f, 0.75f); }
            Gl.glPopMatrix();

            if (!shadowPass && i == stage)
            {
                NoTex();
                Gl.glDisable(Gl.GL_LIGHTING);
                Gl.glColor3f(1f, 0.9f, 0.2f);
                Gl.glPushMatrix();
                Gl.glTranslatef(s.bowlX, 0.08f, s.bowlZ);
                Gl.glRotatef(-90f, 1, 0, 0);
                float rs = 1f + 0.15f * (float)Math.Sin(animTime * 5f);
                Glut.glutSolidTorus(0.05, 1.3 * rs, 8, 28);
                Gl.glPopMatrix();
                if (lightingEnabled) Gl.glEnable(Gl.GL_LIGHTING);
            }
        }

        // золотая миска — объект независимых геометрических преобразований
        private void DrawShowcaseBowl()
        {
            float cx, cy, cz, sc;
            GetBowlPose(out cx, out cy, out cz, out sc);
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, cy, cz);
            if (combActive) Gl.glRotatef(360f * combT, 1, 1, 0);
            Gl.glRotatef(bowlRotY, 0, 1, 0);
            Gl.glRotatef(bowlRotX, 1, 0, 0);
            Gl.glScalef(sc, sc, sc);
            Gl.glTranslatef(0f, -0.6f, 0f);
            UseTexOrCol("wood", 1f, 0.85f, 0.3f);
            if (!shadowPass) Gl.glColor3f(1f, 0.85f, 0.3f);
            DrawBowlMesh();
            NoTex();
            Gl.glPopMatrix();
        }

        private void DrawParticles()
        {
            if (particles.Count == 0) return;
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glDepthMask(Gl.GL_FALSE);
            Gl.glPointSize(5f);
            Gl.glBegin(Gl.GL_POINTS);
            foreach (Particle p in particles)
            {
                Gl.glColor4f(p.r, p.g, p.b, Math.Max(0f, p.life / p.maxLife));
                Gl.glVertex3f(p.x, p.y, p.z);
            }
            Gl.glEnd();
            Gl.glDepthMask(Gl.GL_TRUE);
            if (lightingEnabled) Gl.glEnable(Gl.GL_LIGHTING);
        }

        private void DrawMarkers()
        {
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            for (int i = 0; i < 2; i++)
            {
                float[] c = lightPalette[lightColor[i]];
                Gl.glColor3f(c[0], c[1], c[2]);
                Gl.glPushMatrix();
                Gl.glTranslatef(lightPos[i][0], lightPos[i][1], lightPos[i][2]);
                Glut.glutSolidSphere(i == activeLight ? 0.55 : 0.35, 12, 12);
                Gl.glPopMatrix();
            }
            if (gotoActive)
            {
                Gl.glColor3f(1f, 0.3f, 0.3f);
                Gl.glPushMatrix();
                Gl.glTranslatef(gotoX, 0.06f, gotoZ);
                Gl.glRotatef(-90f, 1, 0, 0);
                Glut.glutSolidTorus(0.05, 0.4, 6, 16);
                Gl.glPopMatrix();
            }
            if (lightingEnabled) Gl.glEnable(Gl.GL_LIGHTING);
        }

        private void DrawHud()
        {
            Begin2D();
            int maxW = Math.Max(300, Math.Min(780, AnT.Width - 40));
            TexInfo t = GetTextTex(hudText, maxW, 18f);
            DrawTex2D(t.id, (AnT.Width - t.w) / 2f, 12f, t.w, t.h);
        }
    }
}
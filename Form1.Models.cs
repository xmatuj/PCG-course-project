using System;
using Tao.OpenGl;
using Tao.FreeGlut;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1
    {
        // Все животные строятся в локальных координатах, смотрят в сторону +Z, стоят на y = 0
        private void DrawAnimal(int i)
        {
            NoTex();
            float t = animTime;
            switch (i)
            {
                case 0: DrawLion(t); break;
                case 1: DrawFox(t); break;
                case 2: DrawWalrus(t); break;
                case 3: DrawElephant(t); break;
                case 4: DrawCrane(t); break;
                case 5: DrawRhino(t); break;
                case 6: DrawKangaroo(t); break;
                case 7: DrawBear(t); break;
            }
        }

        private void DrawLion(float t)
        {
            Col(0.85f, 0.65f, 0.3f); Sph(0, 0.95f, 0, 0.5f, 0.45f, 0.95f); Legs4(0.3f, 0.55f, 0.7f, 0.1f);
            Col(0.9f, 0.72f, 0.4f); Sph(0, 1.25f, 1.0f, 0.36f, 0.34f, 0.36f);
            float p = 1f + 0.06f * (float)Math.Sin(t * 2.5f);
            Col(0.4f, 0.22f, 0.08f + 0.05f * (float)Math.Sin(t * 2f)); Sph(0, 1.25f, 0.85f, 0.62f * p, 0.6f * p, 0.42f);
            Col(0.95f, 0.8f, 0.55f); Sph(0, 1.15f, 1.3f, 0.17f, 0.12f, 0.18f);
            Col(0.1f, 0.05f, 0.05f); Sph(0, 1.2f, 1.46f, 0.05f, 0.04f, 0.04f);
            Eyes(0, 1.37f, 1.3f, 0.14f, 0.045f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 1.0f, -0.95f);
            Gl.glRotatef((float)Math.Sin(t * 3f) * 25f, 0, 1, 0);
            Gl.glRotatef(180f, 0, 1, 0); Gl.glRotatef(-30f, 1, 0, 0);
            Col(0.85f, 0.65f, 0.3f); Glu.gluCylinder(quadric, 0.05, 0.04, 0.9, 8, 1);
            Gl.glTranslatef(0, 0, 0.9f); Col(0.35f, 0.18f, 0.06f); Glut.glutSolidSphere(0.1, 8, 8);
            Gl.glPopMatrix();
        }

        private void DrawFox(float t)
        {
            Col(0.2f, 0.1f, 0.05f); Legs4(0.15f, 0.4f, 0.4f, 0.05f);
            Col(0.9f, 0.45f, 0.1f); Sph(0, 0.6f, 0, 0.28f, 0.27f, 0.6f);
            Sph(0, 0.8f, 0.65f, 0.22f, 0.2f, 0.22f);
            ConeY(-0.12f, 0.95f, 0.62f, 0.07f, 0.2f); ConeY(0.12f, 0.95f, 0.62f, 0.07f, 0.2f);
            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.74f, 0.8f); Col(0.95f, 0.5f, 0.15f); Glut.glutSolidCone(0.1, 0.3, 10, 2); Gl.glPopMatrix();
            Col(0.05f, 0.05f, 0.05f); Sph(0, 0.74f, 1.1f, 0.035f, 0.035f, 0.035f);
            Eyes(0, 0.86f, 0.82f, 0.1f, 0.03f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.65f, -0.55f);
            Gl.glRotatef((float)Math.Sin(t * 3f) * 30f, 0, 1, 0);
            Gl.glRotatef(180f, 0, 1, 0); Gl.glRotatef(-20f, 1, 0, 0);
            Col(0.9f, 0.45f, 0.1f); Sph(0, 0, 0.5f, 0.17f, 0.17f, 0.55f);
            Col(1f, 1f, 1f); Sph(0, 0, 0.95f, 0.15f, 0.15f, 0.2f);
            Gl.glPopMatrix();
        }

        private void DrawWalrus(float t)
        {
            Col(0.55f, 0.4f, 0.3f); Sph(0, 0.5f, 0, 0.85f, 0.55f, 1.15f);
            Sph(0, 0.95f, 1.0f, 0.42f, 0.42f, 0.45f);
            Col(0.7f, 0.55f, 0.45f); Sph(0, 0.8f, 1.4f, 0.28f, 0.2f, 0.18f);
            Col(0.98f, 0.95f, 0.85f);
            for (int s = -1; s <= 1; s += 2)
            {
                Gl.glPushMatrix(); Gl.glTranslatef(s * 0.13f, 0.7f, 1.5f); Gl.glRotatef(90f, 1, 0, 0);
                Glut.glutSolidCone(0.045, 0.45, 8, 2); Gl.glPopMatrix();
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Col(1f, 1f, 1f); Sph(s * 0.18f, 1.07f, 1.36f, 0.08f, 0.08f, 0.08f);
                Col(0.05f, 0.05f, 0.05f); Sph(s * 0.18f, 1.07f, 1.42f, 0.045f, 0.045f, 0.045f);
            }
            Col(0.5f, 0.35f, 0.25f);
            for (int s = -1; s <= 1; s += 2)
            {
                Gl.glPushMatrix(); Gl.glTranslatef(s * 0.85f, 0.45f, 0.4f);
                Gl.glRotatef(s * (25f + (float)Math.Sin(t * 2f) * 15f), 0, 0, 1);
                Sph(s * 0.2f, 0, 0, 0.35f, 0.07f, 0.3f);
                Gl.glPopMatrix();
            }
        }

        private void DrawElephant(float t)
        {
            Col(0.55f, 0.55f, 0.6f);
            Sph(0, 1.4f, 0, 0.9f, 0.85f, 1.3f); Legs4(0.5f, 0.8f, 0.8f, 0.22f);
            Sph(0, 1.7f, 1.35f, 0.6f, 0.6f, 0.55f);
            for (int s = -1; s <= 1; s += 2)
            {
                Gl.glPushMatrix(); Gl.glTranslatef(s * 0.65f, 1.8f, 1.2f);
                Gl.glRotatef(s * (20f + (float)Math.Sin(t * 3f) * 20f), 0, 1, 0);
                Col(0.6f, 0.5f, 0.52f); Sph(s * 0.25f, 0, 0, 0.45f, 0.5f, 0.08f);
                Gl.glPopMatrix();
            }
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 1.55f, 1.85f);
            Col(0.55f, 0.55f, 0.6f);
            for (int k = 0; k < 5; k++)
            {
                Gl.glRotatef(10f + (float)Math.Sin(t * 2f + k * 0.5f) * 12f, 1, 0, 0);
                Glu.gluCylinder(quadric, 0.16 - k * 0.02, 0.14 - k * 0.02, 0.3, 10, 1);
                Gl.glTranslatef(0, 0, 0.3f);
            }
            Gl.glPopMatrix();
            Col(0.98f, 0.95f, 0.85f);
            for (int s = -1; s <= 1; s += 2)
            {
                Gl.glPushMatrix(); Gl.glTranslatef(s * 0.3f, 1.4f, 1.8f); Glut.glutSolidCone(0.06, 0.5, 8, 2); Gl.glPopMatrix();
            }
            Eyes(0, 1.95f, 1.8f, 0.3f, 0.05f);
        }

        private void DrawCrane(float t)
        {
            Col(0.9f, 0.7f, 0.2f); CylY(-0.1f, 0, 0, 0.025f, 0.9f); CylY(0.1f, 0, 0, 0.025f, 0.9f);
            Col(0.95f, 0.95f, 0.95f); Sph(0, 1.1f, 0, 0.28f, 0.24f, 0.5f);
            Sph(0, 1.15f, -0.5f, 0.12f, 0.1f, 0.35f);
            float peck = 35f * Math.Max(0f, (float)Math.Sin(t * 1.8f));
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 1.2f, 0.4f);
            Gl.glRotatef(-70f + peck * 2.5f, 1, 0, 0);
            Col(0.95f, 0.95f, 0.95f); Glu.gluCylinder(quadric, 0.04, 0.04, 0.8, 8, 1);
            Gl.glTranslatef(0, 0, 0.8f);
            Sph(0, 0, 0, 0.09f, 0.09f, 0.09f);
            Col(0.9f, 0.6f, 0.1f); Glut.glutSolidCone(0.04, 0.35, 8, 2);
            Col(0.9f, 0.1f, 0.1f); Sph(0, 0.07f, 0.0f, 0.05f, 0.03f, 0.05f);
            Col(0.05f, 0.05f, 0.05f);
            Sph(-0.075f, 0.03f, 0.03f, 0.03f, 0.03f, 0.03f);
            Sph(0.075f, 0.03f, 0.03f, 0.03f, 0.03f, 0.03f);
            Gl.glPopMatrix();
        }

        private void DrawRhino(float t)
        {
            Col(0.5f, 0.5f, 0.52f);
            Sph(0, 1.0f, 0, 0.7f, 0.6f, 1.2f); Legs4(0.4f, 0.7f, 0.65f, 0.17f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.9f, 1.0f);
            Gl.glRotatef((float)Math.Sin(t * 1.5f) * 10f, 0, 1, 0);
            Sph(0, 0, 0.45f, 0.42f, 0.42f, 0.6f);
            Col(0.85f, 0.8f, 0.7f);
            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.3f, 0.95f); Gl.glRotatef(-60f, 1, 0, 0); Glut.glutSolidCone(0.12, 0.55, 10, 2); Gl.glPopMatrix();
            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.3f, 0.65f); Gl.glRotatef(-60f, 1, 0, 0); Glut.glutSolidCone(0.08, 0.3, 10, 2); Gl.glPopMatrix();
            Col(0.45f, 0.45f, 0.47f);
            ConeY(-0.3f, 0.35f, 0.3f, 0.07f, 0.2f); ConeY(0.3f, 0.35f, 0.3f, 0.07f, 0.2f);
            Eyes(0, 0.2f, 0.75f, 0.35f, 0.045f);
            Gl.glPopMatrix();
        }

        private void DrawKangaroo(float t)
        {
            float hop = (float)Math.Abs(Math.Sin(t * 3f)) * 0.7f;
            Gl.glPushMatrix();
            Gl.glTranslatef(0, hop, 0);
            Col(0.75f, 0.5f, 0.3f);
            Gl.glPushMatrix(); Gl.glTranslatef(0, 1.2f, 0); Gl.glRotatef(-30f, 1, 0, 0); Sph(0, 0, 0, 0.45f, 0.45f, 0.8f); Gl.glPopMatrix();
            Sph(0, 2.0f, 0.5f, 0.25f, 0.25f, 0.3f);
            ConeY(-0.1f, 2.2f, 0.45f, 0.06f, 0.35f); ConeY(0.1f, 2.2f, 0.45f, 0.06f, 0.35f);
            Col(0.85f, 0.65f, 0.45f); Sph(0, 1.9f, 0.8f, 0.12f, 0.1f, 0.15f);
            Eyes(0, 2.08f, 0.72f, 0.12f, 0.035f);
            Col(0.75f, 0.5f, 0.3f);
            Sph(-0.3f, 0.5f, -0.1f, 0.2f, 0.5f, 0.35f); Sph(0.3f, 0.5f, -0.1f, 0.2f, 0.5f, 0.35f);
            Sph(-0.3f, 1.3f, 0.7f, 0.1f, 0.1f, 0.2f); Sph(0.3f, 1.3f, 0.7f, 0.1f, 0.1f, 0.2f);
            Box(-0.3f, 0.05f, 0.25f, 0.2f, 0.08f, 0.6f); Box(0.3f, 0.05f, 0.25f, 0.2f, 0.08f, 0.6f);
            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.8f, -0.5f); Gl.glRotatef(180f, 0, 1, 0); Gl.glRotatef(40f, 1, 0, 0);
            Glut.glutSolidCone(0.2, 1.2, 10, 2); Gl.glPopMatrix();
            Gl.glPopMatrix();
        }

        private void DrawBear(float t)
        {
            Col(0.4f, 0.25f, 0.12f);
            Sph(0, 1.0f, 0, 0.75f, 0.85f, 0.7f);
            Sph(0, 1.95f, 0.25f, 0.42f, 0.4f, 0.42f);
            Sph(-0.3f, 2.3f, 0.2f, 0.14f, 0.14f, 0.1f); Sph(0.3f, 2.3f, 0.2f, 0.14f, 0.14f, 0.1f);
            Sph(-0.35f, 0.2f, 0.4f, 0.28f, 0.2f, 0.4f); Sph(0.35f, 0.2f, 0.4f, 0.28f, 0.2f, 0.4f);
            Sph(-0.7f, 1.1f, 0.35f, 0.2f, 0.45f, 0.2f);
            Gl.glPushMatrix(); Gl.glTranslatef(0.6f, 1.5f, 0.3f); Gl.glRotatef(30f + (float)Math.Sin(t * 4f) * 30f, 0, 0, 1);
            Sph(0.15f, 0.2f, 0, 0.2f, 0.45f, 0.2f); Gl.glPopMatrix();
            Col(0.7f, 0.55f, 0.35f); Sph(0, 1.85f, 0.62f, 0.2f, 0.15f, 0.15f);
            Col(0.05f, 0.05f, 0.05f); Sph(0, 1.92f, 0.76f, 0.05f, 0.04f, 0.04f);
            Eyes(0, 2.05f, 0.6f, 0.15f, 0.04f);
        }

        // === Воробей (управляется с клавиатуры/мыши) ===
        private void DrawSparrow()
        {
            Body b = bodies[SPARROW];
            float sq = b.squash;
            float wing = animationEnabled ? (float)Math.Sin(animTime * 18f) * 35f : 0f;
            float tail = animationEnabled ? (float)Math.Sin(animTime * 6f) * 10f : 0f;
            NoTex();
            Gl.glPushMatrix();
            Gl.glTranslatef(b.x, b.y, b.z);
            Gl.glRotatef(sparrowAngle, 0, 1, 0);
            Gl.glScalef(1f + sq * 0.4f, 1f - sq * 0.5f, 1f + sq * 0.4f);

            Col(0.55f, 0.38f, 0.20f); Sph(0, 0, 0, 0.45f, 0.40f, 0.70f);
            Col(0.60f, 0.45f, 0.25f); Sph(0, 0.35f, -0.55f, 0.32f, 0.32f, 0.32f);
            Col(0.20f, 0.12f, 0.06f); Sph(0, 0.68f, -0.55f, 0.30f, 0.10f, 0.30f);
            Col(0.05f, 0.05f, 0.05f); Sph(-0.26f, 0.40f, -0.75f, 0.07f, 0.07f, 0.07f); Sph(0.26f, 0.40f, -0.75f, 0.07f, 0.07f, 0.07f);
            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.32f, -0.8f); Gl.glRotatef(180f, 1, 0, 0);
            Col(0.95f, 0.70f, 0.10f); Glut.glutSolidCone(0.08, 0.25, 10, 10); Gl.glPopMatrix();

            Gl.glPushMatrix(); Gl.glTranslatef(0, 0.10f, 0.45f); Gl.glRotatef(20f + tail, 1, 0, 0); Gl.glTranslatef(0, 0, 0.25f);
            Col(0.35f, 0.22f, 0.10f); Gl.glScalef(0.30f, 0.08f, 0.50f); TexBox(1, 1, 1, 1, 1); Gl.glPopMatrix();

            Col(0.90f, 0.70f, 0.20f);
            CylY(-0.12f, -0.40f, 0.05f, 0.025f, 0.25f); CylY(0.12f, -0.40f, 0.05f, 0.025f, 0.25f);

            Col(0.45f, 0.30f, 0.15f);
            Gl.glPushMatrix(); Gl.glTranslatef(-0.42f, 0.10f, 0f); Gl.glRotatef(wing, 0, 0, 1); Sph(0, 0, 0, 0.35f, 0.10f, 0.45f); Gl.glPopMatrix();
            Gl.glPushMatrix(); Gl.glTranslatef(0.42f, 0.10f, 0f); Gl.glRotatef(-wing, 0, 0, 1); Sph(0, 0, 0, 0.35f, 0.10f, 0.45f); Gl.glPopMatrix();
            Gl.glPopMatrix();
        }

        // === Крокодил (управляется стрелками) ===
        private void DrawCrocodile()
        {
            Body b = bodies[CROC];
            float sq = b.squash;
            float t = animTime;
            float jaw = crocJaw > 0f ? (float)Math.Sin(Math.Min(1f, crocJaw / 0.7f) * Math.PI) * 45f
                                      : 6f + (float)Math.Sin(t * 2f) * 3f;
            NoTex();
            Gl.glPushMatrix();
            Gl.glTranslatef(b.x, 0f, b.z);
            Gl.glRotatef(crocAngle, 0, 1, 0);
            Gl.glScalef(1f + sq * 0.35f, 1f - sq * 0.45f, 1f + sq * 0.35f);

            UseTexOrCol("skin", 0.2f, 0.45f, 0.2f);
            Sph(0, 0.5f, 0, 0.65f, 0.32f, 1.5f);
            NoTex();
            Col(0.12f, 0.3f, 0.12f);
            for (int k = 0; k < 6; k++) ConeY(0, 0.78f, -1.0f + k * 0.4f, 0.08f, 0.2f);
            Col(0.15f, 0.38f, 0.15f);
            for (int s = -1; s <= 1; s += 2) { Sph(s * 0.75f, 0.22f, 0.7f, 0.25f, 0.18f, 0.18f); Sph(s * 0.75f, 0.22f, -0.6f, 0.25f, 0.18f, 0.18f); }

            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.45f, -1.4f);
            Gl.glRotatef((float)Math.Sin(t * 2.5f) * 20f, 0, 1, 0);
            Gl.glRotatef(180f, 0, 1, 0);
            Col(0.2f, 0.45f, 0.2f); Glut.glutSolidCone(0.4, 2.0, 12, 2);
            Gl.glPopMatrix();

            Col(0.22f, 0.5f, 0.22f); Box(0, 0.55f, 1.9f, 0.4f, 0.14f, 1.1f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0, 0.42f, 1.45f);
            Gl.glRotatef(jaw, 1, 0, 0);
            Col(0.2f, 0.45f, 0.2f); Box(0, -0.04f, 0.5f, 0.36f, 0.1f, 1.0f);
            Col(0.95f, 0.95f, 0.85f);
            for (int k = 0; k < 5; k++)
                for (int s = -1; s <= 1; s += 2)
                { Gl.glPushMatrix(); Gl.glTranslatef(s * 0.15f, 0.02f, 0.15f + k * 0.2f); Gl.glRotatef(-90f, 1, 0, 0); Glut.glutSolidCone(0.025, 0.1, 6, 1); Gl.glPopMatrix(); }
            Gl.glPopMatrix();
            Col(0.95f, 0.95f, 0.85f);
            for (int k = 0; k < 5; k++)
                for (int s = -1; s <= 1; s += 2)
                { Gl.glPushMatrix(); Gl.glTranslatef(s * 0.15f, 0.48f, 1.5f + k * 0.2f); Gl.glRotatef(90f, 1, 0, 0); Glut.glutSolidCone(0.025, 0.1, 6, 1); Gl.glPopMatrix(); }

            Col(0.9f, 0.8f, 0.2f); Sph(-0.18f, 0.7f, 1.55f, 0.09f, 0.09f, 0.09f); Sph(0.18f, 0.7f, 1.55f, 0.09f, 0.09f, 0.09f);
            Col(0.05f, 0.05f, 0.05f); Sph(-0.18f, 0.72f, 1.62f, 0.04f, 0.04f, 0.04f); Sph(0.18f, 0.72f, 1.62f, 0.04f, 0.04f, 0.04f);
            Gl.glPopMatrix();
        }
    }
}
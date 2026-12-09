using System;
using System.Collections.Generic;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1
    {
        private class Body
        {
            public float x, y, z, vx, vy, vz, r, mass, squash;
            public bool gravity, controlled;
        }

        private class Station
        {
            public string name, line;
            public float x, z, rotY, bowlX, bowlZ, h;
            public int type; // 0 - клетка с решёткой, 1 - бассейн, 2 - загон, 3 - пруд
            public float[] food;
            public bool visited;
        }

        private class Particle
        {
            public float x, y, z, vx, vy, vz, life, maxLife, r, g, b;
        }

        private const int SPARROW = 0, CROC = 1;
        private List<Body> bodies = new List<Body>();
        private Station[] stations = new Station[9];
        private List<float[]> obstacles = new List<float[]>(); // x, z, R, H
        private List<Particle> particles = new List<Particle>();
        private Random rnd = new Random();
        private float fountainAcc = 0f;

        private float sparrowAngle = 0f, crocAngle = 180f, crocJaw = 0f;
        private bool gotoActive = false;
        private float gotoX, gotoZ;

        private int stage = 0;
        private string hudText = "";

        private static float EllVol(float a, float b, float c) { return 4f / 3f * (float)Math.PI * a * b * c; }

        // === Инициализация станций по стихотворению ===
        private void InitStations()
        {
            string[] names = { "Лев", "Лисица", "Морж", "Слон", "Журавль", "Носорог", "Кенгуру", "Медведь", "Крокодил" };
            string[] lines = {
                "Пообедал я сперва за решёткою у льва.",
                "Подкрепился у лисицы.",
                "У моржа попил водицы.",
                "Ел морковку у слона.",
                "С журавлем поел пшена.",
                "Погостил у носорога, отрубей поел немного.",
                "Побывал я на пиру у хвостатых кенгуру.",
                "Был на праздничном обеде у мохнатого медведя.",
                "А зубастый крокодил чуть меня не проглотил!" };
            int[] types = { 0, 0, 1, 2, 2, 2, 2, 0, 3 };
            float[] heights = { 2.4f, 2.4f, 0.6f, 1.1f, 1.1f, 1.1f, 1.1f, 2.4f, 0f };
            float[][] food = new float[][] {
                new float[] { 0.8f, 0.15f, 0.15f }, new float[] { 0.9f, 0.5f, 0.2f }, new float[] { 0.3f, 0.6f, 1f },
                new float[] { 1f, 0.55f, 0.1f }, new float[] { 1f, 0.9f, 0.3f }, new float[] { 0.8f, 0.7f, 0.45f },
                new float[] { 0.4f, 0.85f, 0.3f }, new float[] { 0.95f, 0.7f, 0.1f }, new float[] { 1f, 1f, 1f } };
            for (int i = 0; i < 9; i++)
            {
                float phi = (165f - i * 18.75f) * (float)Math.PI / 180f;
                Station s = new Station();
                s.name = names[i]; s.line = lines[i]; s.type = types[i]; s.h = heights[i]; s.food = food[i];
                s.x = 12.6f * (float)Math.Cos(phi);
                s.z = -10.5f * (float)Math.Sin(phi);
                s.rotY = (float)(Math.Atan2(-s.x, -s.z) * 180.0 / Math.PI);
                s.bowlX = s.x * 0.72f; s.bowlZ = s.z * 0.72f;
                stations[i] = s;
            }
        }

        private void ResetWorld()
        {
            bodies.Clear(); particles.Clear(); obstacles.Clear();

            Body sp = new Body();
            sp.x = 0f; sp.y = 3f; sp.z = 9f; sp.r = 0.5f; sp.mass = EllVol(0.45f, 0.4f, 0.7f); sp.controlled = true;
            bodies.Add(sp);

            Body cr = new Body();
            cr.x = stations[8].x * 0.78f; cr.z = stations[8].z * 0.78f; cr.y = 0.6f; cr.r = 1.2f;
            cr.mass = EllVol(0.75f, 0.5f, 2.2f); cr.controlled = true;
            bodies.Add(cr);

            float[][] balls = new float[][] {
                new float[] { -3f, 4f, 3f, 0.5f }, new float[] { 3f, 5f, 2f, 0.7f },
                new float[] { 0f, 3f, -3f, 0.4f }, new float[] { -5f, 6f, -1f, 0.9f } };
            foreach (float[] bl in balls)
            {
                Body b = new Body();
                b.x = bl[0]; b.y = bl[1]; b.z = bl[2]; b.r = bl[3];
                b.mass = EllVol(b.r, b.r, b.r); b.gravity = true;
                bodies.Add(b);
            }

            for (int i = 0; i < 8; i++)
                obstacles.Add(new float[] { stations[i].x, stations[i].z, 1.5f, stations[i].h });
            obstacles.Add(new float[] { 0f, 0f, 1.35f, 1.1f }); // фонтан

            stage = 0; markerU = 0f; crocJaw = 0f; gotoActive = false;
            sparrowAngle = 0f; crocAngle = 180f;
            foreach (Station s in stations) s.visited = false;
            hudText = "Где обедал, воробей? В зоопарке у зверей.\nСледующая остановка: " + stations[0].name;
        }

        // === Физика ===
        private void UpdatePhysics(float dt)
        {
            int steps = 3;
            float h = dt / steps;
            for (int s = 0; s < steps; s++) PhysicsStep(h);
            if (crocJaw > 0f) crocJaw -= dt;
            float k = (float)Math.Exp(-5f * dt);
            foreach (Body b in bodies) b.squash *= k;
        }

        private void PhysicsStep(float h)
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                Body b = bodies[i];
                if (b.gravity) b.vy -= 9.8f * h;
                if (b.controlled)
                {
                    float d = (float)Math.Exp(-(i == CROC ? 2.4f : 2.8f) * h);
                    b.vx *= d; b.vz *= d;
                    if (i == SPARROW) b.vy *= d;
                }
                b.x += b.vx * h; b.y += b.vy * h; b.z += b.vz * h;

                if (i == CROC) { b.y = 0.6f; b.vy = 0f; }
                else if (i == SPARROW)
                {
                    if (b.y < b.r) { b.y = b.r; if (b.vy < 0) b.vy = -b.vy * 0.3f; }
                    if (b.y > 9f) { b.y = 9f; if (b.vy > 0) b.vy = 0f; }
                }
                else if (b.y < b.r)
                {
                    b.y = b.r;
                    if (b.vy < -0.5f)
                    {
                        float imp = -b.vy;
                        b.vy = imp * 0.72f;
                        b.squash = Math.Max(b.squash, Math.Min(0.7f, imp * 0.08f));
                        if (imp > 2.5f) { PlaySfx("hit"); Emit(b.x, 0.1f, b.z, 6, 0.6f, 0.5f, 0.4f, 1.5f); }
                    }
                    else b.vy = 0f;
                    float fr = (float)Math.Exp(-0.5f * h);
                    b.vx *= fr; b.vz *= fr;
                }

                // ограда
                float lim = 14.2f - b.r;
                if (b.x > lim) { b.x = lim; if (b.vx > 0) b.vx = -b.vx * 0.8f; }
                if (b.x < -lim) { b.x = -lim; if (b.vx < 0) b.vx = -b.vx * 0.8f; }
                if (b.z > lim) { b.z = lim; if (b.vz > 0) b.vz = -b.vz * 0.8f; }
                if (b.z < -lim) { b.z = -lim; if (b.vz < 0) b.vz = -b.vz * 0.8f; }

                CollideWithBowl(b);
                // препятствия (бесконечная масса)
                foreach (float[] o in obstacles)
                {
                    if (b.y - b.r >= o[3]) continue;
                    float dx = b.x - o[0], dz = b.z - o[1];
                    float dist = (float)Math.Sqrt(dx * dx + dz * dz);
                    float rr = o[2] + b.r;
                    if (dist < rr && dist > 1e-4f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        b.x = o[0] + nx * rr; b.z = o[1] + nz * rr;
                        float vn = b.vx * nx + b.vz * nz;
                        if (vn < 0)
                        {
                            b.vx -= 1.8f * vn * nx; b.vz -= 1.8f * vn * nz;
                            b.squash = Math.Max(b.squash, Math.Min(0.6f, -vn * 0.1f));
                            if (-vn > 2f) { PlaySfx("hit"); Emit(b.x, b.y, b.z, 5, 0.7f, 0.7f, 0.7f, 1.2f); }
                        }
                    }
                }
            }

            // упругие столкновения тел (масса ~ объёму)
            for (int i = 0; i < bodies.Count; i++)
                for (int j = i + 1; j < bodies.Count; j++)
                {
                    Body a = bodies[i], c = bodies[j];
                    float dx = c.x - a.x, dy = c.y - a.y, dz = c.z - a.z;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
                    float rr = a.r + c.r;
                    if (dist >= rr || dist < 1e-4f) continue;
                    float nx = dx / dist, ny = dy / dist, nz = dz / dist;
                    float inv1 = 1f / a.mass, inv2 = 1f / c.mass;
                    float ov = rr - dist;
                    float s1 = inv1 / (inv1 + inv2), s2 = inv2 / (inv1 + inv2);
                    a.x -= nx * ov * s1; a.y -= ny * ov * s1; a.z -= nz * ov * s1;
                    c.x += nx * ov * s2; c.y += ny * ov * s2; c.z += nz * ov * s2;
                    float vrel = (a.vx - c.vx) * nx + (a.vy - c.vy) * ny + (a.vz - c.vz) * nz;
                    if (vrel > 0f)
                    {
                        float e = 0.95f;
                        float imp = (1f + e) * vrel / (inv1 + inv2);
                        a.vx -= imp * inv1 * nx; a.vy -= imp * inv1 * ny; a.vz -= imp * inv1 * nz;
                        c.vx += imp * inv2 * nx; c.vy += imp * inv2 * ny; c.vz += imp * inv2 * nz;
                        float sq = Math.Min(0.8f, vrel * 0.12f);
                        a.squash = Math.Max(a.squash, sq); c.squash = Math.Max(c.squash, sq);
                        if (vrel > 1.2f)
                        {
                            PlaySfx("hit");
                            Emit((a.x + c.x) / 2f, (a.y + c.y) / 2f, (a.z + c.z) / 2f, 8, 0.8f, 0.75f, 0.6f, 2f);
                        }
                    }
                }
        }

        // Положение и масштаб «золотой миски» (общие для рисования и физики)
        private void GetBowlPose(out float cx, out float cy, out float cz, out float sc)
        {
            sc = bowlScale * 0.8f;
            float lift = 0f;
            if (combActive)
            {
                float k = (float)Math.Sin(Math.PI * combT);
                lift = k * 2f;
                sc *= 1f + 0.8f * k;
            }
            cx = 6.5f; cz = 8.5f; cy = 0.6f + lift; // cy — высота точки вращения
        }

        // Миска — неподвижное препятствие с бесконечной массой (сфера, пересчитывается каждый шаг)
        private void CollideWithBowl(Body b)
        {
            float px, py, pz, sc;
            GetBowlPose(out px, out py, out pz, out sc);
            float cy = py + 0.05f * sc;
            float R = 1.05f * sc;

            float dx = b.x - px, dy = b.y - cy, dz = b.z - pz;
            if (dy < 0f) dy = 0f; // ниже центра выталкиваем только вбок
            float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
            float rr = R + b.r;
            if (dist >= rr || dist < 1e-4f) return;

            float nx = dx / dist, ny = dy / dist, nz = dz / dist;
            float push = rr - dist;
            b.x += nx * push; b.y += ny * push; b.z += nz * push;

            float vn = b.vx * nx + b.vy * ny + b.vz * nz;
            if (vn < 0f)
            {
                b.vx -= 1.8f * vn * nx; b.vy -= 1.8f * vn * ny; b.vz -= 1.8f * vn * nz;
                b.squash = Math.Max(b.squash, Math.Min(0.6f, -vn * 0.1f));
                if (-vn > 2f) { PlaySfx("hit"); Emit(b.x, b.y, b.z, 5, 1f, 0.85f, 0.3f, 1.2f); }
            }
        }

        // === Сюжет ===
        private void UpdateStory(float dt)
        {
            Body sp = bodies[SPARROW];
            if (stage < 8)
            {
                Station s = stations[stage];
                float dx = sp.x - s.bowlX, dz = sp.z - s.bowlZ;
                if (dx * dx + dz * dz < 2.2f * 2.2f && sp.y < 3.5f) Eat();
            }
            else if (stage == 8)
            {
                Body cr = bodies[CROC];
                float dx = sp.x - cr.x, dy = sp.y - cr.y, dz = sp.z - cr.z;
                if (Math.Sqrt(dx * dx + dy * dy + dz * dz) < 3.4f)
                {
                    stage = 9;
                    visitedCroc();
                    CrocSnap();
                    float l = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (l < 1e-3f) { dx = 1f; dz = 0f; l = 1f; }
                    sp.vx += dx / l * 9f; sp.vz += dz / l * 9f; sp.vy += 5f;
                    PlaySfx("win");
                }
            }
        }

        private void visitedCroc()
        {
            stations[8].visited = true;
            hudText = stations[8].line + "\nКонец! Нажмите R, чтобы начать заново.";
        }

        private void Eat()
        {
            Station s = stations[stage];
            s.visited = true;
            Emit(s.bowlX, 0.9f, s.bowlZ, 45, s.food[0], s.food[1], s.food[2], 3.5f);
            PlaySfx("eat");
            stage++;
            string hint = stage < 8 ? "Следующая остановка: " + stations[stage].name
                                    : "Подлети к крокодилу (он управляется стрелками)";
            hudText = s.line + "\n" + hint;
        }

        private void CrocSnap()
        {
            crocJaw = 0.7f;
            PlaySfx("snap");
        }

        // === Частицы ===
        private void Emit(float x, float y, float z, int n, float r, float g, float b, float speed)
        {
            for (int i = 0; i < n && particles.Count < 2500; i++)
            {
                Particle p = new Particle();
                p.x = x; p.y = y; p.z = z;
                p.vx = (float)(rnd.NextDouble() - 0.5) * speed * 2f;
                p.vy = (float)rnd.NextDouble() * speed + speed * 0.5f;
                p.vz = (float)(rnd.NextDouble() - 0.5) * speed * 2f;
                p.maxLife = p.life = 0.6f + (float)rnd.NextDouble() * 0.8f;
                p.r = r; p.g = g; p.b = b;
                particles.Add(p);
            }
        }

        private void UpdateParticles(float dt)
        {
            if (!particlesEnabled) { particles.Clear(); return; }
            fountainAcc += dt * 90f;
            while (fountainAcc >= 1f && particles.Count < 2500)
            {
                fountainAcc -= 1f;
                Particle p = new Particle();
                p.x = 0f; p.y = 1.05f; p.z = 0f;
                p.vx = (float)(rnd.NextDouble() - 0.5) * 1.6f;
                p.vz = (float)(rnd.NextDouble() - 0.5) * 1.6f;
                p.vy = 5.5f + (float)rnd.NextDouble() * 1.5f;
                p.maxLife = p.life = 1.4f;
                p.r = 0.5f; p.g = 0.75f; p.b = 1f;
                particles.Add(p);
            }
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle p = particles[i];
                p.vy -= 9.8f * dt;
                p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt;
                p.life -= dt;
                if (p.life <= 0f || p.y < 0.03f) particles.RemoveAt(i);
            }
        }
    }
}
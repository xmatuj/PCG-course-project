using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Tao.OpenGl;
using Tao.FreeGlut;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Mayorov_Matvey_PRI_123_course
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private bool Down(Keys k)
        {
            return Form.ActiveForm == this && (GetAsyncKeyState((int)k) & 0x8000) != 0;
        }

        // === Сцена и режимы ===
        private int currentScene = 0;
        private readonly string[] sceneNames = { "3D (Зоопарк)", "2D-векторная (Безье, фрактал)", "2D-растровая (спрайт, фильтр)" };
        private bool animationEnabled = true, lightingEnabled = true, shadowsEnabled = true, perspective = true;
        private bool particlesEnabled = true, soundEnabled = true, filterEnabled = true;
        private bool glInitialized = false;
        private float animTime = 0f;
        private Stopwatch clock = new Stopwatch();
        private double lastTime = 0, fpsAccum = 0;
        private int fpsFrames = 0;
        private Glu.GLUquadric quadric;

        // === Камера ===
        private float camYaw = 0f, camPitch = 28f, camDist = 26f;
        private int camMode = 0; // 0 - сцена, 1 - воробей, 2 - крокодил
        private bool rightDown = false;
        private int lastMx, lastMy;
        private double[] mvMatrix = new double[16];
        private double[] prMatrix = new double[16];
        private int[] viewport = new int[4];

        // === Освещение (2 источника) ===
        private float[][] lightPos = new float[][] { new float[] { 8f, 16f, 10f, 1f }, new float[] { -9f, 6f, 8f, 1f } };
        private float[] lightBright = { 1.0f, 0.5f };
        private int[] lightColor = { 0, 1 };
        private int activeLight = 0;
        private readonly float[][] lightPalette = new float[][] {
            new float[] { 1f, 1f, 1f }, new float[] { 1f, 0.85f, 0.6f }, new float[] { 0.6f, 0.8f, 1f },
            new float[] { 1f, 0.5f, 0.5f }, new float[] { 0.6f, 1f, 0.6f } };

        // === Преобразования золотой миски ===
        private float bowlScale = 1f, bowlRotY = 0f, bowlRotX = 0f;
        private bool combActive = false;
        private float combT = 0f;

        // === Элементы интерфейса, создаваемые из кода ===
        private ToolStripLabel lblStage, lblTarget, lblLight;
        private ToolStripMenuItem miFilter, miParticles;
        private bool prevSnap = false;

        public Form1()
        {
            InitializeComponent();
            AnT.StencilBits = 8;
            AnT.DepthBits = 24;
            AnT.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            AnT.InitializeContexts();

            AnT.MouseMove += AnT_MouseMove;
            AnT.MouseDown += AnT_MouseDown;
            AnT.MouseUp += AnT_MouseUp;
            AnT.MouseWheel += AnT_MouseWheel;
            AnT.MouseEnter += (s, e) => AnT.Focus();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.FormClosing += (s, e) => CloseSounds();

            BuildMenus();
        }

        // === ЗАГРУЗКА ===
        private void Form1_Load(object sender, EventArgs e)
        {
            Glut.glutInit();
            Glut.glutInitDisplayMode(Glut.GLUT_RGB | Glut.GLUT_DOUBLE | Glut.GLUT_DEPTH);

            Gl.glClearColor(0.5f, 0.7f, 1.0f, 1.0f);
            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glEnable(Gl.GL_NORMALIZE);
            Gl.glEnable(Gl.GL_COLOR_MATERIAL);
            Gl.glColorMaterial(Gl.GL_FRONT_AND_BACK, Gl.GL_AMBIENT_AND_DIFFUSE);
            Gl.glLightModeli(Gl.GL_LIGHT_MODEL_TWO_SIDE, Gl.GL_TRUE);
            Gl.glLightModelfv(Gl.GL_LIGHT_MODEL_AMBIENT, new float[] { 0.15f, 0.15f, 0.15f, 1f });
            Gl.glMaterialfv(Gl.GL_FRONT_AND_BACK, Gl.GL_SPECULAR, new float[] { 0.25f, 0.25f, 0.25f, 1f });
            Gl.glMaterialf(Gl.GL_FRONT_AND_BACK, Gl.GL_SHININESS, 25f);
            Gl.glShadeModel(Gl.GL_SMOOTH);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glEnable(Gl.GL_POINT_SMOOTH);

            quadric = Glu.gluNewQuadric();
            Glu.gluQuadricNormals(quadric, Glu.GLU_SMOOTH);
            Glu.gluQuadricTexture(quadric, Gl.GL_TRUE);

            LoadAllTextures();
            LoadSpriteAtlas();
            LoadSounds();
            InitBowlProfile();
            InitStations();
            ResetWorld();
            ApplyAmbient();

            glInitialized = true;
            clock.Start();
            RenderTimer.Start();
        }

        // === ТАЙМЕР ===
        private void RenderTimer_Tick(object sender, EventArgs e)
        {
            if (!glInitialized) return;
            double now = clock.Elapsed.TotalSeconds;
            float dt = (float)(now - lastTime);
            lastTime = now;
            fpsAccum += dt; fpsFrames++;
            if (fpsAccum >= 1.0)
            {
                toolStripLabelFPS.Text = "FPS: " + (int)(fpsFrames / fpsAccum);
                fpsAccum = 0; fpsFrames = 0;
            }
            if (dt > 0.05f) dt = 0.05f;
            if (dt <= 0f) dt = 0.001f;

            Update(dt);
            Draw();

            toolStripLabelScene.Text = "Сцена: " + sceneNames[currentScene];
            lblStage.Text = "Этап: " + Math.Min(stage, 9) + "/9";
            lblTarget.Text = stage < 9 ? "Цель: " + stations[stage].name : "Конец";
            lblLight.Text = "Свет " + (activeLight + 1) + ": " + (int)(lightBright[activeLight] * 100) + "%";
        }

        private void Update(float dt)
        {
            if (animationEnabled)
            {
                animTime += dt;
                spriteTimer += dt;
                if (spriteTimer >= SPRITE_FRAME_TIME)
                {
                    spriteTimer = 0f;
                    currentSpriteFrame = (currentSpriteFrame + 1) % spriteFrameCount;
                }
            }
            if (currentScene == 0)
            {
                HandleInput3D(dt);
                UpdatePhysics(dt);
                UpdateStory(dt);
                UpdateParticles(dt);
                UpdateTransform(dt);
            }
            else if (currentScene == 1)
            {
                float d = stage - markerU;
                float step = 2f * dt;
                markerU += Math.Max(-step, Math.Min(step, d));
            }
        }

        // === ОТРИСОВКА ===
        private void Draw()
        {
            if (AnT.Width <= 0 || AnT.Height <= 0) return;
            Gl.glViewport(0, 0, AnT.Width, AnT.Height);
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT | Gl.GL_DEPTH_BUFFER_BIT | Gl.GL_STENCIL_BUFFER_BIT);

            if (currentScene == 0) Draw3DScene();
            else if (currentScene == 1) Draw2DVectorScene();
            else Draw2DRasterScene();

            Gl.glFlush();
            AnT.Invalidate();
        }

        private void Begin2D()
        {
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            Glu.gluOrtho2D(0, AnT.Width, 0, AnT.Height);
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();
            Gl.glDisable(Gl.GL_DEPTH_TEST);
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private void SetupLights()
        {
            if (!lightingEnabled) { Gl.glDisable(Gl.GL_LIGHTING); return; }
            Gl.glEnable(Gl.GL_LIGHTING);
            for (int i = 0; i < 2; i++)
            {
                int id = Gl.GL_LIGHT0 + i;
                float[] c = lightPalette[lightColor[i]];
                float b = lightBright[i];
                float am = i == 0 ? 0.22f : 0f;
                Gl.glLightfv(id, Gl.GL_POSITION, lightPos[i]);
                Gl.glLightfv(id, Gl.GL_DIFFUSE, new float[] { c[0] * b, c[1] * b, c[2] * b, 1f });
                Gl.glLightfv(id, Gl.GL_SPECULAR, new float[] { c[0] * b * 0.5f, c[1] * b * 0.5f, c[2] * b * 0.5f, 1f });
                Gl.glLightfv(id, Gl.GL_AMBIENT, new float[] { c[0] * am, c[1] * am, c[2] * am, 1f });
                Gl.glEnable(id);
            }
        }

        // === ВВОД (клавиатура опрашивается каждый кадр) ===
        private static float Clamp(float v, float a, float b) { return v < a ? a : (v > b ? b : v); }

        private static float LerpAngle(float a, float b, float t)
        {
            float d = b - a;
            while (d > 180f) d -= 360f;
            while (d < -180f) d += 360f;
            return a + d * Math.Min(1f, t);
        }

        private void HandleInput3D(float dt)
        {
            Body sp = bodies[SPARROW];
            Body cr = bodies[CROC];
            float yawR = camYaw * (float)Math.PI / 180f;
            float fx = -(float)Math.Sin(yawR), fz = -(float)Math.Cos(yawR);
            float rx = (float)Math.Cos(yawR), rz = -(float)Math.Sin(yawR);

            // --- воробей: WASD, Space, Shift ---
            float f = 0, r = 0, up = 0;
            if (Down(Keys.W)) f += 1; if (Down(Keys.S)) f -= 1;
            if (Down(Keys.D)) r += 1; if (Down(Keys.A)) r -= 1;
            if (Down(Keys.Space)) up += 1; if (Down(Keys.ShiftKey)) up -= 1;
            float ax = fx * f + rx * r, az = fz * f + rz * r;
            if (f != 0 || r != 0) gotoActive = false;
            if (gotoActive)
            {
                float dx = gotoX - sp.x, dz = gotoZ - sp.z;
                float d = (float)Math.Sqrt(dx * dx + dz * dz);
                if (d < 0.6f) gotoActive = false;
                else { ax = dx / d; az = dz / d; }
            }
            float l = (float)Math.Sqrt(ax * ax + az * az);
            if (l > 1f) { ax /= l; az /= l; }
            sp.vx += ax * 30f * dt; sp.vz += az * 30f * dt; sp.vy += up * 22f * dt;

            // --- крокодил: стрелки ---
            f = 0; r = 0;
            if (Down(Keys.Up)) f += 1; if (Down(Keys.Down)) f -= 1;
            if (Down(Keys.Right)) r += 1; if (Down(Keys.Left)) r -= 1;
            ax = fx * f + rx * r; az = fz * f + rz * r;
            l = (float)Math.Sqrt(ax * ax + az * az);
            if (l > 1f) { ax /= l; az /= l; }
            cr.vx += ax * 16f * dt; cr.vz += az * 16f * dt;

            bool snap = Down(Keys.RControlKey);
            if (snap && !prevSnap) CrocSnap();
            prevSnap = snap;

            if (sp.vx * sp.vx + sp.vz * sp.vz > 0.2f)
                sparrowAngle = LerpAngle(sparrowAngle, (float)(Math.Atan2(-sp.vx, -sp.vz) * 180.0 / Math.PI), 10f * dt);
            if (cr.vx * cr.vx + cr.vz * cr.vz > 0.2f)
                crocAngle = LerpAngle(crocAngle, (float)(Math.Atan2(cr.vx, cr.vz) * 180.0 / Math.PI), 6f * dt);

            // --- камера ---
            if (Down(Keys.Q)) camYaw -= 60f * dt;
            if (Down(Keys.E)) camYaw += 60f * dt;
            if (Down(Keys.Z)) camPitch = Math.Min(85f, camPitch + 40f * dt);
            if (Down(Keys.X)) camPitch = Math.Max(5f, camPitch - 40f * dt);
            if (Down(Keys.PageUp)) camDist = Math.Max(6f, camDist - 15f * dt);
            if (Down(Keys.PageDown)) camDist = Math.Min(60f, camDist + 15f * dt);

            // --- свет ---
            float[] lp = lightPos[activeLight];
            float ls = 10f * dt;
            if (Down(Keys.J)) lp[0] -= ls; if (Down(Keys.L)) lp[0] += ls;
            if (Down(Keys.I)) lp[2] -= ls; if (Down(Keys.K)) lp[2] += ls;
            if (Down(Keys.U)) lp[1] += ls; if (Down(Keys.O)) lp[1] -= ls;
            lp[0] = Clamp(lp[0], -25f, 25f); lp[2] = Clamp(lp[2], -25f, 25f); lp[1] = Clamp(lp[1], 4f, 30f);
            if (Down(Keys.N)) lightBright[activeLight] = Math.Min(1.5f, lightBright[activeLight] + 0.6f * dt);
            if (Down(Keys.B)) lightBright[activeLight] = Math.Max(0.05f, lightBright[activeLight] - 0.6f * dt);

            // --- преобразования золотой миски ---
            if (Down(Keys.D1)) bowlScale = Math.Max(0.4f, bowlScale - 1.0f * dt);
            if (Down(Keys.D2)) bowlScale = Math.Min(2.5f, bowlScale + 1.0f * dt);
            if (Down(Keys.D3)) bowlRotY += 90f * dt;
            if (Down(Keys.D4)) bowlRotX += 90f * dt;
        }

        private void UpdateTransform(float dt)
        {
            if (!combActive) return;
            combT += dt / 2.5f;
            if (combT >= 1f) { combActive = false; combT = 0f; }
        }

        private void StartCombined() { combActive = true; combT = 0f; }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F1: currentScene = 0; break;
                case Keys.F2: currentScene = 1; break;
                case Keys.F3: currentScene = 2; break;
                case Keys.P: animationEnabled = !animationEnabled; break;
                case Keys.H: shadowsEnabled = !shadowsEnabled; break;
                case Keys.T: perspective = !perspective; break;
                case Keys.F: filterEnabled = !filterEnabled; break;
                case Keys.G: particlesEnabled = !particlesEnabled; break;
                case Keys.F4: soundEnabled = !soundEnabled; ApplyAmbient(); break;
                case Keys.C: camMode = (camMode + 1) % 3; break;
                case Keys.Y: activeLight = 1 - activeLight; break;
                case Keys.M: lightColor[activeLight] = (lightColor[activeLight] + 1) % lightPalette.Length; break;
                case Keys.R: if (glInitialized) ResetWorld(); break;
                case Keys.D5: StartCombined(); break;
            }
            SyncMenus();
        }

        // === МЫШЬ ===
        private void AnT_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripLabelMouseX.Text = "Mouse X: " + e.X;
            toolStripLabelMouseY.Text = "Mouse Y: " + e.Y;
            if (currentScene == 0 && rightDown)
            {
                camYaw -= (e.X - lastMx) * 0.4f;
                camPitch = Clamp(camPitch + (e.Y - lastMy) * 0.3f, 5f, 85f);
            }
            if (currentScene == 1 && dragIdx >= 0)
            {
                LayoutMap();
                float nx = Clamp((e.X - mapX) / mapW, 0.02f, 0.98f);
                float ny = Clamp((AnT.Height - e.Y - mapY) / mapH, 0.03f, 0.97f);
                mapPts[dragIdx] = new PointF(nx, ny);
            }
            lastMx = e.X; lastMy = e.Y;
        }

        private void AnT_MouseDown(object sender, MouseEventArgs e)
        {
            lastMx = e.X; lastMy = e.Y;
            if (currentScene == 0)
            {
                if (e.Button == MouseButtons.Right) rightDown = true;
                else if (e.Button == MouseButtons.Left) SetSparrowTarget(e.X, e.Y);
            }
            else if (currentScene == 1 && e.Button == MouseButtons.Left)
            {
                LayoutMap();
                float best = 16f; dragIdx = -1;
                for (int i = 0; i < mapPts.Length; i++)
                {
                    PointF p = MapPx(mapPts[i]);
                    float dx = p.X - e.X, dy = p.Y - (AnT.Height - e.Y);
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < best) { best = d; dragIdx = i; }
                }
            }
        }

        private void AnT_MouseUp(object sender, MouseEventArgs e)
        {
            rightDown = false;
            dragIdx = -1;
        }

        private void AnT_MouseWheel(object sender, MouseEventArgs e)
        {
            camDist = Clamp(camDist - e.Delta * 0.01f, 6f, 60f);
        }

        private void SetSparrowTarget(int mx, int my)
        {
            double ox, oy, oz, fx, fy, fz;
            double wy = viewport[3] - my;
            Glu.gluUnProject(mx, wy, 0.0, mvMatrix, prMatrix, viewport, out ox, out oy, out oz);
            Glu.gluUnProject(mx, wy, 1.0, mvMatrix, prMatrix, viewport, out fx, out fy, out fz);
            double dy = fy - oy;
            if (Math.Abs(dy) < 1e-9) return;
            double t = -oy / dy;
            if (t < 0) return;
            gotoX = Clamp((float)(ox + t * (fx - ox)), -13.5f, 13.5f);
            gotoZ = Clamp((float)(oz + t * (fz - oz)), -13.5f, 13.5f);
            gotoActive = true;
        }

        // === МЕНЮ ===
        private ToolStripMenuItem MakeItem(string text, EventHandler h)
        {
            return new ToolStripMenuItem(text, null, h);
        }

        private void BuildMenus()
        {
            перспективнаяПроекцияToolStripMenuItem.Click += (s, e) => { perspective = true; SyncMenus(); };
            ортогональнаяПроекцияToolStripMenuItem.Click += (s, e) => { perspective = false; SyncMenus(); };

            тениToolStripMenuItem.CheckOnClick = true; тениToolStripMenuItem.Checked = true;
            тениToolStripMenuItem.Click += (s, e) => shadowsEnabled = тениToolStripMenuItem.Checked;
            освещениеToolStripMenuItem.CheckOnClick = true; освещениеToolStripMenuItem.Checked = true;
            освещениеToolStripMenuItem.Click += (s, e) => lightingEnabled = освещениеToolStripMenuItem.Checked;
            анимацияToolStripMenuItem.CheckOnClick = true; анимацияToolStripMenuItem.Checked = true;
            анимацияToolStripMenuItem.Click += (s, e) => animationEnabled = анимацияToolStripMenuItem.Checked;
            звукToolStripMenuItem.CheckOnClick = true; звукToolStripMenuItem.Checked = true;
            звукToolStripMenuItem.Click += (s, e) => { soundEnabled = звукToolStripMenuItem.Checked; ApplyAmbient(); };

            miFilter = new ToolStripMenuItem("Фильтр «акварелизация»") { CheckOnClick = true, Checked = true };
            miFilter.Click += (s, e) => filterEnabled = miFilter.Checked;
            miParticles = new ToolStripMenuItem("Система частиц") { CheckOnClick = true, Checked = true };
            miParticles.Click += (s, e) => particlesEnabled = miParticles.Checked;
            настройкиToolStripMenuItem.DropDownItems.Add(miFilter);
            настройкиToolStripMenuItem.DropDownItems.Add(miParticles);

            ToolStripMenuItem ctl = new ToolStripMenuItem("Управление");
            ctl.DropDownItems.Add(MakeItem("Масштаб миски + (2)", (s, e) => bowlScale = Math.Min(2.5f, bowlScale + 0.2f)));
            ctl.DropDownItems.Add(MakeItem("Масштаб миски − (1)", (s, e) => bowlScale = Math.Max(0.4f, bowlScale - 0.2f)));
            ctl.DropDownItems.Add(MakeItem("Вращение вокруг оси Y (3)", (s, e) => bowlRotY += 15f));
            ctl.DropDownItems.Add(MakeItem("Вращение вокруг оси X (4)", (s, e) => bowlRotX += 15f));
            ctl.DropDownItems.Add(MakeItem("Комбинированное преобразование (5)", (s, e) => StartCombined()));
            ctl.DropDownItems.Add(new ToolStripSeparator());
            ctl.DropDownItems.Add(MakeItem("Свет: следующий источник (Y)", (s, e) => activeLight = 1 - activeLight));
            ctl.DropDownItems.Add(MakeItem("Свет: ярче (N)", (s, e) => lightBright[activeLight] = Math.Min(1.5f, lightBright[activeLight] + 0.1f)));
            ctl.DropDownItems.Add(MakeItem("Свет: темнее (B)", (s, e) => lightBright[activeLight] = Math.Max(0.05f, lightBright[activeLight] - 0.1f)));
            ctl.DropDownItems.Add(MakeItem("Свет: сменить цвет (M)", (s, e) => lightColor[activeLight] = (lightColor[activeLight] + 1) % lightPalette.Length));
            ctl.DropDownItems.Add(new ToolStripSeparator());
            ctl.DropDownItems.Add(MakeItem("Камера: объект слежения (C)", (s, e) => camMode = (camMode + 1) % 3));
            ctl.DropDownItems.Add(MakeItem("Камера: сброс", (s, e) => { camYaw = 0; camPitch = 28f; camDist = 26f; camMode = 0; }));
            ctl.DropDownItems.Add(MakeItem("Перезапуск сюжета (R)", (s, e) => { if (glInitialized) ResetWorld(); }));
            menuStrip1.Items.Insert(menuStrip1.Items.IndexOf(справкаToolStripMenuItem), ctl);

            справкаToolStripMenuItem.DropDownItems.Add(MakeItem("Управление", (s, e) => MessageBox.Show(
                "Воробей: W A S D, Пробел (вверх), Shift (вниз); ЛКМ по земле — лететь в точку\n" +
                "Крокодил: стрелки; Правый Ctrl — пасть\n" +
                "Камера: ПКМ + движение, колесо, Q/E, Z/X, PgUp/PgDn, C — объект слежения\n" +
                "Свет: I J K L U O — позиция, Y — источник, B/N — яркость, M — цвет\n" +
                "Золотая миска: 1/2 — масштаб, 3/4 — вращение, 5 — комбинированное\n" +
                "F1/F2/F3 — сцены, P — анимация, H — тени, T — проекция, F — фильтр, G — частицы, F4 — звук, R — рестарт",
                "Управление")));

            lblStage = new ToolStripLabel("Этап");
            lblTarget = new ToolStripLabel("Цель");
            lblLight = new ToolStripLabel("Свет");
            toolStrip1.Items.Add(lblStage);
            toolStrip1.Items.Add(lblTarget);
            toolStrip1.Items.Add(lblLight);
            SyncMenus();
        }

        private void SyncMenus()
        {
            перспективнаяПроекцияToolStripMenuItem.Checked = perspective;
            ортогональнаяПроекцияToolStripMenuItem.Checked = !perspective;
            тениToolStripMenuItem.Checked = shadowsEnabled;
            освещениеToolStripMenuItem.Checked = lightingEnabled;
            анимацияToolStripMenuItem.Checked = animationEnabled;
            звукToolStripMenuItem.Checked = soundEnabled;
            miFilter.Checked = filterEnabled;
            miParticles.Checked = particlesEnabled;
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Курсовой проект\nТема: Воссоздание сцены из стихотворения «Где обедал воробей?»\nАвтор: Майоров М. С., гр. ПРИ-123", "О программе");
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e) { currentScene = 0; }
        private void векторнаяToolStripMenuItem_Click(object sender, EventArgs e) { currentScene = 1; }
        private void растроваяToolStripMenuItem_Click(object sender, EventArgs e) { currentScene = 2; }
        private void toolStripButton3D_Click(object sender, EventArgs e) { currentScene = 0; }
        private void toolStripButton2DVec_Click(object sender, EventArgs e) { currentScene = 1; }
        private void toolStripButton2DRast_Click(object sender, EventArgs e) { currentScene = 2; }
        private void toolStripButtonAnim_Click(object sender, EventArgs e) { animationEnabled = !animationEnabled; SyncMenus(); }
        private void toolStripButtonLight_Click(object sender, EventArgs e) { lightingEnabled = !lightingEnabled; SyncMenus(); }
        private void toolStripButtonExit_Click(object sender, EventArgs e) { Application.Exit(); }
        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
    }
}
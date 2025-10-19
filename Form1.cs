using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SolarSystemAnimation
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer timer;
        private PointF center;
        private readonly Random random = new Random();

        private float angleMercury, angleVenus, angleEarth, angleMars, angleJupiter, angleSaturn, angleUranus, angleNeptune;
        private float angleMoon;

        private readonly PointF[] stars;
        private readonly int[] starBrightness;
        private readonly List<Comet> comets = new();

        private readonly List<Asteroid> asteroids = new();

        public Form1()
        {
            DoubleBuffered = true;
            Width = 1366;
            Height = 768;
            Text = "Solar System Animation";

            center = new PointF(ClientSize.Width / 3.5f, ClientSize.Height / 2f);

            stars = new PointF[220];
            starBrightness = new int[stars.Length];
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = new PointF(random.Next(0, Width), random.Next(0, Height));
                starBrightness[i] = random.Next(100, 255);
            }

            for (int i = 0; i < 5; i++)
                comets.Add(new Comet(ClientSize.Width, ClientSize.Height, random));

            for (int i = 0; i < 120; i++)
                asteroids.Add(new Asteroid(random));

            timer = new System.Windows.Forms.Timer { Interval = 40 };
            timer.Tick += UpdateScene;
            timer.Start();

            Resize += (s, e) =>
            {
                center = new PointF(ClientSize.Width / 3.5f, ClientSize.Height / 2f);
            };
        }

        private void UpdateScene(object? sender, EventArgs e)
        {
            angleMercury += 4f;
            angleVenus += 3.2f;
            angleEarth += 2.4f;
            angleMars += 1.8f;
            angleJupiter += 1f;
            angleSaturn += 0.8f;
            angleUranus += 0.6f;
            angleNeptune += 0.5f;
            angleMoon += 6f;

            for (int i = 0; i < stars.Length; i++)
            {
                int delta = random.Next(-15, 16);
                starBrightness[i] = Math.Max(100, Math.Min(255, starBrightness[i] + delta));
            }

            foreach (var comet in comets)
                comet.Update(ClientSize.Width, ClientSize.Height);

            foreach (var asteroid in asteroids)
                asteroid.Update();

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Black);

            DrawTwinklingStars(g);
            DrawComets(g);
            DrawSun(g);

            float maxOrbitRadius = Math.Min(ClientSize.Height / 2f - 60, ClientSize.Width / 2f - 60);
            float scale = maxOrbitRadius / 440f;

            DrawOrbit(g, 60 * scale);
            DrawOrbit(g, 100 * scale);
            DrawOrbit(g, 150 * scale);
            DrawOrbit(g, 200 * scale);
            DrawOrbit(g, 260 * scale);
            DrawOrbit(g, 320 * scale);
            DrawOrbit(g, 380 * scale);
            DrawOrbit(g, 440 * scale);

            DrawAsteroidBelt(g, 230 * scale, 250 * scale);

            DrawPlanet(g, Brushes.Gray, 60 * scale, 16, angleMercury, "Mercury");
            DrawPlanet(g, Brushes.Orange, 100 * scale, 20, angleVenus, "Venus");
            PointF earthPos = DrawPlanet(g, Brushes.Blue, 150 * scale, 24, angleEarth, "Earth");
            DrawMoon(g, earthPos, 30 * scale, 8, angleMoon);
            DrawPlanet(g, Brushes.Red, 200 * scale, 22, angleMars, "Mars");
            DrawPlanet(g, Brushes.Brown, 260 * scale, 30, angleJupiter, "Jupiter");
            DrawSaturn(g, 320 * scale, 28, angleSaturn, "Saturn");
            DrawPlanet(g, Brushes.Cyan, 380 * scale, 26, angleUranus, "Uranus");
            DrawPlanet(g, Brushes.LightBlue, 440 * scale, 26, angleNeptune, "Neptune");
        }

        private void DrawOrbit(Graphics g, float radius)
        {
            RectangleF orbitRect = new RectangleF(center.X - radius, center.Y - radius, radius * 2, radius * 2);
            using Pen orbitPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1);
            g.DrawEllipse(orbitPen, orbitRect);
        }

        private PointF DrawPlanet(Graphics g, Brush color, float orbitRadius, float size, float angle, string name)
        {
            float x = center.X + (float)(orbitRadius * Math.Cos(angle * Math.PI / 180));
            float y = center.Y + (float)(orbitRadius * Math.Sin(angle * Math.PI / 180));

            g.FillEllipse(color, x - size / 2, y - size / 2, size, size);
            using Brush highlight = new SolidBrush(Color.FromArgb(80, Color.White));
            g.FillEllipse(highlight, x - size / 4, y - size / 4, size / 2, size / 2);

            using Font font = new Font("Arial", 8);
            g.DrawString($"{name}", font, Brushes.White, x + 10, y - 5);

            return new PointF(x, y);
        }

        private void DrawSun(Graphics g)
        {
            RectangleF sunRect = new RectangleF(center.X - 70, center.Y - 70, 140, 140);
            using GraphicsPath path = new GraphicsPath();
            path.AddEllipse(sunRect);

            using PathGradientBrush pgb = new PathGradientBrush(path)
            {
                CenterColor = Color.Yellow,
                SurroundColors = new Color[] { Color.OrangeRed }
            };
            g.FillEllipse(pgb, sunRect);

            using Font font = new Font("Arial", 10, FontStyle.Bold);
            g.DrawString("SUN", font, Brushes.White, center.X - 80, center.Y + 90);
        }

        private void DrawMoon(Graphics g, PointF earthPosition, float orbitRadius, float size, float angle)
        {
            float x = earthPosition.X + (float)(orbitRadius * Math.Cos(angle * Math.PI / 180));
            float y = earthPosition.Y + (float)(orbitRadius * Math.Sin(angle * Math.PI / 180));

            using Pen orbitPen = new Pen(Color.FromArgb(60, 200, 200, 200), 1);
            g.DrawEllipse(orbitPen, earthPosition.X - orbitRadius, earthPosition.Y - orbitRadius, orbitRadius * 2, orbitRadius * 2);

            g.FillEllipse(Brushes.LightGray, x - size / 2, y - size / 2, size, size);

            using Font font = new Font("Arial", 8);
            g.DrawString("Moon", font, Brushes.White, x + 10, y - 5);
        }

        private void DrawSaturn(Graphics g, float orbitRadius, float size, float angle, string name)
        {
            float x = center.X + (float)(orbitRadius * Math.Cos(angle * Math.PI / 180));
            float y = center.Y + (float)(orbitRadius * Math.Sin(angle * Math.PI / 180));

            using Pen ringPen = new Pen(Color.FromArgb(150, 210, 190, 130), 4);
            g.DrawEllipse(ringPen, x - size * 1.8f, y - size * 0.9f, size * 3.6f, size * 1.8f);

            g.FillEllipse(Brushes.Goldenrod, x - size / 2, y - size / 2, size, size);
            using Brush highlight = new SolidBrush(Color.FromArgb(80, Color.White));
            g.FillEllipse(highlight, x - size / 4, y - size / 4, size / 2, size / 2);

            using Font font = new Font("Arial", 8);
            g.DrawString($"{name}", font, Brushes.White, x + 10, y - 5);
        }

        private void DrawTwinklingStars(Graphics g)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                int brightness = starBrightness[i];
                using Brush starBrush = new SolidBrush(Color.FromArgb(brightness, 255, 255, 255));
                g.FillEllipse(starBrush, stars[i].X, stars[i].Y, 2, 2);
            }
        }

        private void DrawComets(Graphics g)
        {
            foreach (var comet in comets)
                comet.Draw(g);
        }

        private void DrawAsteroidBelt(Graphics g, float innerRadius, float outerRadius)
        {
            foreach (var asteroid in asteroids)
                asteroid.Draw(g, center, innerRadius, outerRadius);
        }

        private class Comet
        {
            public float X, Y, SpeedX, SpeedY;
            private readonly Queue<PointF> trail = new();
            private readonly Random random;

            public Comet(int width, int height, Random rand)
            {
                random = rand;
                Respawn(width, height);
            }

            public void Update(int width, int height)
            {
                X += SpeedX;
                Y += SpeedY;

                trail.Enqueue(new PointF(X, Y));
                if (trail.Count > 15) trail.Dequeue();

                if (X < -50 || Y < -50 || X > width + 50 || Y > height + 50)
                    Respawn(width, height);
            }

            public void Draw(Graphics g)
            {
                PointF[] trailPoints = trail.ToArray();
                for (int i = 0; i < trailPoints.Length; i++)
                {
                    int alpha = (int)(255 * ((float)i / trailPoints.Length));
                    using Pen p = new Pen(Color.FromArgb(alpha, 173, 216, 230), 2);
                    if (i > 0)
                        g.DrawLine(p, trailPoints[i - 1], trailPoints[i]);
                }

                g.FillEllipse(Brushes.White, X - 3, Y - 3, 6, 6);
            }

            private void Respawn(int width, int height)
            {
                X = width + random.Next(50, 300);
                Y = random.Next(height);
                SpeedX = -random.Next(5, 10);
                SpeedY = random.Next(-2, 2);
                trail.Clear();
            }
        }

        private class Asteroid
        {
            private float angle;
            private readonly float speed;
            private readonly float size;
            private readonly Color color;
            private readonly Random random;

            public Asteroid(Random rand)
            {
                random = rand;
                angle = random.Next(0, 360);
                speed = 0.2f + (float)random.NextDouble() * 0.5f;
                size = 2f + (float)random.NextDouble() * 3f;
                color = Color.FromArgb(200 + random.Next(55), 150 + random.Next(105), 130 + random.Next(120));
            }

            public void Update()
            {
                angle += speed;
                if (angle > 360) angle -= 360;
            }

            public void Draw(Graphics g, PointF center, float innerRadius, float outerRadius)
            {
                float radius = innerRadius + (float)random.NextDouble() * (outerRadius - innerRadius);
                float x = center.X + (float)(radius * Math.Cos(angle * Math.PI / 180));
                float y = center.Y + (float)(radius * Math.Sin(angle * Math.PI / 180));

                using Brush b = new SolidBrush(color);
                g.FillEllipse(b, x, y, size, size);
            }
        }
    }
}

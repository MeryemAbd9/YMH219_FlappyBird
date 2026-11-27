namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        // Kuşun bilgileri
        float birdY = 250;            // kuşun dikey konumu
        float velocity = 0;           // kuşun hızı
        const float gravity = 0.5f;   // yerçekimi (her tıkta hız bu kadar artar)
        const int birdX = 80;         // kuşun yatay konumu
        const int birdSize = 30;      // kuşun boyutu

        // Boru bilgileri
        List<Pipe> pipes = new List<Pipe>();   // ekrandaki tüm borular
        Random rnd = new Random();             // rastgele sayı üretici
        const int pipeWidth = 64;              // boru genişliği
        const int gapSize = 160;               // iki boru arasındaki boşluk
        const float pipeSpeed = 3;             // boruların kayma hızı
        int tickCount = 0;                     // kaç tık geçti
        bool isGameOver = false;
        int score = 0;

        public Form1()
        {
            InitializeComponent();
            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Yerçekimi (her tıkta hız biraz artar)
            velocity += gravity;

            // Kuş hızı kadar hareket eder
            birdY += velocity;

            // Her 90 tıkta bir yeni boru ekle
            tickCount++;
            if (tickCount % 90 == 0)
            {
                Pipe p = new Pipe();
                p.X = ClientSize.Width;
                p.GapY = rnd.Next(60, ClientSize.Height - 80 - gapSize - 60);
                pipes.Add(p);
            }

            // Tüm boruları biraz sola kaydır
            foreach (Pipe p in pipes)
            {
                p.X -= pipeSpeed;

                // Kuş bu boruyu geçtiyse (ve daha önce sayılmadıysa) puan ver
                if (!p.Passed && p.X + pipeWidth < birdX)
                {
                    p.Passed = true;
                    score++;
                }
            }

            // Ekrandan çıkan boruları sil
            pipes.RemoveAll(p => p.X + pipeWidth < 0);

            // Kuşun etrafındaki görünmez kutu
            Rectangle bird = new Rectangle(birdX, (int)birdY, birdSize, birdSize);
            int groundY = ClientSize.Height - 80;

            // Zemine veya tavana çarptı mı?
            if (birdY + birdSize >= groundY || birdY < 0)
            {
                GameOver();
            }

            // Borulardan birine çarptı mı?
            foreach (Pipe p in pipes)
            {
                Rectangle top = new Rectangle((int)p.X, 0, pipeWidth, p.GapY);
                Rectangle bottom = new Rectangle((int)p.X, p.GapY + gapSize, pipeWidth, groundY);

                if (bird.IntersectsWith(top) || bird.IntersectsWith(bottom))
                {
                    GameOver();
                }
            }

            // Ekranı yeniden çiz
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = ClientSize.Width;                 // ekran genişliği
            int groundY = ClientSize.Height - 80;     // zeminin başladığı yükseklik

            // 1) Gökyüzü
            g.Clear(Color.FromArgb(78, 192, 202));

            // 2) Bulutlar: yan yana açık renkli daireler
            using (Brush cloud = new SolidBrush(Color.FromArgb(232, 248, 222)))
            {
                for (int i = 0; i < 9; i++)
                {
                    g.FillEllipse(cloud, i * 55 - 30, groundY - 170 + (i % 2) * 18, 100, 80);
                }
                g.FillRectangle(cloud, 0, groundY - 130, w, 130);
            }

            // 3) Çalılar: yeşil daireler
            using (Brush bush = new SolidBrush(Color.FromArgb(94, 226, 112)))
            {
                for (int i = 0; i < 12; i++)
                {
                    g.FillEllipse(bush, i * 40 - 20, groundY - 45, 70, 70);
                }
            }

            // Borular: her boru için üstte ve altta bir parça çiz
            foreach (Pipe p in pipes)
            {
                // Üst boru: ekranın tepesinden boşluğa kadar
                DrawPipe(g, (int)p.X, 0, p.GapY, true);

                // Alt boru: boşluğun altından zemine kadar
                int bottomY = p.GapY + gapSize;
                DrawPipe(g, (int)p.X, bottomY, groundY - bottomY, false);
            }


            // 4) Zemin: kum rengi + üstte çimen şeridi
            using (Brush sand = new SolidBrush(Color.FromArgb(222, 216, 149)))
            using (Brush grass = new SolidBrush(Color.FromArgb(115, 191, 46)))
            {
                g.FillRectangle(sand, 0, groundY, w, ClientSize.Height - groundY);
                g.FillRectangle(grass, 0, groundY, w, 16);
            }
            g.DrawLine(new Pen(Color.FromArgb(84, 56, 71), 3), 0, groundY, w, groundY);

            // 5) Kuş (şimdilik sarı top)
            g.FillEllipse(Brushes.Gold, birdX, birdY, birdSize, birdSize);

            // Puanı ekranın üst ortasına yaz
            using (Font scoreFont = new Font("Segoe UI", 36, FontStyle.Bold))
            {
                string text = score.ToString();
                SizeF size = g.MeasureString(text, scoreFont);
                float x = (w - size.Width) / 2;   // ortala

                // Önce koyu gölge, sonra üstüne beyaz yazı
                g.DrawString(text, scoreFont, Brushes.Black, x + 3, 33);
                g.DrawString(text, scoreFont, Brushes.White, x, 30);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Boşluk tuşuna basıldığında kuş zıplasın
            if (e.KeyCode == Keys.Space)
            {
                velocity = -8; // yukarı doğru hız ver
            }
        }

        private void GameOver()
        {
            isGameOver = true;
            gameTimer.Stop();
        }

        // Bir boruyu çizer: gövde + başlık
        private void DrawPipe(Graphics g, int x, int y, int height, bool isTop)
        {
            Color light = Color.FromArgb(160, 220, 80);   // açık yeşil
            Color dark = Color.FromArgb(80, 140, 40);     // koyu yeşil

            using (Pen outline = new Pen(Color.FromArgb(84, 56, 71), 2))
            {
                // Gövde: soldan sağa açıktan koyuya geçiş
                Rectangle body = new Rectangle(x, y, pipeWidth, height);
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(body, light, dark, 0f))
                {
                    g.FillRectangle(brush, body);
                }
                g.DrawRectangle(outline, body);

                // Başlık: gövdeden biraz daha geniş
                int capHeight = 26;
                int capY = isTop ? y + height - capHeight : y;   // üst boruda altta, alt boruda üstte
                Rectangle cap = new Rectangle(x - 5, capY, pipeWidth + 10, capHeight);
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(cap, light, dark, 0f))
                {
                    g.FillRectangle(brush, cap);
                }
                g.DrawRectangle(outline, cap);
            }
        }


        // Bir boruyu temsil eden küçük sınıf
        class Pipe
        {
            public float X;        // borunun yatay konumu
            public int GapY;       // boşluğun başladığı yükseklik
            public bool Passed;    // kuş bu boruyu geçti mi? (skor için)
        }
    }
}
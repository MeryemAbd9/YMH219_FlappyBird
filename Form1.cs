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
        const int pipeDistance = 230;          // iki boru arasındaki yatay mesafe
        float pipeSpeed = 3;                   // boruların kayma hızı (zamanla artar)

        // Oyunun durumları
        enum GameState { Ready, Playing, Over }
        GameState state = GameState.Ready;     // oyun "hazır" durumunda başlar

        // Puanlar
        int score = 0;                                  // bu oyundaki puan
        int highScore = 0;                              // en iyi puan
        const string highScoreFile = "highscore.txt";   // en iyi puanın kaydedildiği dosya

        public Form1()
        {
            InitializeComponent();

            // Başla butonuna tıklanınca oyunu başlat
            btnPlay.Click += (s, e) => StartGame();

            // Önceki en iyi puanı dosyadan oku
            LoadHighScore();

            // Butonu yatayda ortala
            btnPlay.Left = (ClientSize.Width - btnPlay.Width) / 2;

            // Kuş başlangıçta ekranın ortasında dursun
            birdY = ClientSize.Height / 2f - birdSize;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Yerçekimi (her tıkta hız biraz artar)
            velocity += gravity;

            // Kuş hızı kadar hareket eder
            birdY += velocity;

            // Son boru yeterince uzaklaştıysa yeni boru ekle
            if (pipes.Count == 0 || pipes[pipes.Count - 1].X < ClientSize.Width - pipeDistance)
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
                    pipeSpeed = Math.Min(7, 3 + score * 0.2f);   // her puanda biraz hızlan (en fazla 7)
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
                for (int i = 0; i < 10; i++)
                {
                    g.FillEllipse(cloud, i * 55 - 30, groundY - 170 + (i % 2) * 18, 100, 80);
                }
                g.FillRectangle(cloud, 0, groundY - 130, w, 130);
            }

            // 3) Çalılar: yeşil daireler
            using (Brush bush = new SolidBrush(Color.FromArgb(94, 226, 112)))
            {
                for (int i = 0; i < 14; i++)
                {
                    g.FillEllipse(bush, i * 40 - 20, groundY - 45, 70, 70);
                }
            }

            // 4) Borular: her boru için üstte ve altta bir parça çiz
            foreach (Pipe p in pipes)
            {
                // Üst boru: ekranın tepesinden boşluğa kadar
                DrawPipe(g, (int)p.X, 0, p.GapY, true);

                // Alt boru: boşluğun altından zemine kadar
                int bottomY = p.GapY + gapSize;
                DrawPipe(g, (int)p.X, bottomY, groundY - bottomY, false);
            }

            // 5) Zemin: kum rengi + üstte çimen şeridi
            using (Brush sand = new SolidBrush(Color.FromArgb(222, 216, 149)))
            using (Brush grass = new SolidBrush(Color.FromArgb(115, 191, 46)))
            {
                g.FillRectangle(sand, 0, groundY, w, ClientSize.Height - groundY);
                g.FillRectangle(grass, 0, groundY, w, 16);
            }
            using (Pen line = new Pen(Color.FromArgb(84, 56, 71), 3))
            {
                g.DrawLine(line, 0, groundY, w, groundY);
            }

            // 6) Kuş
            DrawBird(g);

            // 7) Ekran yazıları (duruma göre)
            if (state == GameState.Ready)
            {
                // Başlangıç ekranı
                DrawCenteredText(g, "Flappy Bird", 40, 70, w);
                DrawCenteredText(g, "Başla'ya veya Boşluk'a bas", 12, 165, w);
            }
            else
            {
                // Oyun sırasında ve sonunda puan üstte görünür
                DrawCenteredText(g, score.ToString(), 36, 30, w);
            }

            if (state == GameState.Over)
            {
                // Oyun bitti paneli: yarı saydam lacivert kutu
                Rectangle panel = new Rectangle(50, 120, w - 100, 225);
                using (Brush bg = new SolidBrush(Color.FromArgb(210, 20, 33, 61)))
                {
                    g.FillRectangle(bg, panel);
                }
                using (Pen border = new Pen(Color.White, 2))
                {
                    g.DrawRectangle(border, panel);
                }

                DrawCenteredText(g, "Oyun Bitti", 26, 135, w);
                DrawCenteredText(g, "Skor: " + score, 16, 225, w);
                DrawCenteredText(g, "En iyi: " + highScore, 16, 280, w);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (state == GameState.Playing)
                {
                    velocity = -8;   // oyun sırasında: kuş zıplasın
                }
                else
                {
                    StartGame();     // başlangıçta veya oyun bitince: oyunu başlat
                }

                // Boşluk tuşu butona gitmesin (yoksa butona da basılmış sayılır)
                e.SuppressKeyPress = true;
            }
        }

        // Oyunu (yeniden) başlat: her şeyi sıfırla
        private void StartGame()
        {
            birdY = ClientSize.Height / 2f - birdSize;   // kuş ortaya
            velocity = 0;                                // hız sıfır
            pipes.Clear();                               // tüm boruları sil
            score = 0;                                   // puan sıfır
            pipeSpeed = 3;                               // hız başa dönsün
            state = GameState.Playing;                   // durum: oynuyor
            btnPlay.Visible = false;                     // butonu gizle
            gameTimer.Start();                           // oyunu başlat
        }

        // Oyunu bitir
        private void GameOver()
        {
            // Aynı tıkta iki kere çağrılırsa ikinciyi yok say
            if (state == GameState.Over)
            {
                return;
            }

            state = GameState.Over;
            gameTimer.Stop();

            // Yeni rekor mu? Öyleyse kaydet
            if (score > highScore)
            {
                highScore = score;
                SaveHighScore();
            }

            // Butonu tekrar göster
            btnPlay.Text = "Tekrar Oyna";
            btnPlay.Visible = true;

            Invalidate();
        }

        // En iyi puanı dosyadan oku
        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(highScoreFile))
                {
                    int.TryParse(File.ReadAllText(highScoreFile), out highScore);
                }
            }
            catch (Exception)
            {
                highScore = 0;   // dosya okunamazsa sıfırdan başla
            }
        }

        // En iyi puanı dosyaya yaz
        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(highScoreFile, highScore.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("En iyi skor kaydedilemedi: " + ex.Message);
            }
        }

        // Yazıyı yatayda ortalayarak, gölgeli çizer
        private void DrawCenteredText(Graphics g, string text, float size, int y, int w)
        {
            using (Font font = new Font("Segoe UI", size, FontStyle.Bold))
            {
                SizeF s = g.MeasureString(text, font);
                float x = (w - s.Width) / 2;
                g.DrawString(text, font, Brushes.Black, x + 2, y + 2);   // gölge
                g.DrawString(text, font, Brushes.White, x, y);           // yazı
            }
        }

        // Kırmızı kuşu çizer (hızına göre eğilir)
        private void DrawBird(Graphics g)
        {
            // Çizim ayarlarını kaydet (sonra geri yüklemek için)
            var saved = g.Save();

            // 1) Kuşun merkezine git
            g.TranslateTransform(birdX + birdSize / 2f, birdY + birdSize / 2f);

            // 2) Hıza göre eğ: yukarı giderken yukarı, düşerken aşağı bakar
            float angle = Math.Clamp(velocity * 4, -25, 70);
            g.RotateTransform(angle);

            // 3) Küçült (kuşu büyük çizip yarıya indiriyoruz)
            g.ScaleTransform(0.5f, 0.5f);

            using (Pen outline = new Pen(Color.FromArgb(74, 10, 18), 2.5f))
            using (Brush tail = new SolidBrush(Color.FromArgb(110, 14, 26)))
            using (Brush body = new SolidBrush(Color.FromArgb(181, 23, 46)))
            using (Brush belly = new SolidBrush(Color.FromArgb(242, 163, 174)))
            using (Brush wing = new SolidBrush(Color.FromArgb(211, 47, 69)))
            using (Brush pupil = new SolidBrush(Color.FromArgb(26, 5, 7)))
            using (Brush beak = new SolidBrush(Color.FromArgb(255, 194, 58)))
            {
                // Kuyruk
                PointF[] tailPts = { new(-34, 4), new(-48, -6), new(-44, 8), new(-50, 18), new(-32, 12) };
                g.FillPolygon(tail, tailPts);

                // Gövde
                g.FillEllipse(body, -34, -28, 68, 56);
                g.DrawEllipse(outline, -34, -28, 68, 56);

                // Karın
                g.FillEllipse(belly, -16, 0, 40, 24);

                // Kanat
                g.FillEllipse(wing, -28, -6, 32, 20);
                g.DrawEllipse(outline, -28, -6, 32, 20);

                // Göz (beyaz + göz bebeği)
                g.FillEllipse(Brushes.White, 4, -20, 20, 20);
                g.DrawEllipse(outline, 4, -20, 20, 20);
                g.FillEllipse(pupil, 12.5f, -14.5f, 9, 9);

                // Gaga
                PointF[] beakPts = { new(28, -2), new(48, 4), new(28, 12) };
                g.FillPolygon(beak, beakPts);
                g.DrawPolygon(outline, beakPts);
            }

            // Çizim ayarlarını eski haline getir
            g.Restore(saved);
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
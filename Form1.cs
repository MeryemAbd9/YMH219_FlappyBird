namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        // Kusun bilgileri
        float birdY = 250; // kusun dikey konumu 
        float velocity = 0; // kusun hızı 
        const float gravity = 0.5f; // yerçekimi (her tıkta hız bu kadar artar )
        const int birdX = 80; // kusun yatay konumu 
        const int birdSize = 30; // kusun boyutu

        public Form1()
        {
            InitializeComponent();
            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            //yerçekimi (her tıkta bir artar)
            velocity += gravity;

            // kus hızı kadar hareket eder 
            birdY += velocity;

            // ekranı yeniden çiz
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
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Boşluk tuşuna basıldığında kuş zıplasın
            if (e.KeyCode == Keys.Space) {

                velocity = -8; // yukarı doğru hız ver
            
            }
               
        }
    }
}

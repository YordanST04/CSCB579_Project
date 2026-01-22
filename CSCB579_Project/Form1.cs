using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CSCB579_Project
{
    public partial class MainForm : Form
    {
        int x = 50;
        int y = 50;
        int dx = 4;
        int dy = 3;

        private const int BallSize = 60;
        private Image loadedImage = null;

        public MainForm()
        {
            InitializeComponent();

            // Двоен буфер за формата
            this.DoubleBuffered = true;

            // двоен буфер за ПАНЕЛА, върху който рисуваш
            EnableDoubleBuffer(pnlCanvas);

            // избягва излишно трептене при resize
            pnlCanvas.Resize += (s, e) => pnlCanvas.Invalidate();

            // Настройка на таймера за анимацията
            tmrAnimation.Tick += tmrAnimation_Tick;
            tmrAnimation.Interval = 16;
            tmrAnimation.Start();
        }

        // Активира DoubleBuffered на Panel (свойството е protected, затова се ползва reflection)
        private static void EnableDoubleBuffer(Control c)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, c, new object[] { true });
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // празно 
        }

        private void tmrAnimation_Tick(object sender, EventArgs e)
        {
            // Преместване на топката
            x += dx;
            y += dy;

            // Отскок от стените на панела
            if (x < 0 || x > pnlCanvas.Width - BallSize) dx = -dx;
            if (y < 0 || y > pnlCanvas.Height - BallSize) dy = -dy;

            pnlCanvas.Invalidate(); // прерисуване на панела
        }

        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Първо изчиствам фона (предпазва от „следи“ и визуални артефакти)
            e.Graphics.Clear(pnlCanvas.BackColor);

            // Рисуваме изображение като фон (ако има заредено)
            if (loadedImage != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.DrawImage(loadedImage, 0, 0, pnlCanvas.Width, pnlCanvas.Height);
            }

            // Рисуваме топката
            e.Graphics.FillEllipse(Brushes.DeepSkyBlue, x, y, BallSize, BallSize);
            e.Graphics.DrawEllipse(Pens.Black, x, y, BallSize, BallSize);

            // Рисуваме текст
            e.Graphics.DrawString("Animation OK",
                new Font("Arial", 16, FontStyle.Bold),
                Brushes.Black, 10, 10);
        }

        private void openImgToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Отваряне на диалог за избор на изображение
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Освобождаваме предишното изображение (за да няма file lock и теч на памет)
                    loadedImage?.Dispose();
                    loadedImage = Image.FromFile(ofd.FileName);

                    // Прерисуваме панела с новия фон
                    pnlCanvas.Invalidate();
                }
            }
        }

        private void saveSnapshotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Запис на snapshot (снимка) на панела като PNG или JPG
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                sfd.FileName = "snapshot.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap bmp = new Bitmap(pnlCanvas.Width, pnlCanvas.Height))
                    {
                        // Копира текущото съдържание на панела в bitmap
                        pnlCanvas.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                        // Запис според избрания формат
                        if (sfd.FilterIndex == 1) bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        else bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Затваряне на приложението
            Close();
        }

        private void българскиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // чекчета
            българскиToolStripMenuItem.Checked = true;
            englishToolStripMenuItem.Checked = false;

            // менюта
            fileToolStripMenuItem.Text = "Файл";
            openImgToolStripMenuItem.Text = "Отвори изображение";
            saveSnapshotToolStripMenuItem.Text = "Запази снимка";
            exitToolStripMenuItem.Text = "Изход";

            languageToolStripMenuItem.Text = "Език";
            helpToolStripMenuItem.Text = "Помощ";
            aboutToolStripMenuItem.Text = "За програмата";
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // отметки (checked)
            englishToolStripMenuItem.Checked = true;
            българскиToolStripMenuItem.Checked = false;

            // менюта
            fileToolStripMenuItem.Text = "File";
            openImgToolStripMenuItem.Text = "Open image";
            saveSnapshotToolStripMenuItem.Text = "Save snapshot";
            exitToolStripMenuItem.Text = "Exit";

            languageToolStripMenuItem.Text = "Language";
            helpToolStripMenuItem.Text = "Help";
            aboutToolStripMenuItem.Text = "About";
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Информация за програмата (име, фак. номер и кратко описание)
            MessageBox.Show(
                "CSCB579 Project\n\n" +
                "Име: Йордан Стефанов\n" +
                "Фак. №: F113288\n\n" +
                "Описание:\n" +
                "Windows Forms приложение с меню, зареждане на изображение,\n" +
                "анимация в панел и запис на snapshot.",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}

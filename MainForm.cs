using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace FractalVisualizer
{
    public partial class MainForm : Form
    {
        private DragonCurve dragonCurve;
        private PictureBox fractalPictureBox;
        private Button zoomInButton;
        private Button zoomOutButton;
        private Button resetButton;
        private TrackBar depthTrackBar;
        private TrackBar thicknessTrackBar;
        private TrackBar angleTrackBar;
        private TrackBar foldsTrackBar;
        private TrackBar foldVariationTrackBar;
        private Label depthLabel;
        private Label thicknessLabel;
        private Label angleLabel;
        private Label scaleLabel;
        private Label foldsLabel;
        private Label foldVariationLabel;
        private ComboBox colorComboBox;

        // Для управления динамическим обновлением
        private System.Windows.Forms.Timer updateTimer;
        private bool isGenerating = false;

        // Для перемещения
        private bool isPanning = false;
        private Point lastMousePosition;

        public MainForm()
        {
            dragonCurve = new DragonCurve();
            SetupControls();
            SetupUpdateTimer();
        }

        private void SetupControls()
        {
            this.Text = "Кривая Дракона - Фрактальный Визуализатор";
            this.Size = new Size(1000, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBox для отображения фрактала
            fractalPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            fractalPictureBox.MouseDown += FractalPictureBox_MouseDown;
            fractalPictureBox.MouseMove += FractalPictureBox_MouseMove;
            fractalPictureBox.MouseUp += FractalPictureBox_MouseUp;
            fractalPictureBox.MouseWheel += FractalPictureBox_MouseWheel;

            // Панель управления (увеличиваем высоту для новых элементов)
            var controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.LightGray
            };

            // Кнопки масштабирования
            zoomInButton = new Button
            {
                Text = "+",
                Location = new Point(10, 10),
                Size = new Size(30, 30),
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            zoomInButton.Click += ZoomInButton_Click;

            zoomOutButton = new Button
            {
                Text = "-",
                Location = new Point(50, 10),
                Size = new Size(30, 30),
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            zoomOutButton.Click += ZoomOutButton_Click;

            resetButton = new Button
            {
                Text = "Сброс",
                Location = new Point(90, 10),
                Size = new Size(60, 30)
            };
            resetButton.Click += ResetButton_Click;

            scaleLabel = new Label
            {
                Location = new Point(160, 15),
                Size = new Size(100, 20),
                Text = "Масштаб: 100%"
            };

            // Трекбар глубины рекурсии
            depthTrackBar = new TrackBar
            {
                Location = new Point(10, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 15,
                Value = 10,
                TickFrequency = 2
            };
            depthTrackBar.Scroll += Parameter_Changed;

            depthLabel = new Label
            {
                Location = new Point(170, 55),
                Size = new Size(100, 20),
                Text = $"Глубина: {depthTrackBar.Value}"
            };

            // Трекбар толщины линии
            thicknessTrackBar = new TrackBar
            {
                Location = new Point(280, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 10,
                Value = 1,
                TickFrequency = 1
            };
            thicknessTrackBar.Scroll += Parameter_Changed;

            thicknessLabel = new Label
            {
                Location = new Point(440, 55),
                Size = new Size(100, 20),
                Text = $"Толщина: {thicknessTrackBar.Value}"
            };

            // Трекбар угла поворота
            angleTrackBar = new TrackBar
            {
                Location = new Point(550, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 179,
                Value = 90,
                TickFrequency = 30
            };
            angleTrackBar.Scroll += Parameter_Changed;

            angleLabel = new Label
            {
                Location = new Point(710, 55),
                Size = new Size(100, 20),
                Text = $"Угол: {angleTrackBar.Value}°"
            };

            // Трекбар количества изгибов
            foldsTrackBar = new TrackBar
            {
                Location = new Point(10, 100),
                Size = new Size(150, 45),
                Minimum = 2,
                Maximum = 4,
                Value = 2,
                TickFrequency = 1
            };
            foldsTrackBar.Scroll += Parameter_Changed;

            foldsLabel = new Label
            {
                Location = new Point(170, 105),
                Size = new Size(115, 20),
                Text = $"Изгибов за шаг: {foldsTrackBar.Value - 1}"
            };

            // Трекбар вариации углов изгибов
            foldVariationTrackBar = new TrackBar
            {
                Location = new Point(280, 100),
                Size = new Size(150, 45),
                Minimum = 0,
                Maximum = 45,
                Value = 0,
                TickFrequency = 5
            };
            foldVariationTrackBar.Scroll += Parameter_Changed;

            foldVariationLabel = new Label
            {
                Location = new Point(440, 105),
                Size = new Size(150, 20),
                Text = $"Вариация углов: {foldVariationTrackBar.Value}°"
            };

            // Выбор цвета
            colorComboBox = new ComboBox
            {
                Location = new Point(820, 15),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            colorComboBox.Items.AddRange(new object[] {
                "Синий", "Красный", "Зеленый", "Фиолетовый", "Оранжевый",
                "Темно-синий", "Темно-красный", "Темно-зеленый", "Черный"
            });
            colorComboBox.SelectedIndex = 0;
            colorComboBox.SelectedIndexChanged += ColorComboBox_SelectedIndexChanged;

            // Добавляем элементы на панель
            controlPanel.Controls.AddRange(new Control[]
            {
                zoomInButton, zoomOutButton, resetButton, scaleLabel,
                depthTrackBar, depthLabel,
                thicknessTrackBar, thicknessLabel,
                angleTrackBar, angleLabel,
                foldsTrackBar, foldsLabel,
                foldVariationTrackBar, foldVariationLabel,
                colorComboBox
            });

            this.Controls.Add(fractalPictureBox);
            this.Controls.Add(controlPanel);
        }

        private void SetupUpdateTimer()
        {
            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 300;
            updateTimer.Tick += (s, e) =>
            {
                updateTimer.Stop();
                if (!isGenerating)
                {
                    GenerateDragonCurve();
                }
            };
        }

        private void UpdateScaleLabel()
        {
            scaleLabel.Text = $"Масштаб: {(int)(dragonCurve.Scale * 100)}%";
        }

        // Обработчики масштабирования
        private void ZoomInButton_Click(object sender, EventArgs e)
        {
            dragonCurve.ZoomIn();
            UpdateScaleLabel();
            GenerateDragonCurve();
        }

        private void ZoomOutButton_Click(object sender, EventArgs e)
        {
            dragonCurve.ZoomOut();
            UpdateScaleLabel();
            GenerateDragonCurve();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            dragonCurve.ResetView();
            depthTrackBar.Value = 10;
            thicknessTrackBar.Value = 1;
            angleTrackBar.Value = 90;
            foldsTrackBar.Value = 2;
            foldVariationTrackBar.Value = 0;
            UpdateScaleLabel();
            UpdateParameterLabels();
            GenerateDragonCurve();
        }

        private void UpdateParameterLabels()
        {
            depthLabel.Text = $"Глубина: {depthTrackBar.Value}";
            thicknessLabel.Text = $"Толщина: {thicknessTrackBar.Value}";
            angleLabel.Text = $"Угол: {angleTrackBar.Value}°";
            foldsLabel.Text = $"Изгибов за шаг: {foldsTrackBar.Value - 1}";
            foldVariationLabel.Text = $"Вариация углов: {foldVariationTrackBar.Value}°";
        }

        // Обработчики мыши для панорамирования и масштабирования
        private void FractalPictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                dragonCurve.ZoomIn();
            else
                dragonCurve.ZoomOut();

            UpdateScaleLabel();
            GenerateDragonCurve();
        }

        private void FractalPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isPanning = true;
                lastMousePosition = e.Location;
                fractalPictureBox.Cursor = Cursors.SizeAll;
            }
        }

        private void FractalPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning)
            {
                float dx = e.X - lastMousePosition.X;
                float dy = e.Y - lastMousePosition.Y;

                dragonCurve.Pan(dx, dy);
                lastMousePosition = e.Location;

                GenerateDragonCurve();
            }
        }

        private void FractalPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isPanning = false;
                fractalPictureBox.Cursor = Cursors.Default;
            }
        }

        private void Parameter_Changed(object sender, EventArgs e)
        {
            dragonCurve.Depth = depthTrackBar.Value;
            depthLabel.Text = $"Глубина: {depthTrackBar.Value}";

            dragonCurve.LineThickness = thicknessTrackBar.Value;
            thicknessLabel.Text = $"Толщина: {thicknessTrackBar.Value}";

            dragonCurve.Angle = angleTrackBar.Value;
            angleLabel.Text = $"Угол: {angleTrackBar.Value}°";

            // Новые параметры для изгибов
            dragonCurve.FoldsPerIteration = foldsTrackBar.Value;
            foldsLabel.Text = $"Изгибов за шаг: {foldsTrackBar.Value - 1}";

            dragonCurve.FoldAngleVariation = foldVariationTrackBar.Value;
            foldVariationLabel.Text = $"Вариация углов: {foldVariationTrackBar.Value}°";

            // Всегда запускаем обновление при изменении параметров
            updateTimer.Stop();
            updateTimer.Start();
        }

        private void GenerateDragonCurve()
        {
            if (isGenerating) return;

            try
            {
                isGenerating = true;
                var bitmap = dragonCurve.GenerateDragonCurve(
                    fractalPictureBox.Width,
                    fractalPictureBox.Height);

                fractalPictureBox.Image = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isGenerating = false;
            }
        }

        private void ColorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            dragonCurve.CurveColor = colorComboBox.SelectedIndex switch
            {
                0 => Color.Blue,
                1 => Color.Red,
                2 => Color.Green,
                3 => Color.Purple,
                4 => Color.Orange,
                5 => Color.DarkBlue,
                6 => Color.DarkRed,
                7 => Color.DarkGreen,
                8 => Color.Black,
                _ => Color.Blue
            };

            if (!isGenerating)
            {
                GenerateDragonCurve();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GenerateDragonCurve();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                updateTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
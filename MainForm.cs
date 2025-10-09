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
        private Button generateButton;
        private TrackBar depthTrackBar;
        private TrackBar thicknessTrackBar;
        private TrackBar angleTrackBar;
        private Label depthLabel;
        private Label thicknessLabel;
        private Label angleLabel;
        private ComboBox colorComboBox;
        private CheckBox autoUpdateCheckBox;

        // Для управления динамическим обновлением
        private System.Windows.Forms.Timer updateTimer;
        private bool isGenerating = false;

        public MainForm()
        {
            dragonCurve = new DragonCurve();
            SetupControls();
            SetupUpdateTimer();
        }

        private void SetupControls()
        {
            this.Text = "Кривая Дракона - Фрактальный Визуализатор";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBox для отображения фрактала
            fractalPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // Панель управления
            var controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.LightGray
            };

            // Кнопка генерации
            generateButton = new Button
            {
                Text = "Сгенерировать фрактал",
                Location = new Point(10, 10),
                Size = new Size(150, 30)
            };
            generateButton.Click += GenerateButton_Click;

            // Чекбокс автоматического обновления
            autoUpdateCheckBox = new CheckBox
            {
                Text = "Автообновление",
                Location = new Point(170, 15),
                Size = new Size(100, 20),
                Checked = true
            };

            // Трекбар глубины рекурсии
            depthTrackBar = new TrackBar
            {
                Location = new Point(10, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 20,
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
                Maximum = 179, // Максимум 179 чтобы избежать 180 градусов (прямая линия)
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

            // Выбор цвета
            colorComboBox = new ComboBox
            {
                Location = new Point(550, 15),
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
                generateButton, autoUpdateCheckBox,
                depthTrackBar, depthLabel,
                thicknessTrackBar, thicknessLabel,
                angleTrackBar, angleLabel,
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
                if (autoUpdateCheckBox.Checked && !isGenerating)
                {
                    GenerateDragonCurve();
                }
            };
        }

        private void Parameter_Changed(object sender, EventArgs e)
        {
            // Обновляем значения параметров
            dragonCurve.Depth = depthTrackBar.Value;
            depthLabel.Text = $"Глубина: {depthTrackBar.Value}";

            dragonCurve.LineThickness = thicknessTrackBar.Value;
            thicknessLabel.Text = $"Толщина: {thicknessTrackBar.Value}";

            dragonCurve.Angle = angleTrackBar.Value;
            angleLabel.Text = $"Угол: {angleTrackBar.Value}°";

            // Запускаем/перезапускаем таймер обновления
            if (autoUpdateCheckBox.Checked)
            {
                updateTimer.Stop();
                updateTimer.Start();
            }
        }

        private void GenerateButton_Click(object sender, EventArgs e)
        {
            GenerateDragonCurve();
        }

        private void GenerateDragonCurve()
        {
            if (isGenerating) return;

            try
            {
                isGenerating = true;
                Cursor = Cursors.WaitCursor;
                generateButton.Enabled = false;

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
                generateButton.Enabled = true;
                Cursor = Cursors.Default;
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

            if (autoUpdateCheckBox.Checked && !isGenerating)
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
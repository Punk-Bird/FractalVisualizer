using System;
using System.Drawing;
using System.Windows.Forms;

namespace FractalVisualizer
{
    public partial class MainForm : Form
    {
        private DragonCurve dragonCurve;
        private PictureBox fractalPictureBox;
        private Button generateButton;
        private TrackBar depthTrackBar;
        private TrackBar thicknessTrackBar;
        private Label depthLabel;
        private Label thicknessLabel;
        private ComboBox colorComboBox;

        public MainForm()
        {
            InitializeComponent();
            dragonCurve = new DragonCurve();
            SetupControls();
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

            // Трекбар глубины рекурсии
            depthTrackBar = new TrackBar
            {
                Location = new Point(10, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 15,
                Value = 10,
                TickFrequency = 1
            };
            depthTrackBar.Scroll += DepthTrackBar_Scroll;

            depthLabel = new Label
            {
                Location = new Point(170, 55),
                Size = new Size(100, 20),
                Text = $"Глубина: {depthTrackBar.Value}"
            };

            // Трекбар толщины линии
            thicknessTrackBar = new TrackBar
            {
                Location = new Point(250, 50),
                Size = new Size(150, 45),
                Minimum = 1,
                Maximum = 5,
                Value = 1,
                TickFrequency = 1
            };
            thicknessTrackBar.Scroll += ThicknessTrackBar_Scroll;

            thicknessLabel = new Label
            {
                Location = new Point(410, 55),
                Size = new Size(100, 20),
                Text = $"Толщина: {thicknessTrackBar.Value}"
            };

            // Выбор цвета
            colorComboBox = new ComboBox
            {
                Location = new Point(500, 15),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            colorComboBox.Items.AddRange(new object[] { "Синий", "Красный", "Зеленый", "Фиолетовый", "Оранжевый" });
            colorComboBox.SelectedIndex = 0;
            colorComboBox.SelectedIndexChanged += ColorComboBox_SelectedIndexChanged;

            // Добавляем элементы на панель
            controlPanel.Controls.AddRange(new Control[]
            {
                generateButton, depthTrackBar, depthLabel,
                thicknessTrackBar, thicknessLabel, colorComboBox
            });

            this.Controls.Add(fractalPictureBox);
            this.Controls.Add(controlPanel);
        }

        private void GenerateButton_Click(object sender, EventArgs e)
        {
            GenerateDragonCurve();
        }

        private void GenerateDragonCurve()
        {
            try
            {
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
            }
        }

        private void DepthTrackBar_Scroll(object sender, EventArgs e)
        {
            dragonCurve.Depth = depthTrackBar.Value;
            depthLabel.Text = $"Глубина: {depthTrackBar.Value}";
        }

        private void ThicknessTrackBar_Scroll(object sender, EventArgs e)
        {
            dragonCurve.LineThickness = thicknessTrackBar.Value;
            thicknessLabel.Text = $"Толщина: {thicknessTrackBar.Value}";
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
                _ => Color.Blue
            };
        }
    }
}
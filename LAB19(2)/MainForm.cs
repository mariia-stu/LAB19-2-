using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB19
{
    public partial class MainForm : Form
    {
        private TextBox inputTextBox;
        private Button analyzeButton;
        private Button clearButton;
        private Label titleLabel;
        private Label inputLabel;
        private Label totalLabel;
        private DataGridView resultGridView;

        public MainForm()
        {
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            Text = "Підрахунок голосних букв";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(760, 560);
            MinimumSize = new Size(700, 500);
            BackColor = Color.FromArgb(245, 247, 250);

            titleLabel = new Label();
            titleLabel.Text = "Підрахунок голосних букв у рядку";
            titleLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titleLabel.AutoSize = false;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 70;

            inputLabel = new Label();
            inputLabel.Text = "Введіть рядок символів:";
            inputLabel.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            inputLabel.Location = new Point(30, 90);
            inputLabel.AutoSize = true;

            inputTextBox = new TextBox();
            inputTextBox.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            inputTextBox.Multiline = true;
            inputTextBox.ScrollBars = ScrollBars.Vertical;
            inputTextBox.Location = new Point(30, 120);
            inputTextBox.Size = new Size(680, 110);

            analyzeButton = new Button();
            analyzeButton.Text = "Порахувати";
            analyzeButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            analyzeButton.Location = new Point(30, 250);
            analyzeButton.Size = new Size(160, 40);
            analyzeButton.BackColor = Color.FromArgb(65, 105, 225);
            analyzeButton.ForeColor = Color.White;
            analyzeButton.FlatStyle = FlatStyle.Flat;
            analyzeButton.Click += AnalyzeButton_Click;

            clearButton = new Button();
            clearButton.Text = "Очистити";
            clearButton.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            clearButton.Location = new Point(210, 250);
            clearButton.Size = new Size(140, 40);
            clearButton.BackColor = Color.FromArgb(220, 220, 220);
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Click += ClearButton_Click;

            totalLabel = new Label();
            totalLabel.Text = "Загальна кількість голосних: 0";
            totalLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            totalLabel.Location = new Point(30, 315);
            totalLabel.AutoSize = true;

            resultGridView = new DataGridView();
            resultGridView.Location = new Point(30, 350);
            resultGridView.Size = new Size(680, 150);
            resultGridView.AllowUserToAddRows = false;
            resultGridView.AllowUserToDeleteRows = false;
            resultGridView.ReadOnly = true;
            resultGridView.RowHeadersVisible = false;
            resultGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            resultGridView.BackgroundColor = Color.White;

            resultGridView.Columns.Add("VowelColumn", "Голосна буква");
            resultGridView.Columns.Add("CountColumn", "Кількість");

            Controls.Add(titleLabel);
            Controls.Add(inputLabel);
            Controls.Add(inputTextBox);
            Controls.Add(analyzeButton);
            Controls.Add(clearButton);
            Controls.Add(totalLabel);
            Controls.Add(resultGridView);
        }

        private void AnalyzeButton_Click(object sender, EventArgs e)
        {
            string input = inputTextBox.Text;

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show(
                    "Рядок не може бути пустим. Введіть хоча б один символ.",
                    "Помилка введення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                inputTextBox.Focus();
                return;
            }

            VowelAnalysisResult result = VowelAnalyzer.Analyze(input);

            totalLabel.Text = "Загальна кількість голосних: " + result.TotalCount;

            resultGridView.Rows.Clear();

            foreach (char vowel in VowelAnalyzer.GetVowels())
            {
                resultGridView.Rows.Add(vowel.ToString(), result.Counts[vowel]);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            inputTextBox.Clear();
            resultGridView.Rows.Clear();
            totalLabel.Text = "Загальна кількість голосних: 0";
            inputTextBox.Focus();
        }
    }
}
using Lab7.Models;
using Lab7.Services;
using System.Drawing;
using System.Windows.Forms;

namespace Lab7.Forms;

public sealed class GenerateDataForm : Form
{
    private readonly TextBox _txtFrom = new();
    private readonly TextBox _txtTo = new();
    private readonly TextBox _txtStep = new();
    private readonly TextBox _txtFunction = new();
    private readonly TextBox _txtNoise = new();
    private readonly CheckBox _chkNoise = new();
    private readonly Label _lblStatus = new();
    private readonly ErrorProvider _errors = new();

    public GenerateDataForm()
    {
        Text = "Генерация данных";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(590, 430);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(248, 250, 253);
        Padding = new Padding(18);

        _errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        _errors.ContainerControl = this;

        BuildInterface();
        AcceptButton = null;
        CancelButton = null;
    }

    public IReadOnlyList<Point2D> GeneratedPoints { get; private set; } = Array.Empty<Point2D>();

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(235, 242, 252),
            Padding = new Padding(14, 10, 14, 8),
            Margin = new Padding(0, 0, 0, 10)
        };
        var lblTitle = new Label
        {
            Text = "Генерация точек по формуле",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121)
        };
        var lblSubtitle = new Label
        {
            Text = "Задайте диапазон x, шаг и функцию f(x). При необходимости добавьте шум.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(75, 85, 99)
        };
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        root.Controls.Add(header, 0, 0);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 7,
            Padding = new Padding(4, 0, 4, 0)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        for (int i = 0; i < 6; i++)
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        AddField(fields, 0, "x от:", _txtFrom, "−3");
        AddField(fields, 1, "x до:", _txtTo, "3");
        AddField(fields, 2, "Шаг:", _txtStep, "1");

        fields.Controls.Add(new Label { Text = "Функция f(x):", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
        ConfigureTextBox(_txtFunction, "2*x^2 - x + 1");
        _txtFunction.Dock = DockStyle.Fill;
        _txtFunction.Margin = new Padding(0, 7, 8, 5);
        fields.Controls.Add(_txtFunction, 1, 3);
        fields.SetColumnSpan(_txtFunction, 2);

        var functionHint = new Label
        {
            Text = "Операторы + − * / ^, скобки, sin, cos, exp, sqrt, ln, pi…",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(107, 114, 128),
            Font = new Font("Segoe UI", 8.5f)
        };
        fields.Controls.Add(functionHint, 1, 4);
        fields.SetColumnSpan(functionHint, 2);

        _chkNoise.Text = "Добавить случайный разброс";
        _chkNoise.Dock = DockStyle.Fill;
        _chkNoise.TextAlign = ContentAlignment.MiddleLeft;
        _chkNoise.Checked = true;
        _chkNoise.CheckedChanged += (_, _) => UpdateNoiseState();
        fields.Controls.Add(_chkNoise, 1, 5);
        fields.SetColumnSpan(_chkNoise, 2);
        fields.Controls.Add(new Label
        {
            Text = "Амплитуда ±:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 6);

        ConfigureTextBox(_txtNoise, "0,4");
        _txtNoise.Dock = DockStyle.Fill;
        _txtNoise.Margin = new Padding(0, 7, 8, 5);
        fields.Controls.Add(_txtNoise, 1, 6);

        root.Controls.Add(fields, 0, 1);

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));

        _lblStatus.Text = "Данные заменят текущую таблицу.";
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.ForeColor = Color.FromArgb(107, 114, 128);
        footer.Controls.Add(_lblStatus, 0, 0);

        var btnGenerate = new Button
        {
            Text = "Сгенерировать",
            DialogResult = DialogResult.OK,
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 8, 4, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(31, 111, 235),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btnGenerate.FlatAppearance.BorderSize = 0;
        btnGenerate.Click += OnGenerateClick;
        AcceptButton = btnGenerate;
        footer.Controls.Add(btnGenerate, 1, 0);

        var btnCancel = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 8, 0, 8)
        };
        CancelButton = btnCancel;
        footer.Controls.Add(btnCancel, 2, 0);

        root.Controls.Add(footer, 0, 2);
        Controls.Add(root);
        UpdateNoiseState();
    }

    private static void AddField(TableLayoutPanel table, int row, string label, TextBox textBox, string value)
    {
        table.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        ConfigureTextBox(textBox, value);
        textBox.Dock = DockStyle.Fill;
        textBox.Margin = new Padding(0, 7, 8, 5);
        table.Controls.Add(textBox, 1, row);
    }

    private static void ConfigureTextBox(TextBox textBox, string value)
    {
        textBox.Text = value;
        textBox.Font = new Font("Consolas", 10f);
        textBox.BorderStyle = BorderStyle.FixedSingle;
    }

    private void UpdateNoiseState()
    {
        _txtNoise.Enabled = _chkNoise.Checked;
        if (!_chkNoise.Checked)
            _errors.SetError(_txtNoise, string.Empty);
    }

    private void OnGenerateClick(object? sender, EventArgs e)
    {
        _errors.Clear();
        DialogResult = DialogResult.None;

        if (!TryReadDouble(_txtFrom, "x от", out double from)) return;
        if (!TryReadDouble(_txtTo, "x до", out double to)) return;
        if (!TryReadDouble(_txtStep, "шаг", out double step)) return;

        if (to <= from)
        {
            _errors.SetError(_txtTo, "Значение «x до» должно быть больше «x от».");
            _txtTo.Focus();
            return;
        }

        if (step <= 0)
        {
            _errors.SetError(_txtStep, "Шаг должен быть положительным.");
            _txtStep.Focus();
            return;
        }

        FunctionExpression function;
        try
        {
            function = FunctionExpression.Parse(_txtFunction.Text);
        }
        catch (Exception ex)
        {
            _errors.SetError(_txtFunction, ex.Message);
            _txtFunction.Focus();
            return;
        }

        double noise = 0;
        if (_chkNoise.Checked && !TryReadDouble(_txtNoise, "амплитуду разброса", out noise))
            return;

        if (_chkNoise.Checked && noise < 0)
        {
            _errors.SetError(_txtNoise, "Амплитуда не может быть отрицательной.");
            _txtNoise.Focus();
            return;
        }

        try
        {
            GeneratedPoints = DataGenerator.Generate(from, to, step, function, noise, _chkNoise.Checked);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataGenerationException ex)
        {
            MessageBox.Show(this, ex.Message, "Не удалось сгенерировать данные",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Непредвиденная ошибка генерации:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool TryReadDouble(TextBox textBox, string fieldName, out double value)
    {
        if (NumberParser.TryParse(textBox.Text, out value))
            return true;

        _errors.SetError(textBox, $"Введите число для поля «{fieldName}».");
        textBox.Focus();
        textBox.SelectAll();
        return false;
    }
}

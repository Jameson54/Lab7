using Lab7.Services;
using System.Drawing;
using System.Windows.Forms;

namespace Lab7.Forms;

public sealed class GoogleSheetsForm : Form
{
    private readonly TextBox _txtUrl = new();
    private readonly Button _btnLoad = new();
    private readonly Button _btnCancel = new();
    private readonly Label _lblStatus = new();
    private readonly ErrorProvider _errors = new();
    private bool _loading;

    public GoogleSheetsForm()
    {
        Text = "Загрузка из Google Таблицы";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(660, 330);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(248, 250, 253);
        Padding = new Padding(18);

        _errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        _errors.ContainerControl = this;

        BuildInterface();
    }

    public DataLoadResult? Result { get; private set; }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var title = new Label
        {
            Text = "Ссылка на Google Таблицу",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121),
            TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(title, 0, 0);

        var hint = new Label
        {
            Text = "Вставьте ссылку вида https://docs.google.com/spreadsheets/d/…/edit#gid=0\n" +
                   "или ссылку на опубликованную таблицу. Таблица должна быть доступна по ссылке.\n" +
                   "Первые две числовые колонки (или колонки с заголовками x и y) будут загружены.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(75, 85, 99),
            TextAlign = ContentAlignment.TopLeft
        };
        root.Controls.Add(hint, 0, 1);

        var middle = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        middle.Controls.Add(new Label
        {
            Text = "URL:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _txtUrl.Dock = DockStyle.Fill;
        _txtUrl.Margin = new Padding(0, 3, 0, 3);
        _txtUrl.Font = new Font("Consolas", 9.5f);
        _txtUrl.BorderStyle = BorderStyle.FixedSingle;
        middle.Controls.Add(_txtUrl, 1, 0);

        _lblStatus.Text = "Доступен экспорт в CSV без API-ключа.";
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.TextAlign = ContentAlignment.TopLeft;
        _lblStatus.ForeColor = Color.FromArgb(107, 114, 128);
        middle.Controls.Add(_lblStatus, 1, 1);
        middle.SetColumnSpan(_lblStatus, 2);

        root.Controls.Add(middle, 0, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 7, 0, 0)
        };

        _btnCancel.Text = "Отмена";
        _btnCancel.Size = new Size(108, 32);
        _btnCancel.DialogResult = DialogResult.Cancel;
        _btnCancel.Margin = new Padding(8, 0, 0, 0);
        buttons.Controls.Add(_btnCancel);

        _btnLoad.Text = "Загрузить";
        _btnLoad.Size = new Size(130, 32);
        _btnLoad.FlatStyle = FlatStyle.Flat;
        _btnLoad.BackColor = Color.FromArgb(31, 111, 235);
        _btnLoad.ForeColor = Color.White;
        _btnLoad.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _btnLoad.FlatAppearance.BorderSize = 0;
        _btnLoad.Click += OnLoadClick;
        buttons.Controls.Add(_btnLoad);

        root.Controls.Add(buttons, 0, 3);
        Controls.Add(root);
        AcceptButton = _btnLoad;
        CancelButton = _btnCancel;
    }

    private async void OnLoadClick(object? sender, EventArgs e)
    {
        if (_loading)
            return;

        _errors.Clear();
        string input = _txtUrl.Text.Trim();
        if (input.Length == 0)
        {
            _errors.SetError(_txtUrl, "Введите ссылку на Google Таблицу.");
            _txtUrl.Focus();
            return;
        }

        SetLoading(true);

        try
        {
            DataLoadResult result = await GoogleSheetsLoader.LoadAsync(input);
            Result = result;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataLoadException ex)
        {
            _lblStatus.Text = "Не удалось загрузить данные.";
            _lblStatus.ForeColor = Color.FromArgb(185, 28, 28);
            MessageBox.Show(this, ex.Message, "Google Таблица",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            _lblStatus.Text = "Непредвиденная ошибка.";
            _lblStatus.ForeColor = Color.FromArgb(185, 28, 28);
            MessageBox.Show(this, "Не удалось загрузить таблицу:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
                SetLoading(false);
        }
    }

    private void SetLoading(bool loading)
    {
        _loading = loading;
        _btnLoad.Enabled = !loading;
        _btnCancel.Enabled = !loading;
        _txtUrl.Enabled = !loading;
        UseWaitCursor = loading;
        _lblStatus.Text = loading
            ? "Загрузка данных из Google Таблицы…"
            : "Доступен экспорт в CSV без API-ключа.";
        _lblStatus.ForeColor = Color.FromArgb(107, 114, 128);
    }
}

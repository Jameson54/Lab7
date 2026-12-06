#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab7;

partial class Form1
{
    private IContainer? components = null;

    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _miFile = null!;
    private ToolStripMenuItem _miExcel = null!;
    private ToolStripMenuItem _miGoogle = null!;
    private ToolStripMenuItem _miCsv = null!;
    private ToolStripMenuItem _miExport = null!;
    private ToolStripMenuItem _miExit = null!;
    private ToolStripMenuItem _miData = null!;
    private ToolStripMenuItem _miGenerate = null!;
    private ToolStripMenuItem _miSample = null!;
    private ToolStripMenuItem _miAddPoint = null!;
    private ToolStripMenuItem _miDeletePoints = null!;
    private ToolStripMenuItem _miClear = null!;
    private ToolStripMenuItem _miCalculateMenu = null!;
    private ToolStripMenuItem _miCalculate = null!;
    private ToolStripMenuItem _miResetZoom = null!;
    private ToolStripMenuItem _miHelp = null!;
    private ToolStripMenuItem _miMethod = null!;
    private ToolStripMenuItem _miAbout = null!;

    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;
    private ToolStripStatusLabel _pointsStatusLabel = null!;

    private SplitContainer _mainSplit = null!;
    private TableLayoutPanel _leftLayout = null!;
    private Label _lblGridTitle = null!;
    private Panel _gridHost = null!;
    private DataGridView _grid = null!;
    private Label _lblGridMinimum = null!;
    private Label _lblGridCount = null!;

    private SplitContainer _rightSplit = null!;
    private Panel _chartHost = null!;
    private Chart _chart = null!;
    private TableLayoutPanel _resultsLayout = null!;
    private Label _lblResultsTitle = null!;
    private Label _lblResultsSummary = null!;
    private GroupBox _linearCard = null!;
    private GroupBox _quadraticCard = null!;
    private Label _lblLinearEquation = null!;
    private Label _lblLinearCoefficients = null!;
    private Label _lblLinearStats = null!;
    private Label _lblLinearNote = null!;
    private Label _lblQuadraticEquation = null!;
    private Label _lblQuadraticCoefficients = null!;
    private Label _lblQuadraticStats = null!;
    private Label _lblQuadraticNote = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _errors.Dispose();
            _gridMenu?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        _menuStrip = new MenuStrip();
        _miFile = new ToolStripMenuItem();
        _miExcel = new ToolStripMenuItem();
        _miGoogle = new ToolStripMenuItem();
        _miCsv = new ToolStripMenuItem();
        _miExport = new ToolStripMenuItem();
        _miExit = new ToolStripMenuItem();
        _miData = new ToolStripMenuItem();
        _miGenerate = new ToolStripMenuItem();
        _miSample = new ToolStripMenuItem();
        _miAddPoint = new ToolStripMenuItem();
        _miDeletePoints = new ToolStripMenuItem();
        _miClear = new ToolStripMenuItem();
        _miCalculateMenu = new ToolStripMenuItem();
        _miCalculate = new ToolStripMenuItem();
        _miResetZoom = new ToolStripMenuItem();
        _miHelp = new ToolStripMenuItem();
        _miMethod = new ToolStripMenuItem();
        _miAbout = new ToolStripMenuItem();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _pointsStatusLabel = new ToolStripStatusLabel();
        _mainSplit = new SplitContainer();
        _leftLayout = new TableLayoutPanel();
        _lblGridTitle = new Label();
        _gridHost = new Panel();
        _grid = new DataGridView();
        _lblGridMinimum = new Label();
        _lblGridCount = new Label();
        _rightSplit = new SplitContainer();
        _chartHost = new Panel();
        _chart = new Chart();
        _resultsLayout = new TableLayoutPanel();
        _lblResultsTitle = new Label();
        _lblResultsSummary = new Label();

        SuspendLayout();
        ((ISupportInitialize)_mainSplit).BeginInit();
        _mainSplit.Panel1.SuspendLayout();
        _mainSplit.Panel2.SuspendLayout();
        _mainSplit.SuspendLayout();
        ((ISupportInitialize)_rightSplit).BeginInit();
        _rightSplit.Panel1.SuspendLayout();
        _rightSplit.Panel2.SuspendLayout();
        _rightSplit.SuspendLayout();
        ((ISupportInitialize)_grid).BeginInit();
        ((ISupportInitialize)_chart).BeginInit();
        _menuStrip.SuspendLayout();
        _statusStrip.SuspendLayout();

        _menuStrip.BackColor = Color.White;
        _menuStrip.Dock = DockStyle.Top;
        _menuStrip.Font = new Font("Segoe UI", 10f);
        _menuStrip.GripStyle = ToolStripGripStyle.Hidden;
        _menuStrip.Padding = new Padding(8, 5, 0, 5);
        _menuStrip.RenderMode = ToolStripRenderMode.Professional;
        _menuStrip.ShowItemToolTips = true;

        _miFile.Text = "Файл";
        _miFile.Padding = new Padding(9, 3, 9, 3);
        _miExcel.Text = "Загрузить из Excel...";
        _miExcel.ShortcutKeys = Keys.Control | Keys.O;
        _miGoogle.Text = "Загрузить из Google Таблицы...";
        _miGoogle.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
        _miCsv.Text = "Загрузить из CSV...";
        _miExport.Text = "Сохранить результаты...";
        _miExport.ShortcutKeys = Keys.Control | Keys.S;
        _miExit.Text = "Выход";
        _miFile.DropDownItems.AddRange(new ToolStripItem[]
        {
            _miExcel,
            _miGoogle,
            _miCsv,
            new ToolStripSeparator(),
            _miExport,
            new ToolStripSeparator(),
            _miExit
        });

        _miData.Text = "Данные";
        _miData.Padding = new Padding(9, 3, 9, 3);
        _miGenerate.Text = "Сгенерировать данные...";
        _miGenerate.ShortcutKeys = Keys.Control | Keys.G;
        _miSample.Text = "Пример данных (парабола)";
        _miAddPoint.Text = "Добавить точку";
        _miAddPoint.ShortcutKeys = Keys.Control | Keys.Insert;
        _miDeletePoints.Text = "Удалить выбранные точки";
        _miClear.Text = "Очистить";
        _miData.DropDownItems.AddRange(new ToolStripItem[]
        {
            _miGenerate,
            _miSample,
            new ToolStripSeparator(),
            _miAddPoint,
            _miDeletePoints,
            new ToolStripSeparator(),
            _miClear
        });

        _miCalculateMenu.Text = "Расчёт";
        _miCalculateMenu.Padding = new Padding(9, 3, 9, 3);
        _miCalculate.Text = "Рассчитать";
        _miCalculate.ShortcutKeys = Keys.F5;
        _miResetZoom.Text = "Сбросить масштаб графика";
        _miCalculateMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            _miCalculate,
            new ToolStripSeparator(),
            _miResetZoom
        });

        _miHelp.Text = "Справка";
        _miHelp.Padding = new Padding(9, 3, 9, 3);
        _miMethod.Text = "Методика расчёта";
        _miAbout.Text = "О программе";
        _miHelp.DropDownItems.AddRange(new ToolStripItem[]
        {
            _miMethod,
            new ToolStripSeparator(),
            _miAbout
        });

        _menuStrip.Items.AddRange(new ToolStripItem[]
        {
            _miFile,
            _miData,
            _miCalculateMenu,
            _miHelp
        });
        _statusStrip.BackColor = Color.White;
        _statusStrip.Font = new Font("Segoe UI", 9f);
        _statusStrip.Padding = new Padding(9, 0, 9, 0);
        _statusStrip.SizingGrip = false;
        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _pointsStatusLabel });

        _statusLabel.Spring = true;
        _statusLabel.Text = "Готово.";
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        _pointsStatusLabel.Text = "Точек: 0";
        _pointsStatusLabel.TextAlign = ContentAlignment.MiddleRight;

        _mainSplit.BackColor = Color.FromArgb(223, 228, 236);
        _mainSplit.Dock = DockStyle.Fill;
        _mainSplit.FixedPanel = FixedPanel.Panel1;
        _mainSplit.Location = new Point(0, 33);
        _mainSplit.Name = "_mainSplit";
        _mainSplit.Panel1.BackColor = Color.FromArgb(246, 248, 252);
        _mainSplit.Panel1.Padding = new Padding(14, 12, 7, 12);
        _mainSplit.Panel2.BackColor = Color.FromArgb(244, 246, 250);
        _mainSplit.Panel2.Padding = new Padding(7, 12, 14, 12);
        _mainSplit.Size = new Size(1380, 793);
        _mainSplit.SplitterDistance = 452;
        _mainSplit.SplitterWidth = 6;
        _mainSplit.TabIndex = 0;

        _leftLayout.BackColor = Color.Transparent;
        _leftLayout.ColumnCount = 1;
        _leftLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _leftLayout.Dock = DockStyle.Fill;
        _leftLayout.RowCount = 3;
        _leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        _leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        _leftLayout.Controls.Add(_lblGridTitle, 0, 0);
        _leftLayout.Controls.Add(_gridHost, 0, 1);

        _lblGridTitle.Dock = DockStyle.Fill;
        _lblGridTitle.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        _lblGridTitle.ForeColor = Color.FromArgb(31, 41, 55);
        _lblGridTitle.Text = "Исходные данные\r\nx и y можно вводить вручную";
        _lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;

        _gridHost.BackColor = Color.White;
        _gridHost.BorderStyle = BorderStyle.FixedSingle;
        _gridHost.Controls.Add(_grid);
        _gridHost.Dock = DockStyle.Fill;
        _gridHost.Padding = new Padding(0);

        _grid.AllowUserToAddRows = true;
        _grid.AllowUserToDeleteRows = true;
        _grid.AllowUserToResizeRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 78, 121);
        _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        _grid.ColumnHeadersHeight = 36;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                HeaderText = "x",
                Name = "ColumnX",
                ToolTipText = "Значение независимой переменной",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "G"
                },
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "y",
                Name = "ColumnY",
                ToolTipText = "Значение зависимой переменной",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "G"
                },
                SortMode = DataGridViewColumnSortMode.NotSortable
            }
        });
        _grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(31, 41, 55),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(31, 41, 55),
            Font = new Font("Consolas", 10f),
            Padding = new Padding(5, 0, 5, 0)
        };
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        _grid.Dock = DockStyle.Fill;
        _grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        _grid.EnableHeadersVisualStyles = false;
        _grid.GridColor = Color.FromArgb(229, 231, 235);
        _grid.MultiSelect = true;
        _grid.Name = "_grid";
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 28;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.ShowCellErrors = true;
        _grid.ShowCellToolTips = true;
        _grid.ShowEditingIcon = false;
        _grid.TabIndex = 0;

        var footer = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
        footer.Controls.Add(_lblGridMinimum, 0, 0);
        footer.Controls.Add(_lblGridCount, 1, 0);
        _leftLayout.Controls.Add(footer, 0, 2);

        _lblGridMinimum.Dock = DockStyle.Fill;
        _lblGridMinimum.Font = new Font("Segoe UI", 8.5f);
        _lblGridMinimum.ForeColor = Color.FromArgb(107, 114, 128);
        _lblGridMinimum.Text = "Для n = 1 нужно ≥ 2 точек,\r\nдля n = 2 — ≥ 3 различных x.";
        _lblGridMinimum.TextAlign = ContentAlignment.MiddleLeft;

        _lblGridCount.Dock = DockStyle.Fill;
        _lblGridCount.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
        _lblGridCount.ForeColor = Color.FromArgb(31, 78, 121);
        _lblGridCount.Text = "0 точек";
        _lblGridCount.TextAlign = ContentAlignment.MiddleRight;

        _mainSplit.Panel1.Controls.Add(_leftLayout);

        _rightSplit.BackColor = Color.FromArgb(223, 228, 236);
        _rightSplit.Dock = DockStyle.Fill;
        _rightSplit.FixedPanel = FixedPanel.Panel2;
        _rightSplit.Orientation = Orientation.Horizontal;
        _rightSplit.Panel1.BackColor = Color.White;
        _rightSplit.Panel1.Controls.Add(_chartHost);
        _rightSplit.Panel2.BackColor = Color.FromArgb(244, 246, 250);
        _rightSplit.Panel2.Controls.Add(_resultsLayout);
        _rightSplit.SplitterDistance = 500;
        _rightSplit.SplitterWidth = 6;
        _rightSplit.TabIndex = 0;

        _chartHost.BackColor = Color.White;
        _chartHost.BorderStyle = BorderStyle.FixedSingle;
        _chartHost.Controls.Add(_chart);
        _chartHost.Dock = DockStyle.Fill;
        _chartHost.Padding = new Padding(5);

        _chart.BackColor = Color.White;
        _chart.BorderlineColor = Color.FromArgb(229, 231, 235);
        _chart.BorderlineDashStyle = ChartDashStyle.Solid;
        _chart.Dock = DockStyle.Fill;
        _chart.Name = "_chart";
        _chart.Palette = ChartColorPalette.None;
        _chart.TabIndex = 1;
        _chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

        _resultsLayout.BackColor = Color.Transparent;
        _resultsLayout.ColumnCount = 1;
        _resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _resultsLayout.Dock = DockStyle.Fill;
        _resultsLayout.RowCount = 2;
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _resultsLayout.Controls.Add(CreateResultsHeader(), 0, 0);

        var cards = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _linearCard = CreateModelCard(
            "Линейная модель · n = 1",
            out _lblLinearEquation,
            out _lblLinearCoefficients,
            out _lblLinearStats,
            out _lblLinearNote);
        _linearCard.Margin = new Padding(0, 0, 5, 0);
        cards.Controls.Add(_linearCard, 0, 0);

        _quadraticCard = CreateModelCard(
            "Квадратичная модель · n = 2",
            out _lblQuadraticEquation,
            out _lblQuadraticCoefficients,
            out _lblQuadraticStats,
            out _lblQuadraticNote);
        _quadraticCard.Margin = new Padding(5, 0, 0, 0);
        cards.Controls.Add(_quadraticCard, 1, 0);

        _resultsLayout.Controls.Add(cards, 0, 1);
        _mainSplit.Panel2.Controls.Add(_rightSplit);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1380, 858);
        Controls.Add(_mainSplit);
        Controls.Add(_statusStrip);
        Controls.Add(_menuStrip);
        Font = new Font("Segoe UI", 9.5f);
        MainMenuStrip = _menuStrip;
        MinimumSize = new Size(1080, 700);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Лабораторная работа №7 — Метод наименьших квадратов";

        _menuStrip.ResumeLayout(false);
        _menuStrip.PerformLayout();
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ((ISupportInitialize)_grid).EndInit();
        ((ISupportInitialize)_chart).EndInit();
        _rightSplit.Panel1.ResumeLayout(false);
        _rightSplit.Panel2.ResumeLayout(false);
        ((ISupportInitialize)_rightSplit).EndInit();
        _rightSplit.ResumeLayout(false);
        _mainSplit.Panel1.ResumeLayout(false);
        _mainSplit.Panel2.ResumeLayout(false);
        ((ISupportInitialize)_mainSplit).EndInit();
        _mainSplit.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Control CreateResultsHeader()
    {
        var header = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        _lblResultsTitle.Dock = DockStyle.Fill;
        _lblResultsTitle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _lblResultsTitle.ForeColor = Color.FromArgb(31, 41, 55);
        _lblResultsTitle.Text = "Результаты аппроксимации";
        _lblResultsTitle.TextAlign = ContentAlignment.MiddleLeft;

        _lblResultsSummary.Dock = DockStyle.Fill;
        _lblResultsSummary.Font = new Font("Segoe UI", 8.5f);
        _lblResultsSummary.ForeColor = Color.FromArgb(107, 114, 128);
        _lblResultsSummary.Text = "Нажмите «Рассчитать»";
        _lblResultsSummary.TextAlign = ContentAlignment.MiddleRight;

        header.Controls.Add(_lblResultsTitle, 0, 0);
        header.Controls.Add(_lblResultsSummary, 1, 0);
        return header;
    }

    private static GroupBox CreateModelCard(
        string title,
        out Label equation,
        out Label coefficients,
        out Label stats,
        out Label note)
    {
        var card = new GroupBox
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121),
            Padding = new Padding(10, 8, 10, 8),
            Text = title
        };

        var layout = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        equation = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            Text = "y = —",
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        coefficients = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9.5f),
            ForeColor = Color.FromArgb(75, 85, 99),
            Text = "a₀ = —\r\na₁ = —",
            TextAlign = ContentAlignment.TopLeft
        };
        stats = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(75, 85, 99),
            Text = "SSE = —   R² = —",
            TextAlign = ContentAlignment.MiddleLeft
        };
        note = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(180, 83, 9),
            Text = string.Empty,
            TextAlign = ContentAlignment.TopLeft,
            Visible = false
        };

        layout.Controls.Add(equation, 0, 0);
        layout.Controls.Add(coefficients, 0, 1);
        layout.Controls.Add(stats, 0, 2);
        layout.Controls.Add(note, 0, 3);
        card.Controls.Add(layout);
        return card;
    }
}

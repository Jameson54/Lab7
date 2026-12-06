using Lab7.Forms;
using Lab7.Models;
using Lab7.Services;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab7;

public sealed partial class Form1 : Form
{
    private static readonly Color PointsColor = Color.FromArgb(31, 78, 121);
    private static readonly Color LinearColor = Color.FromArgb(37, 99, 235);
    private static readonly Color QuadraticColor = Color.FromArgb(217, 119, 6);
    private static readonly Color MutedColor = Color.FromArgb(107, 114, 128);
    private static readonly Color ErrorColor = Color.FromArgb(185, 28, 28);

    private readonly ErrorProvider _errors = new();

    private Series _seriesPoints = null!;
    private Series _seriesLinear = null!;
    private Series _seriesQuadratic = null!;
    private ContextMenuStrip _gridMenu = null!;

    private ApproximationResult? _linearResult;
    private ApproximationResult? _quadraticResult;
    private List<Point2D> _lastPoints = new();
    private string _quadraticFailure = string.Empty;
    private bool _loadingData;
    private bool _resultsDirty;
    private bool _chartHasData;

    public Form1()
    {
        InitializeComponent();

        _errors.ContainerControl = this;
        _errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;

        _mainSplit.Panel1MinSize = 320;
        _mainSplit.Panel2MinSize = 520;
        _rightSplit.Panel1MinSize = 260;
        _rightSplit.Panel2MinSize = 195;

        BuildGridMenu();
        InitializeChart();
        WireEvents();
        LoadSampleData("Пример данных загружен.");
    }

    private void BuildGridMenu()
    {
        _gridMenu = new ContextMenuStrip { ShowImageMargin = false, Font = new Font("Segoe UI", 9.5f) };

        var add = new ToolStripMenuItem("Добавить точку", null, (_, _) => AddPoint());
        var delete = new ToolStripMenuItem("Удалить выбранные точки", null, (_, _) => DeleteSelectedPoints())
        {
            ShortcutKeyDisplayString = "Delete"
        };
        var sample = new ToolStripMenuItem("Вставить пример данных", null, (_, _) => LoadSampleData("Загружен пример данных."));
        var clear = new ToolStripMenuItem("Очистить таблицу", null, (_, _) => ClearAll());

        _gridMenu.Items.AddRange(new ToolStripItem[]
        {
            add,
            delete,
            new ToolStripSeparator(),
            sample,
            clear
        });

        _grid.ContextMenuStrip = _gridMenu;
    }

    private void InitializeChart()
    {
        _chart.Series.Clear();
        _chart.ChartAreas.Clear();
        _chart.Legends.Clear();
        _chart.Titles.Clear();

        var area = new ChartArea("MainArea")
        {
            BackColor = Color.White
        };
        area.AxisX.Title = "x";
        area.AxisY.Title = "y";
        area.AxisX.TitleFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        area.AxisY.TitleFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
        area.AxisX.LabelStyle.Format = "0.####";
        area.AxisY.LabelStyle.Format = "0.####";
        area.AxisX.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
        area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
        area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
        area.AxisX.MinorGrid.Enabled = false;
        area.AxisY.MinorGrid.Enabled = false;
        area.AxisX.LineColor = Color.FromArgb(107, 114, 128);
        area.AxisY.LineColor = Color.FromArgb(107, 114, 128);
        area.AxisX.IsMarginVisible = false;
        area.AxisY.IsMarginVisible = false;
        area.AxisX.IsStartedFromZero = false;
        area.AxisY.IsStartedFromZero = false;
        area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
        area.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
        _chart.ChartAreas.Add(area);

        var legend = new Legend("MainLegend")
        {
            Alignment = StringAlignment.Center,
            BackColor = Color.Transparent,
            BorderColor = Color.Transparent,
            Docking = Docking.Top,
            Font = new Font("Segoe UI", 9f),
            IsTextAutoFit = false
        };
        _chart.Legends.Add(legend);

        _chart.Titles.Add(new Title(
            "Опытные точки и аппроксимирующие кривые",
            Docking.Top,
            new Font("Segoe UI", 11.5f, FontStyle.Bold),
            Color.FromArgb(31, 41, 55)));

        _chart.AntiAliasing = AntiAliasingStyles.All;
        _chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

        _seriesPoints = new Series("Опытные точки")
        {
            ChartType = SeriesChartType.Point,
            Color = PointsColor,
            MarkerBorderColor = Color.White,
            MarkerBorderWidth = 2,
            MarkerSize = 9,
            MarkerStyle = MarkerStyle.Circle,
            IsVisibleInLegend = true,
            Enabled = false
        };

        _seriesLinear = new Series("МНК, n = 1")
        {
            ChartType = SeriesChartType.Line,
            Color = LinearColor,
            BorderWidth = 3,
            IsVisibleInLegend = true,
            Enabled = false
        };

        _seriesQuadratic = new Series("МНК, n = 2")
        {
            ChartType = SeriesChartType.Line,
            Color = QuadraticColor,
            BorderWidth = 3,
            IsVisibleInLegend = true,
            Enabled = false
        };

        _chart.Series.Add(_seriesPoints);
        _chart.Series.Add(_seriesLinear);
        _chart.Series.Add(_seriesQuadratic);

        var xAxis = _chart.ChartAreas[0].AxisX;
        var yAxis = _chart.ChartAreas[0].AxisY;
        xAxis.Minimum = -1;
        xAxis.Maximum = 1;
        yAxis.Minimum = -1;
        yAxis.Maximum = 1;
    }

    private void WireEvents()
    {
        _miExcel.Click += (_, _) => LoadExcel();
        _miGoogle.Click += (_, _) => LoadGoogleSheet();
        _miCsv.Click += (_, _) => LoadCsv();
        _miExport.Click += (_, _) => ExportReport();
        _miExit.Click += (_, _) => Close();

        _miGenerate.Click += (_, _) => GenerateData();
        _miSample.Click += (_, _) => LoadSampleData("Загружен пример данных.");
        _miAddPoint.Click += (_, _) => AddPoint();
        _miDeletePoints.Click += (_, _) => DeleteSelectedPoints();
        _miClear.Click += (_, _) => ClearAll();

        _miCalculate.Click += (_, _) => Calculate();
        _miResetZoom.Click += (_, _) => RenderChart(_lastPoints);

        _miMethod.Click += (_, _) => ShowMethodInfo();
        _miAbout.Click += (_, _) => ShowAbout();

        _grid.CellValueChanged += (_, _) =>
        {
            UpdateCounts();
            if (!_loadingData)
                MarkResultsDirty();
        };
        _grid.RowsAdded += (_, _) => UpdateCounts();
        _grid.RowsRemoved += (_, _) => UpdateCounts();
        _grid.DataError += OnGridDataError;
        _grid.KeyDown += OnGridKeyDown;

        _chart.MouseWheel += OnChartMouseWheel;
        _chart.MouseDoubleClick += (_, _) => RenderChart(_lastPoints);
    }

    private void LoadExcel()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Загрузить данные из Excel",
            Filter = "Книги Excel (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|Все файлы (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        RunDataLoad(() => ExcelDataLoader.LoadFile(dialog.FileName));
    }

    private void LoadCsv()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Загрузить данные из CSV",
            Filter = "CSV-файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        RunDataLoad(() => CsvDataLoader.LoadFile(dialog.FileName));
    }

    private void LoadGoogleSheet()
    {
        using var dialog = new GoogleSheetsForm();
        if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result is not null)
        {
            LoadPoints(dialog.Result.Points, dialog.Result.Source, calculate: true);
        }
    }

    private void RunDataLoad(Func<DataLoadResult> loader)
    {
        UseWaitCursor = true;
        try
        {
            DataLoadResult result = loader();
            LoadPoints(result.Points, result.Source, calculate: true);
        }
        catch (DataLoadException ex)
        {
            ShowError("Не удалось загрузить данные", ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Не удалось загрузить данные", ex.Message);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void GenerateData()
    {
        using var dialog = new GenerateDataForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        LoadPoints(dialog.GeneratedPoints, "Сгенерированные данные", calculate: true);
    }

    private void LoadSampleData(string status)
    {
        Point2D[] sample =
        {
            new(-3.0, 22.3),
            new(-2.0, 10.8),
            new(-1.0, 4.1),
            new(0.0, 0.9),
            new(1.0, 2.2),
            new(2.0, 6.8),
            new(3.0, 16.3)
        };

        LoadPoints(sample, "Пример данных", calculate: true);
        SetStatus(status);
    }

    private void LoadPoints(IReadOnlyList<Point2D> points, string source, bool calculate)
    {
        _loadingData = true;
        try
        {
            _grid.Rows.Clear();
            foreach (Point2D point in points)
            {
                _grid.Rows.Add(
                    FormatCellValue(point.X),
                    FormatCellValue(point.Y));
            }
        }
        finally
        {
            _loadingData = false;
        }

        _lastPoints = points.ToList();
        _linearResult = null;
        _quadraticResult = null;
        _quadraticFailure = string.Empty;
        _resultsDirty = false;
        _errors.Clear();

        UpdateCounts();
        ResetResultCards();

        if (calculate)
        {
            Calculate();
            if (!_resultsDirty)
                SetStatus($"Загружено: {source}. {PointCountText(points.Count)}.");
        }
        else
        {
            RenderChart(_lastPoints);
            SetStatus($"Загружено: {source}. {PointCountText(points.Count)}.");
        }
    }

    private void AddPoint()
    {
        int newIndex = _grid.Rows.Add();
        if (newIndex < 0)
            return;

        _grid.CurrentCell = _grid.Rows[newIndex].Cells[0];
        _grid.BeginEdit(true);
        UpdateCounts();
    }

    private void DeleteSelectedPoints()
    {
        if (_grid.IsCurrentCellInEditMode)
            return;

        var rows = _grid.SelectedRows
            .Cast<DataGridViewRow>()
            .Where(row => !row.IsNewRow)
            .OrderByDescending(row => row.Index)
            .ToList();

        if (rows.Count == 0)
        {
            SetStatus("Не выбрано ни одной строки для удаления.", error: true);
            return;
        }

        foreach (DataGridViewRow row in rows)
            _grid.Rows.Remove(row);

        UpdateCounts();
        MarkResultsDirty();
    }

    private void ClearAll()
    {
        if (_grid.Rows.Cast<DataGridViewRow>().Any(row => !row.IsNewRow) || _linearResult is not null)
        {
            DialogResult answer = MessageBox.Show(
                this,
                "Очистить таблицу исходных данных и результаты расчёта?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
                return;
        }

        _loadingData = true;
        try
        {
            _grid.Rows.Clear();
        }
        finally
        {
            _loadingData = false;
        }

        _errors.Clear();
        _lastPoints.Clear();
        _linearResult = null;
        _quadraticResult = null;
        _quadraticFailure = string.Empty;
        _resultsDirty = false;

        UpdateCounts();
        ResetResultCards();
        RenderChart(Array.Empty<Point2D>());
        SetStatus("Таблица и результаты очищены.");
    }

    private void Calculate()
    {
        _errors.Clear();
        GridReadResult read = GridInputReader.Read(_grid);

        if (!read.IsValid)
        {
            _lastPoints = read.Points.ToList();
            _linearResult = null;
            _quadraticResult = null;
            _quadraticFailure = string.Empty;
            ResetResultCards();
            RenderChart(_lastPoints);
            ShowValidationIssues(read.Issues);
            return;
        }

        IReadOnlyList<Point2D> points = read.Points;
        _lastPoints = points.ToList();

        ApproximationResult linear;
        try
        {
            linear = LeastSquaresSolver.Fit(points, 1);
        }
        catch (Exception ex) when (ex is LeastSquaresException or ArgumentException)
        {
            _linearResult = null;
            _quadraticResult = null;
            ResetResultCards();
            RenderChart(points);
            ShowError("Не удалось построить линейную модель", ex.Message);
            return;
        }

        ApproximationResult? quadratic = null;
        _quadraticFailure = string.Empty;

        if (points.Count >= 3)
        {
            try
            {
                quadratic = LeastSquaresSolver.Fit(points, 2);
            }
            catch (LeastSquaresException ex)
            {
                _quadraticFailure = ex.Message;
            }
            catch (Exception ex)
            {
                _quadraticFailure = ex.Message;
            }
        }

        _linearResult = linear;
        _quadraticResult = quadratic;
        _resultsDirty = false;

        UpdateResultCards(points);
        RenderChart(points);

        double minX = points.Min(point => point.X);
        double maxX = points.Max(point => point.X);
        string r2Linear = FormatR2(linear.RSquared);
        string status = $"Рассчитано: {PointCountText(points.Count)}, x ∈ [{FormatNumber(minX)}; {FormatNumber(maxX)}]. " +
                        $"R² (n = 1) = {r2Linear}";
        if (quadratic is not null)
            status += $", R² (n = 2) = {FormatR2(quadratic.RSquared)}";

        SetStatus(status);

        if (!string.IsNullOrEmpty(_quadraticFailure))
        {
            MessageBox.Show(
                this,
                "Квадратичная модель не построена:\n" + _quadraticFailure,
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void UpdateResultCards(IReadOnlyList<Point2D> points)
    {
        if (_linearResult is null)
        {
            _lblLinearEquation.Text = "y = —";
            _lblLinearCoefficients.Text = "a₀ = —\r\na₁ = —";
            _lblLinearStats.Text = "SSE = —   R² = —";
            _lblLinearNote.Visible = false;
        }
        else
        {
            _lblLinearEquation.Text = _linearResult.ToEquationString();
            _lblLinearCoefficients.Text = _linearResult.ToCoefficientString();
            _lblLinearStats.Text = FormatStats(_linearResult);
            _lblLinearNote.Visible = false;
        }

        if (_quadraticResult is null)
        {
            _lblQuadraticEquation.Text = "y = —";
            _lblQuadraticCoefficients.Text = "a₀ = —\r\na₁ = —\r\na₂ = —";
            _lblQuadraticStats.Text = "SSE = —   R² = —";

            string note = points.Count < 3
                ? "Для квадратичной модели требуется минимум 3 точки."
                : _quadraticFailure;
            _lblQuadraticNote.Text = note;
            _lblQuadraticNote.Visible = note.Length > 0;
        }
        else
        {
            _lblQuadraticEquation.Text = _quadraticResult.ToEquationString();
            _lblQuadraticCoefficients.Text = _quadraticResult.ToCoefficientString();
            _lblQuadraticStats.Text = FormatStats(_quadraticResult);
            _lblQuadraticNote.Visible = false;
        }

        double minX = points.Min(point => point.X);
        double maxX = points.Max(point => point.X);
        _lblResultsSummary.Text =
            $"{PointCountText(points.Count)} · x ∈ [{FormatNumber(minX)}; {FormatNumber(maxX)}]";
        _lblResultsSummary.ForeColor = MutedColor;
    }

    private void ResetResultCards()
    {
        _lblLinearEquation.Text = "y = —";
        _lblLinearCoefficients.Text = "a₀ = —\r\na₁ = —";
        _lblLinearStats.Text = "SSE = —   R² = —";
        _lblLinearNote.Visible = false;

        _lblQuadraticEquation.Text = "y = —";
        _lblQuadraticCoefficients.Text = "a₀ = —\r\na₁ = —\r\na₂ = —";
        _lblQuadraticStats.Text = "SSE = —   R² = —";
        _lblQuadraticNote.Text = "Нажмите «Рассчитать» (F5).";
        _lblQuadraticNote.Visible = true;

        _lblResultsSummary.Text = "Нажмите «Рассчитать»";
        _lblResultsSummary.ForeColor = MutedColor;
    }

    private void MarkResultsDirty()
    {
        _resultsDirty = true;
        _lblResultsSummary.Text = "Данные изменены — нажмите F5";
        _lblResultsSummary.ForeColor = Color.FromArgb(180, 83, 9);
        SetStatus("Данные изменены. Для обновления результатов нажмите F5.");
    }

    private void RenderChart(IReadOnlyList<Point2D> points)
    {
        var area = _chart.ChartAreas[0];
        _seriesPoints.Points.Clear();
        _seriesLinear.Points.Clear();
        _seriesQuadratic.Points.Clear();
        _seriesPoints.Enabled = false;
        _seriesLinear.Enabled = false;
        _seriesQuadratic.Enabled = false;
        _chartHasData = false;

        var finitePoints = points
            .Where(point => double.IsFinite(point.X) && double.IsFinite(point.Y))
            .OrderBy(point => point.X)
            .ToList();

        if (finitePoints.Count == 0)
        {
            _chart.Titles[0].Text = "Нет данных — добавьте или загрузите точки";
            area.AxisX.Minimum = -1;
            area.AxisX.Maximum = 1;
            area.AxisY.Minimum = -1;
            area.AxisY.Maximum = 1;
            _chart.Invalidate();
            return;
        }

        _chart.Titles[0].Text = "Опытные точки и аппроксимирующие кривые";
        _seriesPoints.Enabled = true;

        double xMin = finitePoints[0].X;
        double xMax = finitePoints[^1].X;
        double yMin = finitePoints.Min(point => point.Y);
        double yMax = finitePoints.Max(point => point.Y);

        foreach (Point2D point in finitePoints)
        {
            int index = _seriesPoints.Points.AddXY(point.X, point.Y);
            DataPoint chartPoint = _seriesPoints.Points[index];
            chartPoint.ToolTip = $"x = {FormatNumber(point.X)}\ny = {FormatNumber(point.Y)}";
        }

        AddCurve(_seriesLinear, _linearResult, xMin, xMax, ref yMin, ref yMax);
        AddCurve(_seriesQuadratic, _quadraticResult, xMin, xMax, ref yMin, ref yMax);

        double xSpan = xMax - xMin;
        double xPadding = xSpan > 1e-12 ? xSpan * 0.06 : Math.Max(1.0, Math.Abs(xMin) * 0.1);
        double ySpan = yMax - yMin;
        double yPadding = ySpan > 1e-12 ? ySpan * 0.10 : Math.Max(1.0, Math.Abs(yMax) * 0.1);

        double axisXMin = xMin - xPadding;
        double axisXMax = xMax + xPadding;
        double axisYMin = yMin - yPadding;
        double axisYMax = yMax + yPadding;

        if (!double.IsFinite(axisXMin) || !double.IsFinite(axisXMax) ||
            !double.IsFinite(axisYMin) || !double.IsFinite(axisYMax) ||
            axisXMin >= axisXMax || axisYMin >= axisYMax)
        {
            axisXMin = xMin - 1;
            axisXMax = xMax + 1;
            axisYMin = yMin - 1;
            axisYMax = yMax + 1;
        }

        TryResetZoom(area.AxisX);
        TryResetZoom(area.AxisY);

        area.AxisX.Minimum = axisXMin;
        area.AxisX.Maximum = axisXMax;
        area.AxisY.Minimum = axisYMin;
        area.AxisY.Maximum = axisYMax;
        _chartHasData = true;
        _chart.Invalidate();
    }

    private static void AddCurve(
        Series series,
        ApproximationResult? result,
        double xMin,
        double xMax,
        ref double yMin,
        ref double yMax)
    {
        series.Points.Clear();
        if (result is null)
        {
            series.Enabled = false;
            return;
        }

        series.Enabled = true;
        const int sampleCount = 300;
        double span = xMax - xMin;
        if (span < 1e-12)
            span = 1.0;

        for (int i = 0; i <= sampleCount; i++)
        {
            double x = xMin + span * i / sampleCount;
            double y = result.Evaluate(x);
            if (!double.IsFinite(y))
                continue;

            series.Points.AddXY(x, y);
            yMin = Math.Min(yMin, y);
            yMax = Math.Max(yMax, y);
        }
    }

    private static void TryResetZoom(Axis axis)
    {
        try
        {
            if (axis.ScaleView.IsZoomed)
                axis.ScaleView.ZoomReset();
        }
        catch (InvalidOperationException)
        {
        }
    }

    private void OnChartMouseWheel(object? sender, MouseEventArgs e)
    {
        if (!_chartHasData)
            return;

        ChartArea area = _chart.ChartAreas[0];
        double factor = e.Delta > 0 ? 0.85 : 1.0 / 0.85;

        double xRange = area.AxisX.Maximum - area.AxisX.Minimum;
        double yRange = area.AxisY.Maximum - area.AxisY.Minimum;
        if (!double.IsFinite(xRange) || !double.IsFinite(yRange) || xRange <= 0 || yRange <= 0)
            return;

        double newXRange = xRange * factor;
        double newYRange = yRange * factor;

        if (newXRange < 1e-9 || newYRange < 1e-9)
            return;

        double xCenter = (area.AxisX.Minimum + area.AxisX.Maximum) / 2.0;
        double yCenter = (area.AxisY.Minimum + area.AxisY.Maximum) / 2.0;

        area.AxisX.Minimum = xCenter - newXRange / 2.0;
        area.AxisX.Maximum = xCenter + newXRange / 2.0;
        area.AxisY.Minimum = yCenter - newYRange / 2.0;
        area.AxisY.Maximum = yCenter + newYRange / 2.0;
        _chart.Invalidate();
    }

    private void ShowValidationIssues(IReadOnlyList<GridInputIssue> issues)
    {
        var lines = issues
            .Select(issue => issue.Message)
            .Distinct()
            .Take(8)
            .ToList();

        var message = new StringBuilder("Проверьте исходные данные:");
        foreach (string line in lines)
            message.AppendLine().Append("• ").Append(line);
        if (issues.Count > lines.Count)
            message.AppendLine().Append($"• … ещё {issues.Count - lines.Count}");

        GridInputIssue? first = issues.FirstOrDefault(issue => !issue.IsGridLevel);
        if (first is not null &&
            first.RowIndex >= 0 && first.RowIndex < _grid.Rows.Count &&
            first.ColumnIndex >= 0 && first.ColumnIndex < _grid.Columns.Count)
        {
            _errors.SetError(_grid, "Проверьте выделенные ячейки.");
            _grid.CurrentCell = _grid.Rows[first.RowIndex].Cells[first.ColumnIndex];
            _grid.Focus();
        }
        else
        {
            _errors.SetError(_grid, lines.FirstOrDefault() ?? "Проверьте данные.");
        }

        _lblResultsSummary.Text = "Исправьте ошибки ввода";
        _lblResultsSummary.ForeColor = ErrorColor;
        SetStatus("Расчёт не выполнен: найдены ошибки во входных данных.", error: true);

        MessageBox.Show(
            this,
            message.ToString(),
            "Некорректные данные",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void ShowError(string title, string message)
    {
        SetStatus(title + ": " + message, error: true);
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void OnGridDataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        SetStatus($"Ошибка в строке {e.RowIndex + 1}: некорректное значение.", error: true);
    }

    private void OnGridKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && !_grid.IsCurrentCellInEditMode)
        {
            DeleteSelectedPoints();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Insert && e.Control)
        {
            AddPoint();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void UpdateCounts()
    {
        int count = 0;
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.IsNewRow)
                continue;

            string x = Convert.ToString(row.Cells[0].Value)?.Trim() ?? string.Empty;
            string y = Convert.ToString(row.Cells[1].Value)?.Trim() ?? string.Empty;
            if (x.Length > 0 || y.Length > 0)
                count++;
        }

        _lblGridCount.Text = PointCountText(count);
        _pointsStatusLabel.Text = $"Точек: {count}";
    }

    private void ExportReport()
    {
        if (_resultsDirty)
        {
            SetStatus("Сначала пересчитайте результаты (F5), затем сохраните отчёт.", error: true);
            MessageBox.Show(
                this,
                "Данные были изменены после последнего расчёта. Нажмите «Рассчитать» (F5), чтобы обновить результаты.",
                "Нужен пересчёт",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_linearResult is null || _lastPoints.Count == 0)
        {
            MessageBox.Show(
                this,
                "Нет результатов для сохранения. Сначала рассчитайте аппроксимацию.",
                "Отчёт",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить результаты",
            Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*",
            FileName = "lab7_least_squares.txt",
            OverwritePrompt = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var report = new StringBuilder();
            report.AppendLine("ЛАБОРАТОРНАЯ РАБОТА №7 — МЕТОД НАИМЕНЬШИХ КВАДРАТОВ");
            report.AppendLine("Дата: " + DateTime.Now.ToString("g", CultureInfo.CurrentCulture));
            report.AppendLine();
            report.AppendLine($"Исходные точки ({_lastPoints.Count}):");
            report.AppendLine("      x                 y");
            foreach (Point2D point in _lastPoints)
                report.AppendLine($"{FormatNumber(point.X),16}  {FormatNumber(point.Y),16}");

            AppendModelReport(report, _linearResult);
            AppendModelReport(report, _quadraticResult);
            report.AppendLine();
            report.AppendLine("Нормальные уравнения решены методом Гаусса с выбором ведущего элемента.");

            File.WriteAllText(dialog.FileName, report.ToString(), new UTF8Encoding(true));
            SetStatus("Отчёт сохранён: " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Не удалось сохранить отчёт", ex.Message);
        }
    }

    private static void AppendModelReport(StringBuilder report, ApproximationResult? result)
    {
        if (result is null)
            return;

        report.AppendLine();
        report.AppendLine($"Модель степени n = {result.Degree}:");
        for (int i = 0; i < result.Coefficients.Count; i++)
            report.AppendLine($"  a{i} = {FormatNumber(result.Coefficients[i])}");
        report.AppendLine("  " + result.ToEquationString());
        report.AppendLine($"  SSE  = {FormatNumber(result.Sse)}");
        report.AppendLine($"  RMSE = {FormatNumber(result.Rmse)}");
        report.AppendLine($"  R²   = {FormatR2(result.RSquared)}");
    }

    private void ShowMethodInfo()
    {
        MessageBox.Show(
            this,
            "Метод наименьших квадратов подбирает коэффициенты многочлена\r\n" +
            "f(x) = a0 + a1·x + a2·x² так, чтобы минимизировать\r\n" +
            "S = Σ(yi − f(xi))².\r\n\r\n" +
            "Из условия ∂S/∂ak = 0 получается система нормальных уравнений:\r\n" +
            "Σxi^(k+j)·aj = Σyi·xi^k,  k, j = 0…n.\r\n\r\n" +
            "Система решается методом Гаусса с выбором главного элемента.\r\n" +
            "Дополнительно вычисляются SSE, RMSE и R².\r\n\r\n" +
            "Для n = 1 нужно не менее 2 точек, для n = 2 — не менее 3\r\n" +
            "точек с различными значениями x.",
            "Методика расчёта",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            this,
            "Лабораторная работа №7\r\n" +
            "«Метод наименьших квадратов»\r\n\r\n" +
            "C# / .NET 8 / Windows Forms\r\n" +
            "График: WinForms DataVisualization\r\n" +
            "Excel: ClosedXML\r\n\r\n" +
            "Аппроксимация полиномами n = 1 и n = 2,\r\n" +
            "загрузка Excel / CSV / Google Таблицы,\r\n" +
            "генерация данных по формуле.",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private static string FormatCellValue(double value)
        => value.ToString("G15", CultureInfo.CurrentCulture);

    private static string FormatNumber(double value)
    {
        if (!double.IsFinite(value))
            return "—";

        double abs = Math.Abs(value);
        string format = abs != 0 && (abs < 1e-4 || abs >= 1e7) ? "0.######E+0" : "0.######";
        return value.ToString(format, CultureInfo.CurrentCulture);
    }

    private static string FormatR2(double? value)
        => value.HasValue ? FormatNumber(value.Value) : "не определён";

    private static string FormatStats(ApproximationResult result)
        => $"SSE = {FormatNumber(result.Sse)}\r\nR² = {FormatR2(result.RSquared)}   RMSE = {FormatNumber(result.Rmse)}";

    private static string PointCountText(int count)
    {
        int mod100 = Math.Abs(count) % 100;
        int mod10 = Math.Abs(count) % 10;
        string word = mod100 is >= 11 and <= 14
            ? "точек"
            : mod10 switch
            {
                1 => "точка",
                2 or 3 or 4 => "точки",
                _ => "точек"
            };

        return $"{count} {word}";
    }

    private void SetStatus(string text, bool error = false)
    {
        _statusLabel.Text = text;
        _statusLabel.ForeColor = error ? ErrorColor : Color.FromArgb(55, 65, 81);
    }
}

using System.Globalization;
using System.Text;

namespace Lab7.Models;

public sealed class ApproximationResult
{
    public ApproximationResult(
        int degree,
        IReadOnlyList<double> coefficients,
        double sse,
        double? rSquared,
        int pointCount)
    {
        if (coefficients.Count != degree + 1)
            throw new ArgumentException("Число коэффициентов не совпадает со степенью многочлена.", nameof(coefficients));

        Degree = degree;
        Coefficients = coefficients;
        Sse = sse;
        RSquared = rSquared;
        PointCount = pointCount;
    }

    public int Degree { get; }

    public IReadOnlyList<double> Coefficients { get; }

    public double Sse { get; }

    public double? RSquared { get; }

    public int PointCount { get; }

    public double Rmse => PointCount > 0 ? Math.Sqrt(Sse / PointCount) : double.NaN;

    public double LeadingCoefficient => Coefficients[^1];

    public double Evaluate(double x)
    {
        double value = 0;
        for (int i = Coefficients.Count - 1; i >= 0; i--)
            value = value * x + Coefficients[i];

        return value;
    }

    public double Residual(Point2D point) => point.Y - Evaluate(point.X);

    public string ToEquationString()
    {
        var sb = new StringBuilder("y = ");
        for (int i = 0; i < Coefficients.Count; i++)
        {
            double coefficient = Coefficients[i];
            bool isZero = Math.Abs(coefficient) < 1e-12;
            if (isZero && i > 0)
                continue;

            bool negative = coefficient < 0;
            if (i == 0)
            {
                if (negative) sb.Append("− ");
                sb.Append(FormatNumber(Math.Abs(coefficient)));
            }
            else
            {
                sb.Append(negative ? " − " : " + ");
                sb.Append(FormatNumber(Math.Abs(coefficient)));
                sb.Append(i == 1 ? "·x" : i == 2 ? "·x²" : $"·x^{i}");
            }
        }

        if (sb.ToString() == "y = ")
            sb.Append('0');

        return sb.ToString();
    }

    public string ToCoefficientString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < Coefficients.Count; i++)
        {
            if (i > 0) sb.AppendLine();
            sb.Append('a');
            sb.Append(Subscript(i));
            sb.Append(" = ");
            sb.Append(FormatNumber(Coefficients[i]));
        }

        return sb.ToString();
    }

    public static string FormatNumber(double value)
    {
        if (!double.IsFinite(value))
            return "—";

        double abs = Math.Abs(value);
        string format = abs != 0 && (abs < 1e-4 || abs >= 1e7) ? "0.######E+0" : "0.######";
        return value.ToString(format, CultureInfo.CurrentCulture);
    }

    private static char Subscript(int value) => value switch
    {
        0 => '₀',
        1 => '₁',
        2 => '₂',
        3 => '₃',
        4 => '₄',
        5 => '₅',
        6 => '₆',
        7 => '₇',
        8 => '₈',
        9 => '₉',
        _ => 'ₙ'
    };
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lab7.Services;

public sealed class FunctionEvaluationException : Exception
{
    public double X { get; }

    public FunctionEvaluationException(string message, double x) : base(message)
    {
        X = x;
    }
}

public sealed class FunctionExpression
{
    private readonly ExprNode _root;

    public string Source { get; }

    private FunctionExpression(ExprNode root, string source)
    {
        _root = root;
        Source = source;
    }

    public static FunctionExpression Parse(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            throw new FormatException("Строка функции пуста.");

        return new FunctionExpression(new Parser(source).Parse(), source.Trim());
    }

    public double Evaluate(double x)
    {
        double value;
        try
        {
            value = _root.Eval(x);
        }
        catch (FunctionEvaluationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FunctionEvaluationException(ex.Message, x);
        }

        if (!double.IsFinite(value))
            throw new FunctionEvaluationException("получено NaN или бесконечность", x);

        return value;
    }

    private enum TokenType
    {
        Number,
        Identifier,
        Operator,
        LeftParen,
        RightParen,
        Comma,
        End
    }

    private readonly record struct Token(TokenType Type, string Text, double Number)
    {
        public override string ToString() => Type == TokenType.Number
            ? Number.ToString(CultureInfo.InvariantCulture)
            : Text;
    }

    private static readonly HashSet<string> Functions = new(StringComparer.Ordinal)
    {
        "sin", "cos", "tan", "ctg", "asin", "acos", "atan",
        "sinh", "cosh", "tanh", "exp", "ln", "log", "log10", "lg",
        "sqrt", "abs", "sign", "floor", "ceil", "round",
        "pow", "min", "max"
    };

    private static readonly HashSet<string> Constants = new(StringComparer.Ordinal)
    {
        "pi", "e", "tau"
    };

    private static int ExpectedArgumentCount(string name) => name switch
    {
        "pow" or "log" or "min" or "max" => 2,
        _ => 1
    };

    private static bool NextNonWhitespaceIsLeftParenthesis(string input, int index)
    {
        while (index < input.Length && char.IsWhiteSpace(input[index]))
            index++;

        return index < input.Length && input[index] == '(';
    }

    private static readonly Dictionary<char, string> CyrillicMap = new()
    {
        ['х'] = "x", ['е'] = "e", ['о'] = "o", ['р'] = "p", ['с'] = "c",
        ['у'] = "y", ['а'] = "a", ['і'] = "i", ['н'] = "h", ['к'] = "k",
        ['м'] = "m", ['т'] = "t", ['в'] = "b", ['π'] = "pi"
    };

    private static List<Token> Tokenize(string input)
    {
        var tokens = new List<Token>();
        var parenthesisContexts = new Stack<bool>();
        bool pendingMultiArgumentCall = false;
        int i = 0;

        while (i < input.Length)
        {
            char c = input[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            bool commaIsDecimalSeparator =
                c == ',' &&
                (parenthesisContexts.Count == 0 || !parenthesisContexts.Peek());
            bool startsWithDecimalSeparator =
                commaIsDecimalSeparator && i + 1 < input.Length && char.IsDigit(input[i + 1]);

            if (char.IsDigit(c) || c == '.' || startsWithDecimalSeparator)
            {
                pendingMultiArgumentCall = false;
                int start = i;
                bool hasSeparator = false;

                while (i < input.Length &&
                       (char.IsDigit(input[i]) ||
                        (!hasSeparator && input[i] == '.') ||
                        (!hasSeparator && input[i] == ',' &&
                         (parenthesisContexts.Count == 0 || !parenthesisContexts.Peek()))))
                {
                    if (input[i] == '.' || input[i] == ',')
                        hasSeparator = true;
                    i++;
                }

                if (i < input.Length && (input[i] == 'e' || input[i] == 'E'))
                {
                    int expStart = i;
                    i++;
                    if (i < input.Length && (input[i] == '+' || input[i] == '-'))
                        i++;

                    if (i < input.Length && char.IsDigit(input[i]))
                    {
                        while (i < input.Length && char.IsDigit(input[i]))
                            i++;
                    }
                    else
                    {
                        i = expStart;
                    }
                }

                string numberText = input.Substring(start, i - start).Replace(',', '.');
                if (!double.TryParse(numberText, NumberStyles.Float,
                        CultureInfo.InvariantCulture, out double number))
                {
                    throw new FormatException($"Неверное число «{numberText}».");
                }

                tokens.Add(new Token(TokenType.Number, numberText, number));
                continue;
            }

            if (char.IsLetter(c) || c == 'π')
            {
                int start = i;
                while (i < input.Length &&
                       (char.IsLetterOrDigit(input[i]) || input[i] == '_' || input[i] == 'π'))
                {
                    i++;
                }

                string raw = input.Substring(start, i - start);
                var name = new StringBuilder();
                foreach (char ch in raw)
                    name.Append(CyrillicMap.TryGetValue(ch, out string? mapped) ? mapped : ch.ToString());

                string normalizedName = name.ToString().ToLowerInvariant();
                tokens.Add(new Token(TokenType.Identifier, normalizedName, 0));
                pendingMultiArgumentCall =
                    Functions.Contains(normalizedName) &&
                    ExpectedArgumentCount(normalizedName) > 1 &&
                    NextNonWhitespaceIsLeftParenthesis(input, i);
                continue;
            }

            switch (c)
            {
                case '+':
                case '-':
                case '*':
                case '/':
                case '^':
                    pendingMultiArgumentCall = false;
                    tokens.Add(new Token(TokenType.Operator, c.ToString(), 0));
                    i++;
                    break;
                case '(':
                    parenthesisContexts.Push(pendingMultiArgumentCall);
                    pendingMultiArgumentCall = false;
                    tokens.Add(new Token(TokenType.LeftParen, "(", 0));
                    i++;
                    break;
                case ')':
                    pendingMultiArgumentCall = false;
                    if (parenthesisContexts.Count > 0)
                        parenthesisContexts.Pop();
                    tokens.Add(new Token(TokenType.RightParen, ")", 0));
                    i++;
                    break;
                case ',':
                case ';':
                    pendingMultiArgumentCall = false;
                    tokens.Add(new Token(TokenType.Comma, ",", 0));
                    i++;
                    break;
                default:
                    throw new FormatException($"Недопустимый символ «{c}» в функции.");
            }
        }

        InsertImplicitMultiplication(tokens);
        tokens.Add(new Token(TokenType.End, "", 0));
        return tokens;
    }

    private static void InsertImplicitMultiplication(List<Token> tokens)
    {
        for (int i = 0; i < tokens.Count - 1; i++)
        {
            Token left = tokens[i];
            Token right = tokens[i + 1];

            bool leftEndsValue = left.Type is TokenType.Number or TokenType.Identifier or TokenType.RightParen;
            bool rightStartsValue = right.Type is TokenType.Number or TokenType.Identifier or TokenType.LeftParen;

            if (!leftEndsValue || !rightStartsValue)
                continue;

            if (right.Type == TokenType.LeftParen &&
                left.Type == TokenType.Identifier &&
                Functions.Contains(left.Text))
            {
                continue;
            }

            tokens.Insert(i + 1, new Token(TokenType.Operator, "*", 0));
            i++;
        }
    }

    private sealed class Parser
    {
        private readonly List<Token> _tokens;
        private int _pos;

        public Parser(string source)
        {
            _tokens = Tokenize(source);
        }

        private Token Current => _tokens[_pos];

        private void Next() => _pos++;

        public ExprNode Parse()
        {
            ExprNode node = ParseExpression();
            if (Current.Type != TokenType.End)
                throw new FormatException($"Неожиданный символ «{Current.Text}» в конце выражения.");
            return node;
        }

        private ExprNode ParseExpression()
        {
            ExprNode left = ParseTerm();
            while (Current.Type == TokenType.Operator && (Current.Text == "+" || Current.Text == "-"))
            {
                string op = Current.Text;
                Next();
                left = new BinaryNode(op, left, ParseTerm());
            }
            return left;
        }

        private ExprNode ParseTerm()
        {
            ExprNode left = ParseUnary();
            while (Current.Type == TokenType.Operator && (Current.Text == "*" || Current.Text == "/"))
            {
                string op = Current.Text;
                Next();
                left = new BinaryNode(op, left, ParseUnary());
            }
            return left;
        }

        private ExprNode ParseUnary()
        {
            if (Current.Type == TokenType.Operator && (Current.Text == "+" || Current.Text == "-"))
            {
                string op = Current.Text;
                Next();
                return new UnaryNode(op, ParseUnary());
            }
            return ParsePower();
        }

        private ExprNode ParsePower()
        {
            ExprNode left = ParsePrimary();
            if (Current.Type == TokenType.Operator && Current.Text == "^")
            {
                Next();
                return new BinaryNode("^", left, ParseUnary());
            }
            return left;
        }

        private ExprNode ParsePrimary()
        {
            Token token = Current;

            if (token.Type == TokenType.Number)
            {
                Next();
                return new ConstantNode(token.Number);
            }

            if (token.Type == TokenType.Identifier)
            {
                Next();

                if (Current.Type == TokenType.LeftParen)
                {
                    if (!Functions.Contains(token.Text))
                        throw new FormatException($"Неизвестная функция «{token.Text}».");

                    Next();
                    var args = new List<ExprNode>();

                    if (Current.Type != TokenType.RightParen)
                    {
                        args.Add(ParseExpression());
                        while (Current.Type == TokenType.Comma)
                        {
                            Next();
                            args.Add(ParseExpression());
                        }
                    }

                    if (Current.Type != TokenType.RightParen)
                        throw new FormatException("Пропущена закрывающая скобка «)».");
                    Next();

                    int expected = ExpectedArgumentCount(token.Text);
                    if (args.Count != expected)
                    {
                        throw new FormatException(
                            $"Функция «{token.Text}» ожидает {expected} аргумент(а), получено {args.Count}.");
                    }

                    return new FunctionNode(token.Text, args);
                }

                if (token.Text == "x") return new VariableNode();
                if (token.Text == "pi") return new ConstantNode(Math.PI);
                if (token.Text == "e") return new ConstantNode(Math.E);
                if (token.Text == "tau") return new ConstantNode(2 * Math.PI);

                throw new FormatException($"Неизвестная константа «{token.Text}». Возможны: pi, e, tau.");
            }

            if (token.Type == TokenType.LeftParen)
            {
                Next();
                ExprNode node = ParseExpression();
                if (Current.Type != TokenType.RightParen)
                    throw new FormatException("Пропущена закрывающая скобка «)».");
                Next();
                return node;
            }

            if (token.Type == TokenType.End)
                throw new FormatException("Функция оборвалась: ожидается число, x, функция или скобка.");

            throw new FormatException($"Неожиданный символ «{token.Text}».");
        }

    }

    private abstract class ExprNode
    {
        public abstract double Eval(double x);
    }

    private sealed class ConstantNode : ExprNode
    {
        private readonly double _value;
        public ConstantNode(double value) => _value = value;
        public override double Eval(double x) => _value;
    }

    private sealed class VariableNode : ExprNode
    {
        public override double Eval(double x) => x;
    }

    private sealed class UnaryNode : ExprNode
    {
        private readonly string _op;
        private readonly ExprNode _operand;
        public UnaryNode(string op, ExprNode operand) { _op = op; _operand = operand; }

        public override double Eval(double x)
        {
            double v = _operand.Eval(x);
            return _op == "-" ? -v : v;
        }
    }

    private sealed class BinaryNode : ExprNode
    {
        private readonly string _op;
        private readonly ExprNode _left;
        private readonly ExprNode _right;
        public BinaryNode(string op, ExprNode left, ExprNode right)
        {
            _op = op; _left = left; _right = right;
        }

        public override double Eval(double x)
        {
            double l = _left.Eval(x);
            double r = _right.Eval(x);

            switch (_op)
            {
                case "+": return l + r;
                case "-": return l - r;
                case "*": return l * r;
                case "/":
                    if (r == 0.0)
                        throw new DivideByZeroException("деление на нуль");
                    return l / r;
                case "^":
                    double p = Math.Pow(l, r);
                    if (!double.IsFinite(p))
                        throw new ArithmeticException("результат возведения в степень не определён");
                    return p;
                default: throw new InvalidOperationException("Неизвестная операция «" + _op + "».");
            }
        }
    }

    private sealed class FunctionNode : ExprNode
    {
        private readonly string _name;
        private readonly IReadOnlyList<ExprNode> _args;
        public FunctionNode(string name, IReadOnlyList<ExprNode> args) { _name = name; _args = args; }

        public override double Eval(double x)
        {
            var a = new double[_args.Count];
            for (int i = 0; i < a.Length; i++)
                a[i] = _args[i].Eval(x);

            double v = _name switch
            {
                "sin" => Math.Sin(a[0]),
                "cos" => Math.Cos(a[0]),
                "tan" => Math.Tan(a[0]),
                "ctg" => Ctg(a[0]),
                "asin" => Domain(a[0] >= -1 && a[0] <= 1, Math.Asin(a[0]), "asin(x): |x| ≤ 1"),
                "acos" => Domain(a[0] >= -1 && a[0] <= 1, Math.Acos(a[0]), "acos(x): |x| ≤ 1"),
                "atan" => Math.Atan(a[0]),
                "sinh" => Math.Sinh(a[0]),
                "cosh" => Math.Cosh(a[0]),
                "tanh" => Math.Tanh(a[0]),
                "exp" => Math.Exp(a[0]),
                "ln" => Domain(a[0] > 0, Math.Log(a[0]), "ln(x) определена при x > 0"),
                "log" => Domain(a[1] > 0 && a[0] > 0 && a[0] != 1,
                             Math.Log(a[1], a[0]), "log(base, x): x > 0, base > 0, base ≠ 1"),
                "log10" or "lg" => Math.Log10(a[0]),
                "sqrt" => Domain(a[0] >= 0, Math.Sqrt(a[0]), "sqrt(x) определен при x ≥ 0"),
                "abs" => Math.Abs(a[0]),
                "sign" => Math.Sign(a[0]),
                "floor" => Math.Floor(a[0]),
                "ceil" => Math.Ceiling(a[0]),
                "round" => Math.Round(a[0], MidpointRounding.AwayFromZero),
                "pow" => Math.Pow(a[0], a[1]),
                "min" => Math.Min(a[0], a[1]),
                "max" => Math.Max(a[0], a[1]),
                _ => throw new InvalidOperationException("Неизвестная функция «" + _name + "».")
            };

            if (!double.IsFinite(v))
                throw new ArithmeticException($"результат функции «{_name}» не определён");
            return v;
        }

        private static double Ctg(double x)
        {
            double t = Math.Tan(x);
            if (Math.Abs(t) < 1e-15)
                throw new ArithmeticException("ctg(x) не определена в этой точке");
            return 1.0 / t;
        }

        private static double Domain(bool condition, double value, string message)
        {
            if (!condition)
                throw new ArithmeticException(message);
            return value;
        }
    }
}

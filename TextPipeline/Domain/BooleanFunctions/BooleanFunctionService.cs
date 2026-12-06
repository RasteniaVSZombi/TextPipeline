using System.Numerics;

namespace WpEngine.BooleanFunctions;

/// <summary>Построение функции, таблицы истинности, ДНФ/КНФ и формулы в базисе.</summary>
public sealed class BooleanFunctionService
{
    private readonly BooleanFormulaParser _parser;

    public BooleanFunctionService(BooleanFormulaParser? parser = null) =>
        _parser = parser ?? new BooleanFormulaParser();

    public BooleanFunctionAnalysis AnalyzeNumber(
        int variableCount,
        BigInteger number,
        IEnumerable<string>? variableNames = null)
    {
        ValidateVariableCount(variableCount);
        int rowCount = 1 << variableCount;
        BigInteger exclusiveLimit = BigInteger.One << rowCount;
        if (number < BigInteger.Zero || number >= exclusiveLimit)
        {
            BigInteger maximum = exclusiveLimit - BigInteger.One;
            throw new ArgumentOutOfRangeException(nameof(number), number,
                $"Номер функции должен находиться в диапазоне от 0 до {maximum} " +
                $"(для n={variableCount}).");
        }

        var names = variableNames?.ToArray() ?? DefaultVariableNames(variableCount);
        ValidateNames(names, variableCount);
        var values = new bool[rowCount];
        for (int t = 0; t < rowCount; t++)
            values[t] = (number & (BigInteger.One << t)) != BigInteger.Zero;

        var function = new BooleanFunction(names, values);
        return BuildAnalysis(function, null, number);
    }

    public BooleanFunctionAnalysis AnalyzeFormula(string formula)
    {
        var parsed = _parser.Parse(formula);
        ValidateVariableCount(parsed.Variables.Count);

        // Канонический путь: расширенные операции разворачиваются в базис,
        // и вычисление выполняется только по базисным операциям ¬, ∧, ∨.
        var expandedExpression = BooleanBasisExpander.Expand(parsed.Expression);
        string expanded = BooleanExpressionFormatter.Format(expandedExpression);
        var expandedRpn = BooleanExpressionToRpn.Convert(expandedExpression);

        var values = new bool[1 << parsed.Variables.Count];
        for (int row = 0; row < values.Length; row++)
        {
            var assignment = AssignmentForRow(parsed.Variables, row);
            values[row] = BooleanRpnEvaluator.Evaluate(expandedRpn, assignment);
        }

        var function = new BooleanFunction(
            parsed.Variables,
            values,
            sourceFormula: formula,
            expandedFormula: expanded);
        return BuildAnalysis(function, parsed, null);
    }


    public static IReadOnlyDictionary<string, bool> AssignmentForRow(
        IReadOnlyList<string> variables,
        int row)
    {
        ArgumentNullException.ThrowIfNull(variables);
        int rowCount = 1 << variables.Count;
        if (row < 0 || row >= rowCount)
            throw new ArgumentOutOfRangeException(nameof(row));

        var assignment = new Dictionary<string, bool>(variables.Count, StringComparer.Ordinal);
        for (int i = 0; i < variables.Count; i++)
        {
            int bitPosition = variables.Count - i - 1;
            assignment.Add(variables[i], (row & (1 << bitPosition)) != 0);
        }
        return assignment;
    }

    private static BooleanFunctionAnalysis BuildAnalysis(
        BooleanFunction function,
        ParsedBooleanFormula? parsed,
        BigInteger? number)
    {
        var table = BooleanTruthTableBuilder.Build(function);
        var forms = BooleanNormalFormBuilder.Build(function);
        return new BooleanFunctionAnalysis(function, parsed, table, forms, number);
    }

    private static string[] DefaultVariableNames(int count) =>
        Enumerable.Range(1, count).Select(i => $"x{i}").ToArray();

    private static void ValidateVariableCount(int count)
    {
        if (count < 0 || count > BooleanFunction.MaxVariableCount)
            throw new ArgumentOutOfRangeException(nameof(count), count,
                $"Число переменных должно быть от 0 до {BooleanFunction.MaxVariableCount}. " +
                "Количество наборов растёт экспоненциально.");
    }

    private static void ValidateNames(IReadOnlyCollection<string> names, int count)
    {
        if (names.Count != count)
            throw new ArgumentException($"Ожидалось {count} имён переменных.", nameof(names));
        if (names.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Имена переменных не могут быть пустыми.", nameof(names));
        if (names.Distinct(StringComparer.Ordinal).Count() != count)
            throw new ArgumentException("Имена переменных должны быть уникальными.", nameof(names));
    }
}

/// <summary>Вычисляет ОПЗ на заданном наборе булевых переменных.</summary>
public static class BooleanRpnEvaluator
{
    public static bool Evaluate(
        IReadOnlyList<BooleanToken> rpn,
        IReadOnlyDictionary<string, bool> assignment)
    {
        ArgumentNullException.ThrowIfNull(rpn);
        ArgumentNullException.ThrowIfNull(assignment);
        var stack = new Stack<bool>();

        foreach (var token in rpn)
        {
            switch (token.Kind)
            {
                case BooleanTokenKind.Identifier:
                    if (!assignment.TryGetValue(token.Text, out bool value))
                        throw new ArgumentException(
                            $"Для переменной «{token.Text}» не задано значение.", nameof(assignment));
                    stack.Push(value);
                    break;
                case BooleanTokenKind.Constant:
                    stack.Push(token.ConstantValue == true);
                    break;
                case BooleanTokenKind.Not:
                    RequireOperands(stack, 1, token);
                    stack.Push(!stack.Pop());
                    break;
                default:
                    RequireOperands(stack, 2, token);
                    if (token.Kind is BooleanTokenKind.Xor
                        or BooleanTokenKind.Implies
                        or BooleanTokenKind.Equivalent)
                    {
                        throw new BooleanFormulaException(token.Position,
                            $"оператор «{token.Text}» должен быть развёрнут в базис ¬, ∧, ∨ " +
                            "и не должен попадать в вычисление.");
                    }
                    bool right = stack.Pop();
                    bool left = stack.Pop();
                    stack.Push(token.Kind switch
                    {
                        BooleanTokenKind.And => left && right,
                        BooleanTokenKind.Or => left || right,
                        _ => throw new BooleanFormulaException(token.Position,
                            $"неожиданная лексема «{token.Text}» в ОПЗ.")
                    });
                    break;

            }
        }

        if (stack.Count != 1)
            throw new BooleanFormulaException(1, "не удалось вычислить формулу: неверная ОПЗ.");
        return stack.Pop();
    }

    private static void RequireOperands(Stack<bool> stack, int count, BooleanToken token)
    {
        if (stack.Count < count)
            throw new BooleanFormulaException(token.Position,
                $"для оператора «{token.Text}» не хватает операндов.");
    }
}

public static class BooleanTruthTableBuilder
{
    public static BooleanTruthTable Build(BooleanFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        var rows = new BooleanTruthRow[function.RowCount];
        for (int row = 0; row < rows.Length; row++)
        {
            var assignment = BooleanFunctionService.AssignmentForRow(function.Variables, row);
            rows[row] = new BooleanTruthRow(row,
                new Dictionary<string, bool>(assignment, StringComparer.Ordinal),
                function.Values[row]);
        }
        return new BooleanTruthTable(function.Variables, rows);
    }
}

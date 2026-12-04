using System.Collections.ObjectModel;
using System.Numerics;

namespace WpEngine.BooleanFunctions;

/// <summary>Таблица значений одной булевой функции в порядке наборов от 0.</summary>
public sealed class BooleanFunction
{
    public const int MaxVariableCount = 16;

    public IReadOnlyList<string> Variables { get; }
    public IReadOnlyList<bool> Values { get; }
    public string? SourceFormula { get; }
    public string? ExpandedFormula { get; }
    public int RowCount => Values.Count;

    public BooleanFunction(
        IEnumerable<string> variables,
        IEnumerable<bool> values,
        string? sourceFormula = null,
        string? expandedFormula = null)
    {
        ArgumentNullException.ThrowIfNull(variables);
        ArgumentNullException.ThrowIfNull(values);

        var variableArray = variables.ToArray();
        if (variableArray.Length > MaxVariableCount)
            throw new ArgumentOutOfRangeException(nameof(variables),
                $"Поддерживается не более {MaxVariableCount} переменных: число наборов растёт как 2ⁿ.");
        if (variableArray.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Имена переменных не могут быть пустыми.", nameof(variables));
        if (variableArray.Distinct(StringComparer.Ordinal).Count() != variableArray.Length)
            throw new ArgumentException("Имена переменных должны быть уникальными.", nameof(variables));

        var valueArray = values.ToArray();
        int expectedCount = 1 << variableArray.Length;
        if (valueArray.Length != expectedCount)
            throw new ArgumentException(
                $"Для {variableArray.Length} переменных требуется {expectedCount} значений, получено {valueArray.Length}.",
                nameof(values));

        Variables = Array.AsReadOnly(variableArray);
        Values = Array.AsReadOnly(valueArray);
        SourceFormula = sourceFormula;
        ExpandedFormula = expandedFormula;
    }

    /// <summary>Возвращает значение функции для полного набора её переменных.</summary>
    public bool Evaluate(IReadOnlyDictionary<string, bool> assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        int row = 0;
        foreach (string variable in Variables)
        {
            if (!assignment.TryGetValue(variable, out bool value))
                throw new ArgumentException($"В наборе отсутствует переменная «{variable}».", nameof(assignment));
            row = (row << 1) | (value ? 1 : 0);
        }
        return Values[row];
    }
}

/// <summary>Функция, построенная по номеру или формуле.</summary>
public sealed class BooleanFunctionAnalysis
{
    public BooleanFunction Function { get; }
    public ParsedBooleanFormula? ParsedFormula { get; }
    public BooleanTruthTable TruthTable { get; }
    public BooleanNormalForms NormalForms { get; }
    public BigInteger? FunctionNumber { get; }

    internal BooleanFunctionAnalysis(
        BooleanFunction function,
        ParsedBooleanFormula? parsedFormula,
        BooleanTruthTable truthTable,
        BooleanNormalForms normalForms,
        BigInteger? functionNumber)
    {
        Function = function;
        ParsedFormula = parsedFormula;
        TruthTable = truthTable;
        NormalForms = normalForms;
        FunctionNumber = functionNumber;
    }
}

public sealed class BooleanTruthTable
{
    public IReadOnlyList<string> Variables { get; }
    public IReadOnlyList<BooleanTruthRow> Rows { get; }

    internal BooleanTruthTable(IEnumerable<string> variables, IEnumerable<BooleanTruthRow> rows)
    {
        Variables = Array.AsReadOnly(variables.ToArray());
        Rows = Array.AsReadOnly(rows.ToArray());
    }
}

public sealed class BooleanTruthRow
{
    public int Index { get; }
    public IReadOnlyDictionary<string, bool> Assignment { get; }
    public bool Value { get; }

    internal BooleanTruthRow(int index, IDictionary<string, bool> assignment, bool value)
    {
        Index = index;
        Assignment = new ReadOnlyDictionary<string, bool>(
            new Dictionary<string, bool>(assignment, StringComparer.Ordinal));
        Value = value;
    }
}

public sealed class BooleanComplexity
{
    public int DnfLiteralCount { get; }
    public int DnfConjunctionCount { get; }
    public int CnfLiteralCount { get; }
    public int CnfDisjunctionCount { get; }
    public int TotalLiteralCount => DnfLiteralCount + CnfLiteralCount;

    internal BooleanComplexity(
        int dnfLiteralCount,
        int dnfConjunctionCount,
        int cnfLiteralCount,
        int cnfDisjunctionCount)
    {
        DnfLiteralCount = dnfLiteralCount;
        DnfConjunctionCount = dnfConjunctionCount;
        CnfLiteralCount = cnfLiteralCount;
        CnfDisjunctionCount = cnfDisjunctionCount;
    }
}

public sealed class BooleanNormalForms
{
    public string Dnf { get; }
    public string Cnf { get; }
    public BooleanComplexity Complexity { get; }

    internal BooleanNormalForms(string dnf, string cnf, BooleanComplexity complexity)
    {
        Dnf = dnf;
        Cnf = cnf;
        Complexity = complexity;
    }
}

public sealed class BooleanEquivalenceResult
{
    public bool Equivalent => Counterexample is null;
    public IReadOnlyList<string> Variables { get; }
    public BooleanCounterexample? Counterexample { get; }
    public string Explanation => Equivalent
        ? "Функции эквивалентны: значения совпадают на всех наборах."
        : "Функции различаются на наборе " + Counterexample!.FormatAssignment() + ".";

    internal BooleanEquivalenceResult(
        IEnumerable<string> variables,
        BooleanCounterexample? counterexample)
    {
        Variables = Array.AsReadOnly(variables.ToArray());
        Counterexample = counterexample;
    }
}

public sealed class BooleanCounterexample
{
    public int RowIndex { get; }
    public IReadOnlyDictionary<string, bool> Assignment { get; }
    public bool LeftValue { get; }
    public bool RightValue { get; }

    internal BooleanCounterexample(
        int rowIndex,
        IDictionary<string, bool> assignment,
        bool leftValue,
        bool rightValue)
    {
        RowIndex = rowIndex;
        Assignment = new ReadOnlyDictionary<string, bool>(
            new Dictionary<string, bool>(assignment, StringComparer.Ordinal));
        LeftValue = leftValue;
        RightValue = rightValue;
    }

    public string FormatAssignment() => string.Join(", ",
        Assignment.Select(pair => $"{pair.Key}={(pair.Value ? 1 : 0)}"));
}

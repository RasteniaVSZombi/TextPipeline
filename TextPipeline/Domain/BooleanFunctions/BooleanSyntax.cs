using System.Collections.ObjectModel;

namespace WpEngine.BooleanFunctions;

/// <summary>Тип лексемы формулы булевой функции.</summary>
public enum BooleanTokenKind
{
    Identifier,
    Constant,
    Not,
    And,
    Or,
    Xor,
    Implies,
    Equivalent,
    LeftParenthesis,
    RightParenthesis
}

/// <summary>Лексема с исходной позицией (нумерация с единицы).</summary>
public sealed record BooleanToken(
    BooleanTokenKind Kind,
    string Text,
    int Position,
    bool? ConstantValue = null);

/// <summary>Ошибка лексического или синтаксического анализа с позицией.</summary>
public sealed class BooleanFormulaException : FormatException
{
    public int Position { get; }

    public BooleanFormulaException(int position, string message)
        : base($"Ошибка в позиции {position}: {message}")
    {
        Position = position;
    }
}

/// <summary>Результат преобразования формулы в обратную польскую запись.</summary>
public sealed class ParsedBooleanFormula
{
    public string Source { get; }
    public IReadOnlyList<BooleanToken> Tokens { get; }
    public IReadOnlyList<BooleanToken> ReversePolishNotation { get; }
    public IReadOnlyList<string> Variables { get; }
    public BooleanExpression Expression { get; }

    internal ParsedBooleanFormula(
        string source,
        IReadOnlyList<BooleanToken> tokens,
        IReadOnlyList<BooleanToken> rpn,
        IReadOnlyList<string> variables,
        BooleanExpression expression)
    {
        Source = source;
        Tokens = Array.AsReadOnly(tokens.ToArray());
        ReversePolishNotation = Array.AsReadOnly(rpn.ToArray());
        Variables = Array.AsReadOnly(variables.ToArray());
        Expression = expression;
    }
}

public abstract record BooleanExpression;
public sealed record BooleanVariableExpression(string Name) : BooleanExpression;
public sealed record BooleanConstantExpression(bool Value) : BooleanExpression;
public sealed record BooleanNotExpression(BooleanExpression Operand) : BooleanExpression;
public sealed record BooleanBinaryExpression(
    BooleanTokenKind Operator,
    BooleanExpression Left,
    BooleanExpression Right) : BooleanExpression;

/// <summary>Формулы после рекурсивного раскрытия до ¬, ∧ и ∨.</summary>
public static class BooleanBasisExpander
{
    public static BooleanExpression Expand(BooleanExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        return expression switch
        {
            BooleanVariableExpression or BooleanConstantExpression => expression,
            BooleanNotExpression not => new BooleanNotExpression(Expand(not.Operand)),
            BooleanBinaryExpression binary => ExpandBinary(binary),
            _ => throw new NotSupportedException(
                $"Неизвестный тип выражения: {expression.GetType().Name}.")
        };
    }

    public static string ExpandToString(BooleanExpression expression) =>
        BooleanExpressionFormatter.Format(Expand(expression));

    private static BooleanExpression ExpandBinary(BooleanBinaryExpression binary)
    {
        var left = Expand(binary.Left);
        var right = Expand(binary.Right);

        return binary.Operator switch
        {
            BooleanTokenKind.And => new BooleanBinaryExpression(BooleanTokenKind.And, left, right),
            BooleanTokenKind.Or => new BooleanBinaryExpression(BooleanTokenKind.Or, left, right),
            BooleanTokenKind.Implies => Or(new BooleanNotExpression(left), right),
            BooleanTokenKind.Xor => Or(
                And(left, new BooleanNotExpression(right)),
                And(new BooleanNotExpression(left), right)),
            BooleanTokenKind.Equivalent => Or(
                And(left, right),
                And(new BooleanNotExpression(left), new BooleanNotExpression(right))),
            _ => throw new NotSupportedException(
                $"Оператор {binary.Operator} нельзя развернуть.")
        };
    }

    private static BooleanExpression And(BooleanExpression left, BooleanExpression right) =>
        new BooleanBinaryExpression(BooleanTokenKind.And, left, right);

    private static BooleanExpression Or(BooleanExpression left, BooleanExpression right) =>
        new BooleanBinaryExpression(BooleanTokenKind.Or, left, right);
}

/// <summary>Каноническая печать дерева формулы без неоднозначности приоритетов.</summary>
public static class BooleanExpressionFormatter
{
    public static string Format(BooleanExpression expression) => expression switch
    {
        BooleanVariableExpression variable => variable.Name,
        BooleanConstantExpression constant => constant.Value ? "1" : "0",
        BooleanNotExpression not => $"¬{FormatOperand(not.Operand)}",
        BooleanBinaryExpression binary =>
            $"({Format(binary.Left)} {OperatorText(binary.Operator)} {Format(binary.Right)})",
        _ => throw new NotSupportedException(
            $"Неизвестный тип выражения: {expression.GetType().Name}.")
    };

    private static string FormatOperand(BooleanExpression expression) => expression switch
    {
        BooleanVariableExpression or BooleanConstantExpression or BooleanNotExpression => Format(expression),
        _ => $"({Format(expression)})"
    };

    private static string OperatorText(BooleanTokenKind kind) => kind switch
    {
        BooleanTokenKind.And => "∧",
        BooleanTokenKind.Or => "∨",
        BooleanTokenKind.Xor => "⊕",
        BooleanTokenKind.Implies => "→",
        BooleanTokenKind.Equivalent => "=",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Ожидался бинарный оператор.")
    };
}

namespace WpEngine.BooleanFunctions;

/// <summary>
/// Преобразует развёрнутое в базис выражение в обратную польскую запись.
/// Расширенные операции сюда не попадают: дерево уже должно быть развёрнуто.
/// </summary>
public static class BooleanExpressionToRpn
{
    public static IReadOnlyList<BooleanToken> Convert(BooleanExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        var output = new List<BooleanToken>();
        Append(expression, output);
        return output.AsReadOnly();
    }

    private static void Append(BooleanExpression expression, List<BooleanToken> output)
    {
        switch (expression)
        {
            case BooleanVariableExpression variable:
                output.Add(new(BooleanTokenKind.Identifier, variable.Name, 1));
                break;
            case BooleanConstantExpression constant:
                output.Add(new(BooleanTokenKind.Constant,
                    constant.Value ? "1" : "0", 1, constant.Value));
                break;
            case BooleanNotExpression not:
                Append(not.Operand, output);
                output.Add(new(BooleanTokenKind.Not, "!", 1));
                break;
            case BooleanBinaryExpression binary:
                Append(binary.Left, output);
                Append(binary.Right, output);
                output.Add(new(binary.Operator, Symbol(binary.Operator), 1));
                break;
            default:
                throw new NotSupportedException(
                    $"Неизвестный тип выражения: {expression.GetType().Name}.");
        }
    }

    private static string Symbol(BooleanTokenKind kind) => kind switch
    {
        BooleanTokenKind.And => "∧",
        BooleanTokenKind.Or => "∨",
        _ => throw new NotSupportedException(
            $"Оператор {kind} не входит в базис ¬, ∧, ∨.")
    };
}

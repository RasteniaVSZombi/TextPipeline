namespace WpEngine.BooleanFunctions;

/// <summary>
/// Самостоятельный конвейер разбора: лексер, алгоритм сортировочной станции,
/// построение дерева из обратной польской записи.
/// </summary>
public sealed class BooleanFormulaParser
{
    private readonly BooleanLexer _lexer;

    public BooleanFormulaParser(BooleanLexer? lexer = null) =>
        _lexer = lexer ?? new BooleanLexer();

    public ParsedBooleanFormula Parse(string formula)
    {
        var tokens = _lexer.Tokenize(formula);
        var rpn = ToReversePolishNotation(tokens);
        var expression = BuildExpression(rpn);
        var variables = tokens
            .Where(token => token.Kind == BooleanTokenKind.Identifier)
            .Select(token => token.Text)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return new ParsedBooleanFormula(formula, tokens, rpn, variables, expression);
    }

    public static IReadOnlyList<BooleanToken> ToReversePolishNotation(
        IReadOnlyList<BooleanToken> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (tokens.Count == 0)
            throw new BooleanFormulaException(1, "формула пуста.");

        var output = new List<BooleanToken>();
        var operators = new Stack<BooleanToken>();
        bool expectsOperand = true;

        foreach (var token in tokens)
        {
            switch (token.Kind)
            {
                case BooleanTokenKind.Identifier:
                case BooleanTokenKind.Constant:
                    if (!expectsOperand)
                        throw new BooleanFormulaException(token.Position,
                            "между операндами пропущен оператор.");
                    output.Add(token);
                    expectsOperand = false;
                    break;

                case BooleanTokenKind.Not:
                    if (!expectsOperand)
                        throw new BooleanFormulaException(token.Position,
                            "оператор отрицания должен стоять перед выражением.");
                    operators.Push(token);
                    break;

                case BooleanTokenKind.LeftParenthesis:
                    if (!expectsOperand)
                        throw new BooleanFormulaException(token.Position,
                            "перед открывающей скобкой пропущен оператор.");
                    operators.Push(token);
                    expectsOperand = true;
                    break;

                case BooleanTokenKind.RightParenthesis:
                    if (expectsOperand)
                        throw new BooleanFormulaException(token.Position,
                            "перед закрывающей скобкой отсутствует операнд.");

                    bool foundOpening = false;
                    while (operators.Count > 0)
                    {
                        var top = operators.Pop();
                        if (top.Kind == BooleanTokenKind.LeftParenthesis)
                        {
                            foundOpening = true;
                            break;
                        }
                        output.Add(top);
                    }

                    if (!foundOpening)
                        throw new BooleanFormulaException(token.Position,
                            "лишняя закрывающая скобка.");

                    if (operators.Count > 0 && operators.Peek().Kind == BooleanTokenKind.Not)
                        output.Add(operators.Pop());
                    expectsOperand = false;
                    break;

                default:
                    if (expectsOperand)
                        throw new BooleanFormulaException(token.Position,
                            $"у оператора «{token.Text}» отсутствует левый операнд.");

                    while (operators.Count > 0 && IsOperator(operators.Peek().Kind) &&
                           ShouldPop(operators.Peek().Kind, token.Kind))
                        output.Add(operators.Pop());

                    operators.Push(token);
                    expectsOperand = true;
                    break;
            }
        }

        if (expectsOperand)
            throw new BooleanFormulaException(tokens[^1].Position,
                "после оператора или открывающей скобки отсутствует операнд.");

        while (operators.Count > 0)
        {
            var token = operators.Pop();
            if (token.Kind == BooleanTokenKind.LeftParenthesis)
                throw new BooleanFormulaException(token.Position,
                    "не закрыта открывающая скобка.");
            output.Add(token);
        }

        return output.AsReadOnly();
    }

    private static BooleanExpression BuildExpression(IReadOnlyList<BooleanToken> rpn)
    {
        var stack = new Stack<BooleanExpression>();

        foreach (var token in rpn)
        {
            switch (token.Kind)
            {
                case BooleanTokenKind.Identifier:
                    stack.Push(new BooleanVariableExpression(token.Text));
                    break;
                case BooleanTokenKind.Constant:
                    stack.Push(new BooleanConstantExpression(token.ConstantValue == true));
                    break;
                case BooleanTokenKind.Not:
                    if (stack.Count < 1)
                        throw new BooleanFormulaException(token.Position,
                            "для отрицания отсутствует операнд.");
                    stack.Push(new BooleanNotExpression(stack.Pop()));
                    break;
                default:
                    if (stack.Count < 2)
                        throw new BooleanFormulaException(token.Position,
                            $"для оператора «{token.Text}» не хватает операндов.");
                    var right = stack.Pop();
                    var left = stack.Pop();
                    stack.Push(new BooleanBinaryExpression(token.Kind, left, right));
                    break;
            }
        }

        if (stack.Count != 1)
            throw new BooleanFormulaException(1, "формула содержит лишние операнды.");
        return stack.Pop();
    }

    private static bool IsOperator(BooleanTokenKind kind) => kind is
        BooleanTokenKind.Not or BooleanTokenKind.And or BooleanTokenKind.Or or
        BooleanTokenKind.Xor or BooleanTokenKind.Implies or BooleanTokenKind.Equivalent;

    private static bool ShouldPop(BooleanTokenKind stacked, BooleanTokenKind incoming)
    {
        int stackedPriority = Priority(stacked);
        int incomingPriority = Priority(incoming);
        if (stackedPriority > incomingPriority)
            return true;
        if (stackedPriority < incomingPriority)
            return false;

        // Только импликация правоассоциативна: A -> B -> C = A -> (B -> C).
        return incoming != BooleanTokenKind.Implies;
    }

    private static int Priority(BooleanTokenKind kind) => kind switch
    {
        BooleanTokenKind.Not => 5,
        BooleanTokenKind.And => 4,
        BooleanTokenKind.Xor => 3,
        BooleanTokenKind.Or => 2,
        BooleanTokenKind.Implies => 1,
        BooleanTokenKind.Equivalent => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Это не оператор.")
    };
}

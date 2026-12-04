namespace WpEngine.BooleanFunctions;

/// <summary>Сравнивает функции на общем множестве переменных и возвращает первый контрнабор.</summary>
public static class BooleanEquivalenceComparer
{
    public static BooleanEquivalenceResult Compare(
        BooleanFunction left,
        BooleanFunction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var variables = left.Variables
            .Concat(right.Variables.Where(name => !left.Variables.Contains(name, StringComparer.Ordinal)))
            .ToArray();

        if (variables.Length > BooleanFunction.MaxVariableCount)
            throw new ArgumentOutOfRangeException(nameof(right),
                $"Сравнение требует {variables.Length} переменных; поддерживается не более " +
                $"{BooleanFunction.MaxVariableCount}.");

        int rowCount = 1 << variables.Length;
        for (int row = 0; row < rowCount; row++)
        {
            var assignment = BooleanFunctionService.AssignmentForRow(variables, row);
            bool leftValue = left.Evaluate(assignment);
            bool rightValue = right.Evaluate(assignment);
            if (leftValue != rightValue)
            {
                return new BooleanEquivalenceResult(variables,
                    new BooleanCounterexample(row,
                        new Dictionary<string, bool>(assignment, StringComparer.Ordinal),
                        leftValue,
                        rightValue));
            }
        }

        return new BooleanEquivalenceResult(variables, null);
    }

    public static BooleanEquivalenceResult CompareFormulas(
        string leftFormula,
        string rightFormula,
        BooleanFunctionService? service = null)
    {
        service ??= new BooleanFunctionService();
        return Compare(service.AnalyzeFormula(leftFormula).Function,
            service.AnalyzeFormula(rightFormula).Function);
    }
}

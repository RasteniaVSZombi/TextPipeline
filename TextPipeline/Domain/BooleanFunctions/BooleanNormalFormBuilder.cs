namespace WpEngine.BooleanFunctions;

/// <summary>Строит совершенные ДНФ/КНФ непосредственно по строкам таблицы.</summary>
public static class BooleanNormalFormBuilder
{
    public static BooleanNormalForms Build(BooleanFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        var dnfTerms = new List<string>();
        var cnfClauses = new List<string>();
        int dnfLiteralCount = 0;
        int cnfLiteralCount = 0;

        for (int row = 0; row < function.RowCount; row++)
        {
            var assignment = BooleanFunctionService.AssignmentForRow(function.Variables, row);
            if (function.Values[row])
            {
                dnfTerms.Add(FormatConjunction(function.Variables, assignment));
                dnfLiteralCount += function.Variables.Count;
            }
            else
            {
                cnfClauses.Add(FormatDisjunction(function.Variables, assignment));
                cnfLiteralCount += function.Variables.Count;
            }
        }

        // Постоянные функции: пустая ДНФ = 0, пустая КНФ = 1.
        // Для противоположных форм используем один константный терм/клаузу.
        string dnf = dnfTerms.Count switch
        {
            0 => "0",
            _ when dnfTerms.Count == function.RowCount => "1",
            _ => string.Join(" ∨ ", dnfTerms)
        };
        string cnf = cnfClauses.Count switch
        {
            0 => "1",
            _ when cnfClauses.Count == function.RowCount => "0",
            _ => string.Join(" ∧ ", cnfClauses)
        };

        int dnfConjunctionCount = dnfTerms.Count == function.RowCount ? 1 : dnfTerms.Count;
        int cnfDisjunctionCount = cnfClauses.Count == function.RowCount ? 1 : cnfClauses.Count;
        if (dnfTerms.Count == function.RowCount)
            dnfLiteralCount = 0;
        if (cnfClauses.Count == function.RowCount)
            cnfLiteralCount = 0;

        var complexity = new BooleanComplexity(
            dnfLiteralCount,
            dnfConjunctionCount,
            cnfLiteralCount,
            cnfDisjunctionCount);

        return new BooleanNormalForms(dnf, cnf, complexity);
    }

    private static string FormatConjunction(
        IReadOnlyList<string> variables,
        IReadOnlyDictionary<string, bool> assignment)
    {
        if (variables.Count == 0)
            return "1";
        return "(" + string.Join(" ∧ ", variables.Select(variable =>
            assignment[variable] ? variable : "¬" + variable)) + ")";
    }

    private static string FormatDisjunction(
        IReadOnlyList<string> variables,
        IReadOnlyDictionary<string, bool> assignment)
    {
        if (variables.Count == 0)
            return "0";
        // Литерал должен быть ложен на исходной строке функции.
        return "(" + string.Join(" ∨ ", variables.Select(variable =>
            assignment[variable] ? "¬" + variable : variable)) + ")";
    }
}

using System.Numerics;

namespace WpEngine.BooleanFunctions;

public sealed class BooleanFunctionCommands
{
    private readonly BooleanFunctionService _service = new();

    public BooleanFunctionAnalysis AnalyzeByNumber(
        int variableCount,
        BigInteger number,
        IEnumerable<string>? variableNames = null)
    {
        return _service.AnalyzeNumber(variableCount, number, variableNames);
    }

    public BooleanFunctionAnalysis AnalyzeFormula(string formula)
    {
        return _service.AnalyzeFormula(formula);
    }

    public BooleanEquivalenceResult Compare(
        BooleanFunction left,
        BooleanFunction right)
    {
        return BooleanEquivalenceComparer.Compare(left, right);
    }

    public BooleanEquivalenceResult CompareFormulas(
        string leftFormula,
        string rightFormula)
    {
        return BooleanEquivalenceComparer.CompareFormulas(
            leftFormula, rightFormula, _service);
    }

    public BooleanTruthTable GetTruthTable(BooleanFunction function)
    {
        return BooleanTruthTableBuilder.Build(function);
    }

    public BooleanNormalForms GetNormalForms(BooleanFunction function)
    {
        return BooleanNormalFormBuilder.Build(function);
    }

    public IReadOnlyList<BooleanFunctionPreset> GetPresets()
    {
        return BooleanFunctionPresetProvider.GetAll();
    }
}
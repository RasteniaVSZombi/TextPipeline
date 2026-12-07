using System.Linq;
using System.Numerics;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты построения совершенных ДНФ и КНФ.</summary>
public class BooleanNormalFormBuilderTests
{
    private static BooleanNormalForms FormsOfNumber(int n, int num) =>
        BooleanNormalFormBuilder.Build(
            new BooleanFunctionService().AnalyzeNumber(n, new BigInteger(num)).Function);

    private static BooleanNormalForms FormsOfFormula(string formula) =>
        BooleanNormalFormBuilder.Build(
            new BooleanFunctionService().AnalyzeFormula(formula).Function);

    [Fact]
    public void Build_Number11N3_DnfMatchesReference()
    {
        var forms = FormsOfNumber(3, 11);
        Assert.Equal(
            "(¬x1 ∧ ¬x2 ∧ ¬x3) ∨ (¬x1 ∧ ¬x2 ∧ x3) ∨ (¬x1 ∧ x2 ∧ x3)",
            forms.Dnf);
    }

    [Fact]
    public void Build_Number11N3_CnfMatchesReference()
    {
        var forms = FormsOfNumber(3, 11);
        Assert.Equal(
            "(x1 ∨ ¬x2 ∨ x3) ∧ (¬x1 ∨ x2 ∨ x3) ∧ (¬x1 ∨ x2 ∨ ¬x3) ∧ " +
            "(¬x1 ∨ ¬x2 ∨ x3) ∧ (¬x1 ∨ ¬x2 ∨ ¬x3)",
            forms.Cnf);
    }

    [Fact]
    public void Build_AllTrueFunction_DnfAndCnfAreOne()
    {
        var forms = FormsOfNumber(2, 15);
        Assert.Equal("1", forms.Dnf);
        Assert.Equal("1", forms.Cnf);
        Assert.Equal(0, forms.Complexity.DnfLiteralCount);
    }

    [Fact]
    public void Build_AllFalseFunction_DnfAndCnfAreZero()
    {
        var forms = FormsOfNumber(2, 0);
        Assert.Equal("0", forms.Dnf);
        Assert.Equal("0", forms.Cnf);
        Assert.Equal(0, forms.Complexity.CnfLiteralCount);
    }

    [Fact]
    public void Build_SingleVariable_BothFormsEqualVariable()
    {
        var forms = FormsOfFormula("p");
        Assert.Equal("(p)", forms.Dnf);
        Assert.Equal("(p)", forms.Cnf);
    }

    [Fact]
    public void Build_Negation_BothFormsEqualNegatedVariable()
    {
        var forms = FormsOfFormula("!p");
        Assert.Equal("(¬p)", forms.Dnf);
        Assert.Equal("(¬p)", forms.Cnf);
    }

    [Fact]
    public void Build_Conjunction_OneDnfTerm()
    {
        var forms = FormsOfFormula("p & q");
        Assert.Equal("(p ∧ q)", forms.Dnf);
        Assert.Equal(1, forms.Complexity.DnfConjunctionCount);
        Assert.Equal(2, forms.Complexity.DnfLiteralCount);
    }

    [Fact]
    public void Build_Complexity_TotalIsSumOfLiteralCounts()
    {
        var forms = FormsOfNumber(3, 11);
        Assert.Equal(
            forms.Complexity.DnfLiteralCount + forms.Complexity.CnfLiteralCount,
            forms.Complexity.TotalLiteralCount);
    }

    [Fact]
    public void Build_DnfTermCount_EqualsOnesInColumn()
    {
        // Номер 11: три единицы в столбце → три конъюнкта ДНФ.
        var forms = FormsOfNumber(3, 11);
        Assert.Equal(3, forms.Complexity.DnfConjunctionCount);
    }

    [Fact]
    public void Build_CnfTermCount_EqualsZerosInColumn()
    {
        var forms = FormsOfNumber(3, 11);
        Assert.Equal(5, forms.Complexity.CnfDisjunctionCount);
    }
}
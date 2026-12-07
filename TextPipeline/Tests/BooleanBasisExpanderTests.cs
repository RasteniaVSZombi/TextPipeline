using System;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты развёртки расширенных операций в базис ¬, ∧, ∨.</summary>
public class BooleanBasisExpanderTests
{
    private static string Expand(string formula)
    {
        var parsed = new BooleanFormulaParser().Parse(formula);
        return BooleanBasisExpander.ExpandToString(parsed.Expression);
    }

    [Theory]
    [InlineData("p -> q", "(¬p ∨ q)")]
    [InlineData("p ^ q", "((p ∧ ¬q) ∨ (¬p ∧ q))")]
    [InlineData("p = q", "((p ∧ q) ∨ (¬p ∧ ¬q))")]
    public void Expand_ExtendedOperators_ToBasisForm(string formula, string expected)
    {
        Assert.Equal(expected, Expand(formula));
    }

    [Fact]
    public void Expand_AlreadyBasis_Unchanged()
    {
        Assert.Equal("(p ∧ q)", Expand("p & q"));
        Assert.Equal("(p ∨ q)", Expand("p | q"));
        Assert.Equal("¬p", Expand("!p"));
    }

    [Fact]
    public void Expand_NestedImplies_FullUnfold()
    {
        // p -> (q -> r) ==> ¬p ∨ (¬q ∨ r)
        Assert.Equal("(¬p ∨ (¬q ∨ r))", Expand("p -> (q -> r)"));
    }

    [Fact]
    public void Expand_ResultContainsNoExtendedOperators()
    {
        var expanded = BooleanBasisExpander.Expand(
            new BooleanFormulaParser().Parse("p ^ q -> r").Expression);
        var formatted = BooleanExpressionFormatter.Format(expanded);
        Assert.DoesNotContain("⊕", formatted);
        Assert.DoesNotContain("→", formatted);
        Assert.DoesNotContain("=", formatted);
    }

    [Fact]
    public void Expand_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => BooleanBasisExpander.Expand(null!));
    }

    [Fact]
    public void Format_Constants_UseDigits()
    {
        Assert.Equal("1", BooleanExpressionFormatter.Format(new BooleanConstantExpression(true)));
        Assert.Equal("0", BooleanExpressionFormatter.Format(new BooleanConstantExpression(false)));
    }
}
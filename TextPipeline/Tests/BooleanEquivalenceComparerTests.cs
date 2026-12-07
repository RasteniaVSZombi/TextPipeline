using System;
using System.Linq;
using System.Numerics;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты сравнения булевых функций на эквивалентность.</summary>
public class BooleanEquivalenceComparerTests
{
    private static readonly BooleanFunctionService Service = new();

    [Fact]
    public void Compare_IdenticalFunctions_AreEquivalent()
    {
        var left = Service.AnalyzeFormula("p & q").Function;
        var right = Service.AnalyzeFormula("q & p").Function;
        var result = BooleanEquivalenceComparer.Compare(left, right);

        Assert.True(result.Equivalent);
        Assert.Null(result.Counterexample);
        Assert.Contains("эквивалентны", result.Explanation);
    }

    [Fact]
    public void Compare_DeMorgan_AreEquivalent()
    {
        var left = Service.AnalyzeFormula("!(p & q)").Function;
        var right = Service.AnalyzeFormula("!p | !q").Function;
        Assert.True(BooleanEquivalenceComparer.Compare(left, right).Equivalent);
    }

    [Fact]
    public void Compare_DifferentFunctions_ReturnsFirstCounterexample()
    {
        // p|q против p&q расходятся на наборе (p,q)=(0,1) — строка 1.
        var left = Service.AnalyzeFormula("p | q").Function;
        var right = Service.AnalyzeFormula("p & q").Function;
        var result = BooleanEquivalenceComparer.Compare(left, right);

        Assert.False(result.Equivalent);
        Assert.NotNull(result.Counterexample);
        Assert.Equal(1, result.Counterexample!.RowIndex);
        Assert.True(result.Counterexample.LeftValue);
        Assert.False(result.Counterexample.RightValue);
    }

    [Fact]
    public void Compare_DifferentVariableSets_UsesUnion()
    {
        var left = Service.AnalyzeFormula("p").Function;
        var right = Service.AnalyzeFormula("q").Function;
        var result = BooleanEquivalenceComparer.Compare(left, right);

        Assert.False(result.Equivalent);
        Assert.Equal(["p", "q"], result.Variables);
    }

    [Fact]
    public void CompareFormulas_ConjunctionAbsorption_AreEquivalent()
    {
        // (p ∧ q) ∨ (p ∧ ¬q) ≡ p — пресет из задания.
        var result = BooleanEquivalenceComparer.CompareFormulas(
            "(p & q) | (p & !q)", "p");
        Assert.True(result.Equivalent);
    }

    [Fact]
    public void CompareFormulas_ImplicationUnfold_AreEquivalent()
    {
        var result = BooleanEquivalenceComparer.CompareFormulas(
            "p -> q", "!p | q");
        Assert.True(result.Equivalent);
    }

    [Fact]
    public void CompareFormulas_XorAndItsBasisForm_AreEquivalent()
    {
        var result = BooleanEquivalenceComparer.CompareFormulas(
            "p ^ q", "(p & !q) | (!p & q)");
        Assert.True(result.Equivalent);
    }

    [Fact]
    public void CompareFormulas_NegationOfConjunction_DiffersFromConjunction()
    {
        var result = BooleanEquivalenceComparer.CompareFormulas("!(p & q)", "p & q");
        Assert.False(result.Equivalent);
        Assert.Contains("различаются", result.Explanation);
    }

    [Fact]
    public void CompareFormulas_InvalidFormula_Throws()
    {
        Assert.Throws<BooleanFormulaException>(
            () => BooleanEquivalenceComparer.CompareFormulas("p &", "q"));
    }

    [Fact]
    public void Compare_NullArguments_Throw()
    {
        var function = Service.AnalyzeFormula("p").Function;
        Assert.Throws<ArgumentNullException>(
            () => BooleanEquivalenceComparer.Compare(null!, function));
        Assert.Throws<ArgumentNullException>(
            () => BooleanEquivalenceComparer.Compare(function, null!));
    }

    [Fact]
    public void Counterexample_FormatAssignment_ShowsBits()
    {
        var result = BooleanEquivalenceComparer.CompareFormulas("p | q", "p & q");
        var text = result.Counterexample!.FormatAssignment();
        Assert.Contains("p=0", text);
        Assert.Contains("q=1", text);
    }

    [Fact]
    public void Compare_ByNumberAndFormula_SameFunction_AreEquivalent()
    {
        // Номер 11 для (p,q) — это ровно p -> q.
        var byNumber = Service.AnalyzeNumber(2, new BigInteger(11), ["p", "q"]).Function;
        var byFormula = Service.AnalyzeFormula("p -> q").Function;
        Assert.True(BooleanEquivalenceComparer.Compare(byNumber, byFormula).Equivalent);
    }
}
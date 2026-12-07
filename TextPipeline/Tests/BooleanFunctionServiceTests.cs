using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты сервиса построения функций по номеру и по формуле.</summary>
public class BooleanFunctionServiceTests
{
    private static readonly BooleanFunctionService Service = new();

    #region По номеру

    [Fact]
    public void AnalyzeNumber_N3Num11_BuildsExpectedColumn()
    {
        var analysis = Service.AnalyzeNumber(3, new BigInteger(11));
        Assert.Equal(8, analysis.Function.RowCount);
        Assert.Equal(
            [true, true, false, true, false, false, false, false],
            analysis.Function.Values);
        Assert.Equal(new BigInteger(11), analysis.FunctionNumber);
    }

    [Fact]
    public void AnalyzeNumber_N3Num11_UsesDefaultVariableNames()
    {
        var analysis = Service.AnalyzeNumber(3, new BigInteger(11));
        Assert.Equal(["x1", "x2", "x3"], analysis.Function.Variables);
    }

    [Fact]
    public void AnalyzeNumber_CustomNames_Applied()
    {
        var analysis = Service.AnalyzeNumber(3, new BigInteger(11), ["p", "q", "r"]);
        Assert.Equal(["p", "q", "r"], analysis.Function.Variables);
    }

    [Fact]
    public void AnalyzeNumber_N0Num0_SingleFalse()
    {
        var analysis = Service.AnalyzeNumber(0, BigInteger.Zero);
        Assert.Equal([false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N0Num1_SingleTrue()
    {
        var analysis = Service.AnalyzeNumber(0, BigInteger.One);
        Assert.Equal([true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N1Num0_ConstantFalse()
    {
        var analysis = Service.AnalyzeNumber(1, BigInteger.Zero);
        Assert.Equal([false, false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N1Num1_NegatedX()
    {
        var analysis = Service.AnalyzeNumber(1, BigInteger.One);
        Assert.Equal([true, false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N1Num2_VariableX()
    {
        var analysis = Service.AnalyzeNumber(1, new BigInteger(2));
        Assert.Equal([false, true], analysis.Function.Values);
    }
    [Fact]
    public void AnalyzeNumber_N1Num3_ConstantTrue()
    {
        var analysis = Service.AnalyzeNumber(1, new BigInteger(3));
        Assert.Equal([true, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N2Num0_AllFalse()
    {
        var analysis = Service.AnalyzeNumber(2, BigInteger.Zero);
        Assert.Equal([false, false, false, false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_N2Num15_AllTrue()
    {
        var analysis = Service.AnalyzeNumber(2, new BigInteger(15));
        Assert.Equal([true, true, true, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeNumber_NumberOutOfRange_Throws()
    {
        // Для n=3 максимум 2^(2^3)-1 = 255.
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => Service.AnalyzeNumber(3, new BigInteger(256)));
        Assert.Contains("диапазон", ex.Message);
    }

    [Fact]
    public void AnalyzeNumber_NegativeNumber_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Service.AnalyzeNumber(2, new BigInteger(-1)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(17)]
    public void AnalyzeNumber_InvalidVariableCount_Throws(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Service.AnalyzeNumber(count, BigInteger.Zero));
    }

    [Fact]
    public void AnalyzeNumber_NameCountMismatch_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Service.AnalyzeNumber(2, BigInteger.Zero, ["a"]));
    }

    [Fact]
    public void AnalyzeNumber_DuplicateNames_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Service.AnalyzeNumber(2, BigInteger.Zero, ["a", "a"]));
    }

    [Fact]
    public void AnalyzeNumber_BlankName_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Service.AnalyzeNumber(2, BigInteger.Zero, ["a", "  "]));
    }

    #endregion

    #region По формуле

    [Fact]
    public void AnalyzeFormula_SingleVariable_P()
    {
        var analysis = Service.AnalyzeFormula("p");
        Assert.Equal([false, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Negation_NotP()
    {
        var analysis = Service.AnalyzeFormula("!p");
        Assert.Equal([true, false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Conjunction_And()
    {
        var analysis = Service.AnalyzeFormula("p & q");
        Assert.Equal([false, false, false, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Disjunction_Or()
    {
        var analysis = Service.AnalyzeFormula("p | q");
        Assert.Equal([false, true, true, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Implication()
    {
        var analysis = Service.AnalyzeFormula("p -> q");
        Assert.Equal([true, true, false, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Xor()
    {
        var analysis = Service.AnalyzeFormula("p ^ q");
        Assert.Equal([false, true, true, false], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Equivalent()
    {
        var analysis = Service.AnalyzeFormula("p = q");
        Assert.Equal([true, false, false, true], analysis.Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_Constants_BuildSingleRow()
    {
        Assert.Equal([true], Service.AnalyzeFormula("true").Function.Values);
        Assert.Equal([false], Service.AnalyzeFormula("0").Function.Values);
    }

    [Fact]
    public void AnalyzeFormula_ExpandedFormula_UsesOnlyBasis()
    {
        // p -> q разворачивается в ¬p ∨ q.
        var analysis = Service.AnalyzeFormula("p -> q");
        Assert.Equal("(¬p ∨ q)", analysis.Function.ExpandedFormula);
    }

    [Fact]
    public void AnalyzeFormula_SourceFormula_Preserved()
    {
        Assert.Equal("p & q", Service.AnalyzeFormula("p & q").Function.SourceFormula);
    }

    [Fact]
    public void AnalyzeFormula_NumberOfImplication_Equals11()
    {
        var analysis = Service.AnalyzeFormula("p -> q");
        Assert.Equal(new BigInteger(11), ToNumber(analysis.Function));
    }

    [Fact]
    public void AnalyzeFormula_TooManyVariables_Throws()
    {
        var formula = string.Join(" & ",
            Enumerable.Range(1, 17).Select(i => $"x{i}"));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Service.AnalyzeFormula(formula));
    }

    [Fact]
    public void AnalyzeFormula_InvalidSyntax_PropagatesParserError()
    {
        Assert.Throws<BooleanFormulaException>(() => Service.AnalyzeFormula("a &"));
    }

    #endregion

    #region Набор для строки таблицы

    [Fact]
    public void AssignmentForRow_FirstRow_AllFalse()
    {
        var assignment = BooleanFunctionService.AssignmentForRow(["a", "b"], 0);
        Assert.False(assignment["a"]);
        Assert.False(assignment["b"]);
    }

    [Fact]
    public void AssignmentForRow_Row1_LastVariableTrue()
    {
        // Порядок: старший бит — первая переменная.
        var assignment = BooleanFunctionService.AssignmentForRow(["a", "b"], 1);
        Assert.False(assignment["a"]);
        Assert.True(assignment["b"]);
    }

    [Fact]
    public void AssignmentForRow_Row2_FirstVariableTrue()
    {
        var assignment = BooleanFunctionService.AssignmentForRow(["a", "b"], 2);
        Assert.True(assignment["a"]);
        Assert.False(assignment["b"]);
    }

    [Fact]
    public void AssignmentForRow_OutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BooleanFunctionService.AssignmentForRow(["a"], 5));
    }

    [Fact]
    public void AssignmentForRow_NullVariables_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => BooleanFunctionService.AssignmentForRow(null!, 0));
    }

    #endregion

    #region Модель BooleanFunction

    [Fact]
    public void BooleanFunction_Evaluate_KnownRow_ReturnsValue()
    {
        var function = Service.AnalyzeFormula("p & q").Function;
        Assert.True(function.Evaluate(new Dictionary<string, bool> { ["p"] = true, ["q"] = true }));
        Assert.False(function.Evaluate(new Dictionary<string, bool> { ["p"] = true, ["q"] = false }));
    }

    [Fact]
    public void BooleanFunction_Evaluate_MissingVariable_Throws()
    {
        var function = Service.AnalyzeFormula("p & q").Function;
        Assert.Throws<ArgumentException>(
            () => function.Evaluate(new Dictionary<string, bool> { ["p"] = true }));
    }

    [Fact]
    public void BooleanFunction_WrongValueCount_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => new BooleanFunction(["a", "b"], [true, false]));
    }

    [Fact]
    public void BooleanFunction_TooManyVariables_Throws()
    {
        var names = Enumerable.Range(1, 17).Select(i => $"x{i}");
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BooleanFunction(names, Enumerable.Repeat(false, 1)));
    }

    [Fact]
    public void BooleanFunction_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(
            () => new BooleanFunction(null!, [true]));
        Assert.Throws<ArgumentNullException>(
            () => new BooleanFunction(["a"], null!));
    }

    private static BigInteger ToNumber(BooleanFunction function)
    {
        BigInteger number = BigInteger.Zero;
        for (int t = 0; t < function.RowCount; t++)
            if (function.Values[t])
                number += BigInteger.One << t;
        return number;
    }

    #endregion
}
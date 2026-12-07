using System;
using System.Collections.Generic;
using System.Linq;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты вычисления обратной польской записи на наборах.</summary>
public class BooleanRpnEvaluatorTests
{
    private static IReadOnlyList<BooleanToken> Rpn(string formula)
    {
        // Разворачиваем в базис, затем строим ОПЗ — как это делает сервис.
        var parsed = new BooleanFormulaParser().Parse(formula);
        return BooleanExpressionToRpn.Convert(BooleanBasisExpander.Expand(parsed.Expression));
    }

    private static Dictionary<string, bool> Assign(params (string name, bool value)[] pairs) =>
        pairs.ToDictionary(p => p.name, p => p.value);

    [Fact]
    public void Evaluate_SingleVariable_ReturnsAssignedValue()
    {
        Assert.True(BooleanRpnEvaluator.Evaluate(Rpn("p"), Assign(("p", true))));
        Assert.False(BooleanRpnEvaluator.Evaluate(Rpn("p"), Assign(("p", false))));
    }

    [Fact]
    public void Evaluate_Constant_IgnoresAssignment()
    {
        Assert.True(BooleanRpnEvaluator.Evaluate(Rpn("1"), new Dictionary<string, bool>()));
        Assert.False(BooleanRpnEvaluator.Evaluate(Rpn("0"), new Dictionary<string, bool>()));
    }

    [Theory]
    [InlineData("p & q", true, true, true)]
    [InlineData("p & q", true, false, false)]
    [InlineData("p | q", false, true, true)]
    [InlineData("!p", false, false, true)]
    public void Evaluate_BasisOperators_Correct(string formula, bool p, bool q, bool expected)
    {
        var assignment = Assign(("p", p), ("q", q));
        Assert.Equal(expected, BooleanRpnEvaluator.Evaluate(Rpn(formula), assignment));
    }

    [Fact]
    public void Evaluate_MissingVariable_Throws()
    {
        // Создаём ОПЗ для "p & q" вручную, чтобы избежать проблем с Convert.
        var rpn = new BooleanToken[]
        {
        new(BooleanTokenKind.Identifier, "p", 1),
        new(BooleanTokenKind.Identifier, "q", 1),
        new(BooleanTokenKind.And, "∧", 1)
        };
        Assert.Throws<ArgumentException>(
            () => BooleanRpnEvaluator.Evaluate(rpn, Assign(("p", true))));
    }
    [Fact]
    public void Evaluate_UnexpandedXor_Throws()
    {
        var rpn = new BooleanToken[]
        {
        new(BooleanTokenKind.Identifier, "p", 1),
        new(BooleanTokenKind.Identifier, "q", 1),
        new(BooleanTokenKind.Xor, "^", 1)
        };
        Assert.Throws<BooleanFormulaException>(
            () => BooleanRpnEvaluator.Evaluate(rpn, Assign(("p", true), ("q", false))));
    }

    [Fact]
    public void Convert_And_ProducesOperatorAfterOperands()
    {
        var rpn = Rpn("p & q");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Identifier, BooleanTokenKind.And],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Convert_Not_ProducesOperatorAfterOperand()
    {
        var rpn = Rpn("!p");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Not],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Evaluate_InsufficientOperands_Throws()
    {
        var broken = new BooleanToken[]
        {
            new(BooleanTokenKind.Identifier, "p", 1),
            new(BooleanTokenKind.And, "∧", 2)
        };
        Assert.Throws<BooleanFormulaException>(
            () => BooleanRpnEvaluator.Evaluate(broken, Assign(("p", true))));
    }

    [Fact]
    public void Evaluate_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(
            () => BooleanRpnEvaluator.Evaluate(null!, new Dictionary<string, bool>()));
        Assert.Throws<ArgumentNullException>(
            () => BooleanRpnEvaluator.Evaluate(Rpn("p"), null!));
    }
}
using System.Linq;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты парсера булевых формул (вкладка «По формуле»).</summary>
public class BooleanFormulaParserTests
{
    private static readonly BooleanFormulaParser Parser = new();

    private static BooleanToken[] Rpn(string formula) =>
        Parser.Parse(formula).ReversePolishNotation.ToArray();

    [Fact]
    public void Parse_SingleVariable_ExpressionIsVariable()
    {
        var parsed = Parser.Parse("p");
        Assert.IsType<BooleanVariableExpression>(parsed.Expression);
        Assert.Equal(["p"], parsed.Variables);
    }

    [Fact]
    public void Parse_And_Simple_RpnOrder()
    {
        var rpn = Rpn("a & b");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Identifier, BooleanTokenKind.And],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Parse_Priority_AndHigherThanOr()
    {
        // a | b & c  ==>  a b c & |
        var rpn = Rpn("a | b & c");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Identifier, BooleanTokenKind.Identifier,
             BooleanTokenKind.And, BooleanTokenKind.Or],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Parse_Parentheses_ChangeOrder()
    {
        // (a | b) & c  ==>  a b | c &
        var rpn = Rpn("(a | b) & c");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Identifier, BooleanTokenKind.Or,
             BooleanTokenKind.Identifier, BooleanTokenKind.And],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Parse_Implies_IsRightAssociative()
    {
        // a -> b -> c  ==>  a b c -> ->
        var rpn = Rpn("a -> b -> c");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Identifier, BooleanTokenKind.Identifier,
             BooleanTokenKind.Implies, BooleanTokenKind.Implies],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Parse_Equivalent_HasLowestPriority()
    {
        // a = b & c  ==>  a b c & =
        var rpn = Rpn("a = b & c");
        Assert.Equal(BooleanTokenKind.Equivalent, rpn[^1].Kind);
    }

    [Fact]
    public void Parse_Negation_AppliesToOperand()
    {
        var rpn = Rpn("!a");
        Assert.Equal(
            [BooleanTokenKind.Identifier, BooleanTokenKind.Not],
            rpn.Select(t => t.Kind));
    }

    [Fact]
    public void Parse_Variables_AreDistinctAndOrdered()
    {
        var parsed = Parser.Parse("b & a | b");
        Assert.Equal(["b", "a"], parsed.Variables);
    }

    [Fact]
    public void Parse_Source_IsPreserved()
    {
        Assert.Equal("a & b", Parser.Parse("a & b").Source);
    }

    [Fact]
    public void Parse_MissingOperatorBetweenOperands_Throws()
    {
        var ex = Assert.Throws<BooleanFormulaException>(() => Parser.Parse("a b"));
        Assert.Contains("пропущен оператор", ex.Message);
    }

    [Fact]
    public void Parse_TrailingOperator_Throws()
    {
        Assert.Throws<BooleanFormulaException>(() => Parser.Parse("a &"));
    }

    [Fact]
    public void Parse_LeadingBinaryOperator_Throws()
    {
        var ex = Assert.Throws<BooleanFormulaException>(() => Parser.Parse("& a"));
        Assert.Contains("отсутствует левый операнд", ex.Message);
    }

    [Fact]
    public void Parse_UnclosedParenthesis_Throws()
    {
        var ex = Assert.Throws<BooleanFormulaException>(() => Parser.Parse("(a & b"));
        Assert.Contains("не закрыта открывающая скобка", ex.Message);
    }

    [Fact]
    public void Parse_ExtraClosingParenthesis_Throws()
    {
        var ex = Assert.Throws<BooleanFormulaException>(() => Parser.Parse("a & b)"));
        Assert.Contains("лишняя закрывающая скобка", ex.Message);
    }

    [Fact]
    public void Parse_EmptyFormula_Throws()
    {
        Assert.Throws<BooleanFormulaException>(() => Parser.Parse(""));
    }
}
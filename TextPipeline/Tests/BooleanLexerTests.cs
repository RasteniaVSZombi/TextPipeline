using System.Linq;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты лексера булевых формул (вкладка «По формуле»).</summary>
public class BooleanLexerTests
{
    private static readonly BooleanLexer Lexer = new();

    [Fact]
    public void Tokenize_SingleVariable_ReturnsIdentifier()
    {
        var tokens = Lexer.Tokenize("p");
        Assert.Single(tokens);
        Assert.Equal(BooleanTokenKind.Identifier, tokens[0].Kind);
        Assert.Equal("p", tokens[0].Text);
        Assert.Equal(1, tokens[0].Position);
    }

    [Theory]
    [InlineData("!", BooleanTokenKind.Not)]
    [InlineData("¬", BooleanTokenKind.Not)]
    [InlineData("&", BooleanTokenKind.And)]
    [InlineData("∧", BooleanTokenKind.And)]
    [InlineData("|", BooleanTokenKind.Or)]
    [InlineData("∨", BooleanTokenKind.Or)]
    [InlineData("^", BooleanTokenKind.Xor)]
    [InlineData("⊕", BooleanTokenKind.Xor)]
    [InlineData("=", BooleanTokenKind.Equivalent)]
    [InlineData("≡", BooleanTokenKind.Equivalent)]
    [InlineData("(", BooleanTokenKind.LeftParenthesis)]
    [InlineData(")", BooleanTokenKind.RightParenthesis)]
    public void Tokenize_SingleOperator_MapsToCorrectKind(string symbol, BooleanTokenKind kind)
    {
        var tokens = Lexer.Tokenize($"a {symbol} b");
        Assert.Equal(3, tokens.Count);
        Assert.Equal(kind, tokens[1].Kind);
    }

    [Fact]
    public void Tokenize_ImpliesArrow_TwoCharactersAsOneToken()
    {
        var tokens = Lexer.Tokenize("a -> b");
        Assert.Equal(3, tokens.Count);
        Assert.Equal(BooleanTokenKind.Implies, tokens[1].Kind);
        Assert.Equal("->", tokens[1].Text);
    }

    [Theory]
    [InlineData("not", BooleanTokenKind.Not)]
    [InlineData("and", BooleanTokenKind.And)]
    [InlineData("or", BooleanTokenKind.Or)]
    public void Tokenize_WordOperators_Recognized(string word, BooleanTokenKind kind)
    {
        var tokens = Lexer.Tokenize($"a {word} b");
        Assert.Equal(kind, tokens[1].Kind);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public void Tokenize_BoolKeywords_ConstantWithExpectedValue(string word, bool expected)
    {
        var tokens = Lexer.Tokenize(word);
        Assert.Equal(BooleanTokenKind.Constant, tokens[0].Kind);
        Assert.Equal(expected, tokens[0].ConstantValue);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("0", false)]
    public void Tokenize_NumericConstants_ConstantValue(string text, bool expected)
    {
        var tokens = Lexer.Tokenize(text);
        Assert.Equal(BooleanTokenKind.Constant, tokens[0].Kind);
        Assert.Equal(expected, tokens[0].ConstantValue);
    }

    [Fact]
    public void Tokenize_IdentifierWithDigitsAndUnderscore_OneToken()
    {
        var tokens = Lexer.Tokenize("x_123");
        Assert.Single(tokens);
        Assert.Equal(BooleanTokenKind.Identifier, tokens[0].Kind);
        Assert.Equal("x_123", tokens[0].Text);
    }

    [Fact]
    public void Tokenize_Whitespace_Skipped()
    {
        var tokens = Lexer.Tokenize("  a   &   b  ");
        Assert.Equal(3, tokens.Count);
    }

    [Fact]
    public void Tokenize_Positions_AreOneBased()
    {
        var tokens = Lexer.Tokenize("a & b");
        Assert.Equal(1, tokens[0].Position);
        Assert.Equal(3, tokens[1].Position);
        Assert.Equal(5, tokens[2].Position);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Tokenize_EmptyOrWhitespace_Throws(string formula)
    {
        Assert.Throws<BooleanFormulaException>(() => Lexer.Tokenize(formula));
    }

    [Theory]
    [InlineData("a # b")]
    [InlineData("a $ b")]
    [InlineData("a % b")]
    public void Tokenize_InvalidCharacter_ThrowsWithPosition(string formula)
    {
        var ex = Assert.Throws<BooleanFormulaException>(() => Lexer.Tokenize(formula));
        Assert.Contains("недопустимый символ", ex.Message);
    }
}
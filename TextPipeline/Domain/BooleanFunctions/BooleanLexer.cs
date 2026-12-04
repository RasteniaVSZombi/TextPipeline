namespace WpEngine.BooleanFunctions;

/// <summary>Выделяет переменные, константы, операции и скобки в булевой формуле.</summary>
public sealed class BooleanLexer
{
    public IReadOnlyList<BooleanToken> Tokenize(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
            throw new BooleanFormulaException(1, "формула пуста.");

        var tokens = new List<BooleanToken>();
        int i = 0;

        while (i < formula.Length)
        {
            char current = formula[i];
            if (char.IsWhiteSpace(current))
            {
                i++;
                continue;
            }

            int position = i + 1;

            if (i + 1 < formula.Length && formula.AsSpan(i, 2).SequenceEqual("->"))
            {
                tokens.Add(new(BooleanTokenKind.Implies, "->", position));
                i += 2;
                continue;
            }

            if (char.IsLetter(current) || current == '_')
            {
                int start = i++;
                while (i < formula.Length &&
                       (char.IsLetterOrDigit(formula[i]) || formula[i] == '_'))
                    i++;

                string text = formula[start..i];
                var kind = text.ToLowerInvariant() switch
                {
                    "not" => BooleanTokenKind.Not,
                    "and" => BooleanTokenKind.And,
                    "or" => BooleanTokenKind.Or,
                    "true" => BooleanTokenKind.Constant,
                    "false" => BooleanTokenKind.Constant,
                    _ => BooleanTokenKind.Identifier
                };
                bool? constant = kind == BooleanTokenKind.Constant
                    ? text.Equals("true", StringComparison.OrdinalIgnoreCase)
                    : null;
                tokens.Add(new(kind, text, position, constant));
                continue;
            }

            if (current is '0' or '1')
            {
                tokens.Add(new(BooleanTokenKind.Constant, current.ToString(), position, current == '1'));
                i++;
                continue;
            }

            BooleanToken? token = current switch
            {
                '!' or '¬' => new(BooleanTokenKind.Not, current.ToString(), position),
                '&' or '∧' => new(BooleanTokenKind.And, current.ToString(), position),
                '|' or '∨' => new(BooleanTokenKind.Or, current.ToString(), position),
                '^' or '⊕' => new(BooleanTokenKind.Xor, current.ToString(), position),
                '=' or '≡' => new(BooleanTokenKind.Equivalent, current.ToString(), position),
                '→' => new(BooleanTokenKind.Implies, current.ToString(), position),
                '(' => new(BooleanTokenKind.LeftParenthesis, current.ToString(), position),
                ')' => new(BooleanTokenKind.RightParenthesis, current.ToString(), position),
                _ => null
            };

            if (token is null)
                throw new BooleanFormulaException(position,
                    $"недопустимый символ «{current}».");

            tokens.Add(token);
            i++;
        }

        return tokens.AsReadOnly();
    }
}

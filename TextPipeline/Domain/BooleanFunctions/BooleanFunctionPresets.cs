using System.Numerics;

namespace WpEngine.BooleanFunctions;

/// <summary>Именованный пример с вычисленными данными для демонстрации.</summary>
public sealed class BooleanFunctionPreset
{
    public string Name { get; }
    public string Description { get; }
    public BooleanFunctionAnalysis? Analysis { get; }
    public BooleanFunctionAnalysis? ComparedAnalysis { get; }
    public BooleanEquivalenceResult? Equivalence { get; }
    public string? ExpectedDnf { get; }
    public string? ExpectedCnf { get; }

    internal BooleanFunctionPreset(
        string name,
        string description,
        BooleanFunctionAnalysis? analysis = null,
        BooleanFunctionAnalysis? comparedAnalysis = null,
        BooleanEquivalenceResult? equivalence = null,
        string? expectedDnf = null,
        string? expectedCnf = null)
    {
        Name = name;
        Description = description;
        Analysis = analysis;
        ComparedAnalysis = comparedAnalysis;
        Equivalence = equivalence;
        ExpectedDnf = expectedDnf;
        ExpectedCnf = expectedCnf;
    }
}

/// <summary>Обязательные демонстрации задания и пример из логики конвертера.</summary>
public static class BooleanFunctionPresetProvider
{
    private static readonly IReadOnlyList<BooleanFunctionPreset> Presets = CreatePresets();

    public static IReadOnlyList<BooleanFunctionPreset> GetAll() => Presets;

    public static BooleanFunctionPreset GetByName(string name) =>
        Presets.FirstOrDefault(preset => string.Equals(
            preset.Name, name, StringComparison.OrdinalIgnoreCase))
        ?? throw new KeyNotFoundException($"Пресет «{name}» не найден.");

    public static BooleanFunctionPreset NumberEleven => Presets[0];
    public static BooleanFunctionPreset Implication => Presets[1];
    public static BooleanFunctionPreset EquivalentFormulas => Presets[2];
    public static BooleanFunctionPreset ConverterDecision => Presets[3];

    private static IReadOnlyList<BooleanFunctionPreset> CreatePresets()
    {
        var service = new BooleanFunctionService();
        var number = service.AnalyzeNumber(3, new BigInteger(11), ["p", "q", "r"]);
        const string expectedDnf = "(¬p ∧ ¬q ∧ ¬r) ∨ (¬p ∧ ¬q ∧ r) ∨ (¬p ∧ q ∧ r)";
        const string expectedCnf =
            "(p ∨ ¬q ∨ r) ∧ (¬p ∨ q ∨ r) ∧ (¬p ∨ q ∨ ¬r) ∧ " +
            "(¬p ∨ ¬q ∨ r) ∧ (¬p ∨ ¬q ∨ ¬r)";

        var implication = service.AnalyzeFormula("(p ∨ q) → r");

        var equivalentLeft = service.AnalyzeFormula("(p ∧ q) ∨ (p ∧ ¬q)");
        var equivalentRight = service.AnalyzeFormula("p");
        var equivalent = BooleanEquivalenceComparer.Compare(
            equivalentLeft.Function, equivalentRight.Function);

        // Предусловие фильтра из приложения: строка задана и выбран хотя бы один тип символов.
        const string converterLeftFormula = "inputPresent ∧ (letters ∨ digits ∨ others)";
        const string converterRightFormula =
            "inputPresent ∧ ¬(¬letters ∧ ¬digits ∧ ¬others)";
        var converterLeft = service.AnalyzeFormula(converterLeftFormula);
        var converterRight = service.AnalyzeFormula(converterRightFormula);
        var converterEquivalence = BooleanEquivalenceComparer.Compare(
            converterLeft.Function, converterRight.Function);

        return Array.AsReadOnly(new[]
        {
            new BooleanFunctionPreset(
                "Функция по номеру",
                "n = 3, переменные p, q, r, номер функции 11.",
                analysis: number,
                expectedDnf: expectedDnf,
                expectedCnf: expectedCnf),
            new BooleanFunctionPreset(
                "Импликация",
                "Разбор формулы (p ∨ q) → r и раскрытие импликации по правилу ¬A ∨ B.",
                analysis: implication),
            new BooleanFunctionPreset(
                "Эквивалентность формул",
                "Сравнение (p ∧ q) ∨ (p ∧ ¬q) и p; контрнабора нет.",
                analysis: equivalentLeft,
                comparedAnalysis: equivalentRight,
                equivalence: equivalent),
            new BooleanFunctionPreset(
                "Логика конвертера: фильтрация",
                "Проверка предусловия: вход задан и выбран хотя бы один тип символов.",
                analysis: converterLeft,
                comparedAnalysis: converterRight,
                equivalence: converterEquivalence)
        });
    }
}

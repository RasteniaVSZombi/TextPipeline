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

/// <summary>
/// Обязательные демонстрации задания и сюжетные пресеты сценария «Текстовый конвертер».
/// </summary>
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

        // --- Пресет 1 (обязательный): функция по номеру, n = 3, num = 11 ---
        // Сюжетная трактовка: p — «вход пуст», q — «выбран тип символов»,
        // r — «в строке есть символы выбранного типа».
        var number = service.AnalyzeNumber(3, new BigInteger(11), ["p", "q", "r"]);
        const string expectedDnf = "(¬p ∧ ¬q ∧ ¬r) ∨ (¬p ∧ ¬q ∧ r) ∨ (¬p ∧ q ∧ r)";
        const string expectedCnf =
            "(p ∨ ¬q ∨ r) ∧ (¬p ∨ q ∨ r) ∧ (¬p ∨ q ∨ ¬r) ∧ " +
            "(¬p ∨ ¬q ∨ r) ∧ (¬p ∨ ¬q ∨ ¬r)";

        // --- Пресет 2 (обязательный): импликация ---
        // Сюжетная трактовка: p — «выбраны буквы», q — «выбраны цифры»,
        // r — «во входе есть символы выбранных типов».
        // Постусловие-согласованность фильтра: выбранный тип обязан присутствовать во входе.
        var implication = service.AnalyzeFormula("(p ∨ q) → r");

        // --- Пресет 3 (обязательный): эквивалентность формул ---
        // Сюжетная трактовка: p — «строка задана», q — «выбран тип символов».
        // Вывод: предусловие не зависит от выбора типа — «выбор чекбоксов не влияет на доступ».
        var equivalentLeft = service.AnalyzeFormula("(p ∧ q) ∨ (p ∧ ¬q)");
        var equivalentRight = service.AnalyzeFormula("p");
        var equivalent = BooleanEquivalenceComparer.Compare(
            equivalentLeft.Function, equivalentRight.Function);

        // --- Пресет 4 (сюжетный): фильтрация, де Морган ---
        // Предусловие: вход задан и выбран хотя бы один тип символов.
        const string converterLeftFormula = "inputPresent ∧ (letters ∨ digits ∨ others)";
        const string converterRightFormula =
            "inputPresent ∧ ¬(¬letters ∧ ¬digits ∧ ¬others)";
        var converterLeft = service.AnalyzeFormula(converterLeftFormula);
        var converterRight = service.AnalyzeFormula(converterRightFormula);
        var converterEquivalence = BooleanEquivalenceComparer.Compare(
            converterLeft.Function, converterRight.Function);

        // --- Пресет 5 (сюжетный): нормализация, де Морган для постусловия ---
        // hasLeading — «были ведущие пробелы», hasTrailing — «были концевые».
        // Постусловие «пробелов по краям нет»: ¬(A∨B) ≡ ¬A∧¬B.
        var normalizationLeft = service.AnalyzeFormula("¬(hasLeading ∨ hasTrailing)");
        var normalizationRight = service.AnalyzeFormula("¬hasLeading ∧ ¬hasTrailing");
        var normalizationEquivalence = BooleanEquivalenceComparer.Compare(
            normalizationLeft.Function, normalizationRight.Function);

        // --- Пресет 6 (сюжетный): маска, разворот импликации ---
        // maskSet — «маска задана», lengthsMatch — «длины строки и маски совпадают»,
        // hasPlaceholder — «в маске есть символ #».
        // Условие применимости: «если маска задана, то длины совпадают и есть место подстановки».
        var maskLeft = service.AnalyzeFormula("maskSet → (lengthsMatch ∧ hasPlaceholder)");
        var maskRight = service.AnalyzeFormula("¬maskSet ∨ (lengthsMatch ∧ hasPlaceholder)");
        var maskEquivalence = BooleanEquivalenceComparer.Compare(
            maskLeft.Function, maskRight.Function);

        // --- Пресет 7 (сюжетный): фильтрация, поглощение ---
        // В условии фильтра проверка «вход задан» повторяется дважды: напрямую и
        // внутри ветки «вход задан или есть символы выбранного типа». Поглощение
        // A ∧ (A ∨ B) ≡ A убирает дублирующую проверку. Тождество строгое —
        // эквивалентность выполняется на всех наборах, без оговорок о предмете.
        var simplificationLeft = service.AnalyzeFormula(
            "inputPresent ∧ (inputPresent ∨ hasAllowedChars)");
        var simplificationRight = service.AnalyzeFormula("inputPresent");
        var simplificationEquivalence = BooleanEquivalenceComparer.Compare(
            simplificationLeft.Function, simplificationRight.Function);


        return Array.AsReadOnly(new[]
        {
            new BooleanFunctionPreset(
                "Функция по номеру",
                "n = 3, num = 11 (эталон задания). Сюжет: p — «вход пуст», " +
                "q — «выбран тип», r — «есть символы типа»; тогда f = ¬p ∧ (q→r) — «обработка доступна».",
                analysis: number,
                expectedDnf: expectedDnf,
                expectedCnf: expectedCnf),
            new BooleanFunctionPreset(
                "Импликация",
                "(p ∨ q) → r. Сюжет фильтрации: если выбраны буквы или цифры, " +
                "во входе обязаны быть символы этих типов. Разворот: ¬(p∨q)∨r — де Морган.",
                analysis: implication),
            new BooleanFunctionPreset(
                "Эквивалентность формул",
                "(p ∧ q) ∨ (p ∧ ¬q) ≡ p. Сюжет: строка задана и (выбран тип или не выбран) — " +
                "выбор чекбоксов не влияет на доступность операции.",
                analysis: equivalentLeft,
                comparedAnalysis: equivalentRight,
                equivalence: equivalent),
            new BooleanFunctionPreset(
                "Логика конвертера: фильтрация",
                "Предусловие фильтра двумя записями: «вход задан и выбран хотя бы один тип» " +
                "и её де-морганова форма. Контрнабора нет.",
                analysis: converterLeft,
                comparedAnalysis: converterRight,
                equivalence: converterEquivalence),
            new BooleanFunctionPreset(
                "Логика конвертера: нормализация",
                "Постусловие «пробелов по краям нет»: ¬(hasLeading ∨ hasTrailing) ≡ " +
                "¬hasLeading ∧ ¬hasTrailing. Де Морган для постусловия операции нормализации.",
                analysis: normalizationLeft,
                comparedAnalysis: normalizationRight,
                equivalence: normalizationEquivalence),
            new BooleanFunctionPreset(
                "Логика конвертера: маска",
                "Применимость маски: maskSet → (lengthsMatch ∧ hasPlaceholder) ≡ " +
                "¬maskSet ∨ (lengthsMatch ∧ hasPlaceholder). Разворот импликации по правилу ¬A∨B.",
                analysis: maskLeft,
                comparedAnalysis: maskRight,
                equivalence: maskEquivalence),
            new BooleanFunctionPreset(
                "Логика конвертера: упрощение фильтра",
                "Поглощение: inputPresent ∧ (inputPresent ∨ hasAllowedChars) ≡ inputPresent. " +
                "Проверка «вход задан» дублируется в условии фильтра — второе вхождение избыточно, " +
                "упрощение строгое и проверяется по всем наборам.",
                analysis: simplificationLeft,
                comparedAnalysis: simplificationRight,
                equivalence: simplificationEquivalence)

        });
    }
}

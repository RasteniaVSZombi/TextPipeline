namespace WpEngine.Loops;

public static class LoopStrategies
{
    public static LoopStrategy PrefixSum { get; } = new()
    {
        Mode = LoopMode.PrefixSum,
        Name = "Суммарная длина слов",

        Pre = "n >= 0 && j == 0 && res == 0",

        Invariant = "res == prefixSum && 0 <= j && j <= n",

        Post = "res == totalSum",

        Variant = "n - j",

        Guard = "j < n",

        Body = """
            res := res + x
            j := j + 1
            """,

        PreExplanation =
            "До начала цикла индекс равен нулю, " +
            "накопитель равен нулю, длина массива неотрицательна.",

        InvariantExplanation =
            "res равен сумме первых j слов текста. " +
            "Индекс находится в диапазоне от 0 до n.",

        PostExplanation =
            "После обработки всего текста накопитель равен суммарной длине всех слов.",

        VariantExplanation =
            "n - j — количество необработанных слов. " +
            "Оно уменьшается на единицу.",

        BodyExplanation =
            "К накопленной длине прибавляется длина очередного слова, " +
            "затем счётчик обработанных слов увеличивается."
    };

    public static LoopStrategy CountGreaterThanT { get; } = new()
    {
        Mode = LoopMode.CountGreaterThanThreshold,
        Name = "Счётчик длинных слов",

        Pre = "n >= 0 && j == 0 && res == 0",

        Invariant = "res == prefixCount && 0 <= j && j <= n",

        Post = "res == totalCount",

        Variant = "n - j",

        Guard = "j < n",

        Body = """
            if x > T then
            res := res + 1
            else
            res := res
            end
            j := j + 1
            """,

        PreExplanation =
            "Индекс и счётчик начинаются с нуля.",

        InvariantExplanation =
            "res равен количеству слов среди первых j элементов, " +
            "длины которых строго больше T символов.",

        PostExplanation =
            "После обработки всего текста res равен количеству длинных слов, " +
            "количество символов которых строго больших T.",

        VariantExplanation =
            "n - j — количество ещё не обработанных слов. " +
            "Оно уменьшается на каждой итерации.",

        BodyExplanation =
            "Если очередное слово длиннее T, счётчик увеличивается. " +
            "После этого индекс увеличивается."
    };

    public static LoopStrategy PrefixMax { get; } = new()
    {
        Mode = LoopMode.PrefixMax,
        Name = "Самое длинное слово",

        Pre = "n >= 1 && j == 1 && res == first",

        Invariant = "res == prefixMax && 1 <= j && j <= n",

        Post = "res == totalMax",

        Variant = "n - j",

        Guard = "j < n",

        Body = """
            if x > res then
            res := x
            else
            res := res
            end
            j := j + 1
            """,

        PreExplanation =
            "Текст непустой. Первое слово уже обработано: " +
            "j равно 1, res равен A[0].",

        InvariantExplanation =
            "res равен длине самого длинного слова среди первых j слов текста.",

        PostExplanation =
            "После обработки всего текста res равен длине самого длинного слова.",

        VariantExplanation =
            "n - j — количество необработанных слов. " +
            "Оно уменьшается на каждой итерации.",

        BodyExplanation =
            "Если текущее слово длиннее накопленного максимума, " +
            "он становится новым максимумом."
    };

    public static IReadOnlyList<LoopStrategy> All { get; } =
        new[]
        {
            PrefixSum,
            CountGreaterThanT,
            PrefixMax
        };

    public static LoopStrategy Get(LoopMode mode)
    {
        return All.Single(strategy => strategy.Mode == mode);
    }
}
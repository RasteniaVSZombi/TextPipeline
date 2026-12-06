using System;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Windows;
using System.Windows.Input;
using WpEngine.BooleanFunctions;

namespace TextPipeline.ViewModels;

public sealed class BooleanFunctionsViewModel : ObservableObject
{
    /// <summary>Пояснение знаков операций словами по-русски (п. 7 задания).</summary>
    public const string OperatorsLegend =
        "! или not — отрицание (не);   & или and — конъюнкция (и);   " +
        "| или or — дизъюнкция (или);   ^ — сложение по модулю два " +
        "(исключающее или);   -> — импликация (если … то);   " +
        "= — эквивалентность (тогда и только тогда).";

    /// <summary>Порог, с которого появляется предупреждение о сложности O(2^n).</summary>
    public const int ComplexityWarningThreshold = 10;

    private readonly BooleanFunctionCommands _commands = new();

    public ObservableCollection<BooleanTruthRowViewModel> TruthRows { get; } = new();

    public ObservableCollection<BooleanFunctionPreset> Presets { get; } =
        new(BooleanFunctionPresetProvider.GetAll());

    private IReadOnlyList<string> _truthColumns = Array.Empty<string>();
    public IReadOnlyList<string> TruthColumns
    {
        get => _truthColumns;
        private set => Set(ref _truthColumns, value);
    }

    // ===== Видимость блоков результатов: каждая кнопка отвечает за свой блок =====

    private bool _isTableVisible;
    public bool IsTableVisible
    {
        get => _isTableVisible;
        private set => Set(ref _isTableVisible, value);
    }

    private bool _isDnfVisible;
    public bool IsDnfVisible
    {
        get => _isDnfVisible;
        private set => Set(ref _isDnfVisible, value);
    }

    private bool _isCnfVisible;
    public bool IsCnfVisible
    {
        get => _isCnfVisible;
        private set => Set(ref _isCnfVisible, value);
    }

    // ===== Вводы (без стартовых значений) =====

    private string _functionNumber = "";
    public string FunctionNumber
    {
        get => _functionNumber;
        set => Set(ref _functionNumber, value);
    }

    private string _variableCount = "";
    public string VariableCount
    {
        get => _variableCount;
        set => Set(ref _variableCount, value);
    }

    private string _formula = "";
    public string Formula
    {
        get => _formula;
        set => Set(ref _formula, value);
    }

    private string _compareLeft = "";
    public string CompareLeft
    {
        get => _compareLeft;
        set => Set(ref _compareLeft, value);
    }

    private string _compareRight = "";
    public string CompareRight
    {
        get => _compareRight;
        set => Set(ref _compareRight, value);
    }

    private string _compareVariableCount = "";
    public string CompareVariableCount
    {
        get => _compareVariableCount;
        set => Set(ref _compareVariableCount, value);
    }

    private string _compareFunctionNumber = "";
    public string CompareFunctionNumber
    {
        get => _compareFunctionNumber;
        set => Set(ref _compareFunctionNumber, value);
    }

    private string _compareNumberLeft = "";
    public string CompareNumberLeft
    {
        get => _compareNumberLeft;
        set => Set(ref _compareNumberLeft, value);
    }

    private string _compareNumberRight = "";
    public string CompareNumberRight
    {
        get => _compareNumberRight;
        set => Set(ref _compareNumberRight, value);
    }

    // ===== Выводы =====

    private string _result = "Введите n и номер функции или формулу и нажмите кнопку.";
    public string Result
    {
        get => _result;
        private set => Set(ref _result, value);
    }

    private string _errorMessage = "";
    public string ErrorMessage
    {
        get => _errorMessage;
        private set => Set(ref _errorMessage, value);
    }

    private string _dnf = "";
    public string Dnf
    {
        get => _dnf;
        private set => Set(ref _dnf, value);
    }

    private string _cnf = "";
    public string Cnf
    {
        get => _cnf;
        private set => Set(ref _cnf, value);
    }

    private string _expanded = "";
    public string Expanded
    {
        get => _expanded;
        private set => Set(ref _expanded, value);
    }

    private string _complexity = "";
    public string Complexity
    {
        get => _complexity;
        private set => Set(ref _complexity, value);
    }

    private string _warning = "";
    public string Warning
    {
        get => _warning;
        private set => Set(ref _warning, value);
    }

    private BooleanFunctionPreset? _selectedPreset;
    public BooleanFunctionPreset? SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            if (Set(ref _selectedPreset, value) && value is not null)
                LoadPreset(value);
        }
    }

    // ===== Команды =====

    public ICommand AnalyzeNumberTableCommand { get; }
    public ICommand AnalyzeNumberDnfCommand { get; }
    public ICommand AnalyzeNumberCnfCommand { get; }
    public ICommand AnalyzeFormulaCommand { get; }
    public ICommand CompareCommand { get; }
    public ICommand CompareNumberWithFormulaCommand { get; }
    public ICommand CompareNumbersCommand { get; }
    public ICommand CopyDnfCommand { get; }
    public ICommand CopyCnfCommand { get; }

    public BooleanFunctionsViewModel()
    {
        AnalyzeNumberTableCommand = new RelayCommand(AnalyzeNumberTable);
        AnalyzeNumberDnfCommand = new RelayCommand(AnalyzeNumberDnf);
        AnalyzeNumberCnfCommand = new RelayCommand(AnalyzeNumberCnf);
        AnalyzeFormulaCommand = new RelayCommand(AnalyzeFormula);
        CompareCommand = new RelayCommand(Compare);
        CompareNumberWithFormulaCommand = new RelayCommand(CompareNumberWithFormula);
        CompareNumbersCommand = new RelayCommand(CompareNumbers);
        CopyDnfCommand = new RelayCommand(CopyDnf);
        CopyCnfCommand = new RelayCommand(CopyCnf);
    }

    #region Команды: по номеру, каждая кнопка — свой блок

    private void AnalyzeNumberTable()
    {
        try
        {
            ResetMessages();
            var analysis = AnalyzeNumberInputs();
            ShowRows(analysis);
            IsTableVisible = true;
            IsDnfVisible = false;
            IsCnfVisible = false;
            Complexity = "";
            Result = $"Таблица истинности: переменных {analysis.Function.Variables.Count}, " +
                     $"наборов {analysis.Function.RowCount}, " +
                     $"номер функции {analysis.FunctionNumber}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void AnalyzeNumberDnf()
    {
        try
        {
            ResetMessages();
            var analysis = AnalyzeNumberInputs();
            ShowRows(analysis);
            Dnf = analysis.NormalForms.Dnf;
            IsTableVisible = false;
            IsDnfVisible = true;
            IsCnfVisible = false;
            SetComplexity(analysis);
            Result = $"ДНФ построена по строкам, где f = 1. Номер функции {analysis.FunctionNumber}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void AnalyzeNumberCnf()
    {
        try
        {
            ResetMessages();
            var analysis = AnalyzeNumberInputs();
            ShowRows(analysis);
            Cnf = analysis.NormalForms.Cnf;
            IsTableVisible = false;
            IsDnfVisible = false;
            IsCnfVisible = true;
            SetComplexity(analysis);
            Result = $"КНФ построена по строкам, где f = 0. Номер функции {analysis.FunctionNumber}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    #endregion

    #region Команды: по формуле и сравнение

    private void AnalyzeFormula()
    {
        try
        {
            ResetMessages();
            var analysis = _commands.AnalyzeFormula(Formula);
            ShowAll(analysis);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void Compare()
    {
        try
        {
            ResetMessages();
            var comparison = _commands.CompareFormulas(CompareLeft, CompareRight);
            Result = comparison.Equivalent
                ? "Функции эквивалентны: контр-слова нет."
                : "Функции НЕ эквивалентны. Контр-слово: " + FormatCounterexample(comparison);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void CompareNumberWithFormula()
    {
        try
        {
            ResetMessages();
            int count = ParseInt(CompareVariableCount, "число переменных");
            BigInteger number = ParseBigInteger(CompareFunctionNumber, "номер функции");

            var formulaAnalysis = _commands.AnalyzeFormula(CompareRight);
            var names = formulaAnalysis.Function.Variables;
            if (names.Count != count)
                throw new ArgumentException(
                    $"Формула содержит {names.Count} переменных " +
                    $"({string.Join(", ", names)}), а номер задан для {count}. " +
                    "Число переменных должно совпадать с числом переменных формулы.");

            var numberAnalysis = _commands.AnalyzeByNumber(count, number, names);
            var comparison = _commands.Compare(
                numberAnalysis.Function, formulaAnalysis.Function);

            Result = comparison.Equivalent
                ? "Функции эквивалентны: контр-слова нет."
                : "Функции НЕ эквивалентны. Контр-слово: " + FormatCounterexample(comparison);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void CompareNumbers()
    {
        try
        {
            ResetMessages();
            int count = ParseInt(CompareVariableCount, "число переменных");
            BigInteger leftNumber = ParseBigInteger(CompareNumberLeft, "номер первой функции");
            BigInteger rightNumber = ParseBigInteger(CompareNumberRight, "номер второй функции");

            var comparison = _commands.Compare(
                _commands.AnalyzeByNumber(count, leftNumber).Function,
                _commands.AnalyzeByNumber(count, rightNumber).Function);

            Result = comparison.Equivalent
                ? "Функции эквивалентны: контр-слова нет."
                : "Функции НЕ эквивалентны. Контр-слово: " + FormatCounterexample(comparison);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void CopyDnf()
    {
        if (!string.IsNullOrEmpty(Dnf))
            Clipboard.SetText(Dnf);
    }

    private void CopyCnf()
    {
        if (!string.IsNullOrEmpty(Cnf))
            Clipboard.SetText(Cnf);
    }

    #endregion

    #region Пресеты: заполняют все поля всех вкладок и запускают демонстрацию

    private void LoadPreset(BooleanFunctionPreset preset)
    {
        ResetMessages();

        var analysis = preset.Analysis;
        if (analysis is null)
            return;

        int n = analysis.Function.Variables.Count;
        BigInteger num = ToFunctionNumber(analysis);

        // Общие поля: номер всегда вычисляем из таблицы, чтобы он был корректен и для формул.
        VariableCount = n.ToString();
        FunctionNumber = num.ToString();
        Formula = analysis.Function.SourceFormula ?? analysis.NormalForms.Dnf;
        CompareVariableCount = n.ToString();
        CompareFunctionNumber = num.ToString();
        CompareNumberLeft = num.ToString();

        if (preset.Equivalence is not null && preset.ComparedAnalysis is not null)
        {
            // Сравнительный пресет: заполняем обе стороны сравнения
            // и номера обеих функций (у эквивалентных функций они равны).
            var right = preset.ComparedAnalysis;
            BigInteger rightNum = ToFunctionNumber(right);

            CompareLeft = analysis.Function.SourceFormula ?? analysis.NormalForms.Dnf;
            CompareRight = right.Function.SourceFormula ?? right.NormalForms.Dnf;
            CompareFunctionNumber = rightNum.ToString();
            CompareNumberRight = rightNum.ToString();

            Compare();
            return;
        }

        // Обычный пресет: левая сторона сравнения — та же функция, правая очищена.
        CompareLeft = Formula;
        CompareRight = "";
        CompareNumberRight = num.ToString();

        ShowAll(analysis);
    }

    #endregion

    #region Внутренние методы

    private BooleanFunctionAnalysis AnalyzeNumberInputs()
    {
        int count = ParseInt(VariableCount, "число переменных");
        BigInteger number = ParseBigInteger(FunctionNumber, "номер функции");
        return _commands.AnalyzeByNumber(count, number);
    }

    /// <summary>Номер функции по её таблице: num = сумма f(t)·2^t.</summary>
    private static BigInteger ToFunctionNumber(BooleanFunctionAnalysis analysis)
    {
        BigInteger number = BigInteger.Zero;
        for (int t = 0; t < analysis.Function.RowCount; t++)
            if (analysis.Function.Values[t])
                number += BigInteger.One << t;
        return number;
    }

    private void ShowRows(BooleanFunctionAnalysis analysis)
    {
        TruthRows.Clear();
        foreach (var row in analysis.TruthTable.Rows)
            TruthRows.Add(new BooleanTruthRowViewModel(row));
        TruthColumns = analysis.Function.Variables;

        Warning = analysis.Function.Variables.Count >= ComplexityWarningThreshold
            ? $"Внимание: {analysis.Function.Variables.Count} переменных — " +
              $"{analysis.Function.RowCount} наборов; число наборов растёт как 2^n, " +
              "построение может занять время."
            : "";
    }

    /// <summary>Показывает сразу все блоки: таблица, ДНФ, КНФ, развёрнутая формула.</summary>
    private void ShowAll(BooleanFunctionAnalysis analysis)
    {
        ShowRows(analysis);
        Dnf = analysis.NormalForms.Dnf;
        Cnf = analysis.NormalForms.Cnf;
        Expanded = analysis.Function.ExpandedFormula
                   ?? analysis.Function.SourceFormula
                   ?? "";
        IsTableVisible = true;
        IsDnfVisible = true;
        IsCnfVisible = true;
        SetComplexity(analysis);
        Result = $"Переменных: {analysis.Function.Variables.Count}; " +
                 $"наборов: {analysis.Function.RowCount}; " +
                 $"номер: {ToFunctionNumber(analysis)}.";
    }

    private void SetComplexity(BooleanFunctionAnalysis analysis)
    {
        var complexity = analysis.NormalForms.Complexity;
        Complexity =
            $"ДНФ: литералов {complexity.DnfLiteralCount}, " +
            $"конъюнктов {complexity.DnfConjunctionCount}\n" +
            $"КНФ: литералов {complexity.CnfLiteralCount}, " +
            $"дизъюнктов {complexity.CnfDisjunctionCount}\n" +
            $"Всего литералов: {complexity.TotalLiteralCount}";
    }

    private static string FormatCounterexample(BooleanEquivalenceResult comparison)
    {
        var counterexample = comparison.Counterexample!;
        return $"набор ({counterexample.FormatAssignment()}): " +
               $"левая функция даёт {Bit(counterexample.LeftValue)}, " +
               $"правая — {Bit(counterexample.RightValue)}.";
    }

    private static string Bit(bool value) => value ? "1" : "0";

    private void ResetMessages() => ErrorMessage = "";

    private static int ParseInt(string text, string fieldName)
    {
        if (!int.TryParse(text, out int value))
            throw new ArgumentException($"Некорректное {fieldName}: «{text}».");
        return value;
    }

    private static BigInteger ParseBigInteger(string text, string fieldName)
    {
        if (!BigInteger.TryParse(text, out BigInteger value))
            throw new ArgumentException($"Некорректный {fieldName}: «{text}».");
        return value;
    }

    #endregion
}

/// <summary>
/// Строка таблицы истинности для привязки: доступ к значениям переменных
/// по имени через индексатор (Binding вида [p]), флаги подсветки строк ДНФ/КНФ.
/// </summary>
public sealed class BooleanTruthRowViewModel
{
    private readonly IReadOnlyDictionary<string, bool> _assignment;

    public int Index { get; }
    public bool Value { get; }

    public bool IsDnfRow => Value;
    public bool IsCnfRow => !Value;

    public string RowIndexText => Index.ToString();
    public string ValueText => Value ? "1" : "0";

    public BooleanTruthRowViewModel(BooleanTruthRow row)
    {
        Index = row.Index;
        Value = row.Value;
        _assignment = row.Assignment;
    }

    public string this[string variable] =>
        _assignment.TryGetValue(variable, out bool value) ? (value ? "1" : "0") : "";
}

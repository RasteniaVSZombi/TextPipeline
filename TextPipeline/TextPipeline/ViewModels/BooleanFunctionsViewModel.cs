using System;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Windows;
using System.Windows.Input;
using WpEngine.BooleanFunctions;

namespace TextPipeline.ViewModels;

public sealed class BooleanFunctionsViewModel : ObservableObject
{
    private readonly BooleanFunctionService _service = new();

    public ObservableCollection<BooleanTruthRow> TruthRows { get; } = new();

    public ObservableCollection<BooleanFunctionPreset> Presets { get; } =
        new(BooleanFunctionPresetProvider.GetAll());

    private string _functionNumber = "11";
    public string FunctionNumber
    {
        get => _functionNumber;
        set => Set(ref _functionNumber, value);
    }

    private string _variableCount = "3";
    public string VariableCount
    {
        get => _variableCount;
        set => Set(ref _variableCount, value);
    }

    private string _formula = "(p ∧ q) ∨ (p ∧ ¬q)";
    public string Formula
    {
        get => _formula;
        set => Set(ref _formula, value);
    }

    private string _compareLeft = "(p ∧ q) ∨ (p ∧ ¬q)";
    public string CompareLeft
    {
        get => _compareLeft;
        set => Set(ref _compareLeft, value);
    }

    private string _compareRight = "p";
    public string CompareRight
    {
        get => _compareRight;
        set => Set(ref _compareRight, value);
    }

    private string _compareVariableCount = "3";
    public string CompareVariableCount
    {
        get => _compareVariableCount;
        set => Set(ref _compareVariableCount, value);
    }

    private string _compareFunctionNumber = "11";
    public string CompareFunctionNumber
    {
        get => _compareFunctionNumber;
        set => Set(ref _compareFunctionNumber, value);
    }

    private string _compareNumberLeft = "11";
    public string CompareNumberLeft
    {
        get => _compareNumberLeft;
        set => Set(ref _compareNumberLeft, value);
    }

    private string _compareNumberRight = "12";
    public string CompareNumberRight
    {
        get => _compareNumberRight;
        set => Set(ref _compareNumberRight, value);
    }

    private string _result = "Введите номер функции или формулу.";
    public string Result
    {
        get => _result;
        set => Set(ref _result, value);
    }

    private string _dnf = "";
    public string Dnf
    {
        get => _dnf;
        set => Set(ref _dnf, value);
    }

    private string _cnf = "";
    public string Cnf
    {
        get => _cnf;
        set => Set(ref _cnf, value);
    }

    private string _expanded = "";
    public string Expanded
    {
        get => _expanded;
        set => Set(ref _expanded, value);
    }

    private string _complexity = "";
    public string Complexity
    {
        get => _complexity;
        set => Set(ref _complexity, value);
    }

    private string _warning = "";
    public string Warning
    {
        get => _warning;
        set => Set(ref _warning, value);
    }

    private BooleanFunctionPreset? _selectedPreset;
    public BooleanFunctionPreset? SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            if (Set(ref _selectedPreset, value) && value?.Analysis != null)
            {
                Formula = value.Analysis.Function.SourceFormula
                          ?? value.Analysis.Function.ExpandedFormula
                          ?? Formula;
            }
        }
    }

    public ICommand AnalyzeNumberCommand { get; }
    public ICommand AnalyzeFormulaCommand { get; }
    public ICommand CompareCommand { get; }
    public ICommand CompareNumberWithFormulaCommand { get; }
    public ICommand CompareNumbersCommand { get; }
    public ICommand CopyDnfCommand { get; }
    public ICommand CopyCnfCommand { get; }

    public BooleanFunctionsViewModel()
    {
        AnalyzeNumberCommand = new RelayCommand(AnalyzeNumber);
        AnalyzeFormulaCommand = new RelayCommand(AnalyzeFormula);
        CompareCommand = new RelayCommand(Compare);
        CompareNumberWithFormulaCommand =
            new RelayCommand(CompareNumberWithFormula);
        CompareNumbersCommand = new RelayCommand(CompareNumbers);

        CopyDnfCommand = new RelayCommand(() => Clipboard.SetText(Dnf));
        CopyCnfCommand = new RelayCommand(() => Clipboard.SetText(Cnf));
    }

    private void Show(BooleanFunctionAnalysis analysis)
    {
        TruthRows.Clear();

        foreach (var row in analysis.TruthTable.Rows)
            TruthRows.Add(row);

        Dnf = analysis.NormalForms.Dnf;
        Cnf = analysis.NormalForms.Cnf;

        Expanded = analysis.Function.ExpandedFormula
                   ?? analysis.Function.SourceFormula
                   ?? "";

        Result = $"Переменных: {analysis.Function.Variables.Count}; " +
                 $"наборов: {analysis.Function.RowCount}; " +
                 $"номер: {analysis.FunctionNumber?.ToString() ?? "—"}";

        var complexity = analysis.NormalForms.Complexity;

        Complexity =
            $"ДНФ: литералов {complexity.DnfLiteralCount}, " +
            $"конъюнктов {complexity.DnfConjunctionCount}\n" +
            $"КНФ: литералов {complexity.CnfLiteralCount}, " +
            $"дизъюнктов {complexity.CnfDisjunctionCount}\n" +
            $"Всего литералов: {complexity.TotalLiteralCount}";

        Warning = analysis.Function.Variables.Count >= 10
            ? $"Внимание: {analysis.Function.Variables.Count} переменных, " +
              $"{analysis.Function.RowCount} наборов. " +
              "Вычисление таблицы истинности может занять время."
            : "";
    }

    private void AnalyzeNumber()
    {
        try
        {
            if (!int.TryParse(VariableCount, out int count))
                throw new ArgumentException("Некорректное число переменных.");

            if (!BigInteger.TryParse(FunctionNumber, out BigInteger number))
                throw new ArgumentException("Некорректный номер функции.");

            Show(_service.AnalyzeNumber(count, number));
        }
        catch (Exception ex)
        {
            Result = ex.Message;
        }
    }

    private void AnalyzeFormula()
    {
        try
        {
            Show(_service.AnalyzeFormula(Formula));
        }
        catch (Exception ex)
        {
            Result = ex.Message;
        }
    }

    private void Compare()
    {
        try
        {
            var comparison = BooleanEquivalenceComparer.CompareFormulas(
                CompareLeft,
                CompareRight,
                _service);

            Result = comparison.Equivalent
                ? "Функции эквивалентны."
                : $"Функции НЕ эквивалентны. Контрпример: " +
                  $"{comparison.Counterexample?.FormatAssignment()}";
        }
        catch (Exception ex)
        {
            Result = ex.Message;
        }
    }

    private void CompareNumberWithFormula()
    {
        try
        {
            if (!int.TryParse(CompareVariableCount, out int count))
                throw new ArgumentException("Некорректное число переменных.");

            if (!BigInteger.TryParse(
                    CompareFunctionNumber,
                    out BigInteger number))
                throw new ArgumentException("Некорректный номер функции.");

            var numberAnalysis = _service.AnalyzeNumber(count, number);
            var formulaAnalysis = _service.AnalyzeFormula(CompareRight);

            var comparison = BooleanEquivalenceComparer.Compare(
                numberAnalysis.Function,
                formulaAnalysis.Function);

            Result = comparison.Equivalent
                ? "Функции эквивалентны."
                : $"Функции НЕ эквивалентны. Контрпример: " +
                  $"{comparison.Counterexample?.FormatAssignment()}";
        }
        catch (Exception ex)
        {
            Result = ex.Message;
        }
    }

    private void CompareNumbers()
    {
        try
        {
            if (!int.TryParse(CompareVariableCount, out int count))
                throw new ArgumentException("Некорректное число переменных.");

            if (!BigInteger.TryParse(
                    CompareNumberLeft,
                    out BigInteger leftNumber))
                throw new ArgumentException("Некорректный номер первой функции.");

            if (!BigInteger.TryParse(
                    CompareNumberRight,
                    out BigInteger rightNumber))
                throw new ArgumentException("Некорректный номер второй функции.");

            var left = _service.AnalyzeNumber(count, leftNumber);
            var right = _service.AnalyzeNumber(count, rightNumber);

            var comparison = BooleanEquivalenceComparer.Compare(
                left.Function,
                right.Function);

            Result = comparison.Equivalent
                ? "Функции эквивалентны."
                : $"Функции НЕ эквивалентны. Контрпример: " +
                  $"{comparison.Counterexample?.FormatAssignment()}";
        }
        catch (Exception ex)
        {
            Result = ex.Message;
        }
    }
}
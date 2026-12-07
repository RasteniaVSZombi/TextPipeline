using System.Linq;
using System.Numerics;
using TextPipeline.ViewModels;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты ViewModel вкладок «По номеру», «По формуле», «Сравнение».</summary>
public class BooleanFunctionsViewModelTests
{
    #region Вкладка «По номеру»
    [Fact]
    public void AnalyzeNumberTable_ValidInput_BuildsEightRows()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "3", FunctionNumber = "11" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        Assert.True(vm.IsTableVisible);
        Assert.False(vm.IsDnfVisible);
        Assert.False(vm.IsCnfVisible);
        Assert.Equal(8, vm.TruthRows.Count);
        Assert.Equal(["x1", "x2", "x3"], vm.TruthColumns);
        Assert.Contains("Таблица истинности", vm.Result);
        Assert.Equal("", vm.ErrorMessage);
    }

    [Fact]
    public void AnalyzeNumberTable_RowViewModels_IndexerAndFlags()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "2", FunctionNumber = "11" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        // Номер 11 для 2 переменных: столбец [1,1,0,1].
        Assert.Equal("1", vm.TruthRows[0].ValueText);
        Assert.Equal("0", vm.TruthRows[2].ValueText);
        Assert.True(vm.TruthRows[0].IsDnfRow);
        Assert.False(vm.TruthRows[2].IsDnfRow);
        Assert.True(vm.TruthRows[2].IsCnfRow);
        // Строка 2 = набор (x1=1, x2=0).
        Assert.Equal("1", vm.TruthRows[2]["x1"]);
        Assert.Equal("0", vm.TruthRows[2]["x2"]);
    }

    [Fact]
    public void AnalyzeNumberDnf_ValidInput_ShowsDnfBlock()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "3", FunctionNumber = "11" };
        vm.AnalyzeNumberDnfCommand.Execute(null);

        Assert.True(vm.IsDnfVisible);
        Assert.False(vm.IsTableVisible);
        Assert.Contains("∧", vm.Dnf);
        Assert.Contains("ДНФ построена", vm.Result);
        Assert.Contains("ДНФ:", vm.Complexity);
    }

    [Fact]
    public void AnalyzeNumberCnf_ValidInput_ShowsCnfBlock()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "3", FunctionNumber = "11" };
        vm.AnalyzeNumberCnfCommand.Execute(null);

        Assert.True(vm.IsCnfVisible);
        Assert.False(vm.IsDnfVisible);
        Assert.Contains("∨", vm.Cnf);
        Assert.Contains("КНФ построена", vm.Result);
    }

    [Fact]
    public void AnalyzeNumberTable_InvalidVariableCount_SetsErrorMessage()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "abc", FunctionNumber = "11" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        Assert.Contains("Некорректное число переменных", vm.ErrorMessage);
        Assert.Empty(vm.TruthRows);
    }

    [Fact]
    public void AnalyzeNumberTable_NumberOutOfRange_SetsErrorMessage()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "2", FunctionNumber = "999" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        Assert.Contains("диапазон", vm.ErrorMessage);
    }

    [Fact]
    public void AnalyzeNumberTable_LargeN_SetsWarning()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "10", FunctionNumber = "0" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        Assert.Contains("2^n", vm.Warning);
    }

    [Fact]
    public void AnalyzeNumberTable_SmallN_NoWarning()
    {
        var vm = new BooleanFunctionsViewModel { VariableCount = "3", FunctionNumber = "11" };
        vm.AnalyzeNumberTableCommand.Execute(null);

        Assert.Equal("", vm.Warning);
    }
    #endregion

    #region Вкладка «По формуле»
    [Fact]
    public void AnalyzeFormula_ValidInput_ShowsAllBlocks()
    {
        var vm = new BooleanFunctionsViewModel { Formula = "p & q" };
        vm.AnalyzeFormulaCommand.Execute(null);

        Assert.True(vm.IsTableVisible);
        Assert.True(vm.IsDnfVisible);
        Assert.True(vm.IsCnfVisible);
        Assert.Equal(4, vm.TruthRows.Count);
        Assert.Equal("(p ∧ q)", vm.Dnf);
        Assert.Contains("Переменных: 2", vm.Result);
    }

    [Fact]
    public void AnalyzeFormula_Implication_ExpandedShown()
    {
        var vm = new BooleanFunctionsViewModel { Formula = "p -> q" };
        vm.AnalyzeFormulaCommand.Execute(null);

        Assert.Equal("(¬p ∨ q)", vm.Expanded);
    }

    [Fact]
    public void AnalyzeFormula_SyntaxError_SetsErrorMessage()
    {
        var vm = new BooleanFunctionsViewModel { Formula = "a &" };
        vm.AnalyzeFormulaCommand.Execute(null);

        Assert.Contains("Ошибка в позиции", vm.ErrorMessage);
        Assert.Empty(vm.TruthRows);
    }
    #endregion

    #region Вкладка «Сравнение»
    [Fact]
    public void Compare_EquivalentFormulas_ReportsEquivalence()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareLeft = "(p & q) | (p & !q)",
            CompareRight = "p"
        };
        vm.CompareCommand.Execute(null);

        Assert.Contains("эквивалентны", vm.Result);
        Assert.DoesNotContain("НЕ эквивалентны", vm.Result);
        Assert.Equal("", vm.ErrorMessage);
    }

    [Fact]
    public void Compare_DifferentFormulas_ReportsCounterexample()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareLeft = "p | q",
            CompareRight = "p & q"
        };
        vm.CompareCommand.Execute(null);

        Assert.Contains("НЕ эквивалентны", vm.Result);
        Assert.Contains("Контр-слово", vm.Result);
    }

    [Fact]
    public void CompareNumberWithFormula_MatchingNumber_ReportsEquivalence()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareVariableCount = "2",
            CompareFunctionNumber = "11",
            CompareRight = "p -> q"
        };
        vm.CompareNumberWithFormulaCommand.Execute(null);

        Assert.Contains("эквивалентны", vm.Result);
    }

    [Fact]
    public void CompareNumberWithFormula_VariableCountMismatch_SetsError()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareVariableCount = "3",
            CompareFunctionNumber = "11",
            CompareRight = "p -> q"
        };
        vm.CompareNumberWithFormulaCommand.Execute(null);

        Assert.Contains("Число переменных должно совпадать", vm.ErrorMessage);
    }

    [Fact]
    public void CompareNumbers_SameNumbers_AreEquivalent()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareVariableCount = "2",
            CompareNumberLeft = "11",
            CompareNumberRight = "11"
        };
        vm.CompareNumbersCommand.Execute(null);

        Assert.Contains("эквивалентны", vm.Result);
    }

    [Fact]
    public void CompareNumbers_DifferentNumbers_NotEquivalent()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareVariableCount = "2",
            CompareNumberLeft = "11",
            CompareNumberRight = "12"
        };
        vm.CompareNumbersCommand.Execute(null);

        Assert.Contains("НЕ эквивалентны", vm.Result);
    }

    [Fact]
    public void Compare_InvalidFormula_SetsErrorMessage()
    {
        var vm = new BooleanFunctionsViewModel
        {
            CompareLeft = "(",
            CompareRight = "p"
        };
        vm.CompareCommand.Execute(null);

        Assert.False(string.IsNullOrWhiteSpace(vm.ErrorMessage));
    }
    #endregion

    #region Пресеты и состояние по умолчанию
    [Fact]
    public void InitialState_HintResultAndNoError()
    {
        var vm = new BooleanFunctionsViewModel();
        Assert.Contains("Введите n", vm.Result);
        Assert.Equal("", vm.ErrorMessage);
        Assert.Empty(vm.TruthRows);
    }

    [Fact]
    public void Presets_CollectionIsLoaded()
    {
        var vm = new BooleanFunctionsViewModel();
        Assert.Equal(7, vm.Presets.Count);
    }

    [Fact]
    public void SelectedPreset_NumberEleven_FillsFieldsAndRunsDemo()
    {
        var vm = new BooleanFunctionsViewModel();
        vm.SelectedPreset = BooleanFunctionPresetProvider.NumberEleven;

        Assert.Equal("3", vm.VariableCount);
        Assert.Equal("11", vm.FunctionNumber);
        Assert.Equal(8, vm.TruthRows.Count);
        Assert.Equal(vm.Dnf, BooleanFunctionPresetProvider.NumberEleven.ExpectedDnf);
    }

    [Fact]
    public void SelectedPreset_Equivalence_FillsCompareFieldsAndRunsCompare()
    {
        var vm = new BooleanFunctionsViewModel();
        vm.SelectedPreset = BooleanFunctionPresetProvider.EquivalentFormulas;

        Assert.False(string.IsNullOrWhiteSpace(vm.CompareLeft));
        Assert.False(string.IsNullOrWhiteSpace(vm.CompareRight));
        Assert.Contains("эквивалентны", vm.Result);
    }

    [Fact]
    public void OperatorsLegend_ContainsAllOperators()
    {
        foreach (var word in new[] { "отрицание", "конъюнкция", "дизъюнкция",
                                     "импликация", "эквивалентность" })
        {
            Assert.Contains(word, BooleanFunctionsViewModel.OperatorsLegend);
        }
    }
    #endregion
}
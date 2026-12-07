using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using TextPipeline;
using TextPipeline.Converters;
using TextPipeline.ViewModels;
using WpEngine.Core;
using WpEngine.Models;
using Xunit;

namespace Tests;

public class UITests
{
    #region Тесты первой вкладки

    [Fact]
    public void MainWindow_CanBeCreated()
    {
        var created = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var result = window != null;
            window.Close();
            return result;
        });
        Assert.True(created);
    }

    [Fact]
    public void MainWindow_HasCorrectTitle()
    {
        var title = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var result = window.Title;
            window.Close();
            return result;
        });
        Assert.Equal("Операции", title);
    }

    [Fact]
    public void MainWindow_ContainsOperationsList()
    {
        var listBox = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var result = FindVisualChild<ListBox>(window);
            window.Close();
            return result;
        });
        Assert.NotNull(listBox);
    }

    [Fact]
    public void MainWindow_ContainsThreeOperations()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            var result = listBox?.Items.Count ?? 0;
            window.Close();
            return result;
        });
        Assert.Equal(3, count);
    }

    [Fact]
    public void MainWindow_ContainsContentControl()
    {
        var contentControl = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var result = FindVisualChild<ContentControl>(window);
            window.Close();
            return result;
        });
        Assert.NotNull(contentControl);
    }

    [Fact]
    public void MainWindow_FirstOperationCanBeSelected()
    {
        var selected = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox == null || listBox.Items.Count == 0)
            {
                window.Close();
                return false;
            }
            listBox.SelectedIndex = 0;
            var result = listBox.SelectedItem != null;
            window.Close();
            return result;
        });
        Assert.True(selected);
    }

    [Fact]
    public void MainWindow_NormalizeOperationContainsExecuteButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 0;
            }
            window.UpdateLayout();
            var result = FindButtonByContent(window, "Выполнить");
            window.Close();
            return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void MainWindow_NormalizeOperationContainsContractButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 0;
            }
            window.UpdateLayout();
            var result = FindButtonByContent(window, "Показать контракт");
            window.Close();
            return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void MainWindow_FilterOperationContainsCheckBoxes()
    {
        var checkBoxCount = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 1;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<CheckBox>(window).Count;
            window.Close();
            return result;
        });
        Assert.Equal(3, checkBoxCount);
    }

    [Fact]
    public void MainWindow_FilterOperationHasExpectedCheckBoxes()
    {
        var contents = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 1;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<CheckBox>(window)
                .ConvertAll(checkBox => checkBox.Content?.ToString() ?? string.Empty);
            window.Close();
            return result;
        });
        Assert.Contains("Буквы", contents);
        Assert.Contains("Цифры", contents);
        Assert.Contains("Прочие символы", contents);
    }

    [Fact]
    public void MainWindow_MaskOperationContainsExecuteButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 2;
            }
            window.UpdateLayout();
            var result = FindButtonByContent(window, "Выполнить");
            window.Close();
            return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void MainWindow_MaskOperationContainsTwoInputTextBoxes()
    {
        var textBoxCount = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var listBox = FindVisualChild<ListBox>(window);
            if (listBox != null)
            {
                listBox.SelectedIndex = 2;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window).Count;
            window.Close();
            return result;
        });
        Assert.Equal(3, textBoxCount);
    }

    #endregion

    #region UI-тесты второй вкладки «Конструктор фрагмента»

    [Fact]
    public void FragmentConstructor_TabExists()
    {
        var header = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tab = FindVisualChildren<TabItem>(window)
                .FirstOrDefault(item => item.Header?.ToString() == "Конструктор фрагмента");
            var result = tab?.Header?.ToString();
            window.Close();
            return result;
        });
        Assert.Equal("Конструктор фрагмента", header);
    }

    [Fact]
    public void FragmentConstructor_CanBeSelected()
    {
        var selected = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            if (tabs == null) { window.Close(); return false; }
            var tab = tabs.Items.OfType<TabItem>().FirstOrDefault(x => x.Header?.ToString() == "Конструктор фрагмента");
            if (tab == null) { window.Close(); return false; }
            tabs.SelectedItem = tab;
            window.UpdateLayout();
            var result = tabs.SelectedItem == tab;
            window.Close();
            return result;
        });
        Assert.True(selected);
    }

    [Fact]
    public void FragmentConstructor_ContainsExampleSelector()
    {
        var combo = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChild<ComboBox>(window);
            window.Close(); return result;
        });
        Assert.NotNull(combo);
    }

    [Fact]
    public void FragmentConstructor_ExampleSelectorIsPopulated()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChild<ComboBox>(window)?.Items.Count ?? 0;
            window.Close(); return result;
        });
        Assert.Equal(7, count);
    }

    [Fact]
    public void FragmentConstructor_ExampleSelectorDisplaysNames()
    {
        var displayMember = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChild<ComboBox>(window)?.DisplayMemberPath;
            window.Close(); return result;
        });
        Assert.Equal("Name", displayMember);
    }

    [Fact]
    public void FragmentConstructor_ContainsPostconditionGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window).Any(x => x.Header?.ToString() == "Цель (Post)");
            window.Close(); return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void FragmentConstructor_ContainsProgramEditorGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window).Any(x => x.Header?.ToString() == "Код фрагмента");
            window.Close(); return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void FragmentConstructor_ContainsCalculateButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindButtonByContent(window, "Рассчитать wp");
            window.Close(); return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void FragmentConstructor_ContainsShowTriadButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindButtonByContent(window, "Показать триаду");
            window.Close(); return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void FragmentConstructor_ContainsWeakestPreconditionOutput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window).Any(x => x.Header?.ToString() == "Слабейшее предусловие (wp)");
            window.Close(); return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void FragmentConstructor_ContainsHoareTriadOutput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window).Any(x => x.Header?.ToString() == "Триада Хоара");
            window.Close(); return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void FragmentConstructor_ContainsDefinednessConditionsOutput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window).Any(x => x.Header?.ToString() == "Условия определённости");
            window.Close(); return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void FragmentConstructor_ContainsProgramAndResultTextBoxes()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window).Count;
            window.Close(); return result;
        });
        Assert.True(count >= 6);
    }

    [Fact]
    public void FragmentConstructor_ResultFieldsAreReadOnly()
    {
        var readOnlyCount = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window).Count(x => x.IsReadOnly);
            window.Close(); return result;
        });
        Assert.True(readOnlyCount >= 3);
    }

    [Fact]
    public void FragmentConstructor_ViewModelIsAttached()
    {
        var viewModelExists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var result = (window.DataContext as TextPipeline.ViewModels.MainViewModel)?.WpViewModel != null;
            window.Close(); return result;
        });
        Assert.True(viewModelExists);
    }

    [Fact]
    public void FragmentConstructor_ExamplesAreLoadedInitially()
    {
        var data = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)?.WpViewModel;
            var result = (Count: vm?.Examples.Count ?? 0, Selected: vm?.SelectedExample != null);
            window.Close(); return result;
        });
        Assert.Equal(7, data.Count);
        Assert.True(data.Selected);
    }

    [Fact]
    public void FragmentConstructor_SelectingExampleLoadsProgramAndPostcondition()
    {
        var loaded = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            if (vm.Examples.Count < 2) { window.Close(); return false; }
            var example = vm.Examples[1];
            vm.SelectedExample = example;
            var result = vm.ProgramText == example.Program &&
                         vm.Postcondition == example.Postcondition &&
                         vm.PostconditionHuman == example.PostconditionDescription;
            window.Close(); return result;
        });
        Assert.True(loaded);
    }

    [Fact]
    public void FragmentConstructor_CalculateCommandIsAvailable()
    {
        var canExecute = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            var result = vm.CalculateCommand.CanExecute(null);
            window.Close(); return result;
        });
        Assert.True(canExecute);
    }

    [Fact]
    public void FragmentConstructor_CalculationOfDefaultExampleSucceeds()
    {
        var result = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            vm.ProgramText = "z := y - 4";
            vm.Postcondition = "z > 10";
            vm.Calculate();
            var data = (vm.IsSuccess, vm.Precondition, vm.ErrorMessage);
            window.Close(); return data;
        });
        Assert.True(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.Precondition));
        Assert.True(string.IsNullOrEmpty(result.ErrorMessage));
    }

    [Fact]
    public void FragmentConstructor_CalculationPopulatesAnalysisResults()
    {
        var result = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            vm.ProgramText = "z := y - 4";
            vm.Postcondition = "z > 10";
            vm.Calculate();
            var data = (vm.VariablesText, vm.AssignmentsText, vm.StepsText, vm.StatementCount);
            window.Close(); return data;
        });
        Assert.False(string.IsNullOrWhiteSpace(result.StepsText));
        Assert.True(result.StatementCount > 0);
    }

    [Fact]
    public void FragmentConstructor_ShowTriadButtonStartsDisabled()
    {
        var isEnabled = RunOnUiThread(() =>
        {
            var window = new MainWindow(); window.Show(); window.UpdateLayout();
            SelectFragmentTab(window); window.UpdateLayout();
            var result = FindButtonByContent(window, "Показать триаду")?.IsEnabled ?? false;
            window.Close(); return result;
        });
        Assert.False(isEnabled);
    }

    [Fact]
    public void FragmentConstructor_ShowTriadCommandCreatesHoareTriadAfterCalculation()
    {
        var triad = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            vm.ProgramText = "z := y - 4";
            vm.Postcondition = "z > 10";
            vm.Calculate();
            vm.ShowTriadCommand.Execute(null);
            var result = vm.TriadShort;
            window.Close(); return result;
        });
        Assert.Contains("Слабейшее предусловие", triad);
        Assert.Contains("Программа:", triad);
        Assert.Contains("Постусловие:", triad);
    }

    [Fact]
    public void FragmentConstructor_InvalidProgramShowsError()
    {
        var result = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            vm.ProgramText = "if (";
            vm.Postcondition = "x > 0";
            vm.Calculate();
            var data = (vm.IsSuccess, vm.ErrorMessage);
            window.Close(); return data;
        });
        Assert.False(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
    }

    [Fact]
    public void FragmentConstructor_InvalidCalculationDoesNotCreateTriad()
    {
        var triad = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var vm = (window.DataContext as TextPipeline.ViewModels.MainViewModel)!.WpViewModel;
            vm.ProgramText = "if (";
            vm.Postcondition = "x > 0";
            vm.Calculate();
            vm.ShowTriadCommand.Execute(null);
            var result = vm.TriadShort;
            window.Close(); return result;
        });
        Assert.Equal(string.Empty, triad);
    }

    private static void SelectFragmentTab(MainWindow window)
    {
        var tabs = FindVisualChild<TabControl>(window);
        if (tabs == null) return;
        var tab = tabs.Items.OfType<TabItem>()
            .FirstOrDefault(item => item.Header?.ToString() == "Конструктор фрагмента");
        if (tab != null) tabs.SelectedItem = tab;
    }

    #endregion

    #region Тесты окна контрактов

    [Fact]
    public void ContractWindow_CanBeCreated()
    {
        var created = RunOnUiThread(() =>
        {
            var window = new ContractWindow();
            var result = window != null;
            window.Close();
            return result;
        });
        Assert.True(created);
    }

    [Fact]
    public void ContractWindow_HasCorrectTitle()
    {
        var title = RunOnUiThread(() =>
        {
            var window = new ContractWindow();
            var result = window.Title;
            window.Close();
            return result;
        });
        Assert.Equal("Контракт операции", title);
    }

    [Fact]
    public void ContractWindow_ContainsCloseButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new ContractWindow();
            window.Show();
            window.UpdateLayout();
            var result = FindButtonByContent(window, "Закрыть");
            window.Close();
            return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void ContractWindow_ContainsContractTextBlock()
    {
        var textBlock = RunOnUiThread(() =>
        {
            var window = new ContractWindow();
            window.Show();
            window.UpdateLayout();
            var result = FindVisualChild<TextBlock>(window);
            window.Close();
            return result;
        });
        Assert.NotNull(textBlock);
    }

    [Fact]
    public void ContractWindow_CanDisplayContractText()
    {
        var text = RunOnUiThread(() =>
        {
            var window = new ContractWindow();
            window.ContractContent = "Тестовый контракт";
            window.Show();
            window.UpdateLayout();
            var textBlock = FindVisualChild<TextBlock>(window);
            var result = textBlock?.Text;
            window.Close();
            return result;
        });
        Assert.Equal("Тестовый контракт", text);
    }

    #endregion

    #region Тесты вкладки "Циклы"

    [Fact]
    public void MainWindow_ContainsCyclesTab()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var result = tabs?.Items.OfType<TabItem>()
                .Any(item => item.Header?.ToString() == "Циклы") ?? false;
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsTextModelGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Модель текста: длины слов");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsGenerateButton()
    {
        var button = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindButtonByContent(window, "Сгенерировать");
            window.Close();
            return result;
        });
        Assert.NotNull(button);
    }

    [Fact]
    public void CyclesTab_ContainsAlgorithmModeGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Режим алгоритма");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsExecutionButtons()
    {
        var buttonsExist = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var resetButton = FindButtonByContent(window, "Сброс");
            var stepButton = FindButtonByContent(window, "Шаг");
            var runButton = FindButtonByContent(window, "Пуск");
            var result = resetButton != null
                && stepButton != null
                && runButton != null;
            window.Close();
            return result;
        });
        Assert.True(buttonsExist);
    }

    [Fact]
    public void CyclesTab_ContainsPrefixSumMode()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<RadioButton>(window)
                .Any(radio => radio.Content?.ToString()
                    == "Суммарная длина обработанных слов (PrefixSum)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsCountMode()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<RadioButton>(window)
                .Any(radio => radio.Content?.ToString()
                    == "Слова длиннее T символов (Count > T)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsPrefixMaxMode()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<RadioButton>(window)
                .Any(radio => radio.Content?.ToString()
                    == "Самое длинное слово (PrefixMax)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsArrayLengthInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "ArrayLength");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsMinValueInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "MinValue");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsMaxValueInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "MaxValue");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsThresholdInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "Threshold");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsArrayDataGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Текст (длины слов)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsArrayDataGrid()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<DataGrid>(window).Any();
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsExpectedArrayDataGridColumns()
    {
        var columnsExist = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var dataGrid = FindVisualChildren<DataGrid>(window)
                .FirstOrDefault();
            var result = dataGrid != null &&
                         dataGrid.Columns.Count == 2 &&
                         dataGrid.Columns.Any(column => column.Header?.ToString() == "Индекс слова") &&
                         dataGrid.Columns.Any(column => column.Header?.ToString() == "Длина (символов)");
            window.Close();
            return result;
        });
        Assert.True(columnsExist);
    }

    [Fact]
    public void CyclesTab_ContainsInvariantAndVariantGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Инвариант и Вариант-функция");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsInvariantTextInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "InvariantText");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsVariantFunctionFormulaInput()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBox>(window)
                .Any(textBox => textBox.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "VariantFunctionFormula");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsVariantFunctionProgressBar()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<ProgressBar>(window).Any();
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsFormalCorrectnessGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Формальная проверка корректности");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsCorrectnessConditionFormula()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBlock>(window)
                .Any(textBlock => textBlock.Text == "Условие сохранения: (Inv ∧ B) ⇒ wp(S, Inv)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsCorrectnessConditionsItemsControl()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<ItemsControl>(window)
                .Any(itemsControl => itemsControl.GetBindingExpression(ItemsControl.ItemsSourceProperty)
                    ?.ParentBinding.Path.Path == "CorrectnessConditions");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsDefConditionsGroup()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<GroupBox>(window)
                .Any(group => group.Header?.ToString() == "Условия определённости (Def)");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsDefConditionsItemsControl()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<ItemsControl>(window)
                .Any(itemsControl => itemsControl.GetBindingExpression(ItemsControl.ItemsSourceProperty)
                    ?.ParentBinding.Path.Path == "DefConditions");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsDefOverallStatus()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBlock>(window)
                .Any(textBlock => textBlock.GetBindingExpression(TextBlock.TextProperty)
                    ?.ParentBinding.Path.Path == "DefOverallStatus");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void CyclesTab_ContainsWpExplanation()
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var cyclesTab = tabs?.Items.OfType<TabItem>()
                .FirstOrDefault(item => item.Header?.ToString() == "Циклы");
            if (cyclesTab != null)
            {
                tabs!.SelectedItem = cyclesTab;
            }
            window.UpdateLayout();
            var result = FindVisualChildren<TextBlock>(window)
                .Any(textBlock => textBlock.GetBindingExpression(TextBlock.TextProperty)
                    ?.ParentBinding.Path.Path == "WpExplanation");
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    #endregion

    #region Тесты вкладок ЛР4: «По номеру», «По формуле», «Сравнение»

    [Theory]
    [InlineData("По номеру")]
    [InlineData("По формуле")]
    [InlineData("Сравнение")]
    public void MainWindow_ContainsBooleanFunctionsTab(string header)
    {
        var exists = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            var tabs = FindVisualChild<TabControl>(window);
            var result = tabs?.Items.OfType<TabItem>()
                .Any(item => item.Header?.ToString() == header) ?? false;
            window.Close();
            return result;
        });
        Assert.True(exists);
    }

    [Fact]
    public void BooleanTabs_ShareBooleanFunctionsDataContext()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            var main = (MainViewModel)window.DataContext!;
            var result = main.BooleanFunctions is BooleanFunctionsViewModel;
            window.Close();
            return result;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByNumberTab_HasThreeActionButtons()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По номеру");
            var hasTable = FindButtonByContent(window, "Таблица истинности") != null;
            var hasDnf = FindButtonByContent(window, "ДНФ") != null;
            var hasCnf = FindButtonByContent(window, "КНФ") != null;
            window.Close();
            return hasTable && hasDnf && hasCnf;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByNumberTab_HasVariableCountAndNumberInputs()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По номеру");
            var hasN = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "VariableCount");
            var hasNum = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "FunctionNumber");
            window.Close();
            return hasN && hasNum;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByNumberTab_HasTruthGridAndPresetsComboBox()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По номеру");
            var hasGrid = FindVisualChildren<DataGrid>(window).Any();
            var hasPresets = FindVisualChildren<ComboBox>(window)
                .Any(cb => cb.GetBindingExpression(ItemsControl.ItemsSourceProperty)
                    ?.ParentBinding.Path.Path == "Presets");
            window.Close();
            return hasGrid && hasPresets;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByNumberTab_HasCopyButtons()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По номеру");
            var result = FindVisualChildren<Button>(window)
                .Count(b => b.Content?.ToString() == "Скопировать в буфер");
            window.Close();
            return result;
        });
        Assert.Equal(2, count);
    }

    [Fact]
    public void ByFormulaTab_HasAnalyzeButtonAndFormulaInput()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По формуле");
            var hasButton = FindButtonByContent(window, "Разобрать и вычислить") != null;
            var hasFormula = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "Formula");
            window.Close();
            return hasButton && hasFormula;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByFormulaTab_HasExpandedFormulaOutput()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По формуле");
            var result = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "Expanded");
            window.Close();
            return result;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByFormulaTab_HasOperatorsLegend()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "По формуле");
            var result = FindVisualChildren<TextBlock>(window)
                .Any(tb => tb.Text == BooleanFunctionsViewModel.OperatorsLegend);
            window.Close();
            return result;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ComparisonTab_HasThreeCompareButtons()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "Сравнение");
            var result = FindVisualChildren<Button>(window)
                .Count(b => b.Content?.ToString() == "Эквивалентны?");
            window.Close();
            return result;
        });
        Assert.Equal(3, count);
    }

    [Fact]
    public void ComparisonTab_HasAllCompareInputs()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "Сравнение");
            var ok1 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareLeft");
            var ok2 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareRight");
            var ok3 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareVariableCount");
            var ok4 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareFunctionNumber");
            var ok5 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareNumberLeft");
            var ok6 = FindVisualChildren<TextBox>(window)
                .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                    ?.ParentBinding.Path.Path == "CompareNumberRight");
            window.Close();
            return ok1 && ok2 && ok3 && ok4 && ok5 && ok6;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ComparisonTab_HasResultTextBlock()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "Сравнение");
            var result = FindVisualChildren<TextBlock>(window)
                .Any(tb => tb.GetBindingExpression(TextBlock.TextProperty)
                    ?.ParentBinding.Path.Path == "Result");
            window.Close();
            return result;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ComparisonTab_HasPresetsComboBox()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectBooleanTab(window, "Сравнение");
            var result = FindVisualChildren<ComboBox>(window)
                .Any(cb => cb.GetBindingExpression(ItemsControl.ItemsSourceProperty)
                    ?.ParentBinding.Path.Path == "Presets");
            window.Close();
            return result;
        });
        Assert.True(ok);
    }

    [Fact]
    public void ByNumberTab_ExecuteButton_PopulatesTruthGrid()
    {
        var rows = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            SelectBooleanTab(window, "По номеру");

            var vm = ((MainViewModel)window.DataContext!).BooleanFunctions;
            vm.VariableCount = "2";
            vm.FunctionNumber = "11";
            vm.AnalyzeNumberTableCommand.Execute(null);
            window.UpdateLayout();

            var grid = FindVisualChildren<DataGrid>(window).First();
            var result = grid.Items.Count;
            window.Close();
            return result;
        });
        Assert.Equal(4, rows);
    }

    [Fact]
    public void ComparisonTab_ExecuteButton_ShowsCounterexampleText()
    {
        var result = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            SelectBooleanTab(window, "Сравнение");

            var vm = ((MainViewModel)window.DataContext!).BooleanFunctions;
            vm.CompareLeft = "p | q";
            vm.CompareRight = "p & q";
            vm.CompareCommand.Execute(null);

            var text = vm.Result;
            window.Close();
            return text;
        });
        Assert.Contains("НЕ эквивалентны", result);
    }

    private static void SelectBooleanTab(MainWindow window, string header)
    {
        window.Show();
        window.UpdateLayout();
        var tabs = FindVisualChild<TabControl>(window);
        var tab = tabs?.Items.OfType<TabItem>()
            .FirstOrDefault(item => item.Header?.ToString() == header);
        if (tab != null)
        {
            tabs!.SelectedItem = tab;
            window.UpdateLayout();
        }
    }

    #endregion

    #region Вспомогательные методы

    private static T RunOnUiThread<T>(Func<T> action)
    {
        return WpfTestHost.Run(action);
    }

    private static T? FindVisualChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T result)
            {
                return result;
            }
            var descendant = FindVisualChild<T>(child);
            if (descendant != null)
            {
                return descendant;
            }
        }
        return null;
    }

    private static List<T> FindVisualChildren<T>(DependencyObject parent)
        where T : DependencyObject
    {
        var result = new List<T>();
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T element)
            {
                result.Add(element);
            }
            result.AddRange(FindVisualChildren<T>(child));
        }
        return result;
    }

    private static Button? FindButtonByContent(
        DependencyObject parent,
        string content)
    {
        foreach (var button in FindVisualChildren<Button>(parent))
        {
            if (button.Content?.ToString() == content)
            {
                return button;
            }
        }
        return null;
    }

    private static class WpfTestHost
    {
        private static readonly object LockObject = new();
        private static Thread? _thread;
        private static Dispatcher? _dispatcher;
        private static Application? _application;

        public static T Run<T>(Func<T> action)
        {
            EnsureStarted();
            T result = default!;
            Exception? exception = null;
            _dispatcher!.Invoke(() =>
            {
                try
                {
                    result = action();
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            });
            if (exception != null)
            {
                throw exception;
            }
            return result;
        }

        private static void EnsureStarted()
        {
            if (_dispatcher != null)
            {
                return;
            }
            lock (LockObject)
            {
                if (_dispatcher != null)
                {
                    return;
                }
                var started = new ManualResetEventSlim(false);
                _thread = new Thread(() =>
                {
                    _application = new Application();
                    _application.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                    _application.Resources["BackgroundBrush"] =
                        new SolidColorBrush(Color.FromRgb(255, 247, 235));
                    _application.Resources["BorderBrush"] =
                        new SolidColorBrush(Colors.LightGray);
                    _application.Resources["CardBackgroundBrush"] =
                        new SolidColorBrush(Colors.White);
                    _application.Resources["PrimaryButtonBrush"] =
                        new SolidColorBrush(Colors.SteelBlue);
                    _application.Resources["SuccessButtonBrush"] =
                        new SolidColorBrush(Colors.Green);
                    _application.Resources["BoolToColor"] =
                        new BoolToColorConverter();
                    _application.Resources["BoolToText"] =
                        new BoolToTextConverter();
                    _application.Resources["BoolToVisibility"] =
                        new BoolToVisibilityConverter();

                    // ===== ЛР-4: стили таблицы истинности и результатов =====

                    // Подсветка строк таблицы: f=1 — #E8F1E4, f=0 — #F6E8DD.
                    var truthRowStyle = new Style(typeof(DataGridRow));
                    truthRowStyle.Setters.Add(
                        new Setter(DataGridRow.FontSizeProperty, 13.0));
                    var dnfTrigger = new DataTrigger();
                    dnfTrigger.Setters.Add(new Setter(DataGridRow.BackgroundProperty,
                        new SolidColorBrush(Color.FromRgb(232, 241, 228))));
                    truthRowStyle.Triggers.Add(dnfTrigger);
                    dnfTrigger.Binding = new Binding("IsDnfRow");
                    dnfTrigger.Value = true;
                    var cnfTrigger = new DataTrigger();
                    cnfTrigger.Setters.Add(new Setter(DataGridRow.BackgroundProperty,
                        new SolidColorBrush(Color.FromRgb(246, 232, 221))));
                    truthRowStyle.Triggers.Add(cnfTrigger);
                    cnfTrigger.Binding = new Binding("IsCnfRow");
                    cnfTrigger.Value = true;
                    _application.Resources["TruthRowStyle"] = truthRowStyle;

                    // Блок результата: только чтение, перенос строк.
                    var resultTextBox = new Style(typeof(TextBox));
                    resultTextBox.Setters.Add(
                        new Setter(TextBox.IsReadOnlyProperty, true));
                    resultTextBox.Setters.Add(
                        new Setter(TextBox.TextWrappingProperty, TextWrapping.Wrap));
                    resultTextBox.Setters.Add(new Setter(TextBox.BackgroundProperty,
                        new SolidColorBrush(Color.FromRgb(250, 240, 230))));
                    resultTextBox.Setters.Add(new Setter(TextBox.ForegroundProperty,
                        new SolidColorBrush(Color.FromRgb(62, 47, 28))));
                    _application.Resources["ResultTextBox"] = resultTextBox;

                    // Подписи-пояснения: приглушённый текст, перенос, 13.
                    var hintText = new Style(typeof(TextBlock));
                    hintText.Setters.Add(new Setter(TextBlock.ForegroundProperty,
                        new SolidColorBrush(Color.FromRgb(139, 125, 107))));
                    hintText.Setters.Add(
                        new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                    hintText.Setters.Add(new Setter(TextBlock.FontSizeProperty, 13.0));
                    _application.Resources["HintText"] = hintText;

                    // Зона диагностических сообщений: #B3402E, полужирный.
                    var errorText = new Style(typeof(TextBlock));
                    errorText.Setters.Add(new Setter(TextBlock.ForegroundProperty,
                        new SolidColorBrush(Color.FromRgb(179, 64, 46))));
                    errorText.Setters.Add(
                        new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                    errorText.Setters.Add(
                        new Setter(TextBlock.FontWeightProperty, FontWeights.SemiBold));
                    _application.Resources["ErrorText"] = errorText;

                    // Предупреждение о сложности: #A8721F.
                    var warningText = new Style(typeof(TextBlock));
                    warningText.Setters.Add(new Setter(TextBlock.ForegroundProperty,
                        new SolidColorBrush(Color.FromRgb(168, 114, 31))));
                    warningText.Setters.Add(
                        new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                    _application.Resources["WarningText"] = warningText;

                    _dispatcher = Dispatcher.CurrentDispatcher;
                    started.Set();
                    Dispatcher.Run();
                });
                _thread.SetApartmentState(ApartmentState.STA);
                _thread.IsBackground = true;
                _thread.Start();
                started.Wait();
            }
        }

    }

    private class BoolToColorConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            return Brushes.Gray;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    private class BoolToTextConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            return value is bool boolean && boolean ? "Да" : "Нет";
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            return value is bool boolean && boolean ? "Да" : "Нет";
        }

        public object ConvertBack(object value,
            Type targetType,
            object parameter,
            System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    #endregion
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using TextPipeline;
using TextPipeline.ViewModels;
using Xunit;

namespace Tests;

/// <summary>UI-тесты вкладок ЛР4: «По номеру», «По формуле», «Сравнение».</summary>
public class BooleanFunctionsUiTests
{
    #region Наличие вкладок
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
    #endregion

    #region Вкладка «По номеру»
    [Fact]
    public void ByNumberTab_HasThreeActionButtons()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectTab(window, "По номеру");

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
            SelectTab(window, "По номеру");

            var hasN = HasTextBoxBound(window, "VariableCount");
            var hasNum = HasTextBoxBound(window, "FunctionNumber");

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
            SelectTab(window, "По номеру");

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
            SelectTab(window, "По номеру");

            var result = FindVisualChildren<Button>(window)
                .Count(b => b.Content?.ToString() == "Скопировать в буфер");

            window.Close();
            return result;
        });

        Assert.Equal(2, count);
    }
    #endregion

    #region Вкладка «По формуле»
    [Fact]
    public void ByFormulaTab_HasAnalyzeButtonAndFormulaInput()
    {
        var ok = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectTab(window, "По формуле");

            var hasButton = FindButtonByContent(window, "Разобрать и вычислить") != null;
            var hasFormula = HasTextBoxBound(window, "Formula");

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
            SelectTab(window, "По формуле");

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
            SelectTab(window, "По формуле");

            var result = FindVisualChildren<TextBlock>(window)
                .Any(tb => tb.Text == BooleanFunctionsViewModel.OperatorsLegend);

            window.Close();
            return result;
        });

        Assert.True(ok);
    }
    #endregion

    #region Вкладка «Сравнение»
    [Fact]
    public void ComparisonTab_HasThreeCompareButtons()
    {
        var count = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            SelectTab(window, "Сравнение");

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
            SelectTab(window, "Сравнение");

            var ok1 = HasTextBoxBound(window, "CompareLeft");
            var ok2 = HasTextBoxBound(window, "CompareRight");
            var ok3 = HasTextBoxBound(window, "CompareVariableCount");
            var ok4 = HasTextBoxBound(window, "CompareFunctionNumber");
            var ok5 = HasTextBoxBound(window, "CompareNumberLeft");
            var ok6 = HasTextBoxBound(window, "CompareNumberRight");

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
            SelectTab(window, "Сравнение");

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
            SelectTab(window, "Сравнение");

            var result = FindVisualChildren<ComboBox>(window)
                .Any(cb => cb.GetBindingExpression(ItemsControl.ItemsSourceProperty)
                    ?.ParentBinding.Path.Path == "Presets");

            window.Close();
            return result;
        });

        Assert.True(ok);
    }
    #endregion

    #region Сквозной UI-сценарий
    [Fact]
    public void ByNumberTab_ExecuteButton_PopulatesTruthGrid()
    {
        var rows = RunOnUiThread(() =>
        {
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            SelectTab(window, "По номеру");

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
            SelectTab(window, "Сравнение");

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
    #endregion

    #region Вспомогательные методы (WPF-поток)
    private static T RunOnUiThread<T>(Func<T> action) => WpfTestHost.Run(action);

    private static void SelectTab(MainWindow window, string header)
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

    private static bool HasTextBoxBound(MainWindow window, string path) =>
        FindVisualChildren<TextBox>(window)
            .Any(tb => tb.GetBindingExpression(TextBox.TextProperty)
                ?.ParentBinding.Path.Path == path);

    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T result) return result;
            var descendant = FindVisualChild<T>(child);
            if (descendant != null) return descendant;
        }
        return null;
    }

    private static List<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        var result = new List<T>();
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T element) result.Add(element);
            result.AddRange(FindVisualChildren<T>(child));
        }
        return result;
    }

    private static Button? FindButtonByContent(DependencyObject parent, string content) =>
        FindVisualChildren<Button>(parent)
            .FirstOrDefault(button => button.Content?.ToString() == content);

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
                try { result = action(); }
                catch (Exception ex) { exception = ex; }
            });

            if (exception != null) throw exception;
            return result;
        }

        private static void EnsureStarted()
        {
            if (_dispatcher != null) return;
            lock (LockObject)
            {
                if (_dispatcher != null) return;
                var started = new ManualResetEventSlim(false);
                _thread = new Thread(() =>
                {
                    _application = new Application();
                    _application.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                    // Кисти из App.xaml — регистрируем заранее,
                    // иначе MainWindow.xaml не создастся в тестовой среде.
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

                    // Стили вкладок ЛР4 — fallback-ресурсы для тестов.
                    RegisterTextStyle("HintText", Colors.Gray);
                    RegisterTextStyle("WarningText", Colors.DarkOrange);
                    RegisterTextStyle("ErrorText", Colors.Firebrick);
                    RegisterResultTextBoxStyle();
                    RegisterTruthRowStyle();

                    // Конвертеры, используемые разметкой MainWindow.
                    _application.Resources["BoolToColor"] = new StubBoolToColorConverter();
                    _application.Resources["BoolToText"] = new StubBoolToTextConverter();
                    _application.Resources["BoolToVisibility"] = new StubBoolToVisibilityConverter();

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

        private static void RegisterTextStyle(string key, Color color)
        {
            var style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.ForegroundProperty,
                new SolidColorBrush(color)));
            _application!.Resources[key] = style;
        }

        private static void RegisterResultTextBoxStyle()
        {
            var style = new Style(typeof(TextBox));
            style.Setters.Add(new Setter(TextBox.IsReadOnlyProperty, true));
            _application!.Resources["ResultTextBox"] = style;
        }

        private static void RegisterTruthRowStyle()
        {
            _application!.Resources["TruthRowStyle"] = new Style(typeof(DataGridRow));
        }
    }

    private sealed class StubBoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) => Brushes.Gray;
        public object ConvertBack(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }

    private sealed class StubBoolToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) =>
            value is bool b && b ? "Да" : "Нет";
        public object ConvertBack(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }

    private sealed class StubBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) =>
            value is bool b && b ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }
    #endregion
}
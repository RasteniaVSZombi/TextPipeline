using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TextPipeline.ViewModels;

namespace TextPipeline
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<BooleanTruthRowViewModel>? _hookedTruthRows;

        public MainWindow()
        {
            InitializeComponent();

            // Колонки таблицы истинности (ЛР-4) зависят от числа переменных,
            // поэтому подписываемся на их обновления.
            Loaded += OnMainWindowLoaded;
            DataContextChanged += OnMainWindowDataContextChanged;
        }

        private void OnMainWindowLoaded(object sender, RoutedEventArgs e) => HookTruthTable();

        private void OnMainWindowDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
            => HookTruthTable();

        private void OnMainWindowLoaded2(object sender, RoutedEventArgs e) { }

        /// <summary>
        /// Подписывается на изменение строк и колонок таблицы истинности
        /// и строит колонки, если таблица уже построена к моменту загрузки окна.
        /// </summary>
        private void HookTruthTable()
        {
            if (DataContext is not MainViewModel mainVm)
                return;

            var vm = mainVm.BooleanFunctions;

            if (!ReferenceEquals(vm.TruthRows, _hookedTruthRows))
            {
                if (_hookedTruthRows is not null)
                    _hookedTruthRows.CollectionChanged -= OnTruthRowsChanged;

                vm.TruthRows.CollectionChanged += OnTruthRowsChanged;
                _hookedTruthRows = vm.TruthRows;
            }

            vm.PropertyChanged -= OnBooleanVmPropertyChanged;
            vm.PropertyChanged += OnBooleanVmPropertyChanged;

            RebuildTruthColumns(vm);
        }

        private void OnBooleanVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BooleanFunctionsViewModel.TruthColumns) &&
                sender is BooleanFunctionsViewModel vm)
                RebuildTruthColumns(vm);
        }

        private void OnTruthRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (sender is ObservableCollection<BooleanTruthRowViewModel> rows &&
                DataContext is MainViewModel mainVm &&
                ReferenceEquals(rows, mainVm.BooleanFunctions.TruthRows))
                RebuildTruthColumns(mainVm.BooleanFunctions);
        }

        /// <summary>
        /// Строит колонки таблицы истинности: t, переменные (привязка через
        /// индексатор вида [p]) и значение f. Колонки общие для обеих таблиц,
        /// потому что обе показывают один источник строк.
        /// </summary>
        private void RebuildTruthColumns(BooleanFunctionsViewModel vm)
        {
            BuildColumnsFor(TruthGrid, vm);
            BuildColumnsFor(TruthGridFormula, vm);
        }

        private static void BuildColumnsFor(DataGrid grid, BooleanFunctionsViewModel vm)
        {
            grid.Columns.Clear();

            grid.Columns.Add(new DataGridTextColumn
            {
                Header = "t",
                Binding = new Binding(nameof(BooleanTruthRowViewModel.RowIndexText)),
                IsReadOnly = true,
                MinWidth = 36
            });

            foreach (string variable in vm.TruthColumns)
            {
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = variable,
                    // Индексатор this[string variable] — привязка вида [p]
                    Binding = new Binding($"[{variable}]"),
                    IsReadOnly = true,
                    MinWidth = 36
                });
            }

            grid.Columns.Add(new DataGridTextColumn
            {
                Header = "f",
                Binding = new Binding(nameof(BooleanTruthRowViewModel.ValueText)),
                IsReadOnly = true,
                MinWidth = 36,
                FontWeight = FontWeights.Bold
            });
        }

        private void ShowContract_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel mainVm && mainVm.SelectedOperation != null)
            {
                var c = mainVm.SelectedOperation.Contract;

                // Собираем красивый текст из полей контракта
                string contractText =
                    $"{c.Title}\n\n" +
                    $"Предусловие:\n{c.Pre}\n\n" +
                    $"Постусловие:\n{c.Post}\n\n" +
                    $"Эффекты:\n{c.Effects}\n\n" +
                    $"Валидный пример:\n{c.ValidExample}\n\n" +
                    $"Невалидный пример:\n{c.InvalidExample}";

                var contractWindow = new ContractWindow
                {
                    Owner = this,
                    ContractContent = contractText
                };
                contractWindow.ShowDialog();
            }
        }

    }
}
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;
using WpEngine.Loops;

namespace TextPipeline.ViewModels;

/// <summary>
/// ViewModel вкладки «Циклы»
/// Управляет генерацией массива, пошаговым исполнением цикла while (B) { S }, индикаторами инварианта и вариант-функции, а также формальной проверкой четырёх условий корректности через движок wp из ЛР-2.
/// </summary>
public sealed class LoopViewModel : ObservableObject
{
    #region Поля и сервисы

    /// <summary>Сервисный слой Domain: исполнение и проверка циклов.</summary>
    private readonly LoopWorkflowService _service = new();

    /// <summary>Текущее состояние исполнения цикла (или null, если не инициализировано).</summary>
    private LoopExecutionState? _state;

    /// <summary>Текущий пресет: стратегия + массив + порог + ожидаемый результат.</summary>
    private LoopPreset? _preset;

    /// <summary>Идёт ли сейчас автоматический прогон («Пуск»).</summary>
    private bool _isRunning;

    /// <summary>Вычисленное wp(S, Inv) из символического анализа (для разбора словами).</summary>
    private string? _lastCalculatedWp;

    #endregion

    #region Свойства панели «Данные» (генератор массива)

    private int _arrayLength;

    /// <summary>Длина генерируемого массива.</summary>
    public int ArrayLength
    {
        get => _arrayLength;
        set => Set(ref _arrayLength, Math.Max(0, value));
    }

    private int _minValue;

    /// <summary>Нижняя граница значений генератора.</summary>
    public int MinValue
    {
        get => _minValue;
        set => Set(ref _minValue, Math.Max(0, value));
    }

    private int _maxValue;

    /// <summary>Верхняя граница значений генератора.</summary>
    public int MaxValue
    {
        get => _maxValue;
        set => Set(ref _maxValue, Math.Max(0, value));
    }

    private int _threshold;

    /// <summary>Порог T для режима Count bigger T.</summary>
    public int Threshold
    {
        get => _threshold;
        set => Set(ref _threshold, Math.Max(0, value));
    }

    /// <summary>Таблица массива для DataGrid (редактируемая).</summary>
    public ObservableCollection<LoopCellViewModel> ArrayItems { get; }
        = new();

    #endregion

    #region Свойства исполнения (индекс, вариант, подсветка)

    private int _currentIndex;

    /// <summary>Текущий индекс j цикла.</summary>
    public int CurrentIndex
    {
        get => _currentIndex;
        private set => Set(ref _currentIndex, value);
    }

    private int _currentVariantValue;

    /// <summary>Текущее значение вариант-функции t = n - j.</summary>
    public int CurrentVariantValue
    {
        get => _currentVariantValue;
        private set => Set(ref _currentVariantValue, value);
    }

    private int _maxVariantValue;

    /// <summary>Максимальное значение варианта (максимум прогресс-бара убывания).</summary>
    public int MaxVariantValue
    {
        get => _maxVariantValue;
        private set => Set(ref _maxVariantValue, value);
    }

    #endregion

    #region Свойства блока «Инвариант и вариант»

    private string _invariantText = "";

    /// <summary>Инвариант словами (объяснение из Domain).</summary>
    public string InvariantText
    {
        get => _invariantText;
        private set => Set(ref _invariantText, value);
    }

    private string _invariantFormula = "";

    /// <summary>Инвариант формулой в одну строку (из Domain).</summary>
    public string InvariantFormula
    {
        get => _invariantFormula;
        private set => Set(ref _invariantFormula, value);
    }

    private string _variantFunctionFormula = "";

    /// <summary>Формула вариант-функции t(j).</summary>
    public string VariantFunctionFormula
    {
        get => _variantFunctionFormula;
        private set => Set(ref _variantFunctionFormula, value);
    }

    private bool _invariantBeforeColor;

    /// <summary>Истинность инварианта ДО шага (индикатор зелёный/красный).</summary>
    public bool InvariantBeforeColor
    {
        get => _invariantBeforeColor;
        private set => Set(ref _invariantBeforeColor, value);
    }

    private bool _invariantAfterColor;

    /// <summary>Истинность инварианта ПОСЛЕ шага (индикатор зелёный/красный).</summary>
    public bool InvariantAfterColor
    {
        get => _invariantAfterColor;
        private set => Set(ref _invariantAfterColor, value);
    }

    #endregion

    #region Объяснения из Domain (для ToolTip)

    private string _preExplanation = "";

    /// <summary>
    /// Объяснение начального состояния цикла (Pre).
    /// Показывается в подсказке к полям инварианта.
    /// </summary>
    public string PreExplanation
    {
        get => _preExplanation;
        private set => Set(ref _preExplanation, value);
    }

    private string _postExplanation = "";

    /// <summary>
    /// Объяснение постусловия (Post).
    /// Показывается в подсказке к индикатору постусловия.
    /// </summary>
    public string PostExplanation
    {
        get => _postExplanation;
        private set => Set(ref _postExplanation, value);
    }

    private string _variantExplanation = "";

    /// <summary>
    /// Объяснение вариант-функции t.
    /// Показывается в подсказке к прогресс-бару убывания.
    /// </summary>
    public string VariantExplanation
    {
        get => _variantExplanation;
        private set => Set(ref _variantExplanation, value);
    }

    #endregion

    #region Свойства блока «Проверка (wp)» и постусловие

    private bool _isPostSatisfied;

    /// <summary>Индикатор выполнения постусловия Post после завершения цикла.</summary>
    public bool IsPostSatisfied
    {
        get => _isPostSatisfied;
        private set => Set(ref _isPostSatisfied, value);
    }

    /// <summary>Четыре условия корректности для списка в UI.</summary>
    public ObservableCollection<LoopConditionViewModel>
        CorrectnessConditions
    { get; } = new();

    /// <summary>Условия определённости (Def) для списка в UI.</summary>
    public ObservableCollection<LoopConditionViewModel>
        DefConditions
    { get; } = new();

    private string _defOverallStatus = "";

    /// <summary>Итоговый текст статуса определённости.</summary>
    public string DefOverallStatus
    {
        get => _defOverallStatus;
        private set => Set(ref _defOverallStatus, value);
    }

    private Brush _defOverallColor = Brushes.Green;

    /// <summary>Цвет итогового статуса определённости.</summary>
    public Brush DefOverallColor
    {
        get => _defOverallColor;
        private set => Set(ref _defOverallColor, value);
    }

    private string _wpExplanation = "";

    /// <summary>Разбор условия сохранения (Inv ∧ B) => wp(S, Inv) словами.</summary>
    public string WpExplanation
    {
        get => _wpExplanation;
        private set => Set(ref _wpExplanation, value);
    }

    #endregion

    #region Режимы (PrefixSum / Count &gt; T / PrefixMax)

    private bool _isPrefixSumMode;

    /// <summary>Радио-кнопка: режим PrefixSum.</summary>
    public bool IsPrefixSumMode
    {
        get => _isPrefixSumMode;
        set => SetMode(LoopMode.PrefixSum, value);
    }

    private bool _isCountMode;

    /// <summary>Радио-кнопка: режим Count bigger T.</summary>
    public bool IsCountMode
    {
        get => _isCountMode;
        set => SetMode(LoopMode.CountGreaterThanThreshold, value);
    }

    private bool _isMaxMode;

    /// <summary>Радио-кнопка: режим PrefixMax.</summary>
    public bool IsMaxMode
    {
        get => _isMaxMode;
        set => SetMode(LoopMode.PrefixMax, value);
    }

    /// <summary>Выбранный в данный момент режим цикла.</summary>
    private LoopMode SelectedMode { get; set; } = LoopMode.PrefixSum;

    /// <summary>
    /// Устанавливает режим по радио-кнопке, синхронизирует остальные кнопки
    /// и сбрасывает состояние исполнения.
    /// </summary>
    private void SetMode(LoopMode mode, bool isChecked)
    {
        if (!isChecked || SelectedMode == mode)
            return;

        SelectedMode = mode;

        Set(ref _isPrefixSumMode, mode == LoopMode.PrefixSum, nameof(IsPrefixSumMode));
        Set(ref _isCountMode, mode == LoopMode.CountGreaterThanThreshold, nameof(IsCountMode));
        Set(ref _isMaxMode, mode == LoopMode.PrefixMax, nameof(IsMaxMode));

        Reset();
    }

    #endregion

    #region Команды

    /// <summary>Команда генерации массива.</summary>
    public RelayCommand GenerateCommand { get; }

    /// <summary>Команда сброса состояния исполнения.</summary>
    public RelayCommand ResetCommand { get; }

    /// <summary>Команда выполнения одной итерации цикла.</summary>
    public RelayCommand StepCommand { get; }

    /// <summary>Команда автоматического прогона цикла с визуальной задержкой.</summary>
    public RelayCommand RunCommand { get; }

    /// <summary>Шаг доступен, если прогон не идёт и цикл не завершён.</summary>
    private bool CanStep() =>
        !_isRunning && _state is not null && !_state.IsCompleted;

    /// <summary>Прогон доступен на тех же условиях, что и шаг.</summary>
    private bool CanRun() =>
        !_isRunning && _state is not null && !_state.IsCompleted;

    #endregion

    #region Конструктор

    /// <summary>Инициализирует команды, режим по умолчанию и стартовый массив.</summary>
    public LoopViewModel()
    {
        GenerateCommand = new RelayCommand(Generate);
        ResetCommand = new RelayCommand(Reset);
        StepCommand = new RelayCommand(Step, CanStep);
        RunCommand = new RelayCommand(RunAsync, CanRun);

        Set(ref _isPrefixSumMode, true, nameof(IsPrefixSumMode));
        Set(ref _isCountMode, false, nameof(IsCountMode));
        Set(ref _isMaxMode, false, nameof(IsMaxMode));

        Generate();
    }

    #endregion

    #region Генерация и сброс

    /// <summary>Создаёт массив по параметрам генератора и сбрасывает исполнение.</summary>
    private void Generate()
    {
        int length = Math.Max(0, ArrayLength);
        int min = Math.Min(MinValue, MaxValue);
        int max = Math.Max(MinValue, MaxValue);

        var random = new Random();

        ArrayItems.Clear();
        for (int i = 0; i < length; i++)
        {
            ArrayItems.Add(new LoopCellViewModel(
                i, random.Next(min, max + 1)));
        }

        Reset();
    }

    /// <summary>
    /// Пересоздаёт пресет и состояние исполнения по текущей таблице массива.
    /// Обновляет тексты инварианта, вариант и результаты проверок.
    /// </summary>
    private void Reset()
    {
        try
        {
            int[] values = ArrayItems
                .Select(cell => cell.Value)
                .ToArray();

            var strategy = LoopStrategies.Get(SelectedMode);

            _preset = new LoopPreset
            {
                Name = strategy.Name,
                Strategy = strategy,
                Array = values,
                Threshold = Threshold,
                ExpectedResult = ComputeExpected(values, SelectedMode, Threshold)
            };

            _state = _preset.CreateInitialState();
        }
        catch (Exception ex)
        {
            //Например, пустой массив при режиме PrefixMax.
            _state = null;
            _preset = null;
            WpExplanation = "Ошибка инициализации: " + ex.Message;
            return;
        }

        foreach (var cell in ArrayItems)
        {
            cell.IsCurrent = false;
            cell.IsModified = false;
        }

        CurrentIndex = _state.J;
        MaxVariantValue = Math.Max(0,
            _preset.Array.Length - (SelectedMode == LoopMode.PrefixMax ? 1 : 0));
        CurrentVariantValue = _state.Remaining;

        UpdateCommandStates();

        InvariantBeforeColor = CheckInvariant(_state.J, _state.Res);
        InvariantAfterColor = InvariantBeforeColor;

        IsPostSatisfied = false;

        InvariantText = _preset.Strategy.InvariantExplanation;
        InvariantFormula = _preset.Strategy.Invariant;
        VariantFunctionFormula = $"t = {_preset.Strategy.Variant}";

        //Объяснения для всплывающих подсказок.
        PreExplanation = _preset.Strategy.PreExplanation;
        PostExplanation = _preset.Strategy.PostExplanation;
        VariantExplanation = _preset.Strategy.VariantExplanation;

        RefreshDefConditions();
        RefreshVerification();

        WpExplanation =
            "Разбор условия сохранения: пока условие цикла B (" + _preset.Strategy.Guard +
            ") истинно и инвариант Inv верен, выполнение тела S даёт предикат " +
            "wp(S, Inv). Условие корректности требует, чтобы из " +
            "(Inv ∧ B) логически следовал wp(S, Inv). Тело цикла: " +
            _preset.Strategy.BodyExplanation +
            (_lastCalculatedWp is null
                ? ""
                : $"\nВычисленное wp(S, Inv) = {_lastCalculatedWp}");
    }

    #endregion

    #region Исполнение: шаг и пуск

    /// <summary>
    /// Выполняет одну итерацию цикла: проверяет инвариант до шага,
    /// исполняет тело, проверяет инвариант после шага и убывание варианта.
    /// Обновляет подсветку таблицы и индикатор постусловия.
    /// </summary>
    private void Step()
    {
        if (_state is null || _state.IsCompleted)
            return;

        bool before = CheckInvariant(_state.J, _state.Res);
        Debug.Assert(before, "Инвариант нарушен перед шагом цикла.");
        InvariantBeforeColor = before;

        int oldVariant = _state.Remaining;
        int processedIndex = _state.J;

        bool moved = _state.ExecuteOneStep();
        if (!moved)
            return;

        bool after = CheckInvariant(_state.J, _state.Res);
        Debug.Assert(after, "Инвариант нарушен после шага цикла.");
        InvariantAfterColor = after;

        int newVariant = _state.Remaining;
        Debug.Assert(newVariant < oldVariant, "Вариант-функция не уменьшилась.");
        Debug.Assert(newVariant >= 0, "Вариант-функция стала отрицательной.");

        if (processedIndex >= 0 && processedIndex < ArrayItems.Count)
        {
            ArrayItems[processedIndex].IsModified = true;
            ArrayItems[processedIndex].IsCurrent = false;
        }

        CurrentIndex = _state.J;
        CurrentVariantValue = _state.Remaining;

        if (!_state.IsCompleted && _state.J >= 0 && _state.J < ArrayItems.Count)
        {
            ArrayItems[_state.J].IsCurrent = true;
        }

        if (_state.IsCompleted)
        {
            IsPostSatisfied = CheckPost(_state.Res);
            Debug.Assert(IsPostSatisfied,
                "Постусловие не выполнено после завершения цикла.");
            RefreshVerification();
        }

        UpdateCommandStates();
    }

    /// <summary>Автоматический прогон цикла с задержкой 400 мс между шагами.</summary>
    private async void RunAsync()
    {
        if (_state is null || _state.IsCompleted)
            return;

        _isRunning = true;
        UpdateCommandStates();

        while (_state is not null && !_state.IsCompleted)
        {
            Step();
            await Task.Delay(400);
        }

        _isRunning = false;
        UpdateCommandStates();
    }

    /// <summary>Обновляет доступность команд Шаг и Пуск.</summary>
    private void UpdateCommandStates()
    {
        StepCommand?.RaiseCanExecuteChanged();
        RunCommand?.RaiseCanExecuteChanged();
    }

    #endregion

    #region Формальная проверка (wp) и условия определённости

    /// <summary>
    /// Запускает проверку пресета через LoopWorkflowService:
    /// заполняет список четырёх условий корректности и извлекает
    /// вычисленное wp(S, Inv) для разбора словами.
    /// </summary>
    private void RefreshVerification()
    {
        if (_preset is null)
            return;

        var report = _service.Verify(_preset);
        _lastCalculatedWp = report.CalculatedWp;

        CorrectnessConditions.Clear();
        foreach (var condition in report.Conditions)
        {
            CorrectnessConditions.Add(
                new LoopConditionViewModel(condition));
        }

        if (report.Conditions.Count > 1)
        {
            var preservation = report.Conditions[1];
            WpExplanation =
                "Разбор условия сохранения словами: " +
                preservation.Explanation +
                (_lastCalculatedWp is null
                    ? ""
                    : $"\nВычисленное wp(S, Inv) = {_lastCalculatedWp}.");
        }
    }

    /// <summary>
    /// Формирует условия определённости (Def).
    /// В телах пресетов используются только сложение, сравнение и max,
    /// которые определены для любых целых чисел.
    /// </summary>
    private void RefreshDefConditions()
    {
        DefConditions.Clear();

        DefConditions.Add(new LoopConditionViewModel(
            "✓", Brushes.Green,
            "Сложение целых чисел (длин слов) определено",
            "Операция «+» над целыми числами (длинами слов) вычислима всегда " +
            "(с учётом ограничения разрядности int)."));

        DefConditions.Add(new LoopConditionViewModel(
            "✓", Brushes.Green,
            "Сравнение целых чисел (длины слова) определено",
            "Операции «>» и «max» над целыми числами всегда вычислимы."));

        DefOverallStatus = "Определённость обеспечена: все выражения вычислимы.";
        DefOverallColor = Brushes.Green;
    }

    #endregion

    #region Служебные проверки (повторяют логику Domain для индикаторов и Assert)

    /// <summary>
    /// Проверяет истинность инварианта для конкретного состояния (j, res).
    /// Дублирует логику LoopCorrectnessChecker для локальных индикаторов
    /// до/после шага и Debug.Assert.
    /// </summary>
    private bool CheckInvariant(int j, int result)
    {
        if (_preset is null)
            return false;

        int[] values = _preset.Array;

        if (j < 0 || j > values.Length)
            return false;

        return SelectedMode switch
        {
            LoopMode.PrefixSum =>
                result == values.Take(j).Sum(),

            LoopMode.CountGreaterThanThreshold =>
                result == values.Take(j)
                    .Count(v => v > Threshold),

            LoopMode.PrefixMax =>
                j >= 1 && result == values.Take(j).Max(),

            _ => false
        };
    }

    /// <summary>Проверяет выполнение постусловия Post для накопителя res.</summary>
    private bool CheckPost(int result)
    {
        return _preset is not null && result == _preset.ExpectedResult;
    }

    /// <summary>Вычисляет ожидаемый результат режима для заданного массива.</summary>
    private static int ComputeExpected(
        int[] values, LoopMode mode, int threshold)
    {
        return mode switch
        {
            LoopMode.PrefixSum => values.Sum(),

            LoopMode.CountGreaterThanThreshold =>
                values.Count(v => v > threshold),

            LoopMode.PrefixMax =>
                values.Length > 0 ? values.Max() : 0,

            _ => 0
        };
    }

    #endregion
}

/// <summary>
/// Ячейка массива в таблице DataGrid: индекс, редактируемое значение
/// и флаги подсветки (текущая ячейка, обработанная циклом).
/// </summary>
public sealed class LoopCellViewModel : ObservableObject
{
    #region Свойства

    /// <summary>Индекс элемента массива (0..n-1).</summary>
    public int Index { get; }

    private int _value;

    /// <summary>
    /// Значение элемента. Редактируется пользователем;
    /// после правки состояние исполнения обновляется кнопкой «Сброс».
    /// </summary>
    public int Value
    {
        get => _value;
        set => Set(ref _value, Math.Max(0, value));
    }

    private bool _isCurrent;

    /// <summary>Подсветка: сейчас обрабатывается индекс j.</summary>
    public bool IsCurrent
    {
        get => _isCurrent;
        set => Set(ref _isCurrent, value);
    }

    private bool _isModified;

    /// <summary>Подсветка: ячейка уже обработана циклом.</summary>
    public bool IsModified
    {
        get => _isModified;
        set => Set(ref _isModified, value);
    }

    #endregion

    #region Конструктор

    /// <summary>Создаёт ячейку с заданным индексом и начальным значением.</summary>
    public LoopCellViewModel(int index, int value)
    {
        Index = index;
        _value = value;
    }

    #endregion
}

/// <summary>
/// Строка списка условий корректности (или условий определённости)
/// для ItemsControl: переводит статус из Domain в символ и цвет,
/// хранит описание и определение для всплывающей подсказки.
/// </summary>
public sealed class LoopConditionViewModel
{
    #region Свойства для привязок

    /// <summary>Символ статуса: ✓, ✗, ? или !.</summary>
    public string StatusSymbol { get; }

    /// <summary>Цвет символа статуса.</summary>
    public Brush StatusColor { get; }

    /// <summary>Название и формула условия (основная строка списка).</summary>
    public string Description { get; }

    /// <summary>Определение и разбор условия словами (для ToolTip).</summary>
    public string Definition { get; }

    #endregion

    #region Конструкторы

    /// <summary>Создаёт элемент из условия, возвращённого Domain.</summary>
    public LoopConditionViewModel(LoopCondition condition)
    {
        (StatusSymbol, StatusColor) = condition.Status switch
        {
            LoopConditionStatus.Passed => ("✓", Brushes.Green),
            LoopConditionStatus.Failed => ("✗", Brushes.Red),
            LoopConditionStatus.NotProven => ("?", Brushes.Orange),
            _ => ("!", Brushes.DarkRed)
        };

        Description = $"{condition.Name}. {condition.Formula}";
        Definition = condition.Explanation;
    }

    /// <summary>Создаёт элемент вручную (для локальных условий Def).</summary>
    public LoopConditionViewModel(string symbol, Brush color,
        string description, string definition)
    {
        StatusSymbol = symbol;
        StatusColor = color;
        Description = description;
        Definition = definition;
    }

    #endregion
}

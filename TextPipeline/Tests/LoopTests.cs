using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using TextPipeline.ViewModels;

using WpEngine.Loops;

namespace Tests;

public class LoopTests
{
    // Проверяем создание начального состояния для PrefixSum.
    [Fact]
    public void Constructor_PrefixSum_CreatesInitialState()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4, 6 },
            LoopMode.PrefixSum);

        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(3, state.Length);
        Assert.Equal(3, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем создание начального состояния для Count.
    [Fact]
    public void Constructor_Count_CreatesInitialState()
    {
        var state = new LoopExecutionState(
            new[] { 2, 5, 8 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(5, state.Threshold);
        Assert.Equal(3, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем создание состояния PrefixMax с первым элементом массива.
    [Fact]
    public void Constructor_PrefixMax_CreatesCorrectInitialState()
    {
        var state = new LoopExecutionState(
            new[] { 4, 7, 2 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: 4);

        Assert.Equal(1, state.J);
        Assert.Equal(4, state.Res);
        Assert.Equal(2, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем, что исходный массив копируется при создании состояния.
    [Fact]
    public void Constructor_ArrayChangesAfterCreation_DoesNotChangeState()
    {
        var array = new[] { 1, 2, 3 };

        var state = new LoopExecutionState(
            array,
            LoopMode.PrefixSum);

        array[0] = 100;

        Assert.Equal(1, state.Array[0]);
    }

    // Проверяем, что состояние с индексом в конце массива считается завершённым.
    [Fact]
    public void Constructor_IndexAtArrayEnd_CreatesCompletedState()
    {
        var state = new LoopExecutionState(
            new[] { 1, 2, 3 },
            LoopMode.PrefixSum,
            initialIndex: 3,
            initialResult: 6);

        Assert.True(state.IsCompleted);
        Assert.Equal(3, state.J);
        Assert.Equal(0, state.Remaining);
    }

    // Проверяем создание состояния с пустым массивом для PrefixSum.
    [Fact]
    public void Constructor_EmptyArrayPrefixSum_CreatesCompletedState()
    {
        var state = new LoopExecutionState(
            Array.Empty<int>(),
            LoopMode.PrefixSum);

        Assert.True(state.IsCompleted);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(0, state.Remaining);
    }

    // Проверяем создание состояния с пустым массивом для Count.
    [Fact]
    public void Constructor_EmptyArrayCount_CreatesCompletedState()
    {
        var state = new LoopExecutionState(
            Array.Empty<int>(),
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        Assert.True(state.IsCompleted);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(0, state.Remaining);
    }

    // Проверяем, что для PrefixMax нельзя использовать пустой массив.
    [Fact]
    public void Constructor_EmptyArrayPrefixMax_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new LoopExecutionState(
                Array.Empty<int>(),
                LoopMode.PrefixMax));
    }

    // Проверяем обработку отрицательного начального индекса.
    [Fact]
    public void Constructor_NegativeInitialIndex_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoopExecutionState(
                new[] { 1, 2, 3 },
                LoopMode.PrefixSum,
                initialIndex: -1));
    }

    // Проверяем обработку начального индекса, превышающего длину массива.
    [Fact]
    public void Constructor_IndexGreaterThanLength_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoopExecutionState(
                new[] { 1, 2, 3 },
                LoopMode.PrefixSum,
                initialIndex: 4));
    }

    // Проверяем, что для PrefixMax нельзя задать неправильный начальный индекс.
    [Fact]
    public void Constructor_PrefixMaxWrongInitialIndex_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new LoopExecutionState(
                new[] { 4, 7, 2 },
                LoopMode.PrefixMax,
                initialIndex: 0,
                initialResult: 0));
    }

    // Проверяем, что для PrefixMax нельзя задать неправильный начальный результат.
    [Fact]
    public void Constructor_PrefixMaxWrongInitialResult_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new LoopExecutionState(
                new[] { 4, 7, 2 },
                LoopMode.PrefixMax,
                initialIndex: 1,
                initialResult: 0));
    }

    // Проверяем обработку null вместо массива.
    [Fact]
    public void Constructor_NullArray_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LoopExecutionState(
                null!,
                LoopMode.PrefixSum));
    }

    // Проверяем выполнение одного шага PrefixSum.
    [Fact]
    public void ExecuteOneStep_PrefixSum_AddsCurrentElement()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4, 6 },
            LoopMode.PrefixSum);

        bool result = state.ExecuteOneStep();

        Assert.True(result);
        Assert.Equal(2, state.Res);
        Assert.Equal(1, state.J);
        Assert.Equal(2, state.Remaining);
    }

    // Проверяем выполнение нескольких шагов PrefixSum.
    [Fact]
    public void ExecuteOneStep_PrefixSum_MultipleStepsAccumulateSum()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4, 6 },
            LoopMode.PrefixSum);

        state.ExecuteOneStep();
        state.ExecuteOneStep();

        Assert.Equal(6, state.Res);
        Assert.Equal(2, state.J);
        Assert.Equal(1, state.Remaining);
    }

    // Проверяем выполнение одного шага Count при превышении порога.
    [Fact]
    public void ExecuteOneStep_Count_ElementGreaterThanThreshold_IncrementsResult()
    {
        var state = new LoopExecutionState(
            new[] { 8, 3, 5 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        state.ExecuteOneStep();

        Assert.Equal(1, state.Res);
        Assert.Equal(1, state.J);
    }

    // Проверяем, что Count не увеличивается при равенстве порогу.
    [Fact]
    public void ExecuteOneStep_Count_ElementEqualToThreshold_DoesNotIncrementResult()
    {
        var state = new LoopExecutionState(
            new[] { 5, 8 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        state.ExecuteOneStep();

        Assert.Equal(0, state.Res);
        Assert.Equal(1, state.J);
    }

    // Проверяем, что Count не увеличивается при значении ниже порога.
    [Fact]
    public void ExecuteOneStep_Count_ElementBelowThreshold_DoesNotIncrementResult()
    {
        var state = new LoopExecutionState(
            new[] { 3, 8 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        state.ExecuteOneStep();

        Assert.Equal(0, state.Res);
        Assert.Equal(1, state.J);
    }

    // Проверяем обновление максимума PrefixMax.
    [Fact]
    public void ExecuteOneStep_PrefixMax_GreaterElementUpdatesResult()
    {
        var state = new LoopExecutionState(
            new[] { 4, 7, 2 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: 4);

        state.ExecuteOneStep();

        Assert.Equal(7, state.Res);
        Assert.Equal(2, state.J);
        Assert.Equal(1, state.Remaining);
    }

    // Проверяем сохранение максимума PrefixMax при меньшем элементе.
    [Fact]
    public void ExecuteOneStep_PrefixMax_SmallerElementKeepsResult()
    {
        var state = new LoopExecutionState(
            new[] { 10, 4, 2 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: 10);

        state.ExecuteOneStep();

        Assert.Equal(10, state.Res);
        Assert.Equal(2, state.J);
    }

    // Проверяем сохранение максимума PrefixMax при равном элементе.
    [Fact]
    public void ExecuteOneStep_PrefixMax_EqualElementKeepsResult()
    {
        var state = new LoopExecutionState(
            new[] { 7, 7, 2 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: 7);

        state.ExecuteOneStep();

        Assert.Equal(7, state.Res);
        Assert.Equal(2, state.J);
    }

    // Проверяем завершение PrefixSum после последнего шага.
    [Fact]
    public void ExecuteOneStep_LastStepPrefixSum_MarksStateCompleted()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4 },
            LoopMode.PrefixSum);

        state.ExecuteOneStep();
        bool result = state.ExecuteOneStep();

        Assert.True(result);
        Assert.True(state.IsCompleted);
        Assert.Equal(2, state.J);
        Assert.Equal(0, state.Remaining);
        Assert.Equal(6, state.Res);
    }

    // Проверяем, что шаг после завершения не изменяет состояние.
    [Fact]
    public void ExecuteOneStep_CompletedState_DoesNotChangeState()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4 },
            LoopMode.PrefixSum);

        state.ExecuteAll();

        int previousResult = state.Res;
        int previousIndex = state.J;

        bool result = state.ExecuteOneStep();

        Assert.False(result);
        Assert.Equal(previousResult, state.Res);
        Assert.Equal(previousIndex, state.J);
        Assert.True(state.IsCompleted);
    }

    // Проверяем полный запуск PrefixSum.
    [Fact]
    public void ExecuteAll_PrefixSum_ReturnsTotalSum()
    {
        var state = new LoopExecutionState(
            new[] { 2, 4, 6, 8 },
            LoopMode.PrefixSum);

        state.ExecuteAll();

        Assert.Equal(20, state.Res);
        Assert.Equal(4, state.J);
        Assert.Equal(0, state.Remaining);
        Assert.True(state.IsCompleted);
    }

    // Проверяем полный запуск Count.
    [Fact]
    public void ExecuteAll_Count_ReturnsNumberOfElementsAboveThreshold()
    {
        var state = new LoopExecutionState(
            new[] { 2, 9, 4, 12, 7, 3 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5);

        state.ExecuteAll();

        Assert.Equal(3, state.Res);
        Assert.Equal(6, state.J);
        Assert.Equal(0, state.Remaining);
        Assert.True(state.IsCompleted);
    }

    // Проверяем полный запуск PrefixMax.
    [Fact]
    public void ExecuteAll_PrefixMax_ReturnsMaximumElement()
    {
        var state = new LoopExecutionState(
            new[] { -8, -3, -15, -1, -7 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: -8);

        state.ExecuteAll();

        Assert.Equal(-1, state.Res);
        Assert.Equal(5, state.J);
        Assert.Equal(0, state.Remaining);
        Assert.True(state.IsCompleted);
    }

    // Проверяем PrefixSum на пустом массиве.
    [Fact]
    public void ExecuteAll_EmptyArrayPrefixSum_RemainsCompleted()
    {
        var state = new LoopExecutionState(
            Array.Empty<int>(),
            LoopMode.PrefixSum);

        state.ExecuteAll();

        Assert.Equal(0, state.Res);
        Assert.Equal(0, state.J);
        Assert.True(state.IsCompleted);
    }

    // Проверяем Count на пустом массиве.
    [Fact]
    public void ExecuteAll_EmptyArrayCount_RemainsCompleted()
    {
        var state = new LoopExecutionState(
            Array.Empty<int>(),
            LoopMode.CountGreaterThanThreshold);

        state.ExecuteAll();

        Assert.Equal(0, state.Res);
        Assert.Equal(0, state.J);
        Assert.True(state.IsCompleted);
    }

    // Проверяем PrefixMax на массиве из одного элемента.
    [Fact]
    public void ExecuteAll_PrefixMaxSingleElement_CompletesWithoutExtraSteps()
    {
        var state = new LoopExecutionState(
            new[] { -5 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: -5);

        state.ExecuteAll();

        Assert.Equal(-5, state.Res);
        Assert.Equal(1, state.J);
        Assert.Equal(0, state.Remaining);
        Assert.True(state.IsCompleted);
    }

    // Проверяем корректность PrefixMax на массиве отрицательных чисел.
    [Fact]
    public void ExecuteAll_PrefixMaxNegativeArray_ReturnsLargestNegativeElement()
    {
        var state = new LoopExecutionState(
            new[] { -10, -20, -3, -15 },
            LoopMode.PrefixMax,
            initialIndex: 1,
            initialResult: -10);

        state.ExecuteAll();

        Assert.Equal(-3, state.Res);
        Assert.True(state.IsCompleted);
    }

    // Проверяем переполнение при накоплении суммы.
    [Fact]
    public void ExecuteOneStep_PrefixSumOverflow_ThrowsOverflowException()
    {
        var state = new LoopExecutionState(
            new[] { 1 },
            LoopMode.PrefixSum,
            initialResult: int.MaxValue);

        Assert.Throws<OverflowException>(() =>
            state.ExecuteOneStep());
    }

    // Проверяем переполнение счётчика Count.
    [Fact]
    public void ExecuteOneStep_CountOverflow_ThrowsOverflowException()
    {
        var state = new LoopExecutionState(
            new[] { 10 },
            LoopMode.CountGreaterThanThreshold,
            threshold: 5,
            initialResult: int.MaxValue);

        Assert.Throws<OverflowException>(() =>
            state.ExecuteOneStep());
    }

    // Проверяем обработку неизвестного режима исполнения.
    [Fact]
    public void ExecuteOneStep_UnknownMode_ThrowsInvalidOperationException()
    {
        var state = new LoopExecutionState(
            new[] { 1 },
            (LoopMode)999);

        Assert.Throws<InvalidOperationException>(() =>
            state.ExecuteOneStep());
    }

    // Проверяем, что перечисление LoopMode содержит три ожидаемых режима.
    [Fact]
    public void LoopMode_ContainsThreeExpectedModes()
    {
        Assert.Equal(3, Enum.GetValues<LoopMode>().Length);
        Assert.Contains(LoopMode.PrefixSum, Enum.GetValues<LoopMode>());
        Assert.Contains(LoopMode.CountGreaterThanThreshold, Enum.GetValues<LoopMode>());
        Assert.Contains(LoopMode.PrefixMax, Enum.GetValues<LoopMode>());
    }

    // Проверяем создание начального состояния пресета PrefixSum.
    [Fact]
    public void LoopPreset_CreateInitialState_PrefixSum()
    {
        var preset = LoopPresetProvider.GetByName("Сумма");

        var state = preset.CreateInitialState();

        Assert.Equal(LoopMode.PrefixSum, state.Mode);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(preset.Array.Length, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем создание начального состояния пресета Count.
    [Fact]
    public void LoopPreset_CreateInitialState_Count()
    {
        var preset = LoopPresetProvider.GetByName("Счётчик > T");

        var state = preset.CreateInitialState();

        Assert.Equal(LoopMode.CountGreaterThanThreshold, state.Mode);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
        Assert.Equal(preset.Threshold, state.Threshold);
        Assert.Equal(preset.Array.Length, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем создание начального состояния пресета PrefixMax.
    [Fact]
    public void LoopPreset_CreateInitialState_PrefixMax()
    {
        var preset = LoopPresetProvider.GetByName("Максимум");

        var state = preset.CreateInitialState();

        Assert.Equal(LoopMode.PrefixMax, state.Mode);
        Assert.Equal(1, state.J);
        Assert.Equal(preset.Array[0], state.Res);
        Assert.Equal(preset.Array.Length - 1, state.Remaining);
        Assert.False(state.IsCompleted);
    }

    // Проверяем, что пресет PrefixSum корректно обрабатывает пустой массив.
    [Fact]
    public void LoopPreset_CreateInitialState_EmptyArrayPrefixSum()
    {
        var preset = new LoopPreset
        {
            Name = "Пустая сумма",
            Strategy = LoopStrategies.PrefixSum,
            Array = Array.Empty<int>()
        };

        var state = preset.CreateInitialState();

        Assert.True(state.IsCompleted);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
    }

    // Проверяем, что пресет Count корректно обрабатывает пустой массив.
    [Fact]
    public void LoopPreset_CreateInitialState_EmptyArrayCount()
    {
        var preset = new LoopPreset
        {
            Name = "Пустой счётчик",
            Strategy = LoopStrategies.CountGreaterThanT,
            Array = Array.Empty<int>(),
            Threshold = 5
        };

        var state = preset.CreateInitialState();

        Assert.True(state.IsCompleted);
        Assert.Equal(0, state.J);
        Assert.Equal(0, state.Res);
    }

    // Проверяем, что пустой массив для пресета PrefixMax вызывает исключение.
    [Fact]
    public void LoopPreset_CreateInitialState_EmptyArrayPrefixMax()
    {
        var preset = new LoopPreset
        {
            Name = "Пустой максимум",
            Strategy = LoopStrategies.PrefixMax,
            Array = Array.Empty<int>()
        };

        Assert.Throws<InvalidOperationException>(() =>
            preset.CreateInitialState());
    }

    // Проверяем, что GetAll возвращает три готовых пресета.
    [Fact]
    public void LoopPresetProvider_GetAll_ReturnsThreePresets()
    {
        var presets = LoopPresetProvider.GetAll();

        Assert.Equal(3, presets.Count);
    }

    // Проверяем названия готовых пресетов.
    [Fact]
    public void LoopPresetProvider_GetAll_ReturnsExpectedNames()
    {
        var presets = LoopPresetProvider.GetAll();

        Assert.Equal(
            new[] { "Сумма", "Счётчик > T", "Максимум" },
            presets.Select(p => p.Name).ToArray());
    }

    // Проверяем соответствие пресетов режимам.
    [Fact]
    public void LoopPresetProvider_GetAll_ReturnsExpectedModes()
    {
        var presets = LoopPresetProvider.GetAll();

        Assert.Equal(LoopMode.PrefixSum, presets[0].Strategy.Mode);
        Assert.Equal(LoopMode.CountGreaterThanThreshold, presets[1].Strategy.Mode);
        Assert.Equal(LoopMode.PrefixMax, presets[2].Strategy.Mode);
    }

    // Проверяем правильность ожидаемых результатов готовых пресетов.
    [Fact]
    public void LoopPresetProvider_GetAll_ReturnsExpectedResults()
    {
        var presets = LoopPresetProvider.GetAll();

        Assert.Equal(30, presets[0].ExpectedResult);
        Assert.Equal(3, presets[1].ExpectedResult);
        Assert.Equal(-1, presets[2].ExpectedResult);
    }

    // Проверяем правильность порога в пресете Count.
    [Fact]
    public void LoopPresetProvider_CountPreset_HasExpectedThreshold()
    {
        var preset = LoopPresetProvider.GetByName("Счётчик > T");

        Assert.Equal(5, preset.Threshold);
    }

    // Проверяем, что ожидаемый результат пресета PrefixSum совпадает с исполнением.
    [Fact]
    public void LoopPresetProvider_SumPreset_ExpectedResultMatchesExecution()
    {
        var preset = LoopPresetProvider.GetByName("Сумма");

        var state = preset.CreateInitialState();
        state.ExecuteAll();

        Assert.Equal(preset.ExpectedResult, state.Res);
    }

    // Проверяем, что ожидаемый результат пресета Count совпадает с исполнением.
    [Fact]
    public void LoopPresetProvider_CountPreset_ExpectedResultMatchesExecution()
    {
        var preset = LoopPresetProvider.GetByName("Счётчик > T");

        var state = preset.CreateInitialState();
        state.ExecuteAll();

        Assert.Equal(preset.ExpectedResult, state.Res);
    }

    // Проверяем, что ожидаемый результат пресета PrefixMax совпадает с исполнением.
    [Fact]
    public void LoopPresetProvider_MaxPreset_ExpectedResultMatchesExecution()
    {
        var preset = LoopPresetProvider.GetByName("Максимум");

        var state = preset.CreateInitialState();
        state.ExecuteAll();

        Assert.Equal(preset.ExpectedResult, state.Res);
    }

    // Проверяем поиск пресета по имени.
    [Fact]
    public void LoopPresetProvider_GetByName_ReturnsSumPreset()
    {
        var preset = LoopPresetProvider.GetByName("Сумма");

        Assert.Equal("Сумма", preset.Name);
        Assert.Equal(LoopMode.PrefixSum, preset.Strategy.Mode);
    }

    // Проверяем поиск пресета без учёта регистра.
    [Fact]
    public void LoopPresetProvider_GetByName_IsCaseInsensitive()
    {
        var preset = LoopPresetProvider.GetByName("сУмМа");

        Assert.Equal("Сумма", preset.Name);
    }

    // Проверяем, что поиск неизвестного пресета вызывает исключение.
    [Fact]
    public void LoopPresetProvider_GetByName_UnknownName_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            LoopPresetProvider.GetByName("Неизвестный пресет"));
    }

    // Проверяем, что поиск пресета с пустым именем вызывает исключение.
    [Fact]
    public void LoopPresetProvider_GetByName_EmptyName_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            LoopPresetProvider.GetByName(""));
    }

    // Проверяем, что поиск пресета с null вызывает исключение.
    [Fact]
    public void LoopPresetProvider_GetByName_NullName_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            LoopPresetProvider.GetByName(null!));
    }

    // Проверяем, что стратегия PrefixSum содержит все необходимые формулы.
    [Fact]
    public void LoopStrategies_PrefixSum_ContainsRequiredFormulas()
    {
        var strategy = LoopStrategies.PrefixSum;

        Assert.Equal(LoopMode.PrefixSum, strategy.Mode);
        Assert.False(string.IsNullOrWhiteSpace(strategy.Name));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Pre));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Invariant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Post));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Variant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Guard));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Body));
    }

    // Проверяем, что стратегия Count содержит все необходимые формулы.
    [Fact]
    public void LoopStrategies_Count_ContainsRequiredFormulas()
    {
        var strategy = LoopStrategies.CountGreaterThanT;

        Assert.Equal(LoopMode.CountGreaterThanThreshold, strategy.Mode);
        Assert.False(string.IsNullOrWhiteSpace(strategy.Name));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Pre));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Invariant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Post));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Variant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Guard));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Body));
    }

    // Проверяем, что стратегия PrefixMax содержит все необходимые формулы.
    [Fact]
    public void LoopStrategies_PrefixMax_ContainsRequiredFormulas()
    {
        var strategy = LoopStrategies.PrefixMax;

        Assert.Equal(LoopMode.PrefixMax, strategy.Mode);
        Assert.False(string.IsNullOrWhiteSpace(strategy.Name));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Pre));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Invariant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Post));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Variant));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Guard));
        Assert.False(string.IsNullOrWhiteSpace(strategy.Body));
    }

    // Проверяем, что каждая стратегия содержит русские пояснения.
    [Fact]
    public void LoopStrategies_All_ContainRequiredExplanations()
    {
        foreach (var strategy in LoopStrategies.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(strategy.PreExplanation));
            Assert.False(string.IsNullOrWhiteSpace(strategy.InvariantExplanation));
            Assert.False(string.IsNullOrWhiteSpace(strategy.PostExplanation));
            Assert.False(string.IsNullOrWhiteSpace(strategy.VariantExplanation));
            Assert.False(string.IsNullOrWhiteSpace(strategy.BodyExplanation));
        }
    }

    // Проверяем, что список All содержит все три стратегии.
    [Fact]
    public void LoopStrategies_All_ContainsThreeStrategies()
    {
        Assert.Equal(3, LoopStrategies.All.Count);
    }

    // Проверяем, что список All содержит стратегии всех режимов.
    [Fact]
    public void LoopStrategies_All_ContainsAllModes()
    {
        var modes = LoopStrategies.All.Select(s => s.Mode).ToArray();

        Assert.Contains(LoopMode.PrefixSum, modes);
        Assert.Contains(LoopMode.CountGreaterThanThreshold, modes);
        Assert.Contains(LoopMode.PrefixMax, modes);
    }

    // Проверяем получение стратегии PrefixSum по режиму.
    [Fact]
    public void LoopStrategies_Get_ReturnsPrefixSum()
    {
        var strategy = LoopStrategies.Get(LoopMode.PrefixSum);

        Assert.Same(LoopStrategies.PrefixSum, strategy);
    }

    // Проверяем получение стратегии Count по режиму.
    [Fact]
    public void LoopStrategies_Get_ReturnsCount()
    {
        var strategy = LoopStrategies.Get(LoopMode.CountGreaterThanThreshold);

        Assert.Same(LoopStrategies.CountGreaterThanT, strategy);
    }

    // Проверяем получение стратегии PrefixMax по режиму.
    [Fact]
    public void LoopStrategies_Get_ReturnsPrefixMax()
    {
        var strategy = LoopStrategies.Get(LoopMode.PrefixMax);

        Assert.Same(LoopStrategies.PrefixMax, strategy);
    }

    // Проверяем, что для неизвестного режима стратегия не возвращается.
    [Fact]
    public void LoopStrategies_Get_UnknownMode_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() =>
            LoopStrategies.Get((LoopMode)999));
    }

    // Проверяем заполнение всех свойств модели LoopStrategy.
    [Fact]
    public void LoopStrategy_Properties_CanBeInitialized()
    {
        var strategy = new LoopStrategy
        {
            Mode = LoopMode.PrefixSum,
            Name = "Тестовая стратегия",
            Pre = "Pre",
            Invariant = "Inv",
            Post = "Post",
            Variant = "t",
            Guard = "B",
            Body = "S",
            PreExplanation = "Пояснение Pre",
            InvariantExplanation = "Пояснение Inv",
            PostExplanation = "Пояснение Post",
            VariantExplanation = "Пояснение t",
            BodyExplanation = "Пояснение S"
        };

        Assert.Equal(LoopMode.PrefixSum, strategy.Mode);
        Assert.Equal("Тестовая стратегия", strategy.Name);
        Assert.Equal("Pre", strategy.Pre);
        Assert.Equal("Inv", strategy.Invariant);
        Assert.Equal("Post", strategy.Post);
        Assert.Equal("t", strategy.Variant);
        Assert.Equal("B", strategy.Guard);
        Assert.Equal("S", strategy.Body);
        Assert.Equal("Пояснение Pre", strategy.PreExplanation);
        Assert.Equal("Пояснение Inv", strategy.InvariantExplanation);
        Assert.Equal("Пояснение Post", strategy.PostExplanation);
        Assert.Equal("Пояснение t", strategy.VariantExplanation);
        Assert.Equal("Пояснение S", strategy.BodyExplanation);
    }

    // Проверяем значения по умолчанию свойств LoopStrategy.
    [Fact]
    public void LoopStrategy_DefaultValues_AreCorrect()
    {
        var strategy = new LoopStrategy();

        Assert.Equal(LoopMode.PrefixSum, strategy.Mode);
        Assert.Equal("", strategy.Name);
        Assert.Equal("", strategy.Pre);
        Assert.Equal("", strategy.Invariant);
        Assert.Equal("", strategy.Post);
        Assert.Equal("", strategy.Variant);
        Assert.Equal("", strategy.Guard);
        Assert.Equal("", strategy.Body);
        Assert.Equal("", strategy.PreExplanation);
        Assert.Equal("", strategy.InvariantExplanation);
        Assert.Equal("", strategy.PostExplanation);
        Assert.Equal("", strategy.VariantExplanation);
        Assert.Equal("", strategy.BodyExplanation);
    }

    // LoopCondition — проверка модели условия верификации (3 теста)

    // Проверяет значения свойств LoopCondition по умолчанию.
    [Fact]
    public void LoopCondition_DefaultProperties_AreInitializedCorrectly()
    {
        var condition = new LoopCondition();

        Assert.Equal(string.Empty, condition.Name);
        Assert.Equal(string.Empty, condition.Formula);
        Assert.Equal(string.Empty, condition.Explanation);
        Assert.Equal(LoopConditionStatus.Passed, condition.Status);
    }
    

    // Проверяет возможность задать все свойства LoopCondition вручную.
    [Fact]
    public void LoopCondition_CanInitializeAllProperties()
    {
        var condition = new LoopCondition
        {
            Name = "Test condition",
            Formula = "x > 0",
            Status = LoopConditionStatus.Passed,
            Explanation = "Test explanation",
            CalculatedWp = "x > 1"
        };

        Assert.Equal("Test condition", condition.Name);
        Assert.Equal("x > 0", condition.Formula);
        Assert.Equal(LoopConditionStatus.Passed, condition.Status);
        Assert.Equal("Test explanation", condition.Explanation);
        Assert.Equal("x > 1", condition.CalculatedWp);
    }

    // Проверяет возможность присвоения каждому статусу условия значения Status.
    [Fact]
    public void LoopCondition_AllStatuses_CanBeAssigned()
    {
        foreach (LoopConditionStatus status in Enum.GetValues<LoopConditionStatus>())
        {
            var condition = new LoopCondition
            {
                Status = status
            };

            Assert.Equal(status, condition.Status);
        }
    }

    // LoopCorrectnessChecker — конкретная проверка выполнения

    // Проверяет, что для каждого стандартного пресета формируются четыре условия проверки.
    [Fact]
    public void VerifyConcreteExecution_AllPresets_ReturnFourConditions()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.Equal(4, conditions.Count);
        }
    }

    // Проверяет, что все четыре условия конкретной проверки выполнены для стандартных пресетов.
    [Fact]
    public void VerifyConcreteExecution_AllPresets_PassAllConditions()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.All(conditions, condition =>
                Assert.Equal(LoopConditionStatus.Passed, condition.Status));
        }
    }

    // Проверяет название, формулу и пояснение условия инициализации инварианта.
    [Fact]
    public void VerifyConcreteExecution_FirstCondition_IsInvariantInitialization()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.Equal("1. Инициализация инварианта", conditions[0].Name);
            Assert.Contains("Pre => Inv", conditions[0].Formula);
            Assert.NotEmpty(conditions[0].Explanation);
        }
    }

    // Проверяет название, формулу и пояснение условия сохранения инварианта.
    [Fact]
    public void VerifyConcreteExecution_SecondCondition_IsInvariantPreservation()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.Equal("2. Сохранение инварианта", conditions[1].Name);
            Assert.Contains("Inv", conditions[1].Formula);
            Assert.NotEmpty(conditions[1].Explanation);
        }
    }

    // Проверяет название, формулу и пояснение условия достижения постусловия.
    [Fact]
    public void VerifyConcreteExecution_ThirdCondition_IsPostcondition()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.Equal("3. Достижение постусловия", conditions[2].Name);
            Assert.Contains("Post", conditions[2].Formula);
            Assert.NotEmpty(conditions[2].Explanation);
        }
    }

    // Проверяет название, формулу и пояснение условия убывания варианта цикла.
    [Fact]
    public void VerifyConcreteExecution_FourthCondition_IsVariant()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.Equal("4. Убывание варианта", conditions[3].Name);
            Assert.NotEmpty(conditions[3].Formula);
            Assert.NotEmpty(conditions[3].Explanation);
        }
    }

    // Проверяет, что формулы всех условий конкретной проверки не являются пустыми.
    [Fact]
    public void VerifyConcreteExecution_AllConditions_HaveNonEmptyFormulas()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.All(conditions, condition =>
                Assert.False(string.IsNullOrWhiteSpace(condition.Formula)));
        }
    }

    // Проверяет, что все условия конкретной проверки содержат пояснения.
    [Fact]
    public void VerifyConcreteExecution_AllConditions_HaveExplanations()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifyConcreteExecution(preset);

            Assert.All(conditions, condition =>
                Assert.False(string.IsNullOrWhiteSpace(condition.Explanation)));
        }
    }

    // Проверяет, что передача null вместо пресета вызывает ArgumentNullException.
    [Fact]
    public void VerifyConcreteExecution_NullPreset_ThrowsArgumentNullException()
    {
        var checker = new LoopCorrectnessChecker();

        Assert.Throws<ArgumentNullException>(() =>
        {
            checker.VerifyConcreteExecution(null);
        });
    }
    // LoopCorrectnessChecker — символическая проверка

    // Проверяет, что для каждой стандартной стратегии формируются четыре символических условия.
    [Fact]
    public void VerifySymbolically_AllStrategies_ReturnFourConditions()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.Equal(4, conditions.Count);
        }
    }

    // Проверяет последовательность названий четырех символических условий.
    [Fact]
    public void VerifySymbolically_AllStrategies_ReturnExpectedConditionNames()
    {
        var checker = new LoopCorrectnessChecker();

        string[] expectedNames =
        {
        "1. Инициализация инварианта",
        "2. Сохранение инварианта",
        "3. Достижение постусловия",
        "4. Убывание варианта"
    };

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.Equal(
                expectedNames,
                conditions.Select(condition => condition.Name).ToArray());
        }
    }

    // Проверяет, что символическая проверка вычисляет WP для условия сохранения инварианта.
    [Fact]
    public void VerifySymbolically_AllStrategies_CalculateWpSuccessfully()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            var preservation = conditions[1];

            Assert.Equal(
                LoopConditionStatus.NotProven,
                preservation.Status);

            Assert.NotNull(preservation.CalculatedWp);
            Assert.False(string.IsNullOrWhiteSpace(preservation.CalculatedWp));
        }
    }

    // Проверяет, что условие инициализации инварианта не получает статус доказанного при символическом анализе.
    [Fact]
    public void VerifySymbolically_InitializationCondition_IsNotProven()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.Equal(
                LoopConditionStatus.NotProven,
                conditions[0].Status);

            Assert.Null(conditions[0].CalculatedWp);
        }
    }

    // Проверяет, что условие сохранения инварианта содержит рассчитанное WP.
    [Fact]
    public void VerifySymbolically_PreservationCondition_ContainsCalculatedWp()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            var preservation = conditions[1];

            Assert.NotNull(preservation.CalculatedWp);
            Assert.Contains("wp", preservation.Formula);
        }
    }

    // Проверяет, что символическая проверка постусловия не помечает его как доказанное.
    [Fact]
    public void VerifySymbolically_Postcondition_IsNotProven()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.Equal(
                LoopConditionStatus.NotProven,
                conditions[2].Status);

            Assert.Null(conditions[2].CalculatedWp);
        }
    }

    // Проверяет, что символическая проверка варианта не помечает его как доказанное.
    [Fact]
    public void VerifySymbolically_VariantCondition_IsNotProven()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.Equal(
                LoopConditionStatus.NotProven,
                conditions[3].Status);

            Assert.Null(conditions[3].CalculatedWp);
        }
    }

    // Проверяет наличие формул у всех символических условий.
    [Fact]
    public void VerifySymbolically_AllConditions_HaveFormulas()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.All(conditions, condition =>
                Assert.False(string.IsNullOrWhiteSpace(condition.Formula)));
        }
    }

    // Проверяет наличие пояснений у всех символических условий.
    [Fact]
    public void VerifySymbolically_AllConditions_HaveExplanations()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var conditions = checker.VerifySymbolically(preset.Strategy);

            Assert.All(conditions, condition =>
                Assert.False(string.IsNullOrWhiteSpace(condition.Explanation)));
        }
    }

    // Проверяет, что передача null вместо стратегии вызывает ArgumentNullException.
    [Fact]
    public void VerifySymbolically_NullStrategy_ThrowsArgumentNullException()
    {
        var checker = new LoopCorrectnessChecker();

        Assert.Throws<ArgumentNullException>(() =>
        {
            checker.VerifySymbolically(null);
        });
    }

    // LoopCorrectnessChecker — объединенная проверка Verify

    // Проверяет, что Verify возвращает отчет и сохраняет название пресета.
    [Fact]
    public void Verify_AllPresets_ReturnVerificationReport()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            Assert.NotNull(report);
            Assert.Equal(preset.Name, report.PresetName);
        }
    }

    // Проверяет, что итоговый отчет содержит четыре условия конкретной проверки.
    [Fact]
    public void Verify_AllPresets_ReturnFourRuntimeConditions()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            Assert.Equal(4, report.Conditions.Count);
        }
    }

    // Проверяет, что итоговый отчет содержит четыре символических условия.
    [Fact]
    public void Verify_AllPresets_ReturnFourSymbolicConditions()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            Assert.Equal(4, report.SymbolicConditions.Count);
        }
    }

    // Проверяет, что все условия конкретной проверки в итоговом отчете пройдены.
    [Fact]
    public void Verify_AllPresets_RuntimeConditionsPass()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            Assert.True(report.RuntimePassed);
        }
    }

    // Проверяет, что итоговый отчет содержит рассчитанное WP.
    [Fact]
    public void Verify_AllPresets_CalculatedWpIsAvailable()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            Assert.NotNull(report.CalculatedWp);
            Assert.False(string.IsNullOrWhiteSpace(report.CalculatedWp));
        }
    }

    // Проверяет, что рассчитанное WP символического анализа присутствует в условии сохранения инварианта итогового отчета.
    [Fact]
    public void Verify_PreservationCondition_ContainsCalculatedWp()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            var preservation = report.Conditions[1];

            Assert.NotNull(preservation.CalculatedWp);
            Assert.Contains(
                report.SymbolicConditions[1].CalculatedWp!,
                preservation.CalculatedWp);
        }
    }

    // Проверяет, что пояснение условия сохранения инварианта объединяет результаты обоих видов анализа.
    [Fact]
    public void Verify_PreservationCondition_CombinesExplanations()
    {
        var checker = new LoopCorrectnessChecker();

        foreach (var preset in LoopPresetProvider.GetAll())
        {
            var report = checker.Verify(preset);

            var symbolicExplanation =
                report.SymbolicConditions[1].Explanation;

            Assert.Contains(
                symbolicExplanation,
                report.Conditions[1].Explanation);
        }
    }

    // Проверяет, что передача null вместо пресета вызывает ArgumentNullException.
    [Fact]
    public void Verify_NullPreset_ThrowsArgumentNullException()
    {
        var checker = new LoopCorrectnessChecker();

        Assert.Throws<ArgumentNullException>(
            () => checker.Verify(null!));
    }

    // LoopVerificationReport — проверка отчета верификации

    // Проверяет значения свойств отчета по умолчанию.
    [Fact]
    public void LoopVerificationReport_DefaultProperties_AreInitializedCorrectly()
    {
        var report = new LoopVerificationReport();

        Assert.Equal("", report.PresetName);
        Assert.Empty(report.Conditions);
        Assert.Empty(report.SymbolicConditions);
        Assert.False(report.RuntimePassed);
        Assert.Null(report.CalculatedWp);
    }

    // Проверяет возможность заполнения основных свойств отчета.
    [Fact]
    public void LoopVerificationReport_CanInitializeProperties()
    {
        var runtimeConditions = new[]
        {
        new LoopCondition
        {
            Name = "Runtime condition",
            Status = LoopConditionStatus.Passed
        }
    };

        var symbolicConditions = new[]
        {
        new LoopCondition
        {
            Name = "Symbolic condition",
            Status = LoopConditionStatus.NotProven,
            CalculatedWp = "x > 0"
        }
    };

        var report = new LoopVerificationReport
        {
            PresetName = "Test preset",
            Conditions = runtimeConditions,
            SymbolicConditions = symbolicConditions
        };

        Assert.Equal("Test preset", report.PresetName);
        Assert.Single(report.Conditions);
        Assert.Single(report.SymbolicConditions);
    }

    // Проверяет, что RuntimePassed возвращает true, если все четыре условия имеют статус Passed.
    [Fact]
    public void LoopVerificationReport_RuntimePassed_ReturnsTrueWhenAllFourConditionsPass()
    {
        var report = new LoopVerificationReport
        {
            Conditions = Enumerable.Range(0, 4)
                .Select(_ => new LoopCondition
                {
                    Status = LoopConditionStatus.Passed
                })
                .ToArray()
        };

        Assert.True(report.RuntimePassed);
    }

    // Проверяет, что RuntimePassed возвращает false, если хотя бы одно условие имеет статус Failed.
    [Fact]
    public void LoopVerificationReport_RuntimePassed_ReturnsFalseWhenConditionFails()
    {
        var report = new LoopVerificationReport
        {
            Conditions = new[]
            {
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Failed },
            new LoopCondition { Status = LoopConditionStatus.Passed }
        }
        };

        Assert.False(report.RuntimePassed);
    }

    // Проверяет, что RuntimePassed возвращает false, если хотя бы одно условие не доказано.
    [Fact]
    public void LoopVerificationReport_RuntimePassed_ReturnsFalseWhenConditionIsNotProven()
    {
        var report = new LoopVerificationReport
        {
            Conditions = new[]
            {
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.NotProven },
            new LoopCondition { Status = LoopConditionStatus.Passed }
        }
        };

        Assert.False(report.RuntimePassed);
    }

    // Проверяет, что RuntimePassed возвращает false, если хотя бы одно условие содержит ошибку анализа.
    [Fact]
    public void LoopVerificationReport_RuntimePassed_ReturnsFalseWhenConditionHasAnalysisError()
    {
        var report = new LoopVerificationReport
        {
            Conditions = new[]
            {
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.AnalysisError },
            new LoopCondition { Status = LoopConditionStatus.Passed }
        }
        };

        Assert.False(report.RuntimePassed);
    }

    // Проверяет, что RuntimePassed возвращает false при количестве условий, отличном от четырех.
    [Fact]
    public void LoopVerificationReport_RuntimePassed_ReturnsFalseWhenConditionCountIsNotFour()
    {
        var report = new LoopVerificationReport
        {
            Conditions = new[]
            {
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Passed },
            new LoopCondition { Status = LoopConditionStatus.Passed }
        }
        };

        Assert.False(report.RuntimePassed);
    }

    // Проверяет, что CalculatedWp возвращает первое доступное рассчитанное WP.
    [Fact]
    public void LoopVerificationReport_CalculatedWp_ReturnsFirstAvailableWp()
    {
        var report = new LoopVerificationReport
        {
            SymbolicConditions = new[]
            {
            new LoopCondition
            {
                CalculatedWp = null
            },
            new LoopCondition
            {
                CalculatedWp = "x > 0"
            },
            new LoopCondition
            {
                CalculatedWp = "y > 0"
            }
        }
        };

        Assert.Equal("x > 0", report.CalculatedWp);
    }

    // Проверяет, что CalculatedWp возвращает null, если все символические условия не содержат рассчитанного WP.
    [Fact]
    public void LoopVerificationReport_CalculatedWp_ReturnsNullWhenWpIsUnavailable()
    {
        var report = new LoopVerificationReport
        {
            SymbolicConditions = new[]
            {
            new LoopCondition { CalculatedWp = null },
            new LoopCondition { CalculatedWp = null }
        }
        };

        Assert.Null(report.CalculatedWp);
    }

    // Проверяет, что CalculatedWp возвращает null при отсутствии символических условий.
    [Fact]
    public void LoopVerificationReport_CalculatedWp_ReturnsNullWhenSymbolicConditionsAreEmpty()
    {
        var report = new LoopVerificationReport();

        Assert.Null(report.CalculatedWp);
    }

    // Проверяет, что сервис возвращает все доступные пресеты.
    [Fact]
    public void GetPresets_ReturnsAllAvailablePresets()
    {
        var service = new LoopWorkflowService();

        var presets = service.GetPresets();
        var expectedPresets = LoopPresetProvider.GetAll();

        Assert.Equal(expectedPresets.Count, presets.Count);

        foreach (var expectedPreset in expectedPresets)
        {
            Assert.Contains(
                presets,
                preset => preset.Name == expectedPreset.Name);
        }
    }

    // Проверяет, что сервис возвращает нужный пресет по его названию.
    [Fact]
    public void GetPreset_ReturnsPresetByName()
    {
        var service = new LoopWorkflowService();
        var expectedPreset = LoopPresetProvider.GetAll()[0];

        var actualPreset = service.GetPreset(expectedPreset.Name);

        Assert.Equal(expectedPreset.Name, actualPreset.Name);
        Assert.Equal(expectedPreset.Strategy.Mode, actualPreset.Strategy.Mode);
    }

    // Проверяет, что сервис возвращает стратегию выбранного пресета.
    [Fact]
    public void GetStrategy_ReturnsStrategyForPreset()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()[0];

        var strategy = service.GetStrategy(preset.Name);

        Assert.Equal(preset.Strategy.Mode, strategy.Mode);
    }

    // Проверяет, что сервис создаёт начальное состояние выполнения пресета.
    [Fact]
    public void CreateExecution_CreatesInitialState()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()[0];

        var state = service.CreateExecution(preset.Name);

        Assert.Equal(preset.Strategy.Mode, state.Mode);
        Assert.Equal(preset.CreateInitialState().J, state.J);
        Assert.False(state.IsCompleted);
    }

    // Проверяет, что ExecuteStep выполняет одну итерацию и возвращает true.
    [Fact]
    public void ExecuteStep_ExecutesOneIteration()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);
        var initialIndex = state.J;

        var result = service.ExecuteStep(state);

        Assert.True(result);
        Assert.Equal(initialIndex + 1, state.J);
    }

    // Проверяет, что ExecuteStep возвращает false, если выполнение уже завершено.
    [Fact]
    public void ExecuteStep_ReturnsFalseWhenExecutionIsCompleted()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);
        service.ExecuteAll(state);

        var result = service.ExecuteStep(state);

        Assert.False(result);
        Assert.True(state.IsCompleted);
    }

    // Проверяет, что ExecuteAll выполняет цикл до завершения.
    [Fact]
    public void ExecuteAll_CompletesExecution()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);

        service.ExecuteAll(state);

        Assert.True(state.IsCompleted);
        Assert.Equal(state.Length, state.J);
        Assert.Equal(0, state.Remaining);
    }

    // Проверяет, что ExecuteAll не изменяет уже завершённое состояние.
    [Fact]
    public void ExecuteAll_DoesNotChangeCompletedExecution()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);
        service.ExecuteAll(state);

        var indexBefore = state.J;
        var resultBefore = state.Res;

        service.ExecuteAll(state);

        Assert.Equal(indexBefore, state.J);
        Assert.Equal(resultBefore, state.Res);
        Assert.True(state.IsCompleted);
    }

    // Проверяет, что GetExecutionProgress возвращает актуальные показатели начального состояния.
    [Fact]
    public void GetExecutionProgress_ReturnsInitialProgress()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);
        var progress = service.GetExecutionProgress(state);

        Assert.Equal(state.J, progress.Index);
        Assert.Equal(state.Res, progress.Result);
        Assert.Equal(state.Remaining, progress.Remaining);
        Assert.Equal(state.IsCompleted, progress.IsCompleted);
    }

    // Проверяет, что GetExecutionProgress возвращает актуальные показатели после шага.
    [Fact]
    public void GetExecutionProgress_ReturnsProgressAfterStep()
    {
        var service = new LoopWorkflowService();
        var preset = LoopPresetProvider.GetAll()
            .First(preset => preset.CreateInitialState().Length > 0);

        var state = service.CreateExecution(preset.Name);
        service.ExecuteStep(state);

        var progress = service.GetExecutionProgress(state);

        Assert.Equal(state.J, progress.Index);
        Assert.Equal(state.Res, progress.Result);
        Assert.Equal(state.Remaining, progress.Remaining);
        Assert.Equal(state.IsCompleted, progress.IsCompleted);
    }

    // Проверяет, что ExecuteStep при передаче null вызывает ArgumentNullException.
    [Fact]
    public void ExecuteStep_NullState_ThrowsArgumentNullException()
    {
        var service = new LoopWorkflowService();

        Assert.Throws<ArgumentNullException>(() => service.ExecuteStep(null));
    }

    // Проверяет, что ExecuteAll при передаче null вызывает ArgumentNullException.
    [Fact]
    public void ExecuteAll_NullState_ThrowsArgumentNullException()
    {
        var service = new LoopWorkflowService();

        Assert.Throws<ArgumentNullException>(() => service.ExecuteAll(null));
    }

    // Проверяет, что GetExecutionProgress при передаче null вызывает ArgumentNullException.
    [Fact]
    public void GetExecutionProgress_NullState_ThrowsArgumentNullException()
    {
        var service = new LoopWorkflowService();

        Assert.Throws<ArgumentNullException>(
            () => service.GetExecutionProgress(null));
    }

    // Проверяет, что Verify по имени пресета возвращает отчёт проверки.
    [Fact]
    public void Verify_ByName_ReturnsVerificationReport()
    {
        var service = new LoopWorkflowService();
        var preset = service.GetPresets()[0];

        var report = service.Verify(preset.Name);

        Assert.NotNull(report);
        Assert.Equal(preset.Name, report.PresetName);
        Assert.Equal(4, report.Conditions.Count);
        Assert.Equal(4, report.SymbolicConditions.Count);
    }

    // Проверяет, что Verify по переданному пресету возвращает отчёт для него.
    [Fact]
    public void Verify_ByPreset_ReturnsVerificationReport()
    {
        var service = new LoopWorkflowService();
        var preset = service.GetPresets()[0];

        var report = service.Verify(preset);

        Assert.NotNull(report);
        Assert.Equal(preset.Name, report.PresetName);
        Assert.Equal(4, report.Conditions.Count);
        Assert.Equal(4, report.SymbolicConditions.Count);
    }

    // Проверяет, что Verify по имени и по объекту пресета дают одинаковые результаты.
    [Fact]
    public void Verify_ByNameAndPreset_ReturnsEquivalentReports()
    {
        var service = new LoopWorkflowService();
        var preset = service.GetPresets()[0];

        var reportByName = service.Verify(preset.Name);
        var reportByPreset = service.Verify(preset);

        Assert.Equal(
            reportByName.PresetName,
            reportByPreset.PresetName);

        Assert.Equal(
            reportByName.Conditions.Count,
            reportByPreset.Conditions.Count);

        for (int i = 0; i < reportByName.Conditions.Count; i++)
        {
            Assert.Equal(
                reportByName.Conditions[i].Status,
                reportByPreset.Conditions[i].Status);

            Assert.Equal(
                reportByName.Conditions[i].Formula,
                reportByPreset.Conditions[i].Formula);
        }
    }

    // Проверяет, что VerifyAll возвращает отчёты для всех доступных пресетов.
    [Fact]
    public void VerifyAll_ReturnsReportsForAllPresets()
    {
        var service = new LoopWorkflowService();

        var presets = service.GetPresets();
        var reports = service.VerifyAll();

        Assert.Equal(presets.Count, reports.Count);

        foreach (var preset in presets)
        {
            Assert.Contains(
                reports,
                report => report.PresetName == preset.Name);
        }
    }

    // Проверяет, что VerifyAll возвращает отчёты с четырьмя условиями каждого вида.
    [Fact]
    public void VerifyAll_ReturnsFourRuntimeAndSymbolicConditions()
    {
        var service = new LoopWorkflowService();

        var reports = service.VerifyAll();

        Assert.NotEmpty(reports);

        foreach (var report in reports)
        {
            Assert.Equal(4, report.Conditions.Count);
            Assert.Equal(4, report.SymbolicConditions.Count);
        }
    }

    // Проверяет, что VerifyAll успешно проверяет конкретное выполнение всех пресетов.
    [Fact]
    public void VerifyAll_RuntimeConditionsPassForAllPresets()
    {
        var service = new LoopWorkflowService();

        var reports = service.VerifyAll();

        foreach (var report in reports)
        {
            Assert.True(
                report.RuntimePassed,
                $"Не все условия конкретного выполнения пройдены для пресета: {report.PresetName}");
        }
    }

    // Проверяет, что VerifyAll возвращает доступные результаты символического WP-анализа.
    [Fact]
    public void VerifyAll_ReturnsCalculatedWpForAllPresets()
    {
        var service = new LoopWorkflowService();

        var reports = service.VerifyAll();

        foreach (var report in reports)
        {
            Assert.NotNull(report.CalculatedWp);
            Assert.NotEmpty(report.CalculatedWp);
        }
    }

    // Проверяет, что Verify при передаче null вместо пресета вызывает ArgumentNullException.
    [Fact]
    public void WorkflowService_VerifyNullPreset_ThrowsArgumentNullException()
    {
        var service = new LoopWorkflowService();

        Assert.Throws<ArgumentNullException>(() => service.Verify((LoopPreset)null));
    }

    // Проверяет, что конструктор устанавливает режим PrefixSum по умолчанию.
    [Fact]
    public void LoopViewModel_Constructor_SetsPrefixSumMode()
    {
        var vm = new LoopViewModel();

        Assert.True(vm.IsPrefixSumMode);
        Assert.False(vm.IsCountMode);
        Assert.False(vm.IsMaxMode);
    }

    // Проверяет, что конструктор инициализирует пустой массив и начальные значения исполнения.
    [Fact]
    public void LoopViewModel_Constructor_InitializesEmptyArrayAndExecution()
    {
        var vm = new LoopViewModel();

        Assert.Empty(vm.ArrayItems);
        Assert.Equal(0, vm.ArrayLength);
        Assert.Equal(0, vm.CurrentIndex);
        Assert.Equal(0, vm.CurrentVariantValue);
    }

    // Проверяет, что конструктор инициализирует все команды.
    [Fact]
    public void LoopViewModel_Constructor_InitializesCommands()
    {
        var vm = new LoopViewModel();

        Assert.NotNull(vm.GenerateCommand);
        Assert.NotNull(vm.ResetCommand);
        Assert.NotNull(vm.StepCommand);
        Assert.NotNull(vm.RunCommand);
    }

    // Проверяет, что команды шага и запуска недоступны при пустом массиве.
    [Fact]
    public void LoopViewModel_Constructor_DisablesStepAndRunForEmptyArray()
    {
        var vm = new LoopViewModel();

        Assert.False(vm.StepCommand.CanExecute(null));
        Assert.False(vm.RunCommand.CanExecute(null));
    }

    // Проверяет, что свойство ArrayLength не принимает отрицательные значения.
    [Fact]
    public void LoopViewModel_ArrayLength_NegativeValueIsClampedToZero()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = -5;

        Assert.Equal(0, vm.ArrayLength);
    }

    // Проверяет, что свойство MinValue не принимает отрицательные значения.
    [Fact]
    public void LoopViewModel_MinValue_NegativeValueIsClampedToZero()
    {
        var vm = new LoopViewModel();

        vm.MinValue = -10;

        Assert.Equal(0, vm.MinValue);
    }

    // Проверяет, что свойство MaxValue не принимает отрицательные значения.
    [Fact]
    public void LoopViewModel_MaxValue_NegativeValueIsClampedToZero()
    {
        var vm = new LoopViewModel();

        vm.MaxValue = -15;

        Assert.Equal(0, vm.MaxValue);
    }

    // Проверяет, что свойство Threshold не принимает отрицательные значения.
    [Fact]
    public void LoopViewModel_Threshold_NegativeValueIsClampedToZero()
    {
        var vm = new LoopViewModel();

        vm.Threshold = -7;

        Assert.Equal(0, vm.Threshold);
    }

    // Проверяет, что конструктор формирует четыре условия корректности и два условия определённости.
    [Fact]
    public void LoopViewModel_Constructor_InitializesVerificationConditions()
    {
        var vm = new LoopViewModel();

        Assert.Equal(4, vm.CorrectnessConditions.Count);
        Assert.Equal(2, vm.DefConditions.Count);
    }

    // Проверяет, что конструктор заполняет описания инварианта, варианта и условий цикла.
    [Fact]
    public void LoopViewModel_Constructor_InitializesExplanations()
    {
        var vm = new LoopViewModel();

        Assert.NotEmpty(vm.InvariantText);
        Assert.NotEmpty(vm.InvariantFormula);
        Assert.NotEmpty(vm.VariantFunctionFormula);
        Assert.NotEmpty(vm.PreExplanation);
        Assert.NotEmpty(vm.PostExplanation);
        Assert.NotEmpty(vm.VariantExplanation);
    }

    // Проверяет, что команда Generate создаёт массив заданной длины и значения в заданном диапазоне.
    [Fact]
    public void LoopViewModel_GenerateCommand_CreatesArrayWithinRange()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 10;
        vm.MinValue = 3;
        vm.MaxValue = 8;

        vm.GenerateCommand.Execute(null);

        Assert.Equal(10, vm.ArrayItems.Count);
        Assert.All(vm.ArrayItems, cell =>
        {
            Assert.InRange(cell.Value, 3, 8);
        });
    }

    // Проверяет, что генератор корректно использует границы, если MinValue больше MaxValue.
    [Fact]
    public void LoopViewModel_GenerateCommand_SwapsMinAndMaxBounds()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 20;
        vm.MinValue = 10;
        vm.MaxValue = 2;

        vm.GenerateCommand.Execute(null);

        Assert.Equal(20, vm.ArrayItems.Count);
        Assert.All(vm.ArrayItems, cell =>
        {
            Assert.InRange(cell.Value, 2, 10);
        });
    }

    // Проверяет, что команда Generate создаёт пустой массив при длине, равной нулю.
    [Fact]
    public void LoopViewModel_GenerateCommand_CreatesEmptyArrayForZeroLength()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 0;
        vm.GenerateCommand.Execute(null);

        Assert.Empty(vm.ArrayItems);
    }

    // Проверяет, что переключение в режим Count сбрасывает состояние исполнения и синхронизирует переключатели.
    [Fact]
    public void LoopViewModel_IsCountMode_ActivatesCountModeAndResetsExecution()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 5;
        vm.GenerateCommand.Execute(null);

        vm.IsCountMode = true;

        Assert.True(vm.IsCountMode);
        Assert.False(vm.IsPrefixSumMode);
        Assert.False(vm.IsMaxMode);
        Assert.Equal(0, vm.CurrentIndex);
        Assert.Equal(5, vm.CurrentVariantValue);
    }

    // Проверяет, что переключение в режим PrefixMax синхронизирует переключатели режимов.
    [Fact]
    public void LoopViewModel_IsMaxMode_ActivatesMaxMode()
    {
        var vm = new LoopViewModel();

        vm.IsMaxMode = true;

        Assert.True(vm.IsMaxMode);
        Assert.False(vm.IsPrefixSumMode);
        Assert.False(vm.IsCountMode);
    }

    // Проверяет, что переключение обратно в PrefixSum восстанавливает соответствующий режим.
    [Fact]
    public void LoopViewModel_IsPrefixSumMode_ActivatesPrefixSumMode()
    {
        var vm = new LoopViewModel();

        vm.IsCountMode = true;
        vm.IsPrefixSumMode = true;

        Assert.True(vm.IsPrefixSumMode);
        Assert.False(vm.IsCountMode);
        Assert.False(vm.IsMaxMode);
    }

    // Проверяет, что команда Reset сбрасывает исполнение после изменения значений массива.
    [Fact]
    public void LoopViewModel_ResetCommand_ResetsExecutionState()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);

        Assert.Equal(1, vm.CurrentIndex);

        vm.ResetCommand.Execute(null);

        Assert.Equal(0, vm.CurrentIndex);
        Assert.Equal(3, vm.CurrentVariantValue);
        Assert.False(vm.IsPostSatisfied);
    }

    // Проверяет, что один шаг увеличивает текущий индекс и уменьшает вариант-функцию.
    [Fact]
    public void LoopViewModel_StepCommand_AdvancesIndexAndDecreasesVariant()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);

        Assert.Equal(1, vm.CurrentIndex);
        Assert.Equal(2, vm.CurrentVariantValue);
    }

    // Проверяет, что после одного шага первая ячейка отмечается обработанной, а следующая становится текущей.
    [Fact]
    public void LoopViewModel_StepCommand_UpdatesCellHighlighting()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);

        Assert.True(vm.ArrayItems[0].IsModified);
        Assert.False(vm.ArrayItems[0].IsCurrent);

        Assert.True(vm.ArrayItems[1].IsCurrent);
        Assert.False(vm.ArrayItems[1].IsModified);

        Assert.False(vm.ArrayItems[2].IsCurrent);
        Assert.False(vm.ArrayItems[2].IsModified);
    }

    // Проверяет, что пошаговое исполнение режима PrefixSum корректно обновляет накопленный результат и инвариант.
    [Fact]
    public void LoopViewModel_StepCommand_PrefixSumUpdatesInvariantIndicators()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 2;
        vm.MaxValue = 2;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);

        Assert.True(vm.InvariantBeforeColor);
        Assert.True(vm.InvariantAfterColor);
        Assert.Equal(1, vm.CurrentIndex);
    }

    // Проверяет, что вариант-функция уменьшается на единицу после каждого шага в режиме PrefixSum.
    [Fact]
    public void LoopViewModel_StepCommand_PrefixSumDecreasesVariantByOne()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 4;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        Assert.Equal(4, vm.CurrentVariantValue);

        vm.StepCommand.Execute(null);
        Assert.Equal(3, vm.CurrentVariantValue);

        vm.StepCommand.Execute(null);
        Assert.Equal(2, vm.CurrentVariantValue);

        vm.StepCommand.Execute(null);
        Assert.Equal(1, vm.CurrentVariantValue);
    }

    // Проверяет, что команда Step не выполняет действия после завершения цикла.
    [Fact]
    public void LoopViewModel_StepCommand_DoesNothingAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 2;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        int index = vm.CurrentIndex;
        int variant = vm.CurrentVariantValue;

        vm.StepCommand.Execute(null);

        Assert.Equal(index, vm.CurrentIndex);
        Assert.Equal(variant, vm.CurrentVariantValue);
    }

    // Проверяет, что команда Step недоступна после завершения исполнения цикла.
    [Fact]
    public void LoopViewModel_StepCommand_IsDisabledAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 2;
        vm.MinValue = 1;
        vm.MaxValue = 1;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        Assert.False(vm.StepCommand.CanExecute(null));
    }

    // Проверяет, что после полного выполнения цикла постусловие считается выполненным.
    [Fact]
    public void LoopViewModel_StepCommand_SatisfiesPostconditionAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 2;
        vm.MaxValue = 2;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        Assert.True(vm.IsPostSatisfied);
    }

    // Проверяет, что после завершения цикла вариант-функция равна нулю.
    [Fact]
    public void LoopViewModel_StepCommand_SetsVariantToZeroAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 2;
        vm.MaxValue = 2;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        Assert.Equal(0, vm.CurrentVariantValue);
    }

    // Проверяет, что после полного выполнения индекс указывает на конец массива.
    [Fact]
    public void LoopViewModel_StepCommand_UpdatesIndexAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 2;
        vm.MaxValue = 2;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        Assert.Equal(3, vm.CurrentIndex);
    }

    // Проверяет, что после завершения все обработанные ячейки отмечены,
    // а текущая ячейка отсутствует.
    [Fact]
    public void LoopViewModel_StepCommand_MarksAllCellsModifiedAfterCompletion()
    {
        var vm = new LoopViewModel();

        vm.ArrayLength = 3;
        vm.MinValue = 2;
        vm.MaxValue = 2;
        vm.GenerateCommand.Execute(null);

        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);
        vm.StepCommand.Execute(null);

        Assert.All(vm.ArrayItems, cell => Assert.True(cell.IsModified));
        Assert.All(vm.ArrayItems, cell => Assert.False(cell.IsCurrent));
    }

    // Проверяет, что конструктор корректно задаёт индекс и значение ячейки.
    [Fact]
    public void LoopCellViewModel_Constructor_SetsIndexAndValue()
    {
        var cell = new LoopCellViewModel(2, 5);

        Assert.Equal(2, cell.Index);
        Assert.Equal(5, cell.Value);
    }

    // Проверяет, что ячейка изначально не выделена как текущая и обработанная.
    [Fact]
    public void LoopCellViewModel_Constructor_InitializesHighlightingFlags()
    {
        var cell = new LoopCellViewModel(0, 10);

        Assert.False(cell.IsCurrent);
        Assert.False(cell.IsModified);
    }

    // Проверяет, что значение ячейки можно изменять.
    [Fact]
    public void LoopCellViewModel_Value_CanBeChanged()
    {
        var cell = new LoopCellViewModel(0, 5);

        cell.Value = 15;

        Assert.Equal(15, cell.Value);
    }

    // Проверяет, что отрицательное значение ячейки ограничивается нулём.
    [Fact]
    public void LoopCellViewModel_Value_NegativeValueIsClampedToZero()
    {
        var cell = new LoopCellViewModel(0, 5);

        cell.Value = -10;

        Assert.Equal(0, cell.Value);
    }

    // Проверяет, что флаги подсветки можно изменять независимо.
    [Fact]
    public void LoopCellViewModel_HighlightingFlags_CanBeChangedIndependently()
    {
        var cell = new LoopCellViewModel(0, 5);

        cell.IsCurrent = true;
        Assert.True(cell.IsCurrent);
        Assert.False(cell.IsModified);

        cell.IsModified = true;
        Assert.True(cell.IsModified);
        Assert.True(cell.IsCurrent);

        cell.IsCurrent = false;
        Assert.False(cell.IsCurrent);
        Assert.True(cell.IsModified);
    }

    // Проверяет, что конструктор из Domain-условия корректно отображает успешный статус.
    [Fact]
    public void LoopConditionViewModel_Constructor_PassedConditionSetsCorrectProperties()
    {
        var condition = new LoopCondition
        {
            Name = "Условие 1",
            Formula = "x >= 0",
            Status = LoopConditionStatus.Passed,
            Explanation = "Условие выполнено."
        };

        var vm = new LoopConditionViewModel(condition);

        Assert.Equal("✓", vm.StatusSymbol);
        Assert.Equal(Brushes.Green, vm.StatusColor);
        Assert.Equal("Условие 1. x >= 0", vm.Description);
        Assert.Equal("Условие выполнено.", vm.Definition);
    }

    // Проверяет отображение неуспешного статуса.
    [Fact]
    public void LoopConditionViewModel_Constructor_FailedConditionSetsCorrectProperties()
    {
        var condition = new LoopCondition
        {
            Name = "Условие 2",
            Formula = "x < 0",
            Status = LoopConditionStatus.Failed,
            Explanation = "Условие не выполнено."
        };

        var vm = new LoopConditionViewModel(condition);

        Assert.Equal("✗", vm.StatusSymbol);
        Assert.Equal(Brushes.Red, vm.StatusColor);
        Assert.Equal("Условие 2. x < 0", vm.Description);
        Assert.Equal("Условие не выполнено.", vm.Definition);
    }

    // Проверяет отображение статуса, если условие не доказано.
    [Fact]
    public void LoopConditionViewModel_Constructor_NotProvenConditionSetsCorrectProperties()
    {
        var condition = new LoopCondition
        {
            Name = "Условие 3",
            Formula = "x == 0",
            Status = LoopConditionStatus.NotProven,
            Explanation = "Условие не доказано."
        };

        var vm = new LoopConditionViewModel(condition);

        Assert.Equal("?", vm.StatusSymbol);
        Assert.Equal(Brushes.Orange, vm.StatusColor);
        Assert.Equal("Условие 3. x == 0", vm.Description);
        Assert.Equal("Условие не доказано.", vm.Definition);
    }

    // Проверяет отображение статуса ошибки анализа.
    [Fact]
    public void LoopConditionViewModel_Constructor_AnalysisErrorConditionSetsCorrectProperties()
    {
        var condition = new LoopCondition
        {
            Name = "Условие 4",
            Formula = "x > 0",
            Status = LoopConditionStatus.AnalysisError,
            Explanation = "Ошибка анализа."
        };

        var vm = new LoopConditionViewModel(condition);

        Assert.Equal("!", vm.StatusSymbol);
        Assert.Equal(Brushes.DarkRed, vm.StatusColor);
        Assert.Equal("Условие 4. x > 0", vm.Description);
        Assert.Equal("Ошибка анализа.", vm.Definition);
    }

    // Проверяет, что ручной конструктор сохраняет переданные значения.
    [Fact]
    public void LoopConditionViewModel_ManualConstructor_SetsProperties()
    {
        var vm = new LoopConditionViewModel(
            "✓",
            Brushes.Blue,
            "Проверка вручную",
            "Пользовательское определение.");

        Assert.Equal("✓", vm.StatusSymbol);
        Assert.Equal(Brushes.Blue, vm.StatusColor);
        Assert.Equal("Проверка вручную", vm.Description);
        Assert.Equal("Пользовательское определение.", vm.Definition);
    }

    // Проверяет, что ручной конструктор принимает разные символы и цвета.
    [Fact]
    public void LoopConditionViewModel_ManualConstructor_AcceptsDifferentStatusValues()
    {
        var vm = new LoopConditionViewModel(
            "?",
            Brushes.Orange,
            "Другое условие",
            "Другое определение.");

        Assert.Equal("?", vm.StatusSymbol);
        Assert.Equal(Brushes.Orange, vm.StatusColor);
        Assert.Equal("Другое условие", vm.Description);
        Assert.Equal("Другое определение.", vm.Definition);
    }
}

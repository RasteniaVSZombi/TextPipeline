using System.Collections.Generic;
using WpEngine.BooleanFunctions;
using Xunit;

namespace Tests;

/// <summary>Тесты обязательных и сюжетных пресетов ЛР4.</summary>
public class BooleanFunctionPresetProviderTests
{
    [Fact]
    public void GetAll_ReturnsSevenPresets()
    {
        Assert.Equal(7, BooleanFunctionPresetProvider.GetAll().Count);
    }

    [Fact]
    public void GetByName_CaseInsensitive_FindsPreset()
    {
        var preset = BooleanFunctionPresetProvider.GetByName("импликация");
        Assert.Equal("Импликация", preset.Name);
    }

    [Fact]
    public void GetByName_Unknown_Throws()
    {
        Assert.Throws<KeyNotFoundException>(
            () => BooleanFunctionPresetProvider.GetByName("нет такого"));
    }

    [Fact]
    public void NumberEleven_Preset_HasReferenceDnfAndCnf()
    {
        var preset = BooleanFunctionPresetProvider.NumberEleven;
        Assert.NotNull(preset.Analysis);
        Assert.Equal(preset.ExpectedDnf, preset.Analysis!.NormalForms.Dnf);
        Assert.Equal(preset.ExpectedCnf, preset.Analysis!.NormalForms.Cnf);
    }

    [Fact]
    public void Implication_Preset_AnalysisHasThreeVariables()
    {
        var preset = BooleanFunctionPresetProvider.Implication;
        Assert.Equal(3, preset.Analysis!.Function.Variables.Count);
    }

    [Fact]
    public void EquivalentFormulas_Preset_EquivalenceHolds()
    {
        var preset = BooleanFunctionPresetProvider.EquivalentFormulas;
        Assert.NotNull(preset.Equivalence);
        Assert.True(preset.Equivalence!.Equivalent);
    }

    [Theory]
    [InlineData("Логика конвертера: фильтрация")]
    [InlineData("Логика конвертера: нормализация")]
    [InlineData("Логика конвертера: маска")]
    [InlineData("Логика конвертера: упрощение фильтра")]
    public void ConverterPresets_AllEquivalencesHold(string name)
    {
        var preset = BooleanFunctionPresetProvider.GetByName(name);
        Assert.NotNull(preset.Analysis);
        Assert.NotNull(preset.ComparedAnalysis);
        Assert.NotNull(preset.Equivalence);
        Assert.True(preset.Equivalence!.Equivalent);
    }

    [Fact]
    public void AllPresets_HaveDescriptionAndName()
    {
        foreach (var preset in BooleanFunctionPresetProvider.GetAll())
        {
            Assert.False(string.IsNullOrWhiteSpace(preset.Name));
            Assert.False(string.IsNullOrWhiteSpace(preset.Description));
        }
    }
}
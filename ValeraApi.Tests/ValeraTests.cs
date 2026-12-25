using ValeraApi.Models;
using Xunit;

namespace ValeraApi.Tests;

public class ValeraTests
{
    // === GoToWork ===

    [Fact]
    public void GoToWork_WhenConditionsMet_ChangesState()
    {
        var v = new Valera();
        v.Reset(alcohol: 10, fatigue: 5, joy: 5, money: 500);

        var result = v.GoToWork();

        Assert.True(result);
        Assert.Equal(0, v.Joy);        // 5 - 5
        Assert.Equal(0, v.Alcohol);    // 10 - 30 -> clamp 0
        Assert.Equal(600, v.Money);    // 500 + 100
        Assert.Equal(75, v.Fatigue);   // 5 + 70
    }

    [Fact]
    public void GoToWork_WhenAlcoholTooHigh_ReturnsFalse()
    {
        var v = new Valera();
        v.Reset(alcohol: 50, fatigue: 5);

        Assert.False(v.GoToWork());
    }

    [Fact]
    public void GoToWork_WhenFatigueTooHigh_ReturnsFalse()
    {
        var v = new Valera();
        v.Reset(alcohol: 10, fatigue: 10);

        Assert.False(v.GoToWork());
    }

    // === ContemplateNature ===

    [Fact]
    public void ContemplateNature_ChangesState()
    {
        var v = new Valera();
        v.Reset(alcohol: 20, joy: 5, fatigue: 0);

        v.ContemplateNature();

        Assert.Equal(6, v.Joy);
        Assert.Equal(10, v.Alcohol);
        Assert.Equal(10, v.Fatigue);
    }

    // === DrinkWineAndWatchSeries ===

    [Fact]
    public void DrinkWineAndWatchSeries_ChangesState()
    {
        var v = new Valera();
        v.Reset(health: 100, alcohol: 0, joy: 5, fatigue: 0, money: 500);

        v.DrinkWineAndWatchSeries();

        Assert.Equal(95, v.Health);
        Assert.Equal(30, v.Alcohol);
        Assert.Equal(4, v.Joy);
        Assert.Equal(10, v.Fatigue);
        Assert.Equal(480, v.Money);
    }

    // === GoToBar ===

    [Fact]
    public void GoToBar_ChangesState()
    {
        var v = new Valera();
        v.Reset(health: 100, alcohol: 0, joy: 5, fatigue: 0, money: 500);

        v.GoToBar();

        Assert.Equal(90, v.Health);
        Assert.Equal(60, v.Alcohol);
        Assert.Equal(6, v.Joy);
        Assert.Equal(40, v.Fatigue);
        Assert.Equal(400, v.Money);
    }

    // === DrinkWithMarginals ===

    [Fact]
    public void DrinkWithMarginals_ChangesState()
    {
        var v = new Valera();
        v.Reset(health: 100, alcohol: 0, joy: 0, fatigue: 0, money: 500);

        v.DrinkWithMarginals();

        Assert.Equal(20, v.Health);
        Assert.Equal(90, v.Alcohol);
        Assert.Equal(5, v.Joy);
        Assert.Equal(80, v.Fatigue);
        Assert.Equal(350, v.Money);
    }

    [Fact]
    public void DrinkWithMarginals_HealthCannotGoBelowZero()
    {
        var v = new Valera();
        v.Reset(health: 50);

        v.DrinkWithMarginals();

        Assert.Equal(0, v.Health);
    }

    // === SingInSubway ===

    [Fact]
    public void SingInSubway_NoBonus_WhenAlcoholLow()
    {
        var v = new Valera();
        v.Reset(alcohol: 10, joy: 0, fatigue: 0, money: 100);

        v.SingInSubway();

        Assert.Equal(110, v.Money);    // только +10
        Assert.Equal(20, v.Alcohol);
        Assert.Equal(1, v.Joy);
        Assert.Equal(20, v.Fatigue);
    }

    [Fact]
    public void SingInSubway_Bonus_WhenAlcoholInRange()
    {
        var v = new Valera();
        v.Reset(alcohol: 50, money: 100);

        v.SingInSubway();

        Assert.Equal(160, v.Money);    // +10 и +50 бонус
    }

    [Fact]
    public void SingInSubway_NoBonus_WhenAlcoholExactly40()
    {
        var v = new Valera();
        v.Reset(alcohol: 40, money: 100);

        v.SingInSubway();

        Assert.Equal(110, v.Money);    // 40 не входит в (40; 70)
    }

    [Fact]
    public void SingInSubway_NoBonus_WhenAlcoholExactly70()
    {
        var v = new Valera();
        v.Reset(alcohol: 70, money: 100);

        v.SingInSubway();

        Assert.Equal(110, v.Money);    // 70 не входит в (40; 70)
    }

    // === Sleep ===

    [Fact]
    public void Sleep_HealsAndRemovesFatigue_WhenAlcoholLow()
    {
        var v = new Valera();
        v.Reset(health: 10, alcohol: 20, joy: 5, fatigue: 80);

        v.Sleep();

        Assert.Equal(100, v.Health);   // +90
        Assert.Equal(0, v.Alcohol);    // -50 -> clamp 0
        Assert.Equal(5, v.Joy);        // без изменений
        Assert.Equal(10, v.Fatigue);   // -70
    }

    [Fact]
    public void Sleep_LowersJoy_WhenAlcoholHigh()
    {
        var v = new Valera();
        v.Reset(health: 100, alcohol: 80, joy: 5, fatigue: 80);

        v.Sleep();

        Assert.Equal(2, v.Joy);        // -3
        Assert.Equal(30, v.Alcohol);   // -50
        Assert.Equal(10, v.Fatigue);
    }

    // === Границы ===

    [Fact]
    public void Joy_CannotExceedMax()
    {
        var v = new Valera();
        v.Reset(joy: 10);

        v.ContemplateNature();

        Assert.Equal(10, v.Joy);
    }

    [Fact]
    public void Joy_CannotGoBelowMin()
    {
        var v = new Valera();
        v.Reset(joy: -10, alcohol: 10, fatigue: 0);

        // сначала поднимем усталость и алкоголь, чтобы GoToWork сработал
        v.Reset(alcohol: 0, fatigue: 0, joy: -10);
        v.GoToWork();

        Assert.Equal(-10, v.Joy);
    }

    [Fact]
    public void Fatigue_CannotExceed100()
    {
        var v = new Valera();
        v.Reset(fatigue: 50);

        v.DrinkWithMarginals();

        Assert.Equal(100, v.Fatigue);
    }

    [Fact]
    public void Alcohol_CannotExceed100()
    {
        var v = new Valera();
        v.Reset(alcohol: 50);

        v.DrinkWithMarginals();

        Assert.Equal(100, v.Alcohol);
    }
}
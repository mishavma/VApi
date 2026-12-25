namespace ValeraApi.Models;

public class Valera
{
    public string Name { get; set; } = "Валера";
    
    public int Id { get; set; }
    public int? UserId { get; set; }
    public AppUser? Owner { get; set; }
    public int Health { get; private set; } = 100;
    public int Alcohol { get; private set; } = 0;
    public int Joy { get; private set; } = 5;
    public int Fatigue { get; private set; } = 0;
    public int Money { get; private set; } = 500;

    private static int Clamp(int value, int min, int max)
        => Math.Max(min, Math.Min(max, value));

    private void ApplyHealth(int delta)
        => Health = Clamp(Health + delta, 0, 100);

    private void ApplyAlcohol(int delta)
        => Alcohol = Clamp(Alcohol + delta, 0, 100);

    private void ApplyJoy(int delta)
        => Joy = Clamp(Joy + delta, -10, 10);

    private void ApplyFatigue(int delta)
        => Fatigue = Clamp(Fatigue + delta, 0, 100);

    private void ApplyMoney(int delta)
        => Money += delta; 

    public bool GoToWork()
    {
        if (Alcohol >= 50 || Fatigue >= 10)
            return false;

        ApplyJoy(-5);
        ApplyAlcohol(-30);
        ApplyMoney(+100);
        ApplyFatigue(+70);
        return true;
    }

    public void ContemplateNature()
    {
        ApplyJoy(+1);
        ApplyAlcohol(-10);
        ApplyFatigue(+10);
    }

    public void DrinkWineAndWatchSeries()
    {
        ApplyJoy(-1);
        ApplyAlcohol(+30);
        ApplyFatigue(+10);
        ApplyHealth(-5);
        ApplyMoney(-20);
    }

    public void GoToBar()
    {
        ApplyJoy(+1);
        ApplyAlcohol(+60);
        ApplyFatigue(+40);
        ApplyHealth(-10);
        ApplyMoney(-100);
    }

    public void DrinkWithMarginals()
    {
        ApplyJoy(+5);
        ApplyHealth(-80);
        ApplyAlcohol(+90);
        ApplyFatigue(+80);
        ApplyMoney(-150);
    }

    public void SingInSubway()
    {
        int alcoholBefore = Alcohol;

        ApplyJoy(+1);
        ApplyAlcohol(+10);
        ApplyFatigue(+20);

        int earned = 10;
        if (alcoholBefore > 40 && alcoholBefore < 70)
            earned += 50;

        ApplyMoney(+earned);
    }

    public void Sleep()
    {
        if (Alcohol < 30)
            ApplyHealth(+90);

        if (Alcohol > 70)
            ApplyJoy(-3);

        ApplyAlcohol(-50);
        ApplyFatigue(-70);
    }

    public void Reset(int health = 100, int alcohol = 0, int joy = 5,
                      int fatigue = 0, int money = 500)
    {
        Health = Clamp(health, 0, 100);
        Alcohol = Clamp(alcohol, 0, 100);
        Joy = Clamp(joy, -10, 10);
        Fatigue = Clamp(fatigue, 0, 100);
        Money = money;
    }
}
namespace ValeraApi.DTOs;

public class CreateValeraRequest
{
    public string Name { get; set; } = "Валера";
    public int Health { get; set; } = 100;
    public int Alcohol { get; set; } = 0;
    public int Joy { get; set; } = 5;
    public int Fatigue { get; set; } = 0;
    public int Money { get; set; } = 500;
}
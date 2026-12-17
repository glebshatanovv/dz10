using System;
using System.Collections;

class Building
{
    private static int lastNumber = 0;

    private readonly int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    // Конструктор доступен только фабрике Creator.
    internal Building()
    {
        number = ++lastNumber;
    }

    public int GetNumber() => number;

    public void SetData(double height, int floors, int apartments, int entrances)
    {
        if (height <= 0 || floors <= 0 || apartments <= 0 || entrances <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Все значения должны быть больше нуля.");

        this.height = height;
        this.floors = floors;
        this.apartments = apartments;
        this.entrances = entrances;
    }

    public double CalculateFloorHeight() => floors == 0 ? 0 : height / floors;
    public double CalculateApartmentsPerEntrance() => entrances == 0 ? 0 : (double)apartments / entrances;
    public double CalculateApartmentsPerFloor() => floors == 0 ? 0 : (double)apartments / floors;

    public void PrintInfo()
    {
        Console.WriteLine($"Здание №{number}: высота {height} м, этажей {floors}, квартир {apartments}, подъездов {entrances}");
        Console.WriteLine($"Высота этажа: {CalculateFloorHeight():F2} м");
        Console.WriteLine($"Квартир на подъезд: {CalculateApartmentsPerEntrance():F2}");
        Console.WriteLine($"Квартир на этаж: {CalculateApartmentsPerFloor():F2}");
    }
}

static class Creator
{
    private static readonly Hashtable buildings = new Hashtable();

    static Creator() { }

    // Перегруженный фабричный метод: создает пустое здание.
    public static int CreateBuild()
    {
        Building building = new Building();
        buildings.Add(building.GetNumber(), building);
        return building.GetNumber();
    }

    // Перегруженный фабричный метод: создает и сразу заполняет здание.
    public static int CreateBuild(double height, int floors, int apartments, int entrances)
    {
        Building building = new Building();
        building.SetData(height, floors, apartments, entrances);
        buildings.Add(building.GetNumber(), building);
        return building.GetNumber();
    }

    public static Building GetBuild(int number)
    {
        return buildings[number] as Building;
    }

    public static bool DeleteBuild(int number)
    {
        if (!buildings.ContainsKey(number))
            return false;

        buildings.Remove(number);
        return true;
    }
}

class Program
{
    static void Main()
    {
        

        int firstNumber = Creator.CreateBuild(30, 10, 100, 4);
        int secondNumber = Creator.CreateBuild(45, 15, 180, 6);

        Console.WriteLine("\nСозданные здания:");
        Creator.GetBuild(firstNumber)?.PrintInfo();
        Creator.GetBuild(secondNumber)?.PrintInfo();

        Console.WriteLine($"\nУдаление здания №{firstNumber}: " +
                          (Creator.DeleteBuild(firstNumber) ? "выполнено" : "здание не найдено"));
        Console.WriteLine($"Здание №{firstNumber} после удаления: " +
                          (Creator.GetBuild(firstNumber) == null ? "отсутствует" : "найдено"));
    }
}

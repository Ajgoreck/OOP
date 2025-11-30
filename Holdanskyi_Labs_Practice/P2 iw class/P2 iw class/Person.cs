using System.Xml.Linq;
using System;
class Person
{
    private string name; 
    private double height; 
    private double weight; 
    public Person(string name, double height, int weight)
    {
        this.name = name;
        this.height = height;
        this.weight = weight;
    }
    public void InputData()
    {
        Console.Write("Enter name: ");
        name = Console.ReadLine();
        Console.Write("Enter height (in meters): ");
        height = double.Parse(Console.ReadLine());
        Console.Write("Enter weight (in kilograms): ");
        weight = double.Parse(Console.ReadLine());
    }
    public string GetName() { return name; }
    public double GetHeight() { return height; }
    public double GetWeight() { return weight; }
}
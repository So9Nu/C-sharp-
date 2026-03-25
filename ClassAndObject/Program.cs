using System;
using System.Text;

class Player
{
    public int health = 30;
}


class Sonu
{
    public static void Main(string[] args)
    {
        Player tommy = new Player();
        Console.WriteLine($"Fucking health {tommy.health}");
    }
}
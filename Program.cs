using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        /*int health = 5;
        int damage = 10;
        health = health - damage;

        if (health <= 0)
        {
            Console.WriteLine("전투 종료");
        }
        else
        {
            Console.WriteLine($"남은 체력: {health}");
        }

        int turn = 1;
        while (turn <= 3)
        {
            Console.WriteLine(turn);
            turn = turn + 1;
        }
        int[] damages = { 4, 7, 10 };

        for (int index = 0; index < damages.Length; index++)
        {
            Console.WriteLine($"{index + 1}턴 피해: {damages[index]}");
        }

        foreach (int damage in damages)
        {
            Console.WriteLine($"피해: {damage}");
        }*/

        int health = 18;
        int[] damages = { 4, 7, 10 };
        int index = 0;

        while (index < damages.Length && health > 0)
        {
            int damage = damages[index];
            health = health - damage;
            Console.WriteLine($"{index + 1}턴 피해: {damage}, 남은 체력: {health}");
            index = index + 1;
        }

        if (health <= 0)
        {
            Console.WriteLine("전투 종료");
        }
        else
        {
            Console.WriteLine("모든 턴 종료");
        }
    }
}
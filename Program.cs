using System;

class Program
{
    static void Main()
    {
        int health = 18;
        int[] damages = { 4, 7, 10 };
        int index = 0;

        while (index < damages.Length && health > 0)
        {
            int damage = damages[index];
            health = ApplyDamage(health, damage);
            PrintTurn(index + 1, damage, health);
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

    static int ApplyDamage(int health, int damage)
    {
        int remainingHealth = health - damage;
        return remainingHealth;
    }

    static void PrintTurn(int turn, int damage, int health)
    {
        Console.WriteLine($"{turn}턴 피해: {damage}, 남은 체력: {health}");
    }
}
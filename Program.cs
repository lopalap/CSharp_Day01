using System;

class Program
{
    static void Main()
    {
        // 변수의 타입 : int(integer)정수
        // 변수의 이름 : health 

        /*int health;

        health = 20;
        Console.WriteLine(health);

        health = 30;
        Console.WriteLine(health);

        health +=  3;
        Console.WriteLine(health);

        health -=  15;
        Console.WriteLine(health);

        int damage =3;
        health -= damage;
        Console.WriteLine(health);

        int heal = 5;
        health += heal;
        Console.WriteLine(health);*/

        /*float moveSpeed = 2.5f;
        Console.WriteLine($"moveSpeed : {moveSpeed}");

        double elapsedSpeed = 2.5;
        Console.WriteLine($"elapsedSpeed : {elapsedSpeed}");

        bool hasShield = true;
        Console.WriteLine($"hasShield : {hasShield}");

        string playerName = "Fary";
        Console.WriteLine($"playerName : {playerName}");

        // +(더하기), -(빼기), *(곱하기), /(나누기), %(나머지)
        Console.WriteLine($"3 + 1 = {3 + 1}");
        Console.WriteLine($"3 - 1 = {3 - 1}");
        Console.WriteLine($"3 * 1 = {3 * 1}");
        Console.WriteLine($"3 / 1 = {3 / 1}");
        Console.WriteLine($"3 % 1 = {3 % 1}");

        int a = 5;
        float b = 1.756f;
        double c = 3.45667;

        Console.WriteLine($"a + b + c = {a + b + c}");
        Console.WriteLine($"a - b - c = {a - b - c}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"b * c = {b * c}");       
        Console.WriteLine($"c * a = {c * a}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"b / c = {b / c}");

        int a1 = 2;
        Console.WriteLine($"a / a1 = {a / a1}");
        Console.WriteLine($"a % a1 = {a % a1}");*/

        

        Console.WriteLine("캐릭터 이름을 입력하세요.");
        string PlayerName = Console.ReadLine(); 

        int health = 20;
        int damage = 10;
        Console.WriteLine($"{PlayerName}의 공격 전 체력: {health}");

        health = health - damage;
        Console.WriteLine($"피해량 : {damage}");
        Console.WriteLine($"{PlayerName}의 공격 후 체력: {health}");

        
    }
}


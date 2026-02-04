namespace _01._02._2026_DZ
{
    class Program
    {
        static void Main(string[] args)
        {
            Hero warrior = new Hero("Воїн", 60);
            Hero mage = new Hero("Маг", 40);
            warrior.ShowInfo();
            mage.ShowInfo();
            Console.WriteLine("\nОб’єднання героїв:");
            Hero team = warrior + mage;
            team.ShowInfo();
            Console.WriteLine("\nОслаблення героя:");
            Hero weakened = warrior - mage;
            weakened.ShowInfo();
            Console.WriteLine("\nПідсилення героя:");
            Hero buffed = mage * 2;
            buffed.ShowInfo();
            Console.WriteLine("\nОслаблення діленням:");
            Hero cursed = warrior / 2;
            cursed.ShowInfo();
            Console.WriteLine("\nПорівняння героїв:");
            Console.WriteLine($"Воїн сильніший за мага: {warrior > mage}");
            Console.WriteLine($"Сили рівні: {warrior == mage}");
            Console.ReadKey();
        }
    }
}
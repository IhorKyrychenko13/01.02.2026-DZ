namespace _01._02._2026_DZ
{
    public class Hero
    {
        public string Name { get; set; }
        public int Power { get; set; }
        public Hero(string name, int power)
        {
            Name = name;
            Power = power;
        }
        // Оператор +
        public static Hero operator +(Hero h1, Hero h2)
        {
            return new Hero(
                $"{h1.Name} & {h2.Name}",
                h1.Power + h2.Power
            );
        }
        // Оператор -
        public static Hero operator -(Hero h1, Hero h2)
        {
            return new Hero(
                h1.Name,
                Math.Max(0, h1.Power - h2.Power)
            );
        }
        // Оператор *
        public static Hero operator *(Hero hero, int multiplier)
        {
            return new Hero(
                hero.Name,
                hero.Power * multiplier
            );
        }
        // Оператор /
        public static Hero operator /(Hero hero, int divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("Ділення на нуль заборонено");

            return new Hero(
                hero.Name,
                hero.Power / divisor
            );
        }
        // Оператори порівняння за силою
        public static bool operator >(Hero h1, Hero h2)
        {
            return h1.Power > h2.Power;
        }
        public static bool operator <(Hero h1, Hero h2)
        {
            return h1.Power < h2.Power;
        }
        public static bool operator ==(Hero h1, Hero h2)
        {
            if (ReferenceEquals(h1, h2)) return true;
            if (h1 is null || h2 is null) return false;
            return h1.Power == h2.Power;
        }
        public static bool operator !=(Hero h1, Hero h2)
        {
            return !(h1 == h2);
        }
        public override bool Equals(object? obj)
        {
            return obj is Hero other && this == other;
        }
        public override int GetHashCode()
        {
            return Power.GetHashCode();
        }
        // Вивід інформації про героя
        public void ShowInfo()
        {
            Console.WriteLine($"Герой: {Name}, Сила: {Power}");
        }
    }
}
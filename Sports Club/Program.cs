using System;
using System.Text;

namespace SportStoreApp
{
    class Program
    {
        static void Main(string[] args)
           



        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Ласкаво просимо до спортивного магазину ===");
            Console.ResetColor();

            // Ціни товарів
            double ballPrice = 450.75;     // м'яч
            double dumbbellPrice = 320.50; // гантелі
            double sneakersPrice = 1899.99; // кросівки

            // Меню
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nКаталог товарів:");
            Console.ResetColor();
            Console.WriteLine($"1. М'яч спортивний      - {ballPrice} грн");
            Console.WriteLine($"2. Гантелі (1 пара)     - {dumbbellPrice} грн");
            Console.WriteLine($"3. Кросівки спортивні   - {sneakersPrice} грн");

            // Ввід кількості
            Console.Write("\nВведіть кількість м'ячів: ");
            int ballQty = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введіть кількість гантелей (пар): ");
            int dumbbellQty = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введіть кількість кросівок (пар): ");
            int sneakersQty = Convert.ToInt32(Console.ReadLine());

            // Розрахунок вартості
            double ballCost = ballPrice * ballQty;
            double dumbbellCost = dumbbellPrice * dumbbellQty;
            double sneakersCost = sneakersPrice * sneakersQty;

            double total = ballCost + dumbbellCost + sneakersCost;

            // Math (демонстрація)
            double sqrtTotal = Math.Sqrt(total);
            double powExample = Math.Pow(ballQty, 2);

            // Випадкова знижка
            Random random = new Random();
            int discountPercent = random.Next(5, 21); // 5–20%

            double discountAmount = total * discountPercent / 100;
            double finalTotal = total - discountAmount;

            // Округлення
            total = Math.Round(total, 2);
            finalTotal = Math.Round(finalTotal, 2);

            // Вивід результатів
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n--- Чек ---");
            Console.ResetColor();

            Console.WriteLine($"М'ячі: {ballCost:F2} грн");
            Console.WriteLine($"Гантелі: {dumbbellCost:F2} грн");
            Console.WriteLine($"Кросівки: {sneakersCost:F2} грн");

            Console.WriteLine($"\nСума без знижки: {total} грн");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Знижка: {discountPercent}% (-{Math.Round(discountAmount, 2)} грн)");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"До сплати: {finalTotal} грн");
            Console.ResetColor();

            Console.WriteLine("\nДодаткові обчислення:");
            Console.WriteLine($"Квадратний корінь із суми: {Math.Round(sqrtTotal, 2)}");
            Console.WriteLine($"Кількість м'ячів у квадраті: {powExample}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nДякуємо за покупку у спортивному магазині!");
            Console.ResetColor();

            Console.ReadKey();
        }
    }
}

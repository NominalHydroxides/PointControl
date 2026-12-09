namespace PointControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta punktisumma: ");

            string pointsNominal = Console.ReadLine();
            int pointsNominalParsed = int.Parse(pointsNominal);

            if (pointsNominalParsed >= 50)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Tulemus: Arvestatud.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Tulemus: Harjuta veel.");
                Console.ResetColor();
            }
        }
    }
}
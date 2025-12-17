namespace Delegete_Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int, bool> isCut = (n) => n % 2 == 0;


            Func<int, bool> isMusbet = (n) => n > 0;




            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            foreach (int num in numbers)
            {
                Console.WriteLine($"\nƏdəd: {num}");
                Console.WriteLine($"  {num} cütdür? {isCut(num)}");
                Console.WriteLine($"  {num} müsbətdir? {isMusbet(num)}");



            }
        }
    }
}

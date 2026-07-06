using davaleba_2.Models;

namespace davaleba_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 7, 9, 10 };

            Calc calc = new Calc(numbers);
            Console.WriteLine(calc.ToString());
        }
    }
}

using davaleba_1.Models;

namespace davaleba_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arr arr = new Arr(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });

            arr.ShowEven();
            arr.ShowOdd();
        }
    }
}

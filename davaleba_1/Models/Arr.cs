
using davaleba_1.interfaces;

namespace davaleba_1.Models
{
    internal class Arr : IOutput2
    {
        public Arr(int[] numArr)
        {
            NumArr = numArr;
        }

        public int[] NumArr { get; set; }
        public void ShowEven()
        {
            foreach (var item in NumArr)
            {
                if (item % 2 == 0)
                {
                    Console.WriteLine($"{item} is even");
                }
            }
        }

        public void ShowOdd()   
        {
            foreach(var item in NumArr)
            {
                if (item % 2 != 0)
                {
                    Console.WriteLine($"{item} is odd");
                }
            }
        }
    }
}

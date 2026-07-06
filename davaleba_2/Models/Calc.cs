using davaleba_2.Interfaces;

namespace davaleba_2.Models
{
    internal class Calc : ICalc2
    {
  

        public int[] collection { get; set; }

        public Calc(int[] collection)
        {
            this.collection = collection;
        }

        public int CountDistinct()
        {
            bool isDublicated = false;
            int count = 0;

            for (int i = 0; i < collection.Length; i++)
            {
                for (int j = i + 1; j < collection.Length; j++)
                {
                    if (collection[i] == collection[j])
                    {
                        isDublicated = true;
                        break;
                    }
                }
                if (!isDublicated)
                {
                    count++;
                }
            }
            return count;

        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;

            foreach (int item in collection)
            {
                if (item == valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }   
    }
}

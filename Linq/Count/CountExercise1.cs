using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Count
{
    public class CountExercise1
    {
        public bool AreThereFewerOddThanEvenNumbers(IEnumerable<int> numbers)
        {
            //TODO your code goes here
            return numbers.Count(x => x % 2 != 0)  < numbers.Count (x => x % 2 == 0);

    }
}
}

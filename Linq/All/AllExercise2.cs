using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.All
{
    public class AllExercise2
    {
        public bool AreAllWordsOfTheSameLength_Refactored(List<string> words)
        {
            //TODO your code goes here
            return words.All(x => x.Length == words[0].Length);
            
        }
    

      public bool AreAllWordsOfTheSameLength(List<string> words)
        {
            if (words.Count == 0 || words.Count == 1)
            {
                return true;
            }
            var length0 = words[0].Length;
            for (int i = 1; i < words.Count; i++)
            {
                if (words[i].Length != length0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Contain
{
    public class ContainExercise3
    {
        public bool ContainsBannedWords_Refactored(IEnumerable<string> words, IEnumerable<string> bannedWords)
        {
            //TODO your code goes here
            return words.Any(x => bannedWords.Contains(x));
        }

        //do not modify this method
        public static bool ContainsBannedWords(IEnumerable<string> words, IEnumerable<string> bannedWords)
        {
            foreach (var word in words)
            {
                foreach (var bannedWord in bannedWords)
                {
                    if (word == bannedWord)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

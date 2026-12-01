using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Any
{
    public class AnyExercise1
    {
        public bool AreAllNamesValid_Refactored(string[] names)
        {
            //TODO your code goes here
            return !names.Any(x => char.IsLower(x.ElementAt(0)) || x.Length < 2 || x.Length > 25);
        }

        public bool AreAllNamesValid(string[] names)
        {
            foreach (var name in names)
            {
                if (char.IsLower(name[0]))
                {
                    return false;
                }
                if (name.Length < 2)
                {
                    return false;
                }
                if (name.Length > 25)
                {
                    return false;
                }
            }
            return true;
        }

    }


}

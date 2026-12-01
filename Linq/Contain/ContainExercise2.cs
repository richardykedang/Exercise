using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Contain
{
    public class ContainExercise2
    {
        public int CountFriendsOf(Friend friend, IEnumerable<Person> people)
        {
            //TODO your code goes here
            return people.Count(x => x.Friends.Contains(friend));
        }
    }

    public class Person
    {
        public string Name { get; }
        public IEnumerable<Friend> Friends { get; }

        public Person(string name, IEnumerable<Friend> friends)
        {
            Name = name;
            Friends = friends;
        }
    }

    public class Friend
    {
        public string Name { get; }
    }
}

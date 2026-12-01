using Linq.Contain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Linq.Test
{
    public class ContainTest
    {
        [Fact]
        public void ShouldReturnTrueIsAppointmentDateAvailable()
        {
            //Arrange
            var Execution = new ContainExercise1();
            var expectation = true;
            IEnumerable<DateTime> existingAppointmentDates = new List<DateTime>
            {
                new DateTime(2022, 1, 11),
                new DateTime(2022, 1, 12)
            };
            var date = new DateTime(2022, 1, 10);
            //Act
            var result = Execution.IsAppointmentDateAvailable(date, existingAppointmentDates);
            //Assert
            Assert.Equal(expectation, result);

        }

        [Fact]
        public void ShouldReturnFalseIsAppointmentDateAvailable()
        {
            //Arrange
            var Execution = new ContainExercise1();
            var expectation = false;
            IEnumerable<DateTime> existingAppointmentDates = new List<DateTime>
            {
                new DateTime(2022, 1, 11),
                new DateTime(2022, 1, 10)
            };
            var date = new DateTime(2022, 1, 10);
            //Act
            var result = Execution.IsAppointmentDateAvailable(date, existingAppointmentDates);
            //Assert
            Assert.Equal(expectation, result);

        }

        [Fact]
        public void ShouldReturn3CountFriendsOf()
        {
            //Arrange
            var Execution = new ContainExercise2();
            var expectation = 3;
            var friend = new Friend();
            var otherfriend = new Friend();
            var people = new List<Person>
            {
                new Person("John", new[] {friend}),
                new Person("Mary", new[] {friend, otherfriend}),
                new Person("Jack", new[] {friend, otherfriend}),
                new Person("Martin", new[] {otherfriend}),
            };
            //Act
            var result = Execution.CountFriendsOf(friend, people);
            //Assert
            Assert.Equal(expectation, result);
        }

        [Fact]
        public void ShouldreturntrueContainsBannedWords_Refactored()
        {
            //Arrange
            var Execution = new ContainExercise3();
            var expectation = true;
            var words = new List<string> { "Apple", "Banana" };
            var bannedWords = new List<string> { "Cat", "Dog", "Banana" };
            //Act
            var result = Execution.ContainsBannedWords_Refactored(words, bannedWords);
            //Assert
            Assert.Equal(expectation, result);
        }
    }
}

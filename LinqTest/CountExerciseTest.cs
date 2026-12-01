using Linq.Count;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Linq.Test
{
    public class CountExerciseTest
    {
        [Fact]
        public void ShouldreturnTrueAreThereFewerOddThanEvenNumbers()
        {
            //Arrange
            var Execution = new CountExercise1();
            int[] numbers = new int[] { 1, 2, 3, 4, 6 };
            var expectation = true;

            //Act
            var result = Execution.AreThereFewerOddThanEvenNumbers(numbers);
            Assert.Equal(expectation, result);

        }

        [Fact]
        public void ShouldreturnFalseAreThereFewerOddThanEvenNumbers()
        {
            //Arrange
            var Execution = new CountExercise1();
            int[] numbers = new int[] { 1, 2, 3, 4 };
            var expectation = false;

            //Act
            var result = Execution.AreThereFewerOddThanEvenNumbers(numbers);
            Assert.Equal(expectation, result);

        }

        [Fact]
        public void ShouldreturnTrueIsAnySequenceTooLong_Refactored()
        {
            //Arrange
            var Execution = new CountExercise2();
            IEnumerable<IEnumerable<int>> numberSequences = new List<List<int>> 
            {
                new() { 1, 2, 3 },
                new() { 4, 5 },
                new() { 6, 7, 8, 9, 10 }
            };

            int maxLength = 4;

            var expectation = false;

            //Act
            var result = Execution.IsAnySequenceTooLong_Refactored(numberSequences, maxLength);
            Assert.Equal(expectation, result);

        }
    }
}

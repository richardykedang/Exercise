using Linq.All;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Linq.Test
{
    public class AllExercise2Test
    {
        [Fact]
        public void ShouldReturnTrueAreAllWordsOfTheSameLength_Refactored()
        {
            //Arrange
            var Execution = new AllExercise2();
            List<string> words = new List<string> { "test", "coba"};
            var expected = true;
            //Act
            var result = Execution.AreAllWordsOfTheSameLength_Refactored(words);
            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ShouldReturnFalseAreAllWordsOfTheSameLength_Refactored()
        {
            //Arrange
            var Execution = new AllExercise2();
            List<string> words = new List<string> { "test", "coba","testing" };
            var expected = false;
            //Act
            var result = Execution.AreAllWordsOfTheSameLength_Refactored(words);
            //Assert
            Assert.Equal(expected, result);
        }
    }
}

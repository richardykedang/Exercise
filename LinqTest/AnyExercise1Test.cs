using Linq.Any;
using Xunit;

namespace Linq.Test
{
    public class AnyExercise1Test
    {
        [Fact]
        public void ShouldReturnTrueAreAllNamesValid_Refactored()
        {
            //Arrange
            var Execution = new AnyExercise1();
            var name = new string[]
            {
                "James", "Bagus", "Ana"
            };
            bool expected = true;

            //Act
            var result = Execution.AreAllNamesValid_Refactored(name);
            //Assert
            Assert.Equal(expected, result);
        }
    }
}

using Linq.All;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Linq.Test
{
    public class AllExerciseTest
    {
        [Fact]
        public void ShouldReturnTrueAreAllPetsOfTheSameType()
        {
            //Arrange
            var Execution1 = new AllExercise1();
            var Pet = new List<Pet>()
            {
                new Pet(1, "Kucing1", PetType.Cat, 3),
                new Pet(2, "Kucing2", PetType.Cat,2),
                new Pet(3, "Kucing3", PetType.Cat, 1)

            };

            bool expected = true;

            // Act
            var result = Execution1.AreAllPetsOfTheSameType(Pet);
            //Assert
            Assert.Equal(expected, result);
        }

        public void ShouldReturnFalseAreAllPetsOfTheSameType()
        {
            //Arrange
            var Execution1 = new AllExercise1();
            var Pet = new List<Pet>()
            {
                new Pet(1, "Kucing", PetType.Cat, 3),
                new Pet(2, "Ikan", PetType.Fish,2),
                new Pet(3, "Anjing", PetType.Dog, 1)

            };

            bool expected = false;

            // Act
            var result = Execution1.AreAllPetsOfTheSameType(Pet);
            //Assert
            Assert.Equal(expected, result);
        }
    }
}

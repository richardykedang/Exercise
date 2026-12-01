using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.All
{
    public class AllExercise1
    {
        public bool AreAllPetsOfTheSameType(IEnumerable<Pet> pets)
        {
            //TODO your code goes here
            IEnumerable<PetType>AllEnum = Enum.GetValues(typeof(PetType)).Cast<PetType>();
            return AllEnum.Any(x => pets.All(y => y.PetType == x));
            
        }
    
    }

    public class Pet
    {
        public int Id { get; }
        public string Name { get; }
        public PetType PetType { get; }
        public float Weight { get; }

        public Pet(int id, string name, PetType petType, float weight)
        {
            Id = id;
            Name = name;
            PetType = petType;
            Weight = weight;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Type: {PetType}, Weight: {Weight}";
        }
    }

    public enum PetType
    {
        Cat,
        Dog,
        Fish
    }
}


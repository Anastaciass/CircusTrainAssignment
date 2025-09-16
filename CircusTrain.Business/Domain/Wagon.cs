using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircusTrain.Business.Domain
{
    public class Wagon
    {
        const int CapacityMax = 10;
        protected readonly List<Animal> _animals = new List<Animal>();

        public IReadOnlyList<Animal> GetAnimals()
        {
            return _animals.AsReadOnly();
        }

        public int RemainingCapacity()
        { 
            int sum = 0;
            for (int i = 0; i < _animals.Count; i++)
            {
                Animal animal = _animals[i];
                sum = sum + animal.GetSizePoints();
            }
            int remaining = CapacityMax - sum;
            return remaining;
        }
        public int Capacity() { };

    }
}

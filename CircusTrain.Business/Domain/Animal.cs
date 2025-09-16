using System;
using System.Collections.Generic;


namespace CircusTrain.Business.Domain
{
    public class Animal
    {
        private Size _size;
        private Diet _diet;

        public Animal(Size size, Diet diet)
        {
            _size = size;
            _diet = diet;
        }

        public Size GetSize()
        {
            return _size;
        }

        public Diet GetDiet()
        {
            return _diet;
        }

        public int GetSizePoints()
        { 
            return (int) _size;
        }

        public bool IsCarnivore()
        {
            return _diet == Diet.Carnivore;
        }

    }
}

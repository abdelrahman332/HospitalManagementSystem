using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Person : IPerson
    {
        static int identity = 0;
        public int Id { get; }

        public string Name { get; set; }
        public int Age { get; set; }

        public Person()
        {
            identity++;
            Id = identity;
        }
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}";
        }
    }
}

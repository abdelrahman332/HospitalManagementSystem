using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Repository <T> where T : IPerson
    {
        List<T> persons;

        public Repository()
        {
            persons = new List<T>();
        }

        public void Add(T person)
        {
            persons.Add(person);
            Console.WriteLine("Person has been added.");
        }

        public void Remove(int id)
        {
            var personToRemove = persons.FirstOrDefault(p => p.Id == id);
            if (personToRemove is not null)
            {
                persons.Remove(personToRemove);
            }
            else Console.WriteLine("Person Is not Found.");
        }

        public T? GetById(int id)
        {
            return persons.FirstOrDefault(p => p.Id == id);
        }

        public List<T> GetAll()
        {
            return persons;
        }

        public void DisplayAll()
        {
            foreach (var person in persons)
            {
                Console.WriteLine(person);
            }
        }
    }

}

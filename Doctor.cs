using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Doctor : Person
    {
        public int ExperienceYears { get; set; }

        public string Specialization { get; set; }

        public override string ToString()
        {
            return base.ToString() + $", Experience Years: {ExperienceYears}, Specialization: {Specialization}";
        }
    }
}

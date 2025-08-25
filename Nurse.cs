using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Nurse : Person
    {
        public ShiftType ShiftType { get; set; }

        public override string ToString()
        {
            return base.ToString() + $", Shift Type: {ShiftType}";
        }
    }
}

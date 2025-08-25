using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class AdminStaff : Person
    {
        public string Department { get; set; }

        public override string ToString()
        {
            return base.ToString() + $", Department: {Department}";
        }
    }
}

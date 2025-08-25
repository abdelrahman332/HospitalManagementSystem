using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal interface IPerson
    {
        
        int Id { get; }
        string Name { get; set; }

        int Age { get; set; }


    }
}

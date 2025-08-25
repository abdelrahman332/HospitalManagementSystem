using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Patient : Person
    {

        public string Diagnosis { get; set; }

        public bool IsAdmitted { get; set; }


        public override string ToString()
        {
            string yesOrNo = IsAdmitted ? "Yes" : "No";
            return base.ToString() + $", Diagnosis: {Diagnosis}, Admitted: {yesOrNo}";
        }

    }
}

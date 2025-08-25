using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Room
    {
        public int RoomId { get; set; }

        public int Capacity { get; set; }
        List<Patient> Patients { get; set; }

        public Room()
        {
            Patients = new List<Patient>();
        }


    }
}

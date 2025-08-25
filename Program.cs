namespace HospitalManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Repository<Doctor> doctors = new Repository<Doctor>();
            Repository<Patient> patients = new Repository<Patient>();
            Repository<Nurse> nurses = new Repository<Nurse>();
            Repository<AdminStaff> admins = new Repository<AdminStaff>();



            Doctor doctor1 = new Doctor() { Name = "ahmed", Age = 22, ExperienceYears = 7, Specialization= "Cardiology" };
            Doctor doctor2 = new Doctor() { Name = "mohamed", Age = 55, ExperienceYears = 30, Specialization = "Batna" };

            Patient patient1 = new Patient() { Name = "hassan", Age = 30, Diagnosis = "ko7a", IsAdmitted = true };
            Patient patient2 = new Patient() {Name   = "abdo", Age = 40, Diagnosis = "3abeet", IsAdmitted=true };
            Patient patient3 = new Patient() { Name = "karam", Age = 43, Diagnosis = "ahbal", IsAdmitted = false };

            Nurse nurse1 = new Nurse() { Name = "samia", Age = 30, ShiftType = ShiftType.Night };
            Nurse nurse2 = new Nurse() { Name = "3abeer", Age = 40, ShiftType = ShiftType.Morning };


            AdminStaff admin1 = new AdminStaff() { Name = "sobhi", Age = 50, Department = "Hr" };
            AdminStaff admin2 = new AdminStaff() { Name = "ashraf", Age = 55, Department = "nessa w tawleed" };


            doctors.Add(doctor1);
            doctors.Add(doctor2);

            patients.Add(patient1);
            patients.Add(patient2);
            patients.Add(patient3);

            nurses.Add(nurse1);
            nurses.Add(nurse2);


            admins.Add(admin1);
            admins.Add(admin2);

            Console.WriteLine("======================================= Linq ==========================");
            Console.WriteLine();

            Console.WriteLine("         Admitted Patient");
            var admittedPatient = patients.GetAll().Where(p => p.IsAdmitted == true);

            foreach (var p in admittedPatient)
            {
                Console.WriteLine(p);
            }


            Console.WriteLine("         Cardiology Doctors");
            var cardiologyDoctors = doctors.GetAll().Where(d => d.Specialization.Equals("Cardiology", StringComparison.OrdinalIgnoreCase));

            foreach (var d in cardiologyDoctors)
            {
                Console.WriteLine(d);
            }

            Console.WriteLine("         Average Patients Age");
            var averagePatientsAge = patients.GetAll().Select(p => p.Age).Average();

            Console.WriteLine(averagePatientsAge);


            Console.WriteLine("         Older Patient");
            var olderPatient = patients.GetAll().OrderByDescending(p => p.Age).FirstOrDefault();    

            Console.WriteLine(olderPatient);

            Console.WriteLine("         Hr Count");
            var HrAdminsCount = admins.GetAll().Where(a => a.Department.Equals("Hr", StringComparison.OrdinalIgnoreCase)).Count();

            Console.WriteLine(HrAdminsCount);



        }
    }
}

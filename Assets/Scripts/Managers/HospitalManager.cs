using UnityEngine;
using System.Collections.Generic;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages hospital operations, departments, and patient care
    /// </summary>
    public class HospitalManager : MonoBehaviour
    {
        private List<Hospital> hospitals = new List<Hospital>();
        private int hospitalIdCounter = 0;

        private void Start()
        {
            Debug.Log("✅ Hospital Manager initialized");
        }

        public Hospital CreateHospital(string name, Vector3 position)
        {
            Hospital hospital = new Hospital
            {
                Id = hospitalIdCounter++,
                Name = name,
                Position = position,
                TotalBeds = 100,
                OccupiedBeds = 0,
                Staff = new List<HospitalStaff>(),
                Departments = new List<Department>(),
                Patients = new List<Patient>()
            };

            hospital.Departments.Add(new Department { Name = "Emergency", Capacity = 20 });
            hospital.Departments.Add(new Department { Name = "ICU", Capacity = 15 });
            hospital.Departments.Add(new Department { Name = "Surgery", Capacity = 10 });
            hospital.Departments.Add(new Department { Name = "General", Capacity = 55 });

            hospitals.Add(hospital);
            Debug.Log($"🏥 Hospital created: {name}");
            return hospital;
        }

        public bool AdmitPatient(Hospital hospital, Patient patient)
        {
            if (hospital.OccupiedBeds < hospital.TotalBeds)
            {
                hospital.Patients.Add(patient);
                hospital.OccupiedBeds++;
                Debug.Log($"🤒 Patient admitted: {patient.Name}");
                return true;
            }
            return false;
        }

        public List<Hospital> GetAllHospitals() => hospitals;
    }

    public class Hospital
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Vector3 Position { get; set; }
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public List<HospitalStaff> Staff { get; set; }
        public List<Department> Departments { get; set; }
        public List<Patient> Patients { get; set; }
    }

    public class Department
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
    }

    public class HospitalStaff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public StaffPosition Position { get; set; }
    }

    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Condition { get; set; }
    }

    public enum StaffPosition { Doctor, Nurse, Surgeon, Technician, Administrator, Cleaner }
}

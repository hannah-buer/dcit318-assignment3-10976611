using System;
using System.Collections.Generic;
using System.Linq;

namespace DCIT318Assignment3
{
    // Question 2: Healthcare System

    // a. Generic Repository class
    public class Repository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T? GetById(Func<T, bool> predicate)
        {
            return items.FirstOrDefault(predicate);
        }

        public bool Remove(Func<T, bool> predicate)
        {
            var itemToRemove = items.FirstOrDefault(predicate);
            if (itemToRemove != null)
            {
                items.Remove(itemToRemove);
                return true;
            }
            return false;
        }
    }

    // b. Patient class
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        public override string ToString()
        {
            return $"Patient ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}";
        }
    }

    // c. Prescription class
    public class Prescription
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string MedicationName { get; set; }
        public DateTime DateIssued { get; set; }

        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id;
            PatientId = patientId;
            MedicationName = medicationName;
            DateIssued = dateIssued;
        }

        public override string ToString()
        {
            return $"Prescription ID: {Id}, Patient ID: {PatientId}, Medication: {MedicationName}, Date: {DateIssued:yyyy-MM-dd}";
        }
    }

    // g. HealthSystemApp class
    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new Repository<Patient>();
        private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

        public void SeedData()
        {
            // Add patients
            _patientRepo.Add(new Patient(1, "John Doe", 30, "Male"));
            _patientRepo.Add(new Patient(2, "Jane Smith", 25, "Female"));
            _patientRepo.Add(new Patient(3, "Bob Johnson", 45, "Male"));

            // Add prescriptions
            _prescriptionRepo.Add(new Prescription(1, 1, "Aspirin", DateTime.Now.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Vitamin D", DateTime.Now.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Ibuprofen", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(4, 2, "Calcium", DateTime.Now.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(5, 3, "Blood Pressure Medication", DateTime.Now));
        }

        public void BuildPrescriptionMap()
        {
            var allPrescriptions = _prescriptionRepo.GetAll();
            
            foreach (var prescription in allPrescriptions)
            {
                if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                {
                    _prescriptionMap[prescription.PatientId] = new List<Prescription>();
                }
                _prescriptionMap[prescription.PatientId].Add(prescription);
            }
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("=== All Patients ===");
            var patients = _patientRepo.GetAll();
            foreach (var patient in patients)
            {
                Console.WriteLine(patient);
            }
            Console.WriteLine();
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            if (_prescriptionMap.ContainsKey(patientId))
            {
                return _prescriptionMap[patientId];
            }
            return new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int patientId)
        {
            var patient = _patientRepo.GetById(p => p.Id == patientId);
            if (patient != null)
            {
                Console.WriteLine($"=== Prescriptions for {patient.Name} (ID: {patientId}) ===");
                var prescriptions = GetPrescriptionsByPatientId(patientId);
                
                if (prescriptions.Any())
                {
                    foreach (var prescription in prescriptions)
                    {
                        Console.WriteLine(prescription);
                    }
                }
                else
                {
                    Console.WriteLine("No prescriptions found for this patient.");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine($"Patient with ID {patientId} not found.");
            }
        }
    }

    // Main class for Healthcare System
    public class HealthcareProgram
    {
        public static void Main()
        {
            Console.WriteLine("=== QUESTION 2: Healthcare System ===");
            Console.WriteLine();

            var healthApp = new HealthSystemApp();
            
            // Seed data
            healthApp.SeedData();
            
            // Build prescription map
            healthApp.BuildPrescriptionMap();
            
            // Print all patients
            healthApp.PrintAllPatients();
            
            // Print prescriptions for specific patients
            healthApp.PrintPrescriptionsForPatient(1);
            healthApp.PrintPrescriptionsForPatient(2);
            healthApp.PrintPrescriptionsForPatient(3);
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}

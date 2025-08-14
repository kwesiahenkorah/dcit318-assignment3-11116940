
using System;
using System.Collections.Generic;
using System.Linq;

namespace Question2HealthSystemApp
{
    // (a) Generic Repository<T>
    public class Repository<T>
    {
        private readonly List<T> items = new();

        public void Add(T item) => items.Add(item);

        public List<T> GetAll() => new(items);

        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);

        public bool Remove(Func<T, bool> predicate)
        {
            var idx = items.FindIndex(i => predicate(i));
            if (idx >= 0)
            {
                items.RemoveAt(idx);
                return true;
            }
            return false;
        }
    }

    // (b) Patient
    public class Patient
    {
        public int Id;
        public string Name;
        public int Age;
        public string Gender;

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        public override string ToString() => $"Patient #{Id}: {Name}, {Age}, {Gender}";
    }

    // (c) Prescription
    public class Prescription
    {
        public int Id;
        public int PatientId;
        public string MedicationName;
        public DateTime DateIssued;

        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id;
            PatientId = patientId;
            MedicationName = medicationName;
            DateIssued = dateIssued;
        }

        public override string ToString() => $"Rx #{Id} for Patient {PatientId}: {MedicationName} ({DateIssued:d})";
    }

    public class HealthSystemApp
    {
        // (g) Fields
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        // (f) Helper method
        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
            => _prescriptionMap.TryGetValue(patientId, out var list) ? list : new List<Prescription>();

        // Methods
        public void SeedData()
        {
            // Add 2–3 Patient objects
            _patientRepo.Add(new Patient(1, "Alice Mensah", 28, "Female"));
            _patientRepo.Add(new Patient(2, "Kofi Owusu", 35, "Male"));
            _patientRepo.Add(new Patient(3, "Ama Boateng", 42, "Female"));

            // Add 4–5 Prescriptions
            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin 500mg", DateTime.Today.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen 200mg", DateTime.Today.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Loratadine 10mg", DateTime.Today.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Metformin 500mg", DateTime.Today.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(5, 2, "Paracetamol 1g", DateTime.Today.AddDays(-7)));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();
            foreach (var rx in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.TryGetValue(rx.PatientId, out var list))
                {
                    list = new List<Prescription>();
                    _prescriptionMap[rx.PatientId] = list;
                }
                list.Add(rx);
            }
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("All Patients:");
            foreach (var p in _patientRepo.GetAll())
            {
                Console.WriteLine("  " + p);
            }
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            Console.WriteLine($"Prescriptions for Patient #{id}:");
            var rxs = GetPrescriptionsByPatientId(id);
            if (rxs.Count == 0)
            {
                Console.WriteLine("  (none)");
                return;
            }
            foreach (var rx in rxs)
            {
                Console.WriteLine("  " + rx);
            }
        }

        public static void Main()
        {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();
            Console.WriteLine();
            app.PrintPrescriptionsForPatient(2); // choose one to display
        }
    }
}

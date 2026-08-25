using Microsoft.AspNetCore.Mvc;
using HospitalAppointment.Models;
using System.Numerics;

namespace HospitalAppointment.Controllers
{
    public class DoctorsController : Controller
    {
        private static readonly List<Doctor> Doctors = new()
        {
            new Doctor
            {
                Id = 1,
                Name = "Dr. John Smith",
                Specialty = "Cardiologist",
                Image = "doctor1.jpg"
            },
            new Doctor
            {
                Id = 2,
                Name = "Dr. Sarah Johnson",
                Specialty = "Dermatologist",
                Image = "doctor2.jpg"
            },
            new Doctor
            {
                Id = 3,
                Name = "Dr. Michael Brown",
                Specialty = "Neurologist",
                Image = "doctor3.jpg"
            },
            new Doctor
            {
                Id = 4,
                Name = "Dr. Emily Davis",
                Specialty = "Pediatrician",
                Image = "doctor4.jpg"
            },
            new Doctor
            {
                Id = 5,
                Name = "Dr. David Wilson",
                Specialty = "Orthopedic",
                Image = "doctor5.jpg"
            },
            new Doctor
            {
                Id = 6,
                Name = "Dr. Lisa Anderson",
                Specialty = "Gynecologist",
                Image = "doctor6.jpg"
            }
        };

        public IActionResult BookAppointment()
        {
            return View(Doctors);
        }

        public IActionResult CompleteAppointment(int id)
        {
            var doctor = Doctors.FirstOrDefault(d => d.Id == id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }
    }
}
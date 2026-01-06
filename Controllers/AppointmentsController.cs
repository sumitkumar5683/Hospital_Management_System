using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management_System.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Appointments
        public async Task<IActionResult> Index(string searchString, AppointmentStatus? status, DateTime? date, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["StatusFilter"] = status;
            ViewData["DateFilter"] = date?.ToString("yyyy-MM-dd");
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(AppointmentStatus)));

            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                appointments = appointments.Where(a =>
                    a.AppointmentNumber.Contains(searchString) ||
                    a.Patient!.FirstName.Contains(searchString) ||
                    a.Patient.LastName.Contains(searchString) ||
                    a.Doctor!.FirstName.Contains(searchString) ||
                    a.Doctor.LastName.Contains(searchString));
            }

            if (status.HasValue)
            {
                appointments = appointments.Where(a => a.Status == status.Value);
            }

            if (date.HasValue)
            {
                appointments = appointments.Where(a => a.AppointmentDate.Date == date.Value.Date);
            }

            int pageSize = 10;
            return View(await PaginatedList<Appointment>.CreateAsync(
                appointments.OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime).AsNoTracking(),
                pageNumber ?? 1, pageSize));
        }

        // GET: Appointments/Calendar
        public async Task<IActionResult> Calendar()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ToListAsync();

            return View(appointments);
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // GET: Appointments/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.Where(p => p.IsActive).ToListAsync(),
                "Id", "FullName");
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Where(d => d.IsAvailable).Include(d => d.Department).ToListAsync(),
                "Id", "FullName");
            return View();
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,AppointmentDate,AppointmentTime,ReasonForVisit,Symptoms,Notes")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                appointment.AppointmentNumber = GenerateAppointmentNumber();
                appointment.Status = AppointmentStatus.Scheduled;
                appointment.CreatedDate = DateTime.Now;

                // Get consultation fee from doctor
                var doctor = await _context.Doctors.FindAsync(appointment.DoctorId);
                if (doctor != null)
                {
                    appointment.ConsultationFee = doctor.ConsultationFee;
                }

                _context.Add(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Appointment scheduled successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = new SelectList(
                await _context.Patients.Where(p => p.IsActive).ToListAsync(),
                "Id", "FullName", appointment.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Where(d => d.IsAvailable).Include(d => d.Department).ToListAsync(),
                "Id", "FullName", appointment.DoctorId);
            return View(appointment);
        }

        // GET: Appointments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            ViewBag.Patients = new SelectList(
                await _context.Patients.ToListAsync(),
                "Id", "FullName", appointment.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Include(d => d.Department).ToListAsync(),
                "Id", "FullName", appointment.DoctorId);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(AppointmentStatus)), appointment.Status);
            return View(appointment);
        }

        // POST: Appointments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AppointmentNumber,PatientId,DoctorId,AppointmentDate,AppointmentTime,EndTime,Status,ReasonForVisit,Notes,Symptoms,ConsultationFee,IsPaid,CreatedDate")] Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    appointment.LastUpdated = DateTime.Now;
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Appointment updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = new SelectList(
                await _context.Patients.ToListAsync(),
                "Id", "FullName", appointment.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Include(d => d.Department).ToListAsync(),
                "Id", "FullName", appointment.DoctorId);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(AppointmentStatus)), appointment.Status);
            return View(appointment);
        }

        // POST: Appointments/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = status;
            appointment.LastUpdated = DateTime.Now;

            if (status == AppointmentStatus.Completed)
            {
                appointment.EndTime = DateTime.Now.TimeOfDay;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // GET: Appointments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Appointments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Appointment deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Get available doctors for a date
        [HttpGet]
        public async Task<IActionResult> GetAvailableDoctors(DateTime date)
        {
            var doctors = await _context.Doctors
                .Where(d => d.IsAvailable)
                .Include(d => d.Department)
                .Select(d => new { d.Id, d.FullName, Department = d.Department!.Name, d.ConsultationFee })
                .ToListAsync();

            return Json(doctors);
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.Id == id);
        }

        private string GenerateAppointmentNumber()
        {
            var lastAppointment = _context.Appointments.OrderByDescending(a => a.Id).FirstOrDefault();
            int nextId = (lastAppointment?.Id ?? 0) + 1;
            return $"APT-{DateTime.Now:yyyyMMdd}-{nextId:D4}";
        }
    }
}

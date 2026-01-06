using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management_System.Controllers
{
    public class MedicalRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MedicalRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MedicalRecords
        public async Task<IActionResult> Index(int? patientId, int? doctorId, int? pageNumber)
        {
            ViewData["PatientFilter"] = patientId;
            ViewData["DoctorFilter"] = doctorId;
            ViewBag.Patients = new SelectList(await _context.Patients.ToListAsync(), "Id", "FullName", patientId);
            ViewBag.Doctors = new SelectList(await _context.Doctors.ToListAsync(), "Id", "FullName", doctorId);

            var records = _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .AsQueryable();

            if (patientId.HasValue)
            {
                records = records.Where(m => m.PatientId == patientId);
            }

            if (doctorId.HasValue)
            {
                records = records.Where(m => m.DoctorId == doctorId);
            }

            int pageSize = 10;
            return View(await PaginatedList<MedicalRecord>.CreateAsync(
                records.OrderByDescending(m => m.RecordDate).AsNoTracking(),
                pageNumber ?? 1, pageSize));
        }

        // GET: MedicalRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicalRecord == null)
            {
                return NotFound();
            }

            return View(medicalRecord);
        }

        // GET: MedicalRecords/Create
        public async Task<IActionResult> Create(int? patientId)
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.Where(p => p.IsActive).ToListAsync(),
                "Id", "FullName", patientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Where(d => d.IsAvailable).ToListAsync(),
                "Id", "FullName");
            return View();
        }

        // POST: MedicalRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,RecordDate,Diagnosis,Symptoms,Treatment,Prescription,LabResults,Notes,FollowUpDate,BloodPressure,Temperature,Weight,Height,PulseRate")] MedicalRecord medicalRecord)
        {
            if (ModelState.IsValid)
            {
                medicalRecord.RecordNumber = GenerateRecordNumber();
                medicalRecord.CreatedDate = DateTime.Now;
                _context.Add(medicalRecord);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Medical record created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = new SelectList(
                await _context.Patients.Where(p => p.IsActive).ToListAsync(),
                "Id", "FullName", medicalRecord.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.Where(d => d.IsAvailable).ToListAsync(),
                "Id", "FullName", medicalRecord.DoctorId);
            return View(medicalRecord);
        }

        // GET: MedicalRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords.FindAsync(id);
            if (medicalRecord == null)
            {
                return NotFound();
            }

            ViewBag.Patients = new SelectList(
                await _context.Patients.ToListAsync(),
                "Id", "FullName", medicalRecord.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.ToListAsync(),
                "Id", "FullName", medicalRecord.DoctorId);
            return View(medicalRecord);
        }

        // POST: MedicalRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RecordNumber,PatientId,DoctorId,RecordDate,Diagnosis,Symptoms,Treatment,Prescription,LabResults,Notes,FollowUpDate,BloodPressure,Temperature,Weight,Height,PulseRate,CreatedDate")] MedicalRecord medicalRecord)
        {
            if (id != medicalRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicalRecord);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Medical record updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalRecordExists(medicalRecord.Id))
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
                "Id", "FullName", medicalRecord.PatientId);
            ViewBag.Doctors = new SelectList(
                await _context.Doctors.ToListAsync(),
                "Id", "FullName", medicalRecord.DoctorId);
            return View(medicalRecord);
        }

        // GET: MedicalRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicalRecord == null)
            {
                return NotFound();
            }

            return View(medicalRecord);
        }

        // POST: MedicalRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicalRecord = await _context.MedicalRecords.FindAsync(id);
            if (medicalRecord != null)
            {
                _context.MedicalRecords.Remove(medicalRecord);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Medical record deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: MedicalRecords/PatientHistory/5
        public async Task<IActionResult> PatientHistory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.MedicalRecords)
                    .ThenInclude(m => m.Doctor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        private bool MedicalRecordExists(int id)
        {
            return _context.MedicalRecords.Any(e => e.Id == id);
        }

        private string GenerateRecordNumber()
        {
            var lastRecord = _context.MedicalRecords.OrderByDescending(m => m.Id).FirstOrDefault();
            int nextId = (lastRecord?.Id ?? 0) + 1;
            return $"MR-{DateTime.Now:yyyyMMdd}-{nextId:D4}";
        }
    }
}

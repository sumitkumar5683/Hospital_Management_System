using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management_System.Controllers
{
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Patients
        public async Task<IActionResult> Index(string searchString, string sortOrder, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["CurrentFilter"] = searchString;

            var patients = from p in _context.Patients select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.FirstName.Contains(searchString)
                    || p.LastName.Contains(searchString)
                    || p.PatientId.Contains(searchString)
                    || p.PhoneNumber.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    patients = patients.OrderByDescending(p => p.FirstName);
                    break;
                case "Date":
                    patients = patients.OrderBy(p => p.RegistrationDate);
                    break;
                case "date_desc":
                    patients = patients.OrderByDescending(p => p.RegistrationDate);
                    break;
                default:
                    patients = patients.OrderBy(p => p.FirstName);
                    break;
            }

            int pageSize = 10;
            return View(await PaginatedList<Patient>.CreateAsync(patients.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Patients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .Include(p => p.MedicalRecords)
                    .ThenInclude(m => m.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            ViewBag.BloodGroups = new SelectList(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" });
            return View();
        }

        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,DateOfBirth,Gender,PhoneNumber,Email,Address,BloodGroup,EmergencyContact,EmergencyContactName,Allergies,MedicalHistory,InsuranceProvider,InsuranceNumber")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                patient.PatientId = GeneratePatientId();
                patient.RegistrationDate = DateTime.Now;
                _context.Add(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Patient registered successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.BloodGroups = new SelectList(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" });
            return View(patient);
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            ViewBag.BloodGroups = new SelectList(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" }, patient.BloodGroup);
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" }, patient.Gender);
            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,FirstName,LastName,DateOfBirth,Gender,PhoneNumber,Email,Address,BloodGroup,EmergencyContact,EmergencyContactName,Allergies,MedicalHistory,InsuranceProvider,InsuranceNumber,IsActive,RegistrationDate")] Patient patient)
        {
            if (id != patient.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Patient updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patient.Id))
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

            ViewBag.BloodGroups = new SelectList(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" }, patient.BloodGroup);
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" }, patient.Gender);
            return View(patient);
        }

        // GET: Patients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Patient deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }

        private string GeneratePatientId()
        {
            var lastPatient = _context.Patients.OrderByDescending(p => p.Id).FirstOrDefault();
            int nextId = (lastPatient?.Id ?? 0) + 1;
            return $"PAT-{DateTime.Now:yyyyMM}-{nextId:D4}";
        }
    }

    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}

using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management_System.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Doctors
        public async Task<IActionResult> Index(string searchString, int? departmentId, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["DepartmentFilter"] = departmentId;
            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", departmentId);

            var doctors = _context.Doctors.Include(d => d.Department).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                doctors = doctors.Where(d => d.FirstName.Contains(searchString)
                    || d.LastName.Contains(searchString)
                    || d.Specialization.Contains(searchString)
                    || d.Email.Contains(searchString));
            }

            if (departmentId.HasValue)
            {
                doctors = doctors.Where(d => d.DepartmentId == departmentId);
            }

            int pageSize = 10;
            return View(await PaginatedList<Doctor>.CreateAsync(doctors.OrderBy(d => d.FirstName).AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Doctors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Department)
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctors/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = new SelectList(await _context.Departments.Where(d => d.IsActive).ToListAsync(), "Id", "Name");
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" });
            return View();
        }

        // POST: Doctors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,PhoneNumber,Specialization,LicenseNumber,DepartmentId,YearsOfExperience,ConsultationFee,Qualification,Address,DateOfBirth,Gender,IsAvailable")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                doctor.CreatedDate = DateTime.Now;
                _context.Add(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Doctor added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(await _context.Departments.Where(d => d.IsActive).ToListAsync(), "Id", "Name", doctor.DepartmentId);
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" }, doctor.Gender);
            return View(doctor);
        }

        // GET: Doctors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Departments = new SelectList(await _context.Departments.Where(d => d.IsActive).ToListAsync(), "Id", "Name", doctor.DepartmentId);
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" }, doctor.Gender);
            return View(doctor);
        }

        // POST: Doctors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,PhoneNumber,Specialization,LicenseNumber,DepartmentId,YearsOfExperience,ConsultationFee,Qualification,Address,DateOfBirth,Gender,ProfileImage,IsAvailable,CreatedDate")] Doctor doctor)
        {
            if (id != doctor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doctor);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Doctor updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctor.Id))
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

            ViewBag.Departments = new SelectList(await _context.Departments.Where(d => d.IsActive).ToListAsync(), "Id", "Name", doctor.DepartmentId);
            ViewBag.Genders = new SelectList(new[] { "Male", "Female", "Other" }, doctor.Gender);
            return View(doctor);
        }

        // GET: Doctors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Doctor deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.Id == id);
        }
    }
}

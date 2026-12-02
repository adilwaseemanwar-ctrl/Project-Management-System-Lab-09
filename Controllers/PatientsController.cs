using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management_System.Controllers
{
    public class PatientsController : Controller
    {
        private readonly PatientRepository _repository;
        public PatientsController(PatientRepository repository) { _repository = repository; }

        public async Task<IActionResult> Index() => View(await _repository.GetAllAsync());

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid) return View(patient);
            await _repository.CreateAsync(patient);
            TempData["Success"] = "Patient record added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _repository.GetByIdAsync(id);
            return patient == null ? NotFound() : View(patient);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id) return BadRequest();
            if (!ModelState.IsValid) return View(patient);
            if (await _repository.GetByIdAsync(id) == null) return NotFound();
            await _repository.UpdateAsync(patient);
            TempData["Success"] = "Patient record updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _repository.GetByIdAsync(id);
            return patient == null ? NotFound() : View(patient);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _repository.GetByIdAsync(id) == null) return NotFound();
            await _repository.DeleteAsync(id);
            TempData["Success"] = "Patient record deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
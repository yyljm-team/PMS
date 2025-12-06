using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UnitsController : Controller
    {
        private readonly IUnitService _unitService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public UnitsController(IWebHostEnvironment hostingEnvironment, IUnitService unitService)
        {
            _hostingEnvironment = hostingEnvironment;
            _unitService = unitService;
        }

        public async Task<IActionResult> Index()
        {
            var units = await _unitService.GetAllUnits();
            return View(units);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var branches = await _unitService.GetAllBranches();
            ViewBag.Branches = new SelectList(branches, "BranchID", "BranchName");
            ViewBag.Statuses = new SelectList(_unitService.GetStatuses());
            ViewBag.Types = new SelectList(_unitService.GetTypes());
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Unit unit, List<IFormFile>? unitImages)
        {
            if (!ModelState.IsValid)
            {
                var branches = await _unitService.GetAllBranches();
                ViewBag.Branches = new SelectList(branches, "BranchID", "BranchName", unit.BranchID);
                return View(unit);
            }

            await _unitService.CreateUnit(unit, unitImages, _hostingEnvironment);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var unit = await _unitService.GetUnitByIdAsync(id);
            if (unit == null) return NotFound();

            var branches = await _unitService.GetAllBranches();
            ViewBag.Branches = new SelectList(branches, "BranchID", "BranchName", unit.BranchID);
            ViewBag.Statuses = new SelectList(_unitService.GetStatuses(), unit.Status);
            ViewBag.Types = new SelectList(_unitService.GetTypes(), unit.Type);

            return View(unit);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
     int id,
     Unit updatedUnit,
     List<IFormFile>? newImages,
     List<string>? imagesToDelete)
        {
            if (!ModelState.IsValid)
            {
                var branches = await _unitService.GetAllBranches();
                ViewBag.Branches = new SelectList(branches, "BranchID", "BranchName", updatedUnit.BranchID);
                ViewBag.Statuses = new SelectList(_unitService.GetStatuses(), updatedUnit.Status);
                ViewBag.Types = new SelectList(_unitService.GetTypes(), updatedUnit.Type);
                return View(updatedUnit);
            }

            var result = await _unitService.UpdateUnitAsync(
                id,
                updatedUnit,
                newImages,
                _hostingEnvironment,
                imagesToDelete);

            if (!result)
                return NotFound();

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var unit = await _unitService.GetUnitDetailsAsync(id);
            if (unit == null)
                return NotFound();

            return View(unit);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var unit = await _unitService.GetUnitForDelete(id);
            if (unit == null)
                return NotFound();

            return View(unit);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _unitService.DeleteUnitAsync(id);

            if (!result.Success)
            {
                if (result.Error == "NotFound")
                    return NotFound();

                if (result.Error == "HasReservations")
                {
                    TempData["ErrorMessage"] = "This unit cannot be deleted because it has active reservations.";
                    return RedirectToAction("Index");
                }
            }

            TempData["SuccessMessage"] = "Unit deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}

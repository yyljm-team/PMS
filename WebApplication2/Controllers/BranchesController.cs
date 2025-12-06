using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Service;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;

        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var branches = await _branchService.GetBranches(search);

            ViewBag.CurrentSearch = search;

            return View(branches);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var branch = await _branchService.GetBranchDetail(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Branch branch)
        {
            if (!ModelState.IsValid)
                return View(branch);

            await _branchService.CreateBranch(branch);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.GetBranchById(id);

            if (branch == null)
            return NotFound();
            return View(branch);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Branch branch)
        {
            if (!ModelState.IsValid)
                return View(branch);

            var success = await _branchService.UpdateBranch(branch);

            if (!success)
                return NotFound();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _branchService.GetBranchForDelete(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }


        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int BranchID)
        {
            var success = await _branchService.DeleteBranchAsync(BranchID);

            if (!success)
             return NotFound();
           return RedirectToAction("Index");
        }

    }
}

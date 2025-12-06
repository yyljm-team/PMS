using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Service.Interfaces;
using WebApplication2.Models;

[Authorize(Roles = "User")]
public class UserController : Controller
{
    private readonly IUnitService _unitService;

    public UserController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    public async Task<IActionResult> Index()
    {
        var units = await _unitService.GetAllUnitsForUserAsync();
        return View(units);
    }

    public IActionResult Book(int unitId)
    {
        return RedirectToAction("Book", "UserReservations", new { id = unitId });
    }

    public async Task<IActionResult> Details(int id)
    {
        var unit = await _unitService.GetUnitDetailsAsync(id);
        if (unit == null)
        {
            return NotFound();
        }
        return View(unit);
    }

}

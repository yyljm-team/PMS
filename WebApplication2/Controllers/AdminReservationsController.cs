using Microsoft.AspNetCore.Mvc;
using WebApplication2.Service;
using WebApplication2.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Controllers
{
    public class AdminReservationsController : Controller
    {
        private readonly AdminReservationService _adminReservationService;

        public AdminReservationsController(AdminReservationService adminReservationService)
        {
            _adminReservationService = adminReservationService;
        }

        public async Task<IActionResult> Index(
            string search,
            string status,
            string sortOrder)
        {
            var reservations = await _adminReservationService.GetAllReservationsAsync();
            var query = reservations.AsQueryable();

           
            if (!string.IsNullOrEmpty(search))
            {
                string s = search.ToLower();
                query = query.Where(r =>
                    (r.User != null && (
                        r.User.FullName.ToLower().Contains(s) ||
                        r.User.Email.ToLower().Contains(s)
                    )));
            }

            
            if (!string.IsNullOrEmpty(status))
                query = query.Where(r => r.Status == status);

            switch (sortOrder)
            {
                case "amount_desc":
                    query = query.OrderByDescending(r => r.Payments.Sum(p => p.Amount));
                    break;

                case "amount_asc":
                    query = query.OrderBy(r => r.Payments.Sum(p => p.Amount));
                    break;

                case "date_desc":
                    query = query.OrderByDescending(r => r.CheckInDate);
                    break;

                case "date_asc":
                    query = query.OrderBy(r => r.CheckInDate);
                    break;

                case "name_desc":
                    query = query.OrderByDescending(r => r.User.FullName);
                    break;

                case "name_asc":
                    query = query.OrderBy(r => r.User.FullName);
                    break;

                default:
                    query = query.OrderByDescending(r => r.ReservationID);
                    break;
            }

            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.Status = status;

            return View(query.ToList());
        }
    }
}

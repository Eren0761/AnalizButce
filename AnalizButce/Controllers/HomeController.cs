using AnalizButce.Data;
using AnalizButce.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace AnalizButce.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var allUsers = _context.Users
            .Include(u => u.Expenses)
                .ThenInclude(e => e.Category)
                .ToList();
            var chartData = allUsers.Select(u => new
            {
                Region = string.IsNullOrEmpty(u.Region) ? "Belirtilmemiş": u.Region,
                Gender = string.IsNullOrEmpty(u.Gender) ? "Belirtilmemiş" : u.Gender,
                Incomes = u.Expenses != null ? u.Expenses.Where(e => e.Category != null && e.Category.IsIncome).Select(e => (object)new
                {
                    CategoryName = e.Category.Name,
                    Amount = e.Amount
                }).ToList() : new List<object>(),
                Expenses = u.Expenses != null ? u.Expenses.Where(e => e.Category != null && !e.Category.IsIncome).Select(e => (object)new
                {
                    CategoryName = e.Category.Name,
                    Amount = e.Amount,
                    IsIncome = e.Category != null ? e.Category.IsIncome : false
                }).ToList() : new List<object>()
            }).ToList();
            var model = new HomeStatsViewModel
            {
                TotalUsers = allUsers.Count,
                TotalIncomeVolume = allUsers.SelectMany(u => u.Expenses ?? new List<Expense>()).Where(e => e.Category != null && e.Category.IsIncome).Sum(e => e.Amount),
                TotalExpenseVolume = allUsers.SelectMany(u => u.Expenses ?? new List<Expense>()).Where(e => e.Category != null && !e.Category.IsIncome).Sum(e => e.Amount),
                ChartDataJson = JsonSerializer.Serialize(chartData)
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult HttpError(int? statusCode)
        {
            if(statusCode == null || statusCode == 0)
            {
                statusCode = 500;
            }
            ViewBag.StatusCode = statusCode;
            return View();
        }
    }
}

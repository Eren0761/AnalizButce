using AnalizButce.Data;
using AnalizButce.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Security.Claims;

namespace AnalizButce.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null;
        }

        [HttpGet]
        public IActionResult Add()
        {
            var categories = _context.Categories.Where(c => c.IsActive == true).ToList();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpGet]
        public IActionResult Index(int page = 1)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            var currentUser = _context.Users.FirstOrDefault(u => u.Id == currentUserId.Value);
            if (currentUser != null)
            {
                int payDay = currentUser.SalaryCycleDay > 0 ? currentUser.SalaryCycleDay : 1;
                DateTime today = DateTime.Today;
                int year = today.Year;
                int month = today.Month;
                if (today.Day < payDay)
                {
                    month--;
                    if (month == 0)
                    {
                        month = 12;
                        year--;
                    }
                }
                int validStartDay = Math.Min(payDay, DateTime.DaysInMonth(year, month));
                DateTime cycleStartDate = new DateTime(year, month, validStartDay);
                DateTime cycleEndDate = cycleStartDate.AddMonths(1).AddDays(-1);

                var baseQuery = _context.Expenses
                    .Include(e => e.Category)
                    .Where(e => e.UserId == currentUser.Id &&
                                e.IsActive == true &&
                                e.Date >= cycleStartDate &&
                                e.Date <= cycleEndDate);

                ViewBag.TotalIncome = baseQuery.Where(x => x.Category != null && x.Category.IsIncome).Sum(x => x.Amount);
                ViewBag.TotalExpense = baseQuery.Where(x => x.Category != null && !x.Category.IsIncome).Sum(x => x.Amount);

                int pageSize = 10;
                int totalItems = baseQuery.Count();
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
                var expenses = baseQuery
                    .OrderByDescending(e => e.Date)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CycleStart = cycleStartDate.ToString("dd MMM yyyy");
                ViewBag.CycleEnd = cycleEndDate.ToString("dd MMM yyyy");
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                return View(expenses);
            }
            return View(new List<Expense>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Expense expense)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            ModelState.Remove("Category");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                expense.UserId = currentUserId.Value;
                expense.CreatedTime = DateTime.Now;
                expense.ProcessTime = DateTime.Now;
                expense.IsActive = true;
                _context.Expenses.Add(expense);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = _context.Categories.Where(c => c.IsActive == true).ToList();
            return View(expense);
        }

        public IActionResult Delete(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            // Sadece giriş yapan kullanıcıya ait kaydı bul
            var expense = _context.Expenses.FirstOrDefault(e => e.Id == id && e.UserId == currentUserId.Value);
            if (expense == null)
            {
                return NotFound();
            }

            _context.Expenses.Remove(expense);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            // Sadece giriş yapan kullanıcıya ait kaydı getir
            var expense = _context.Expenses.FirstOrDefault(e => e.Id == id && e.UserId == currentUserId.Value);
            if (expense == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Expense model)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            ModelState.Remove("Category");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                var existingExpense = _context.Expenses.FirstOrDefault(e => e.Id == model.Id && e.UserId == currentUserId.Value);
                if (existingExpense == null)
                {
                    return NotFound();
                }

                existingExpense.CategoryId = model.CategoryId;
                existingExpense.Amount = model.Amount;
                existingExpense.Description = model.Description;
                existingExpense.Date = model.Date;
                existingExpense.ProcessTime = DateTime.Now;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(model);
        }

        [HttpGet]
        public IActionResult ExportToExcel(DateTime? startDate, DateTime? endDate)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            var query = _context.Expenses
                .Include(x => x.Category)
                .Where(x => x.UserId == currentUserId.Value && x.IsActive == true)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(x => x.Date >= startDate.Value && x.Date <= endDate.Value);
            }
            var expenseList = query.OrderByDescending(x => x.Date).ToList();
            if (expenseList.Count == 0)
            {
                TempData["ExcelWarning"] = "Seçilen tarih aralığında dışa aktarılacak herhangi bir finansal veri bulunamadı.";
                string referer = Request.Headers["Referer"].ToString();
                if (string.IsNullOrEmpty(referer))
                {
                    return RedirectToAction("Index", "User");
                }
                return Redirect(referer);
            }
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Finansal Rapor");
                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.FromArgb(78, 115, 223);
                headerRow.Style.Font.FontColor = XLColor.White;
                worksheet.Cell(1, 1).Value = "Tarih";
                worksheet.Cell(1, 2).Value = "Kategori";
                worksheet.Cell(1, 3).Value = "Açıklama";
                worksheet.Cell(1, 4).Value = "Tutar (₺)";
                worksheet.Cell(1, 5).Value = "Tür";
                int row = 2;
                foreach (var item in expenseList)
                {
                    worksheet.Cell(row, 1).Value = item.Date.ToString("dd.MM.yyyy");
                    worksheet.Cell(row, 2).Value = item.Category != null ? item.Category.Name : "-";
                    worksheet.Cell(row, 3).Value = item.Description ?? "";
                    worksheet.Cell(row, 4).Value = item.Amount;
                    worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";

                    bool isIncome = item.Category != null && item.Category.IsIncome;
                    worksheet.Cell(row, 5).Value = isIncome ? "Gelir" : "Gider";
                    worksheet.Cell(row, 5).Style.Font.FontColor = isIncome ? XLColor.SeaGreen : XLColor.IndianRed;
                    row++;
                }
                worksheet.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string fileName = $"Finansal_Rapor_{DateTime.Now: dd-MM-yyyy}.xlsx";
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
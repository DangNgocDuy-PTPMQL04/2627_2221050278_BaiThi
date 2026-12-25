using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThi.Data;

namespace QuanLyKetQuaThi.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public IActionResult Error() => View();

    public async Task<IActionResult> Index()
    {
        var query = db.ExamResults.AsNoTracking();
        ViewBag.Total = await query.CountAsync();
        ViewBag.Passed = await query.CountAsync(x => x.Result == "Đạt");
        ViewBag.Failed = await query.CountAsync(x => x.Result == "Chưa đạt");
        ViewBag.PassRate = ViewBag.Total == 0 ? 0 :
            Math.Round((decimal)ViewBag.Passed * 100 / ViewBag.Total, 1);
        ViewBag.Average = await query.AnyAsync()
            ? await query.AverageAsync(x => x.TotalScore) : 0m;

        var recent = await query.OrderByDescending(x => x.ExamDate)
            .ThenByDescending(x => x.Id).Take(10).ToListAsync();
        return View(recent);
    }
}

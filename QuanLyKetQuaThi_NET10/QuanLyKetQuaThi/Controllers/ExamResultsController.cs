using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThi.Data;
using QuanLyKetQuaThi.Models;
using QuanLyKetQuaThi.Services;

namespace QuanLyKetQuaThi.Controllers;

public class ExamResultsController(
    ApplicationDbContext db,
    IGradingService grading) : Controller
{
    public async Task<IActionResult> Index(string? keyword, string? result)
    {
        var query = db.ExamResults.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(x => x.StudentCode.Contains(keyword) ||
                                     x.FullName.Contains(keyword) ||
                                     (x.ClassName != null && x.ClassName.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(result))
            query = query.Where(x => x.Result == result);

        ViewBag.Keyword = keyword;
        ViewBag.ResultFilter = result;
        return View(await query.OrderByDescending(x => x.ExamDate)
            .ThenByDescending(x => x.Id).ToListAsync());
    }

    public IActionResult Create() => View(new ExamResult { ExamDate = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamResult model)
    {
        if (!ModelState.IsValid) return View(model);

        var calculated = grading.Calculate(model.TheoryScore, model.PracticeScore);
        model.TotalScore = calculated.TotalScore;
        model.Result = calculated.Result;
        db.ExamResults.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.ExamResults.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.ExamResults.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExamResult model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var item = await db.ExamResults.FindAsync(id);
        if (item == null) return NotFound();

        item.StudentCode = model.StudentCode;
        item.FullName = model.FullName;
        item.ClassName = model.ClassName;
        item.ExamDate = model.ExamDate;
        item.TheoryScore = model.TheoryScore;
        item.PracticeScore = model.PracticeScore;

        var calculated = grading.Calculate(item.TheoryScore, item.PracticeScore);
        item.TotalScore = calculated.TotalScore;
        item.Result = calculated.Result;

        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.ExamResults.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.ExamResults.FindAsync(id);
        if (item == null) return NotFound();
        db.ExamResults.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Import() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Vui lòng chọn file Excel.");
            return View();
        }

        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("", "Chỉ hỗ trợ file .xlsx.");
            return View();
        }

        var imported = 0;
        var errors = new List<string>();

        try
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheets.First();
            var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;

            for (var row = 2; row <= lastRow; row++)
            {
                try
                {
                    var code = sheet.Cell(row, 1).GetString().Trim();
                    var name = sheet.Cell(row, 2).GetString().Trim();
                    var className = sheet.Cell(row, 3).GetString().Trim();
                    if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name))
                        continue;
                    if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
                        throw new Exception("Thiếu mã sinh viên hoặc họ tên.");

                    var dateCell = sheet.Cell(row, 4);
                    var examDate = dateCell.TryGetValue<DateTime>(out var parsedDate)
                        ? parsedDate : DateTime.Today;
                    var theory = sheet.Cell(row, 5).GetValue<decimal>();
                    var practice = sheet.Cell(row, 6).GetValue<decimal>();

                    if (theory < 0 || theory > 10 || practice < 0 || practice > 10)
                        throw new Exception("Điểm phải nằm trong khoảng 0–10.");

                    var calc = grading.Calculate(theory, practice);
                    db.ExamResults.Add(new ExamResult
                    {
                        StudentCode = code,
                        FullName = name,
                        ClassName = string.IsNullOrWhiteSpace(className) ? null : className,
                        ExamDate = examDate,
                        TheoryScore = theory,
                        PracticeScore = practice,
                        TotalScore = calc.TotalScore,
                        Result = calc.Result
                    });
                    imported++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Dòng {row}: {ex.Message}");
                }
            }

            if (imported > 0) await db.SaveChangesAsync();
            ViewBag.Imported = imported;
            ViewBag.Errors = errors;
            return View("ImportResult");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không đọc được file Excel: " + ex.Message);
            return View();
        }
    }

    public async Task<IActionResult> Export()
    {
        var rows = await db.ExamResults.AsNoTracking()
            .OrderBy(x => x.StudentCode).ThenByDescending(x => x.ExamDate).ToListAsync();

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("KetQuaThi");
        var headers = new[] { "Mã sinh viên", "Họ và tên", "Lớp", "Ngày thi",
            "Điểm lý thuyết", "Điểm thực hành", "Điểm tổng", "Kết quả" };

        for (var col = 0; col < headers.Length; col++)
        {
            sheet.Cell(1, col + 1).Value = headers[col];
            sheet.Cell(1, col + 1).Style.Font.Bold = true;
        }

        for (var i = 0; i < rows.Count; i++)
        {
            var r = i + 2;
            sheet.Cell(r, 1).Value = rows[i].StudentCode;
            sheet.Cell(r, 2).Value = rows[i].FullName;
            sheet.Cell(r, 3).Value = rows[i].ClassName;
            sheet.Cell(r, 4).Value = rows[i].ExamDate;
            sheet.Cell(r, 4).Style.DateFormat.Format = "dd/MM/yyyy";
            sheet.Cell(r, 5).Value = rows[i].TheoryScore;
            sheet.Cell(r, 6).Value = rows[i].PracticeScore;
            sheet.Cell(r, 7).Value = rows[i].TotalScore;
            sheet.Cell(r, 8).Value = rows[i].Result;
        }

        sheet.Columns().AdjustToContents();
        using var output = new MemoryStream();
        workbook.SaveAs(output);
        return File(output.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"KetQuaThi_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    public IActionResult DownloadTemplate()
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("DuLieu");
        var headers = new[] { "Mã sinh viên", "Họ và tên", "Lớp", "Ngày thi",
            "Điểm lý thuyết", "Điểm thực hành" };
        for (var i = 0; i < headers.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = headers[i];
            sheet.Cell(1, i + 1).Style.Font.Bold = true;
        }
        sheet.Cell(2, 1).Value = "SV001";
        sheet.Cell(2, 2).Value = "Nguyễn Văn A";
        sheet.Cell(2, 3).Value = "CNTT Kxx";
        sheet.Cell(2, 4).Value = DateTime.Today;
        sheet.Cell(2, 4).Style.DateFormat.Format = "dd/MM/yyyy";
        sheet.Cell(2, 5).Value = 7;
        sheet.Cell(2, 6).Value = 8;
        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "Mau_Import_KetQuaThi.xlsx");
    }
}

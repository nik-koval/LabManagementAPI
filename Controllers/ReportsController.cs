using APIproject.Data;
using APIproject.DTOs;
using APIproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace APIproject.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reports = await _context.Reports.ToListAsync();

        return Ok(reports);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReportDto dto)
    {
        var labExists = await _context.LabWorks.AnyAsync(x => x.Id == dto.LabWorkId);

        if (!labExists)
        {
            return BadRequest("Лабораторная работа с таким Id не существует");
        }

        var report = new Report
        {
            LabWorkId = dto.LabWorkId,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reports.Add(report);

        await _context.SaveChangesAsync();

        return Ok(report);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateReportDto dto)
    {
        var report = await _context.Reports.FindAsync(id);

        if (report == null)
        {
            return NotFound("Отчёт не найден");
        }

        var labExists = await _context.LabWorks.AnyAsync(x => x.Id == dto.LabWorkId);

        if (!labExists)
        {
            return BadRequest("Лабораторная работа с таким Id не существует");
        }

        report.LabWorkId = dto.LabWorkId;
        report.Content = dto.Content;

        await _context.SaveChangesAsync();

        return Ok(report);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var report = await _context.Reports.FindAsync(id);

        if (report == null)
        {
            return NotFound("Отчёт не найден");
        }

        _context.Reports.Remove(report);

        await _context.SaveChangesAsync();

        return NoContent();
    }
    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(int id, PatchReportDto dto)
    {
        var report = await _context.Reports.FindAsync(id);

        if (report == null)
        {
            return NotFound("Отчёт не найден");
        }

        if (dto.LabWorkId != null)
        {
            var labExists = await _context.LabWorks.AnyAsync(x => x.Id == dto.LabWorkId);

            if (!labExists)
            {
                return BadRequest("Лабораторная работа с таким Id не существует");
            }

            report.LabWorkId = dto.LabWorkId.Value;
        }

        if (dto.Content != null)
        {
            report.Content = dto.Content;
        }

        await _context.SaveChangesAsync();

        return Ok(report);
    }
}
using APIproject.DTOs;
using APIproject.Data;
using APIproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using APIproject.Services;

namespace APIproject.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LabsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly LabService _labService;

    public LabsController(AppDbContext context, LabService labService)
    {
        _context = context;
        _labService = labService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var labs = await _labService.GetAllAsync();

        return Ok(labs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var lab = await _context.LabWorks.FindAsync(id);

        if (lab == null)
        {
            return NotFound("Лабораторная работа не найдена");
        }

        return Ok(lab);
    }

    [HttpPost]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> Create(CreateLabWorkDto dto)
    {
        var labWork = new LabWork
        {
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.LabWorks.Add(labWork);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = labWork.Id }, labWork);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> Update(int id, UpdateLabWorkDto dto)
    {
        var labWork = await _context.LabWorks.FindAsync(id);

        if (labWork == null)
        {
            return NotFound("Лабораторная работа не найдена");
        }

        labWork.Title = dto.Title;
        labWork.Description = dto.Description;

        await _context.SaveChangesAsync();

        return Ok(labWork);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var labWork = await _context.LabWorks.FindAsync(id);

        if (labWork == null)
        {
            return NotFound("Лабораторная работа не найдена");
        }

        _context.LabWorks.Remove(labWork);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> Patch(int id, PatchLabWorkDto dto)
    {
        var labWork = await _context.LabWorks.FindAsync(id);

        if (labWork == null)
        {
            return NotFound("Лабораторная работа не найдена");
        }

        if (dto.Title != null)
        {
            labWork.Title = dto.Title;
        }

        if (dto.Description != null)
        {
            labWork.Description = dto.Description;
        }

        await _context.SaveChangesAsync();

        return Ok(labWork);
    }
}
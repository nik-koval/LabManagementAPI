using APIproject.Data;
using APIproject.Models;
using Microsoft.EntityFrameworkCore;    

namespace APIproject.Services;

public class LabService
{
    private readonly AppDbContext _context;

    public LabService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LabWork>> GetAllAsync()
    {
        return await _context.LabWorks.ToListAsync();
    }
}

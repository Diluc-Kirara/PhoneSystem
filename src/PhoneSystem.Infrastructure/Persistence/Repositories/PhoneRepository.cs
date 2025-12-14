using Microsoft.EntityFrameworkCore;
using PhoneSystem.Application.Interfaces;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Infrastructure.Persistence.Repositories;

public class PhoneRepository : IPhoneRepository
{
    private readonly AppDbContext _context;

    public PhoneRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Phone>> GetAllAsync() => await _context.Phones.ToListAsync();
    public async Task<Phone> GetByIdAsync(int id) => await _context.Phones.FindAsync(id);
    public async Task AddAsync(Phone phone) { _context.Phones.Add(phone); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Phone phone) { _context.Phones.Update(phone); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var p = await _context.Phones.FindAsync(id); if (p != null) { _context.Phones.Remove(p); await _context.SaveChangesAsync(); } }
}



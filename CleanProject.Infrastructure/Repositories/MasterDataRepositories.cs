using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class CodeDistrictRepository : IDistrictRepository
{
    private readonly ApplicationDbContext _context;
    public CodeDistrictRepository(ApplicationDbContext context) { _context = context; }
    public async Task<District> AddAsync(District entity) { _context.Districts.Add(entity); await _context.SaveChangesAsync(); return entity; }
}

public class CodeDonorRepository : IDonorRepository
{
    private readonly ApplicationDbContext _context;
    public CodeDonorRepository(ApplicationDbContext context) { _context = context; }
    public async Task<Donor> AddAsync(Donor entity) { _context.Donors.Add(entity); await _context.SaveChangesAsync(); return entity; }
}

public class CodeAreaOfficeRepository : IAreaOfficeRepository
{
    private readonly ApplicationDbContext _context;
    public CodeAreaOfficeRepository(ApplicationDbContext context) { _context = context; }
    public async Task<AreaOffice> AddAsync(AreaOffice entity) { _context.AreaOffices.Add(entity); await _context.SaveChangesAsync(); return entity; }
    public async Task<AreaOffice?> GetByIdAsync(int id) { return await _context.AreaOffices.FindAsync(id); }
}

public class CodeLedgerGroupRepository : ILedgerGroupRepository
{
    private readonly ApplicationDbContext _context;
    public CodeLedgerGroupRepository(ApplicationDbContext context) { _context = context; }
    public async Task<LedgerGroup> AddAsync(LedgerGroup entity) { _context.LedgerGroups.Add(entity); await _context.SaveChangesAsync(); return entity; }
}

public class CodeLedgerSubGroupRepository : ILedgerSubGroupRepository
{
    private readonly ApplicationDbContext _context;
    public CodeLedgerSubGroupRepository(ApplicationDbContext context) { _context = context; }
    public async Task<LedgerSubGroup> AddAsync(LedgerSubGroup entity) { _context.LedgerSubGroups.Add(entity); await _context.SaveChangesAsync(); return entity; }
}

public class CodeLedgerRepository : ILedgerRepository
{
    private readonly ApplicationDbContext _context;
    public CodeLedgerRepository(ApplicationDbContext context) { _context = context; }
    public async Task<Ledger> AddAsync(Ledger entity) { _context.Ledgers.Add(entity); await _context.SaveChangesAsync(); return entity; }
    public async Task<IEnumerable<Ledger>> GetAllAsync() { return await _context.Ledgers.ToListAsync(); }
}

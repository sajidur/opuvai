using CleanProject.Domain.Entities;

namespace CleanProject.Domain.Interfaces;

public interface IDistrictRepository { Task<District> AddAsync(District entity); }
public interface IDonorRepository { Task<Donor> AddAsync(Donor entity); }

public interface IAreaOfficeRepository 
{ 
    Task<AreaOffice> AddAsync(AreaOffice entity); 
    Task<AreaOffice?> GetByIdAsync(int id);
}

public interface ILedgerGroupRepository { Task<LedgerGroup> AddAsync(LedgerGroup entity); }
public interface ILedgerSubGroupRepository { Task<LedgerSubGroup> AddAsync(LedgerSubGroup entity); }

public interface ILedgerRepository 
{ 
    Task<Ledger> AddAsync(Ledger entity); 
    Task<IEnumerable<Ledger>> GetAllAsync();
}

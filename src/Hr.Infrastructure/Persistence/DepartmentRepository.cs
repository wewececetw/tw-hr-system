using Hr.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hr.Infrastructure.Persistence;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly HrDbContext _db;

    public DepartmentRepository(HrDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Department department, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Departments
            .AnyAsync(x => x.Code == department.Code, cancellationToken);
        if (exists)
            throw new InvalidOperationException("部門代碼已存在。");

        _db.Departments.Add(department);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return _db.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    public Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}

using Hr.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hr.Infrastructure.Persistence;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly HrDbContext _db;

    public EmployeeRepository(HrDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Employees
            .AnyAsync(x => x.EmployeeNumber == employee.EmployeeNumber, cancellationToken);
        if (exists)
            throw new InvalidOperationException("員工編號已存在。");

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Employee?> GetByEmployeeNumberAsync(
        string employeeNumber,
        CancellationToken cancellationToken = default)
    {
        return _db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EmployeeNumber == employeeNumber, cancellationToken);
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _db.Employees.Update(employee);
        await _db.SaveChangesAsync(cancellationToken);
    }
}

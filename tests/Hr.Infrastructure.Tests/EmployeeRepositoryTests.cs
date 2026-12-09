using Hr.Domain;
using Hr.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hr.Infrastructure.Tests;

public class EmployeeRepositoryTests
{
    private static HrDbContext CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<HrDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new HrDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task Add_ThenGetByEmployeeNumber_ReturnsEmployee()
    {
        await using var db = CreateContext();
        var departments = new DepartmentRepository(db);
        var employees = new EmployeeRepository(db);
        var dept = Department.Create("ENG", "工程部");
        await departments.AddAsync(dept);

        var emp = Employee.Create("E001", "王小明", new DateOnly(2024, 1, 15), dept.Id, "工程師");
        await employees.AddAsync(emp);

        var found = await employees.GetByEmployeeNumberAsync("E001");
        Assert.NotNull(found);
        Assert.Equal(emp.Id, found.Id);
        Assert.Equal(dept.Id, found.DepartmentId);
        Assert.True(found.IsActive);
    }

    [Fact]
    public async Task Add_DuplicateEmployeeNumber_Throws()
    {
        await using var db = CreateContext();
        var departments = new DepartmentRepository(db);
        var employees = new EmployeeRepository(db);
        var dept = Department.Create("ENG", "工程部");
        await departments.AddAsync(dept);
        await employees.AddAsync(
            Employee.Create("E001", "王小明", new DateOnly(2024, 1, 15), dept.Id, "工程師"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            employees.AddAsync(
                Employee.Create("E001", "另一人", new DateOnly(2024, 2, 1), dept.Id, "工程師")));
    }

    [Fact]
    public async Task Update_AfterDeactivate_PersistsIsActiveFalse()
    {
        await using var db = CreateContext();
        var departments = new DepartmentRepository(db);
        var employees = new EmployeeRepository(db);
        var dept = Department.Create("ENG", "工程部");
        await departments.AddAsync(dept);
        var emp = Employee.Create("E001", "王小明", new DateOnly(2024, 1, 15), dept.Id, "工程師");
        await employees.AddAsync(emp);

        emp.Deactivate();
        await employees.UpdateAsync(emp);

        var found = await employees.GetByEmployeeNumberAsync("E001");
        Assert.NotNull(found);
        Assert.False(found.IsActive);
    }
}

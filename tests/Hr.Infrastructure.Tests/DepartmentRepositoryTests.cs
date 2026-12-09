using Hr.Domain;
using Hr.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hr.Infrastructure.Tests;

public class DepartmentRepositoryTests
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
    public async Task Add_ThenGetByCode_ReturnsSameDepartment()
    {
        await using var db = CreateContext();
        var repo = new DepartmentRepository(db);
        var dept = Department.Create("HR", "人資部");

        await repo.AddAsync(dept);

        var found = await repo.GetByCodeAsync("HR");
        Assert.NotNull(found);
        Assert.Equal(dept.Id, found.Id);
        Assert.Equal("人資部", found.Name);
    }

    [Fact]
    public async Task Add_DuplicateCode_Throws()
    {
        await using var db = CreateContext();
        var repo = new DepartmentRepository(db);
        await repo.AddAsync(Department.Create("HR", "人資部"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repo.AddAsync(Department.Create("HR", "另一個人資")));
    }
}

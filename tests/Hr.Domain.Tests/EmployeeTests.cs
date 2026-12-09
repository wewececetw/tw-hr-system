using Hr.Domain;

namespace Hr.Domain.Tests;

public class EmployeeTests
{
    private static readonly Guid DeptId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    [Fact]
    public void Create_WithRequiredFields_IsActiveByDefault()
    {
        var hireDate = new DateOnly(2024, 1, 15);

        var emp = Employee.Create(
            employeeNumber: "E001",
            name: "王小明",
            hireDate: hireDate,
            departmentId: DeptId,
            title: "工程師");

        Assert.False(emp.Id == Guid.Empty);
        Assert.Equal("E001", emp.EmployeeNumber);
        Assert.Equal("王小明", emp.Name);
        Assert.Equal(hireDate, emp.HireDate);
        Assert.Equal(DeptId, emp.DepartmentId);
        Assert.Equal("工程師", emp.Title);
        Assert.True(emp.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutEmployeeNumber_Throws(string? number)
    {
        Assert.Throws<ArgumentException>(() =>
            Employee.Create(number!, "王小明", new DateOnly(2024, 1, 1), DeptId, "工程師"));
    }

    [Fact]
    public void Create_WithEmptyDepartmentId_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Employee.Create("E001", "王小明", new DateOnly(2024, 1, 1), Guid.Empty, "工程師"));
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var emp = Employee.Create("E001", "王小明", new DateOnly(2024, 1, 1), DeptId, "工程師");

        emp.Deactivate();

        Assert.False(emp.IsActive);
    }
}

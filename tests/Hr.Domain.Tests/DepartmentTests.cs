using Hr.Domain;

namespace Hr.Domain.Tests;

public class DepartmentTests
{
    [Fact]
    public void Create_WithCodeAndName_Succeeds()
    {
        var dept = Department.Create("HR", "人資部");

        Assert.False(dept.Id == Guid.Empty);
        Assert.Equal("HR", dept.Code);
        Assert.Equal("人資部", dept.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutCode_Throws(string? code)
    {
        Assert.Throws<ArgumentException>(() => Department.Create(code!, "人資部"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutName_Throws(string? name)
    {
        Assert.Throws<ArgumentException>(() => Department.Create("HR", name!));
    }
}

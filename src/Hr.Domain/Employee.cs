namespace Hr.Domain;

public sealed class Employee
{
    public Guid Id { get; private set; }
    public string EmployeeNumber { get; private set; } = "";
    public string Name { get; private set; } = "";
    public DateOnly HireDate { get; private set; }
    public Guid DepartmentId { get; private set; }
    public string Title { get; private set; } = "";
    public bool IsActive { get; private set; }

    // EF Core 讀回資料時用
    private Employee()
    {
    }

    private Employee(
        Guid id,
        string employeeNumber,
        string name,
        DateOnly hireDate,
        Guid departmentId,
        string title)
    {
        Id = id;
        EmployeeNumber = employeeNumber;
        Name = name;
        HireDate = hireDate;
        DepartmentId = departmentId;
        Title = title;
        IsActive = true;
    }

    public static Employee Create(
        string employeeNumber,
        string name,
        DateOnly hireDate,
        Guid departmentId,
        string title)
    {
        if (string.IsNullOrWhiteSpace(employeeNumber))
            throw new ArgumentException("員工編號不可空白。", nameof(employeeNumber));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("姓名不可空白。", nameof(name));
        if (departmentId == Guid.Empty)
            throw new ArgumentException("部門不可空白。", nameof(departmentId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("職稱不可空白。", nameof(title));

        return new Employee(
            Guid.NewGuid(),
            employeeNumber.Trim(),
            name.Trim(),
            hireDate,
            departmentId,
            title.Trim());
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}

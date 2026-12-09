namespace Hr.Domain;

public sealed class Department
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";

    // EF Core 讀回資料時用
    private Department()
    {
    }

    private Department(Guid id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
    }

    public static Department Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("部門代碼不可空白。", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("部門名稱不可空白。", nameof(name));

        return new Department(Guid.NewGuid(), code.Trim(), name.Trim());
    }
}

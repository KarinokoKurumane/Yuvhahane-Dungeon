public readonly struct ToDisplayValues
{
    public readonly string Name;
    public readonly string Description;

    public ToDisplayValues(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public bool IsEmptyOrNull()
    {
        return string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Description);
    }
}

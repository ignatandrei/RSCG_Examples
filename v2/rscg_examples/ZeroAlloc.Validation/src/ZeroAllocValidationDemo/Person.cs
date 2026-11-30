using ZeroAlloc.Validation;

[Validate]
public class Person
{
    [NotEmpty, MaxLength(50)]
    public string FirstName { get; set; } = "";

    [NotEmpty, MaxLength(50)]
    public string LastName { get; set; } = "";
}

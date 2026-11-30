using GenericDto.Core.Attributes;

namespace GenericDtoDemo;

[GenericDto]
public class Person
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
}

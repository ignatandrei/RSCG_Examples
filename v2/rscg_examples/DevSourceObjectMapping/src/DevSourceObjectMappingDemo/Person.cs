using DevSource.ObjectMapping;

namespace DevSourceObjectMappingDemo;

public class Person : IMapTo<PersonDto>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

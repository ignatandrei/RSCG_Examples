using DotNetBrightener.Mapper;

namespace MapperDemo;

[MappingTarget<Person>(nameof(Person.Password))]
public partial class PersonDto
{
    public string FullName => $"{FirstName} {LastName}";
}

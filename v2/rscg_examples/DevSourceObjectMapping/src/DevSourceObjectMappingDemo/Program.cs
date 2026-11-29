using DevSourceObjectMappingDemo;

var person = new Person
{
    FirstName = "Ignat",
    LastName = "Andrei"
};

PersonDto dto = person.ToPersonDto();
Console.WriteLine($"{dto.FirstName} {dto.LastName}");

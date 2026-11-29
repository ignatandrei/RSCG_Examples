using MapperDemo;

var person = new Person
{
    Id = 42,
    FirstName = "Andrei",
    LastName = "Ignat",
    Password = "secret"
};

var dto = new PersonDto(person);
Console.WriteLine($"{dto.Id}: {dto.FullName}");

var projected = new[] { person }
    .AsQueryable()
    .Select(PersonDto.Projection)
    .Single();
Console.WriteLine($"Projected: {projected.FullName}");

using SynthetixDemo;

var person = new Person
{
    Id = 42,
    Name = "Ignat Andrei",
    Email = "ignatandrei@yahoo.com",
    Address = new Address
    {
        City = "Bucarest",
        Country = "Romania"
    }
};

var mapper = new PersonMapper();
PersonDto dto = mapper.ToDto(person);

Console.WriteLine($"Id: {dto.Id}");
Console.WriteLine($"Name: {dto.Name}");
Console.WriteLine($"Email: {dto.Email}");
Console.WriteLine($"City: {dto.AddressCity}");
Console.WriteLine($"Country: {dto.AddressCountry}");

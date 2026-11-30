using GenericDtoDemo;
using GenericDtoDemo.Dto;

var person = new Person { FirstName = "Andrei", LastName = "Ignat" };
PersonDto dto = person.ToDto();
Console.WriteLine($"DTO: {dto.FirstName} {dto.LastName}");

Person restored = dto.ToEntity();
Console.WriteLine($"Person: {restored.FirstName} {restored.LastName}");

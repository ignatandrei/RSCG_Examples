var validator = new PersonValidator();

var person = new Person { FirstName = "Ignat", LastName = "Andrei" };
var result = validator.Validate(person);
Console.WriteLine($"{person.FirstName} {person.LastName} is valid: {result.IsValid}");

var invalidPerson = new Person { FirstName = "", LastName = "" };
var invalidResult = validator.Validate(invalidPerson);
Console.WriteLine($"Empty names are valid: {invalidResult.IsValid}");
foreach (ref readonly var failure in invalidResult.Failures)
{
    Console.WriteLine($"{failure.PropertyName}: {failure.ErrorMessage}");
}

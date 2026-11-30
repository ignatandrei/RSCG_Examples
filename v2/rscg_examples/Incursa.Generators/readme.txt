# Incursa.Generators

Incursa.Generators generates strongly typed domain models from JSON and XML definition files. This example defines a `Person` DTO in `Person.dto.json` with required `FirstName` and `LastName` properties.

The generated `Person.Create` factory validates the new record before returning it. The demo creates a person and prints the full name. DTO/entity definitions use FluentValidation, so the project references that package directly.

See the [Incursa.Generators repository](https://github.com/incursa/generators) for the full documentation and supported definition formats.

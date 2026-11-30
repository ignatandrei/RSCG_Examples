using Splice;

namespace SpliceDemo;

public static partial class PersonInterceptors
{
    [Interceptor(typeof(Person), nameof(Person.FullName))]
    public static partial string InterceptFullName(this Person person)
    {
        return $"Intercepted: {person.FirstName} {person.LastName}";
    }
}

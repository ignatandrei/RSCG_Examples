using Synthetix;

namespace SynthetixDemo;

[Mapper]
public partial class PersonMapper
{
    public partial PersonDto ToDto(Person person);
}

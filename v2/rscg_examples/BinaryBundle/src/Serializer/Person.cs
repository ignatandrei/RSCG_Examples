using BinaryBundle;

namespace BinaryBundleDemo;

[BinaryBundle]
public partial class Person
{
    public int Age { get; set; }
    public string Name { get; set; } = string.Empty;
}

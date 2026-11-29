using BinaryBundle;
using BinaryBundleDemo;

var original = new Person
{
    Age = 55,
    Name = "Andrei Ignat"
};

var buffer = new byte[256];
var writer = new BundleDefaultWriter(buffer);
original.Serialize(writer);

var copy = new Person();
var reader = new BundleDefaultReader(buffer);
copy.Deserialize(reader);

Console.WriteLine($"Name: {copy.Name}, age: {copy.Age}");

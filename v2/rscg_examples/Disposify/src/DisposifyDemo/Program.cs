using Disposify;

var publisher = new Publisher();

Console.WriteLine("Before subscription:");
publisher.Raise("no listener");

using (publisher.Disposify().Changed(value =>
       Console.WriteLine($"Received: {value}")))
{
    Console.WriteLine("Inside subscription:");
    publisher.Raise("while subscribed");
}

Console.WriteLine("After disposal:");
publisher.Raise("no listener");

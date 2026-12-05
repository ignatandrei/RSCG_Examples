using SbeDemo.V0;

var trade = new TradeData
{
    TradeId = 42,
    Price = 100_00,
    Quantity = 25
};

byte[] buffer = new byte[TradeData.MESSAGE_SIZE];

if (trade.TryEncode(buffer, out int bytesWritten))
{
    Console.WriteLine($"Encoded {bytesWritten} bytes");
}

if (TradeData.TryParse(buffer, out var reader))
{
    Console.WriteLine(
        $"Trade {reader.Data.TradeId.Value}: {reader.Data.Quantity.Value} @ {reader.Data.Price.Value}");
}

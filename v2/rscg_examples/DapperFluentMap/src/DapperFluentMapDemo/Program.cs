using Dapper.FluentMap;
using Microsoft.Data.Sqlite;

FluentMapper.Initialize(config => config.AddGeneratedMappings());
FluentMapper.Validate();

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

var customer = connection.QueryMappedSingle<Customer>(
    "SELECT 42 AS customer_id, 'Ada Lovelace' AS customer_name;");

Console.WriteLine($"{customer.Id}: {customer.Name}");

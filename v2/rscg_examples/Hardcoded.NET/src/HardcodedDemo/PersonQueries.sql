-- @hardcoded
-- @namespace HardcodedDemo
-- @class PersonQueries
-- @query GetPersonById
-- Retrieves a person by identifier
SELECT Id, Name
FROM Person
WHERE Id = @Id

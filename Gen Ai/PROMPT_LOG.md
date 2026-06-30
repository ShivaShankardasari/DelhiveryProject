# Prompt Engineering Log

## Objective

Generate a SQL Server query to find all shipments that have been **In Transit for more than 3 days**.

## Iteration 1

### Prompt

Write a SQL query to find all shipments that have been In Transit for more than 3 days.

### AI Output

sql
SELECT *
FROM Shipment
WHERE Status = 'In Transit'
AND BookedAt < DATEADD(DAY, -3, GETDATE());

### prompt
Write a SQL Server query that returns AWBNumber, SenderName, ReceiverName, Origin, Destination, BookedAt, and Status for shipments whose status is 'In Transit' for more than 3 days. Order the results by BookedAt in ascending order.

### AI Output

SELECT
    AWBNumber,
    SenderName,
    ReceiverName,
    Origin,
    Destination,
    BookedAt,
    Status
FROM Shipment
WHERE Status = 'In Transit'
AND BookedAt <= DATEADD(DAY, -3, GETDATE())
ORDER BY BookedAt ASC;

## Comparison

The first prompt generated a basic SQL query that returned all columns using `SELECT *`.

The second prompt was more specific by requesting only the required columns and ordering the results by the booking date. Because the prompt included more detailed requirements, the generated SQL query was cleaner, more efficient, and better suited for reporting.

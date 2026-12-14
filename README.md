# Sydney Hotel Reservation System

A C# console program that calculates hotel charges for a number of customers.

## How it works

1. Enter how many customers to book.
2. For each customer, enter their name, the number of nights (1 to 20) and whether they want room service (yes/no).
3. The program prints each customer's total, a summary table of all customers, and who spent the most and the least.

## Pricing

| Nights  | Price per night |
|---------|-----------------|
| 1 - 3   | $100.00         |
| 4 - 10  | $80.50          |
| 11 - 20 | $75.30          |

Room service adds 10% to the total.

## How to run

Open the folder in Visual Studio 2022 and press **F5**, or run `dotnet run --project SydneyHotel`.

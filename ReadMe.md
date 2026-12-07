# Coding Exercise
> This repository holds coding exercises for candidates going through the hiring process.

You should have been assigned one of the coding exercises in this list.  More details can be found in the specific md file for that assignment.

Instructions: Fork this repository, do the assigned work, and submit a pull request for review.

[Investment Performance Web API](InvestmentPerformanceWebAPI.md#investment-performance-web-api)

[Online Ordering SQL](OnlineOrderingSQL.md#online-ordering)

# License

```
Copyright 2021 Nuix

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

   http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
```

# Investment Performance Web API – Solution

## Overview

This project provides a REST API to retrieve current investments for a user and calculate the performance of individual investments.

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger
- xUnit

## Prerequisites

- .NET 10 SDK
- Git

No separate database installation is required.

## How to Run

Clone the repository and navigate to the project root.

Run the following commands:

```bash
dotnet restore
dotnet build
dotnet run --project InvestmentPerformance.Api --no-launch-profile -- --urls http://localhost:5000
```

Open Swagger in your browser:

http://localhost:5000/swagger

The SQLite database and sample investment records are created automatically when the application starts.

## API Endpoints

### Get Current Investments

GET /api/users/1/investments

Returns the investment ID and name for each current investment belonging to the user.

### Get Investment Details

GET /api/users/1/investments/101

Returns the number of shares, cost basis per share, current value, current price, holding term and total gain or loss.

## Sample Data

- User 1: Apple Stock, Microsoft Stock and Government Bond.
- User 2: Index Mutual Fund.
- User 3: No current investments.

## Financial Calculations

- Current Value = Number of Shares × Current Price
- Original Cost = Number of Shares × Cost Basis Per Share
- Total Gain/Loss = Current Value − Original Cost
- Short-Term = Holding period of one calendar year or less.
- Long-Term = Holding period greater than one calendar year.

## Running Tests

```bash
dotnet test
```

The unit tests cover profit, loss, current value, fractional shares, holding-period boundaries and invalid investment data.

## Error Handling and Logging

The application includes centralized exception handling, structured logging, input validation and appropriate HTTP status codes.

## Assumptions and Scope

- SQLite was selected to simplify local setup and execution.
- Each investment represents a single purchase lot.
- Current prices are fictional sample values.
- All monetary values are assumed to use the same currency.
- Only investments with positive share quantities are considered current investments.
- Holding periods are calculated using UTC calendar dates.
- Authentication and authorization are expected to be integrated with the parent application before production deployment.
- Live market prices, trading transactions, taxes and dividends are outside the scope of this exercise.
- Automatic database creation is used for the assessment. A production implementation would use database migrations.

## Project Structure

- Models: Database entities.
- Data: Entity Framework database configuration.
- DTOs: API response models.
- Services: Investment calculation logic.
- Controllers: REST API endpoints.
- Tests: Automated unit tests.
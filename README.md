# CS Assignment

This project is a .NET application that extracts wind energy data from a specified HTML report, processes the data, and saves it to a CSV file. The application uses the `HtmlAgilityPack` library to parse HTML and extract relevant information.

## Features

- Extracts the "Last Update" timestamp from the HTML report.
- Finds the "WIND" section in the HTML and processes its table data.
- Cleans and formats the data, including asset names and generation values.
- Saves the processed data to a CSV file with the following columns:
  - `LastUpdate`
  - `Asset`
  - `AssetID`
  - `TotalNetGeneration`

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet) or later
- Internet connection to fetch the HTML report
- Git (optional, for version control)

## Dependencies

This project uses the following NuGet package:
- [HtmlAgilityPack](https://www.nuget.org/packages/HtmlAgilityPack) (v1.12.4)

## Installation

1. Clone the repository:
   ```bash
   git clone git@github.com:Sundar3122001/cs_Assignment.git
   cd cs_Assignment
Restore dependencies:
    dotnet restore
Build the project:
    dotnet build
Run the application:
    dotnet run


How It Works
Fetch HTML Report:

The application fetches the HTML report from the specified URL using HttpClient.
Extract "Last Update":

The ExtractLastUpdate method extracts the "Last Update" timestamp from the HTML.
Find WIND Section:

The FindWindSection method locates the <table> containing the "WIND" data.
Process Data:

The ExtractWindData method processes the rows in the table, extracting Asset, AssetID, and TotalNetGeneration.
Save to CSV:

The WriteToCsv method saves the processed data to a CSV file named WindData.csv.
Output Example
The output CSV file will look like this:

LastUpdate,Asset,AssetID,TotalNetGeneration
2025-10-20 14:30:00,WIND - Castle Rock Ridge 2,CRR2,145.2
2025-10-20 14:30:00,WIND – Summerview 1,IEW1,89.7
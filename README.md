# Mini Econ Lab

Mini Econ Lab is a C#/.NET console application that fetches
historical cryptocurrency price data from the CoinGecko public API.

The app compares two investing strategies:

1. Buy & Hold
2. Dollar-Cost Averaging (DCA)

The goal of this project was to practice C#, REST APIs, JSON parsing,
asynchronous programming, and basic financial simulation logic using
real-world data.

## Features

* Fetches historical cryptocurrency price data from CoinGecko
* Supports 3 tested crypto assets: Bitcoin, Ethereum, and Solana
* Converts timestamped API data into daily price points
* Simulates Buy & Hold investing
* Simulates Dollar-Cost Averaging investing
* Calculates total invested amount, final value, and percent return
* Handles API errors with basic exception handling

## Technologies Used

* C#
* .NET
* CoinGecko Public API
* REST APIs
* JSON parsing
* Async/Await
* Lists and Dictionaries

## How It Works

The user enters a cryptocurrency coin id, number of days, lump sum
investment amount, DCA amount, and DCA frequency.

The application calls CoinGecko's market chart endpoint and receives
historical price data. It then parses the JSON response and converts
timestamped data into a daily price series.

After cleaning the data, the program runs two strategies.

### Buy & Hold

Buy & Hold invests the full lump sum at the first available price and
holds until the final day.

### Dollar-Cost Averaging

Dollar-Cost Averaging invests a fixed amount every set number of days
and accumulates shares over time.

The app prints the total invested amount, final value, and return
percentage for both strategies.

## How to Run

Make sure the .NET SDK is installed.

```bash
dotnet --version
dotnet run
```

Then enter the requested inputs in the terminal, such as the coin id,
number of days, lump sum amount, DCA amount, and DCA frequency.

## Project Purpose

I built this project as a beginner-friendly but practical way to learn
C# through a real data-focused application.

It helped me practice API integration, asynchronous requests, JSON
processing, data cleaning, and writing simple investment simulation
logic.

This project is not intended to provide financial advice. It is a
historical backtesting tool for learning and comparison purposes.

## Future Improvements

* Add support for stock price data
* Add caching to reduce repeated API calls
* Reuse a shared HttpClient instance
* Add volatility and max drawdown calculations
* Export results to CSV
* Add charts or a simple user interface
# Mini Econ Lab

Mini Econ Lab is a C#/.NET console application that fetches
historical cryptocurrency price data from the CoinGecko public API.

The app compares two investing strategies:

1. Buy & Hold
2. Dollar-Cost Averaging (DCA)

The goal of this project was to practice C#, REST APIs, JSON parsing,
asynchronous programming, and basic financial simulation logic using
real-world data.

## Features

* Fetches historical cryptocurrency price data from CoinGecko
* Supports 3 tested crypto assets: Bitcoin, Ethereum, and Solana
* Converts timestamped API data into daily price points
* Simulates Buy & Hold investing
* Simulates Dollar-Cost Averaging investing
* Calculates total invested amount, final value, and percent return
* Handles API errors with basic exception handling

## Technologies Used

* C#
* .NET
* CoinGecko Public API
* REST APIs
* JSON parsing
* Async/Await
* Lists and Dictionaries

## How It Works

The user enters a cryptocurrency coin id, number of days, lump sum
investment amount, DCA amount, and DCA frequency.

The application calls CoinGecko's market chart endpoint and receives
historical price data. It then parses the JSON response and converts
timestamped data into a daily price series.

After cleaning the data, the program runs two strategies.

### Buy & Hold

Buy & Hold invests the full lump sum at the first available price and
holds until the final day.

### Dollar-Cost Averaging

Dollar-Cost Averaging invests a fixed amount every set number of days
and accumulates shares over time.

The app prints the total invested amount, final value, and return
percentage for both strategies.

## How to Run

Make sure the .NET SDK is installed.

```bash
dotnet --version
dotnet run
```

Then enter the requested inputs in the terminal, such as the coin id,
number of days, lump sum amount, DCA amount, and DCA frequency.

## Project Purpose

I built this project as a beginner-friendly but practical way to learn
C# through a real data-focused application.

It helped me practice API integration, asynchronous requests, JSON
processing, data cleaning, and writing simple investment simulation
logic.

This project is not intended to provide financial advice. It is a
historical backtesting tool for learning and comparison purposes.

## Future Improvements

* Add support for stock price data
* Add caching to reduce repeated API calls
* Reuse a shared HttpClient instance
* Add volatility and max drawdown calculations
* Add charts or a simple user interface

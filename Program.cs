using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class PricePoint
{
    public DateTime Date { get; set; }
    public decimal Close { get; set; }
    public PricePoint(DateTime date, decimal close)
    {
        Date = date;
        Close = close;
    }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Mini Econ Lab (Crypto - CoinGecko)");
        Console.WriteLine("----------------------------------");

        Console.Write("Coin id (bitcoin / ethereum / solana): ");
        string coinId = Console.ReadLine();
        if (coinId == null || coinId.Trim().Length == 0)
        {
            coinId = "bitcoin";
        }
        coinId = coinId.Trim().ToLowerInvariant();

        Console.Write("Days of data (e.g., 30 or 90): ");
        int days = ReadInt(30);

        Console.Write("Lump sum investment (e.g., 1000): ");
        decimal lumpSum = ReadDecimal(1000m);

        Console.Write("DCA amount each time (e.g., 100): ");
        decimal dcaAmount = ReadDecimal(100m);

        Console.Write("DCA frequency in days (e.g., 7): ");
        int dcaEveryDays = ReadInt(7);

        Console.WriteLine();
        Console.WriteLine("Fetching real prices from CoinGecko...");

        List<PricePoint> prices;
        try
        {
            prices = await FetchCoinGeckoPrices(coinId, days);
        }
        catch (Exception ex)
        {
            Console.WriteLine("API fetch failed: " + ex.Message);
            return;
        }

        if (prices.Count < 2)
        {
            Console.WriteLine("Not enough price points returned.");
            return;
        }

        Console.WriteLine("Got " + prices.Count + " daily prices.");
        Console.WriteLine("Start: " + prices[0].Date.ToString("yyyy-MM-dd") + "  $" + prices[0].Close.ToString("F2"));
        Console.WriteLine("End:   " + prices[prices.Count - 1].Date.ToString("yyyy-MM-dd") + "  $" + prices[prices.Count - 1].Close.ToString("F2"));

        decimal buyHoldFinalValue = RunBuyAndHold(prices, lumpSum);

        decimal dcaTotalInvested;
        decimal dcaFinalValue = RunDca(prices, dcaAmount, dcaEveryDays, out dcaTotalInvested);

        PrintResults("Buy & Hold", lumpSum, buyHoldFinalValue);
        PrintResults("DCA", dcaTotalInvested, dcaFinalValue);
    }

    static async Task<List<PricePoint>> FetchCoinGeckoPrices(string coinId, int days)
    {
        string url =
            "https://api.coingecko.com/api/v3/coins/" +
            coinId +
            "/market_chart?vs_currency=usd&days=" +
            days.ToString();

        HttpClient http = new HttpClient();

        // REQUIRED by CoinGecko now (to identify the app)
        http.DefaultRequestHeaders.UserAgent.ParseAdd("MiniEconLab/1.0 CSharpConsoleApp");

        HttpResponseMessage response = await http.GetAsync(url);
        string json = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode == false)
        {
            throw new Exception("HTTP " + ((int)response.StatusCode).ToString() + ": " + json);
        }


        JsonDocument doc = JsonDocument.Parse(json);

        JsonElement pricesArray = doc.RootElement.GetProperty("prices");

        // collect one entry per day
        Dictionary<DateTime, decimal> daily = new Dictionary<DateTime, decimal>();

        foreach (JsonElement item in pricesArray.EnumerateArray())
        {
            long timestampMs = item[0].GetInt64();
            decimal price = item[1].GetDecimal();

            DateTime day = DateTimeOffset.FromUnixTimeMilliseconds(timestampMs).UtcDateTime.Date;

            // Keep the last price seen for each day
            if (daily.ContainsKey(day))
            {
                daily[day] = price;
            }
            else
            {
                daily.Add(day, price);
            }
        }

        // convert dictionary to list 
        List<DateTime> dates = new List<DateTime>(daily.Keys);
        dates.Sort();

        List<PricePoint> result = new List<PricePoint>();
        foreach (DateTime d in dates)
        {
            result.Add(new PricePoint(d, daily[d]));
        }

        return result;
    }

    static decimal RunBuyAndHold(List<PricePoint> prices, decimal invested)
    {
        decimal firstPrice = prices[0].Close;
        decimal lastPrice = prices[prices.Count - 1].Close;

        decimal sharesBought = invested / firstPrice;
        decimal finalValue = sharesBought * lastPrice;

        return finalValue;
    }

    static decimal RunDca(List<PricePoint> prices, decimal amount, int everyDays, out decimal totalInvested)
    {
        decimal shares = 0m;
        totalInvested = 0m;

        int i = 0;
        while (i < prices.Count)
        {
            bool shouldInvestToday = false;

            if (i % everyDays == 0)
            {
                shouldInvestToday = true;
            }

            if (shouldInvestToday)
            {
                decimal priceToday = prices[i].Close;

                decimal sharesThisTime = amount / priceToday;
                shares = shares + sharesThisTime;

                totalInvested = totalInvested + amount;
            }

            i++;
        }

        decimal lastPrice = prices[prices.Count - 1].Close;
        decimal finalValue = shares * lastPrice;

        return finalValue;
    }

    static void PrintResults(string name, decimal invested, decimal finalValue)
    {
        Console.WriteLine();
        Console.WriteLine(name);

        Console.WriteLine("  Invested: " + invested.ToString("C"));
        Console.WriteLine("  Final:    " + finalValue.ToString("C"));

        decimal returnPct;

        if (invested == 0m)
        {
            returnPct = 0m;
        }
        else
        {
            returnPct = (finalValue - invested) / invested * 100m;
        }

        Console.WriteLine("  Return:   " + returnPct.ToString("F2") + "%");
    }

    static int ReadInt(int fallback)
    {
        string s = Console.ReadLine();
        int value;

        if (s == null)
        {
            return fallback;
        }

        s = s.Trim();
        if (int.TryParse(s, out value))
        {
            return value;
        }

        return fallback;
    }

    static decimal ReadDecimal(decimal fallback)
    {
        string s = Console.ReadLine();
        decimal value;

        if (s == null)
        {
            return fallback;
        }

        s = s.Trim();
        if (decimal.TryParse(s, out value))
        {
            return value;
        }

        return fallback;
    }
}


using System.Diagnostics;

namespace TradeLedgerV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Trade> trades = new List<Trade>
            {
                new Trade { TradeId = "TR001", Fund = "Apex", Amount = 15000, Status = "Pending" },
                new Trade { TradeId = "TR002", Fund = "Newton", Amount = 22000, Status = "Settled" },
                new Trade { TradeId = "TR003", Fund = "Apex", Amount = 8000, Status = "Settled" },
                new Trade { TradeId = "TR004", Fund = "HSBC", Amount = 45000, Status = "Pending" },
                new Trade { TradeId = "TR005", Fund = "Apex", Amount = 12000, Status = "Pending" },
                new Trade { TradeId = "TR006", Fund = "Newton", Amount = 5000, Status = "Settled" }
            };

            var pending = trades
                .Where(t => t.Status == "Pending")
                .OrderByDescending(t => t.Amount)
                //.OrderByDescending(t => t.Status == "Pending")
                //.Select(t => t.TradeId)
                .ToList();

            foreach (var trade in pending)
            {
                Console.WriteLine($"{trade.TradeId} : {trade.Fund} - £{trade.Amount}");
            }

            var settledTotal = trades
                .Where(t => t.Status == "Settled")
                .Sum(t => t.Amount);
            Console.WriteLine($"Total Settled: £{settledTotal}");

            var settledAverage = trades
                .Average(t => t.Amount);
            Console.WriteLine($"AVerage: £{Math.Round(settledAverage, 2)}");

            var groupedTrades = trades
                .GroupBy(t => t.Fund);

            foreach (var group in groupedTrades)
            {
                Console.WriteLine($"{group.Key}: {group.Count()} total £{group.Sum(t => t.Amount)}");
            }

            Trade? firstLookup = trades
                .FirstOrDefault(t => t.TradeId == "TR999");
            if (firstLookup == null)
            {
                Console.WriteLine("TR999 not found.");
            }
            else
            {
                Console.WriteLine($"{firstLookup.TradeId}: {firstLookup.Fund}");
            }

            Trade? tr003 = trades
                .FirstOrDefault(t => t.TradeId == "TR003");
            if (tr003 == null)
            {
                Console.WriteLine("TR003 not found.");
            }
            else
            {
                Console.WriteLine($"Found: {tr003.TradeId}: {tr003.Fund} - £{tr003.Amount}");
            }

                var anyPending = trades
                    .Any(t => t.Amount > 40000 && t.Status == "Pending");
            Console.WriteLine(anyPending ? "There are pending trades" : "No pending trades");


            var allPositive = trades
                .All(t => t.Amount > 0);
            Console.WriteLine($"All positive: {allPositive}");


            var apexFunds = trades
                .Where(t => t.Fund == "Apex");

            trades.Add(new Trade { TradeId = "TR007", Fund = "Apex", Amount = 5000000, Status = "Settled" });

            Console.WriteLine("Apex trades (query was built BEFORE TR007 was added");
            foreach (var trade in apexFunds)
            {
                Console.WriteLine($"{trade.TradeId}: {trade.Fund} - £{trade.Amount}");
            }
            Console.WriteLine("TR007 appears above even though it was added after the query was written - that's deferred execution");
        }
    }
}


public class Trade
{
    public string TradeId { get; set; }
    public string Fund { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; }
}


namespace Bank_project.Application.Services
{
    public static class CurrencyConverter
    {
        private static readonly Dictionary<string, decimal> RatesPerUsd = new()
        {
            ["USD"] = 1m,
            ["EUR"] = 0.90m,
            ["GEL"] = 2.70m
        };

        public static bool IsSupported(string currency) => RatesPerUsd.ContainsKey(currency);

        public static decimal GetRate(string from, string to)
        {
            return Math.Round(RatesPerUsd[to] / RatesPerUsd[from], 6);
        }

        public static decimal Convert(decimal amount, decimal rate)
        {
            return Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
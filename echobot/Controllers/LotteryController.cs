using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;

namespace echobot.Controllers
{
    public class LotteryController : Controller
    {
        public IActionResult Index()
        {
            var drawResults = new List<DrawResult>
        {
            new DrawResult(new DateTime(2025, 07, 14), 3, 7, 2),
            new DrawResult(new DateTime(2025, 07, 14), 6, 1, 4),

            new DrawResult(new DateTime(2025, 07, 15), 2, 5, 9),
            new DrawResult(new DateTime(2025, 07, 15), 1, 3, 6),

            new DrawResult(new DateTime(2025, 07, 16), 4, 1, 3),
            new DrawResult(new DateTime(2025, 07, 16), 7, 2, 8),

            new DrawResult(new DateTime(2025, 07, 17), 2, 5, 1),
            new DrawResult(new DateTime(2025, 07, 17), 1, 6, 3),

            new DrawResult(new DateTime(2025, 07, 18), 2, 8, 1),
            new DrawResult(new DateTime(2025, 07, 18), 2,7, 4),

            new DrawResult(new DateTime(2025, 07, 19), 3, 8, 1),
            new DrawResult(new DateTime(2025, 07, 19), 5, 2, 1),

            new DrawResult(new DateTime(2025, 07, 20), 1, 3, 7),
            new DrawResult(new DateTime(2025, 07, 20), 8, 4, 5),

            new DrawResult(new DateTime(2025, 07, 21), 7, 6, 2),
            new DrawResult(new DateTime(2025, 07, 21), 4, 1, 8),

            new DrawResult(new DateTime(2025, 07, 22), 4, 1, 3),
            new DrawResult(new DateTime(2025, 07, 22), 6, 2, 7),

            new DrawResult(new DateTime(2025, 07, 23), 8, 2, 6),
            new DrawResult(new DateTime(2025, 07, 23), 5, 3, 7),

            new DrawResult(new DateTime(2025, 07, 24), 8, 4, 1),
            new DrawResult(new DateTime(2025, 07, 24), 6, 7, 5),

            new DrawResult(new DateTime(2025, 07, 25), 4, 5, 6),
            new DrawResult(new DateTime(2025, 07, 25), 2, 6, 9)

        };
            var mostRecent = drawResults.Last();
            var coldNumbers = GetLeastUsedNumbers(drawResults);
            var Frequencies = GetNumberFrequencies(drawResults);

            var freq = "";
            var recent = mostRecent.Date.ToShortDateString() + " " + mostRecent.Number1 + "_" + mostRecent.Number2 + "_" + mostRecent.Number3;
            var cold = coldNumbers[0] + "_" + coldNumbers[1] + "_" + coldNumbers[2];
            foreach (var item in Frequencies)
            {
                freq += item.Key + " (" + item.Value + ")\n";

            }

            return View();
        }
        public static Dictionary<int, int> GetNumberFrequencies(List<DrawResult> drawResults)
        {
            var frequency = new Dictionary<int, int>();

            // Initialize frequency for digits 0 to 9
            for (int i = 1; i <= 9; i++)
            {
                frequency[i] = 1;
            }

            // Count appearances of each number
            foreach (var draw in drawResults)
            {
                foreach (var num in draw.GetNumbers())
                {
                    frequency[num]++;
                }
            }

            return frequency;
        }
        public static List<int> GetLeastUsedNumbers(List<DrawResult> drawResults, int count = 3)
        {
            var frequency = new Dictionary<int, int>();

            // Initialize frequency for numbers 0–9
            for (int i = 1; i <= 9; i++)
                frequency[i] = 1;

            // Count each number's total appearances
            foreach (var draw in drawResults)
            {
                foreach (var num in draw.GetNumbers())
                {
                    frequency[num]++;
                }
            }

            // Return the N least used numbers
            return frequency
                .OrderBy(kv => kv.Value)         // by frequency
                .ThenBy(kv => kv.Key)            // optional: by number
                .Take(count)                     // take least used N
                .Select(kv => kv.Key)
                .ToList();
        }

        public class DrawResult
        {
            public DateTime Date { get; set; }
            public int Number1 { get; set; }
            public int Number2 { get; set; }
            public int Number3 { get; set; }

            public DrawResult(DateTime date, int number1, int number2, int number3)
            {
                Date = date;
                Number1 = number1;
                Number2 = number2;
                Number3 = number3;
            }
            public IEnumerable<int> GetNumbers()
            {
                yield return Number1;
                yield return Number2;
                yield return Number3;
            }
        }
    }
}

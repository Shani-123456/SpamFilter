namespace SpamFilter
{
    public class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> highScores = new Dictionary<string, int>(); {
                highScores.Add("NinjaMan", 9500);
                highScores.Add("XtremeGamer", 8700);
                highScores.Add("PixelPal", 7200);
                highScores["NinjaMan"] = 9900; // Update score
                if (highScores.ContainsKey("Shadow"))
                {
                    Console.WriteLine("the score is " + highScores["Shadow"]);
                }else
                
                    {
                        Console.WriteLine("Player 'Shadow' has no score yet.");
                    }
                foreach (var entry in highScores)
                {
                    Console.WriteLine("the score is " + entry.Value);
                }


                highScores.Remove("PixelPal"); // Remove player
            }
            foreach (var entry in highScores)
            {
                Console.WriteLine("the score is " + entry.Value);
            }
        }

        }
    }


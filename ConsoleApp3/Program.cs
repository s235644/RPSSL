using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();
        int playerScore = 0, agentScore = 0;
        int winningScore = 3;

        Console.WriteLine("Rock Paper Scissors Lizard Spock (r/p/s/l/k)");

        while (playerScore < winningScore && agentScore < winningScore)
        {
            Console.Write("\nHvad er dit valg?: ");
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            // spillerens valg
            string player = choice switch
            {
                'r' => "Rock",
                'p' => "Paper",
                's' => "Scissors",
                'l' => "Lizard",
                'k' => "Spock",
                _ => "Rock"
            };

            // agentens/computerens vælger noget tilfældigt
            string[] shapes = { "Rock", "Paper", "Scissors", "Lizard", "Spock" };
            string agent = shapes[rnd.Next(shapes.Length)];

            // bruger switch til at afgøre
            string result;
            switch (player + agent)
            {
                case "RockScissors":
                case "RockLizard":
                case "PaperRock":
                case "PaperSpock":
                case "ScissorsPaper":
                case "ScissorsLizard":
                case "LizardSpock":
                case "LizardPaper":
                case "SpockRock":
                case "SpockScissors":
                    playerScore++; result = "Du vandt indtil videre!"; break;

                case var s when player == agent:
                    result = "Prøv igen"; break;

                default:
                    agentScore++; result = "Agent/Computer vandt indtil videre!"; break;
            }

            Console.WriteLine($"You: {player} | Agent: {agent} → {result}");
            Console.WriteLine($"Score: You {playerScore} - {agentScore} Agent");
        }

        Console.WriteLine(playerScore > agentScore ? "\nYuhuu du vandt spillet!" : "\nAgent/Computer vandt spillet!");
    }
}
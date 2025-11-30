using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // The @ symbol is added to make these verbatim strings, preventing the "unrecognized escape sequence" error.
    static readonly string[] HangmanStages = new string[]
    {
        // Stage 0: Empty Gallow
        @"\n\n\n\n\n\n",
        // Stage 1: Base
        @"\n\n\n\n\n____",
        // Stage 2: Vertical Post (Using multi-line verbatim string)
        @"     |
     |
     |
     |
     |
____",
        // Stage 3: Top Beam (Using multi-line verbatim string)
        @"  +---+
      |
      |
      |
      |
____",
        // Stage 4: Noose (Using multi-line verbatim string)
        @"  +---+
  |   |
      |
      |
      |
____",
        // Stage 5: Head (Using multi-line verbatim string)
        @"  +---+
  |   |
  O   |
      |
      |
____",
        // Stage 6: Body (Using multi-line verbatim string)
        @"  +---+
  |   |
  O   |
  |   |
      |
____",
        // Stage 7: Left Arm (Using multi-line verbatim string)
        @"  +---+
  |   |
  O   |
 /|   |
      |
____",
        // Stage 8: Right Arm (Backslash is now literal)
        @"  +---+
  |   |
  O   |
 /|\  |
      |
____",
        // Stage 9: Left Leg (Backslash is now literal)
        @"  +---+
  |   |
  O   |
 /|\  |
 /    |
____",
        // Stage 10: Right Leg (Final Stage, Backslash is now literal)
        @"  +---+
  |   |
  O   |
 /|\  |
 / \  |
____"
    };

    static void Main()
    {
        var words = new List<string> { "computer", "programming", "hangman", "visualstudio", "developer", "network", "keyboard" };
        var rnd = new Random();

        bool playAgain = true;
        while (playAgain)
        {
            string word = words[rnd.Next(words.Count)].ToLower();
            char[] hidden = word.Select(c => c == ' ' ? ' ' : '_').ToArray();
            var guessed = new HashSet<char>();
            // maxAttempts is set higher than HangmanStages.Length (11) which means the gallow will finish building 
            // before the game ends. I've left the logic as requested.
            int maxAttempts = word.Length + 3;
            int incorrect = 0;

            while (incorrect < maxAttempts && hidden.Contains('_'))
            {
                Console.Clear();
                // Map incorrect to stage index (cap to last stage)
                int stageIndex = Math.Min(incorrect, HangmanStages.Length - 1);
                Console.WriteLine(HangmanStages[stageIndex]);

                Console.Write("Word: ");
                Console.WriteLine(string.Join(' ', hidden));

                Console.WriteLine($"Attempts left: {maxAttempts - incorrect}");
                Console.Write("Guessed letters: ");
                Console.WriteLine(string.Join(' ', guessed.OrderBy(c => c)));

                Console.Write("Enter a letter: ");
                string input = Console.ReadLine().Trim().ToLower();
                if (string.IsNullOrEmpty(input) || input.Length != 1 || !char.IsLetter(input[0]))
                {
                    Console.WriteLine("Please enter a single letter (a-z). Press Enter to continue.");
                    Console.ReadLine();
                    continue;
                }

                char letter = input[0];
                if (guessed.Contains(letter))
                {
                    Console.WriteLine("You've already guessed that letter. Press Enter to continue.");
                    Console.ReadLine();
                    continue;
                }

                guessed.Add(letter);

                if (word.Contains(letter))
                {
                    for (int i = 0; i < word.Length; i++)
                    {
                        if (word[i] == letter) hidden[i] = letter;
                    }
                }
                else
                {
                    incorrect++;
                }
            }

            Console.Clear();
            int finalStage = Math.Min(incorrect, HangmanStages.Length - 1);
            Console.WriteLine(HangmanStages[finalStage]);
            Console.WriteLine("Word: " + string.Join(' ', hidden));

            if (!hidden.Contains('_'))
            {
                Console.WriteLine("Congratulations — you guessed the word!");
            }
            else
            {
                Console.WriteLine($"Out of attempts. The word was: {word}");
            }

            Console.Write("Play again? (y/n): ");
            string again = Console.ReadLine().Trim().ToLower();
            playAgain = (again == "y" || again == "yes");
        }
    }
}
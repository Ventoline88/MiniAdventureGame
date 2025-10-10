using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.CharacterClasses.EnemyClasses;
using MiniAdventureGame.CharacterClasses.PlayerClasses;
using MiniAdventureGame.Constants;

namespace MiniAdventureGame.HelperClasses
{
    /// <summary>
    /// Class that contains helper methods for the adventure game.
    /// </summary>
    internal static class AdventureHelper
    {

        /// <summary>
        /// Prints out a list if the classes available to choose.
        /// </summary>
        public static void PrintAvailableClasses()
        {
            foreach (string availableClass in PlayerConstants.AVAILABLE_CLASSES)
            {
                Console.WriteLine(availableClass);
            }
        }

        /// <summary>
        /// Lets the player select their class.
        /// Will loop until a valid class is entered.
        /// Defaults to the warrior class.
        /// </summary>
        public static AbstractPlayer SelectClass(string name)
        {
            PrintClassesDescription();

            Console.Write(MessageConstants.PROMPT_ENTER_CLASS_NAME);
            string chosenClass = Console.ReadLine() ?? string.Empty;

            while (!IsAvailableClass(chosenClass))  // If the chosen class is not available, the user is 
                                                    // asked to enter a class again until a correct one is chosen.
            {
                Console.WriteLine("\n" + MessageConstants.MESSAGE_CLASS_NOT_AVAILABLE + "\n");
                Console.WriteLine(MessageConstants.MESSAGE_AVAILABLE_CLASSES);

                PrintAvailableClasses();
                Console.Write("\n" + MessageConstants.PROMPT_ENTER_CLASS_NAME);
                chosenClass = Console.ReadLine() ?? string.Empty;
            }

            switch (chosenClass.ToLower())
            {
                case "warrior":
                    return new Warrior(name);

                case "mage":
                    return new Mage(name);

                // Defults to a warrior for safety.
                default:
                    return new Warrior(name);
            }
        }

        /// <summary>
        /// Prints the descriptions of all the classes.
        /// </summary>
        private static void PrintClassesDescription()
        {
            foreach (string classDescription in PlayerConstants.CLASS_DESCRIPTIONS)
            {
                Console.WriteLine(classDescription + "\n");
            }
        }

        /// <summary>
        /// Checks that an entered class exists in the classes available to choose, ignores case.
        /// </summary>
        /// <param name="chosenClass">The name of the class to check.</param>
        /// <returns>True if the selected class exists, false otherwise.</returns>
        private static bool IsAvailableClass(string chosenClass)
        {
            foreach (string availableClass in PlayerConstants.AVAILABLE_CLASSES)
            {
                if (string.Equals(availableClass, chosenClass, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Prints out a list of the available actions a player can perform.
        /// </summary>
        public static void PrintAvailableActions()
        {
            Console.WriteLine(MessageConstants.PROMPT_ENTER_NAME_OR_NUMBER + "\n");

            for (int i = 0; i < AdventureConstants.AVAILABLE_ACTIONS.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {AdventureConstants.AVAILABLE_ACTIONS[i]}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Generates a random enemy from the available enemy names and sets the enemy variable
        /// to the enemy generated.
        /// </summary>
        public static AbstractEnemy GenerateRandomEnemy(Random random)
        {
            string enemyName =
                EnemyConstants.AVAILABLE_ENEMIES[random.Next(EnemyConstants.AVAILABLE_ENEMIES.Length)];

            switch (enemyName)
            {
                case "Rat":
                    return new Rat();

                case "Goblin":
                    return new Goblin();

                case "Skeleton":
                    return new Skeleton();

                case "Bandit":
                    return new Bandit();

                // Defaults to a rat enemy for safety.
                default:
                    return new Rat();
            }
        }

        /// <summary>
        /// Prints a list of the available options
        /// the player has during combat.
        /// </summary>
        public static void PrintCombatOptions()
        {
            Console.WriteLine("\n" + MessageConstants.PROMPT_ENTER_NAME_OR_NUMBER + "\n");

            for (int i = 0; i < CombatConstants.AVAILABLE_COMBAT_OPTIONS.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {CombatConstants.AVAILABLE_COMBAT_OPTIONS[i]}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Increases the difficulty modifier of enemies by 1, making future enemies stronger.
        /// </summary>
        public static void IncreaseDifficultyModifier()
        {
            AbstractEnemy.difficultyModifier++;
        }

        /// <summary>
        /// Displays the available potions as well as their quantity prefixed by a number starting from 1.
        /// Also displays a cancel option after all potions.
        /// </summary>
        /// <param name="player">The player whose potions are to be displayed.</param>
        public static void DisplayPotions(AbstractPlayer player)
        {
            string[] availablePotions = player.PotionQuantity().Split("\n");

            for (int i = 0; i < availablePotions.Length; i++)
            {
                Console.WriteLine($"[{i + 1}]. {availablePotions[i]}");
            }

            Console.WriteLine($"[{availablePotions.Length + 1}]. Cancel");
        }
    }
}

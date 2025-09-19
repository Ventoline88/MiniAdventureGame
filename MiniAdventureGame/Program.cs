namespace MiniAdventureGame
{
    internal class Program
    {
        // Constants for text.

        /* The message to display at the start of the game */
        private const string WELCOME_MESSAGE =
            "*********************\n" +
            "*WELCOME TO THE GAME*\n" +
            "*********************\n";
        /* The message to display at the end of the game */
        private const string GAME_OVER_MESSAGE =
            "*********************\n" +
            "******GAME OVER******\n" +
            "*********************\n";
        /* The description of the warrior class */
        private const string WARRIOR_DESCRIPTION =
            "Warriors have a higher max health and can " +
            "recover more HP by resting but deal less " +
            "damage and cannot heal inside of combat.";
        /* The description of the mage class */
        private const string MAGE_DESCRIPTION =
            "Mages have a lower max health and can " +
            "recover less HP by resting but deal more " +
            "damage and can heal inside of combat.";

        // Constants for choosing an action outside of combat.

        /* The command to adventure */
        private const string ADVENTURE_COMMAND = "adventure";
        /* The number to adventure as a string */
        private const string ADVENTURE_COMMAND_NUMBER = "1";
        /* The command to rest */
        private const string REST_COMMAND = "rest";
        /* The number to rest as a string */
        private const string REST_COMMAND_NUMBER = "2";
        /* The command to show the player status */
        private const string STATUS_COMMAND = "status";
        /* The number to show the player status */
        private const string STATUS_COMMAND_NUMBER = "3";
        /* The command to exit the game */
        private const string EXIT_COMMAND = "exit";
        /* The number to exit the game as a string */
        private const string EXIT_COMMAND_NUMBER = "4";

        // Constants for choosing an action inside combat.

        /* The command to attack the enemy */
        private const string ATTACK_COMMAND = "attack";
        /* The number to attack the enemy as a string */
        private const string ATTACK_COMMAND_NUMBER = "1";
        /* The command to heal in a battle */
        private const string HEAL_COMMAND = "heal";
        /* The number to heal in a battle as a string */
        private const string HEAL_COMMAND_NUMBER = "2";
        /* The command to run from a battle */
        private const string RUN_COMMAND = "run";
        /* The number to run from a battle as a string */
        private const string RUN_COMMAND_NUMBER = "3";

        // Variables

        /* Variable for the player */
        private Player player;
        /* Variable for the enemy */
        private Enemy enemy;
        /* Variable for generating random numbers */
        private Random random = new Random();

        /* The name of the player */
        private string name;
        /* The class the player chose */
        private string chosenClass;
        /* The action the player wants to take outside of combat */
        private string chosenOption;

        /* Array of the available classes */
        private string[] availableClasses = { "Warrior", "Mage" };
        /* Array of the available enemies */
        private string[] availableEnemies = { "Rat", "Goblin", "Skeleton", "Bandit" };
        /* Array of the actions available outside of combat */
        private string[] availableActions = { "Adventure", "Rest", "Status", "Exit" };
        /* Array of the actions available inside of combat */
        private string[] availableCombatOptions = { "Attack", "Heal", "Run" };
        /* Array of messages that can be displayed when the player loots an enemy */
        private string[] lootMessages =
        {
            "You search through the remains and find some gold.",
            "You see some gold that was left behind after the battle.",
            "You find some gold after the battle."
        };
        /* Array of messages that can be displayed when a warrior attacks an enemy */
        private string[] warriorAttackMessages =
        {
            "with a vertical slash",
            "with a horizontal slash",
            "with a series of rapid strikes"
        };
        /* Array of messages that can be displayed when a mage attacks an enemy */
        private string[] mageAttackMessages =
        {
            "with fire",
            "with lightning",
            "with wind"
        };

        static void Main(string[] args)
        {
            Program program = new Program();
            program.MainGameLoop();
        }

        /*
         * The main loop of the program.
         */
        private void MainGameLoop()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(WELCOME_MESSAGE);
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine("Enter the name of your class:");

            PrintAvailableClasses();

            SelectClass();

            player.PrintPlayerDescription();

            bool exitGame = false;

            do
            {
                Console.Clear();
                PrintAvailableActions();
                Console.Write("Action: ");
                chosenOption = Console.ReadLine();

                switch (chosenOption.ToLower())
                {
                    case ADVENTURE_COMMAND_NUMBER:
                    case ADVENTURE_COMMAND:
                        SetRandomEnemy();
                        Adventure();
                        break;

                    case REST_COMMAND_NUMBER:
                    case REST_COMMAND:
                        player.Rest();
                        break;

                    case STATUS_COMMAND_NUMBER:
                    case STATUS_COMMAND:
                        player.PrintPlayerDescription();
                        break;

                    case EXIT_COMMAND_NUMBER:
                    case EXIT_COMMAND:
                        exitGame = true;
                        break;

                    default:
                        Console.WriteLine("Unknown option, choose again.\n");
                        Console.WriteLine("Press any key to continue");
                        Console.ReadKey();
                        break;
                }
            }
            while (!exitGame && player.GetCurrentHP() > 0);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine(GAME_OVER_MESSAGE);
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine($"You defeated {player.GetEnemiesDefeated()} enemies.");
            Console.WriteLine($"You ended up with {player.GetCurrentGold()} gold.");
        }

        /*
         * Lets the player select their class.
         * Will loop until a valid class is entered.
         */
        public void SelectClass()
        {
            Console.WriteLine();
            Console.WriteLine(WARRIOR_DESCRIPTION);
            Console.WriteLine(MAGE_DESCRIPTION);
            Console.WriteLine();

            chosenClass = Console.ReadLine();

            while (!IsAvailableClass(chosenClass))
            {
                Console.WriteLine("The selected class is not available.");
                Console.WriteLine("Choose between the following classes:");

                PrintAvailableClasses();
                chosenClass = Console.ReadLine();
            }

            switch (chosenClass.ToLower())
            {
                case "warrior":
                    player = new Player(name, "Warrior", 200, 15, 0, 20);
                    break;

                case "mage":
                    player = new Player(name, "Mage", 100, 30, 30, 10);
                    break;

                default:
                    player = new Player();
                    break;
            }
        }

        /*
         * Checks that an entered class exists in the classes available to choose, ignores case.
         */
        public bool IsAvailableClass(string chosenClass)
        {
            foreach (string availableClass in availableClasses)
            {
                if (string.Equals(availableClass, chosenClass, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /*
         * Prints out a list if the classes available to choose.
         */
        public void PrintAvailableClasses()
        {
            foreach (string availableClass in availableClasses)
            {
                Console.WriteLine(availableClass);
            }
        }

        /*
         * Prints out a list of the available actions a player can perform.
         */
        public void PrintAvailableActions()
        {
            Console.WriteLine("Enter the number or name of the action you would like to preform:\n");

            for (int i = 0; i < availableActions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {availableActions[i]}");
            }

            Console.WriteLine();
        }

        /*
         * Generates a random enemy from the available enemy names and sets the enemy variable
         * to the enemy generated.
         */
        public void SetRandomEnemy()
        {
            string enemyName = availableEnemies[random.Next(availableEnemies.Length)];

            switch (enemyName)
            {
                case "Rat":
                    enemy = new Enemy("Rat", 5, 3, 2);
                    break;

                case "Goblin":
                    enemy = new Enemy("Goblin", 10, 5, 6);
                    break;

                case "Skeleton":
                    enemy = new Enemy("Skeleton", 15, 7, 10);
                    break;

                case "Bandit":
                    enemy = new Enemy("Bandit", 25, 20, 15);
                    break;

                default:
                    enemy = new Enemy();
                    break;
            }
        }

        /*
         * Creates an encounter between the player and an enemy.
         * The encounter ends when either the player or the enemy is defeated.
         */
        public void Adventure()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n!!! You enounter a {enemy.GetName()} !!!");
            Console.ForegroundColor = ConsoleColor.White;

            enemy.PrintInformation();

            string chosenOption;
            bool runFromEnemy = false;

            do
            {
                PrintCombatOptions();
                Console.Write("Action: ");
                chosenOption = Console.ReadLine();
                Console.WriteLine();

                switch (chosenOption.ToLower())
                {
                    case ATTACK_COMMAND:
                    case ATTACK_COMMAND_NUMBER:
                        AttackTurn();
                        break;

                    case HEAL_COMMAND:
                    case HEAL_COMMAND_NUMBER:
                        HealTurn();
                        break;

                    case RUN_COMMAND:
                    case RUN_COMMAND_NUMBER:
                        runFromEnemy = true;
                        break;

                    default:
                        Console.WriteLine("Unknown command, choose another\n");
                        break;
                }

                if (player.GetCurrentHP() > 0)
                {
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey();
                }

            } while (player.GetCurrentHP() > 0 &&
                enemy.GetCurrentHP() > 0 &&
                !runFromEnemy);

            if (runFromEnemy)
            {
                Console.WriteLine("You run away from the enemy");
                Console.WriteLine("\nPress any key to continue");
                Console.ReadKey();
            }
            else if (player.GetCurrentHP() <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"You were killed by the {enemy.GetName()}.\n");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        /*
         * Performs one full turn of the player attacking a specified enemy, 
         * the enemy fighting back and recieveing a reward for defeating the enemy.
         */
        public void AttackTurn()
        {
            string[] attackMessages;

            switch (player.GetClass())
            {
                case "Warrior":
                    attackMessages = warriorAttackMessages;
                    break;

                case "Mage":
                    attackMessages = mageAttackMessages;
                    break;

                default:
                    attackMessages = new string[] { };
                    break;
            }

            player.Attack(enemy, random, attackMessages);

            if (enemy.GetCurrentHP() <= 0)
            {
                int goldReward = random.Next(enemy.GetMaxGoldReward()) + 1;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"You defeated the {enemy.GetName()}!");
                Console.WriteLine(lootMessages[random.Next(lootMessages.Length)]);
                Console.WriteLine($"You recieve {goldReward} gold.");
                Console.WriteLine("The enemies' power increase.\n");
                Console.ForegroundColor = ConsoleColor.White;

                player.RecieveGold(goldReward);
                player.IncreaseEnemiesDefeatedSinceLastRest();
                Enemy.IncreaseDifficultyModifier();
                player.IncreaseEnemiesDefeated();
            }
            else
            {
                enemy.Attack(player, random);
            }
        }

        /*
         * Performs one full turn of the player healing and the enemy attacking.
         */
        public void HealTurn()
        {
            if (player.GetMana() > 0)
            {
                player.Heal();
                enemy.Attack(player, random);
            }
            else
            {
                Console.WriteLine("You have insufficient mana to heal!");
            }
        }

        /*
         * Prints a list of the available options
         * the player has during combat.
         */
        public void PrintCombatOptions()
        {
            Console.WriteLine("\nEnter the number or name of the action you would like to take:\n");

            for (int i = 0; i < availableCombatOptions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {availableCombatOptions[i]}");
            }

            Console.WriteLine();
        }
    }
}

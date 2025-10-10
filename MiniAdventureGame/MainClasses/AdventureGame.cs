using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.HelperClasses;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.MainClasses
{
    internal class AdventureGame
    {
        /// <summary>
        /// Variable for the player.
        /// </summary>
        private AbstractPlayer _player;
        /// <summary>
        /// Variable for the enemy.
        /// </summary>
        private AbstractEnemy _enemy;
        /// <summary>
        /// Variable for generating random numbers.
        /// </summary>
        private Random _random = new Random();

        /// <summary>
        /// The name of the player.
        /// </summary>
        private string _name;
        /// <summary>
        /// The action the player wants to take outside of combat.
        /// </summary>
        private string _chosenOption;

        /// <summary>
        /// The main loop of the program.
        /// </summary>
        public void Play()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(MessageConstants.MESSAGE_WELCOME);
            Console.ResetColor();

            LoadOrCreatePlayer();
            _player.PrintInformation();

            bool exitGame = false;
            bool savedGame = false;

            do
            {
                Console.Clear();
                AdventureHelper.PrintAvailableActions();
                Console.Write(MessageConstants.PROMPT_ACTION);
                _chosenOption = Console.ReadLine() ?? string.Empty; // If Console.ReadLine() somehow returns a null value,
                                                                    // choice is set to an empty string.

                switch (_chosenOption.ToLower())
                {
                    case AdventureConstants.ADVENTURE_COMMAND_NUMBER:
                    case AdventureConstants.ADVENTURE_COMMAND:
                        _enemy = AdventureHelper.GenerateRandomEnemy(_random);
                        Adventure();
                        _player.ResetAttackValue(); // Resets the max damage of the player if they used
                                                    // an attack potion in combat.
                        break;

                    case AdventureConstants.REST_COMMAND_NUMBER:
                    case AdventureConstants.REST_COMMAND:
                        _player.Rest();
                        break;

                    case AdventureConstants.STATUS_COMMAND_NUMBER:
                    case AdventureConstants.STATUS_COMMAND:
                        _player.PrintInformation();
                        break;

                    case AdventureConstants.EXIT_COMMAND_NUMBER:
                    case AdventureConstants.EXIT_COMMAND:
                        exitGame = true;
                        break;

                    case AdventureConstants.SAVE_EXIT_COMMAND_NUMBER:
                    case AdventureConstants.SAVE_EXIT_COMMAND:
                        DataManager.SavePlayerData(_player);
                        savedGame = true;
                        exitGame = true;
                        break;

                    // Invalid choices are handled here.
                    // It simply prints a message telling the user that their choice
                    // was invalid, waits for the user to press any key and the while loop starts over.
                    default:
                        Console.WriteLine("\n" + MessageConstants.MESSAGE_UNKNOWN_CHOICE + "\n");
                        Console.WriteLine(MessageConstants.MESSAGE_PRESS_ANY_KEY);
                        Console.ReadKey();
                        break;
                }
            }
            while (!exitGame && _player.CurrentHP > 0);

            if (!savedGame) // If the player saves the game the game over message is not displayed.
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine(MessageConstants.MESSAGE_GAME_OVER);
                Console.ResetColor();

                Console.WriteLine(MessageConstants.MESSAGE_END_ENEMIES_DEFEATED, _player.EnemiesDefeated);
                Console.WriteLine(MessageConstants.MESSAGE_END_GOLD_AMOUNT, _player.CurrentGold);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine();
                Console.WriteLine(MessageConstants.MESSAGE_GAME_SAVED);
                Console.ResetColor();

                Console.WriteLine(MessageConstants.MESSAGE_CURRENT_ENEMIES_DEFEATED, _player.EnemiesDefeated);
                Console.WriteLine(MessageConstants.MESSAGE_CURRENT_GOLD, _player.CurrentGold);
            }
        }

        /// <summary>
        /// Checks if player save data exists and asks the user if they want to load it.
        /// If the player chooses yes a player is created based on the saved data.
        /// If no save data was found, or if the player chooses no,
        /// the user is asked to created a new player.
        /// </summary>
        private void LoadOrCreatePlayer()
        {
            string choice = string.Empty;
            bool playerLoaded = false;

            if (DataManager.DoesSaveDataExist())
            {
                Console.Write(MessageConstants.PROMPT_LOAD_SAVE_DATA);
                choice = Console.ReadLine() ?? string.Empty;
            }

            while (choice != "no" && choice != string.Empty && !playerLoaded)
            {
                if (string.Equals(choice, "yes", StringComparison.OrdinalIgnoreCase)) // Check if the input equals yes, ignoring case.
                {
                    _player = DataManager.LoadPlayerData();
                    playerLoaded = true;
                }
                else
                {
                    Console.WriteLine("\n" + MessageConstants.MESSAGE_UNKNOWN_CHOICE + "\n");
                    Console.Write(MessageConstants.PROMPT_LOAD_SAVE_DATA);
                    choice = Console.ReadLine() ?? string.Empty;
                }
            }

            if (!playerLoaded)
            {
                _player = CreateNewCharacter();
                InitializePlayerPotions(_player);
            }
        }

        /// <summary>
        /// Askes the user for input and creates a new character based on the entered information.
        /// </summary>
        /// <returns>A new AbstractPlayer object based on the user input.</returns>
        private AbstractPlayer CreateNewCharacter()
        {
            Console.Write(MessageConstants.PROMPT_ENTER_NAME);
            _name = Console.ReadLine() ?? string.Empty;

            Console.WriteLine();

            Console.WriteLine(MessageConstants.MESSAGE_AVAILABLE_CLASSES);
            AdventureHelper.PrintAvailableClasses();

            Console.WriteLine();

            return AdventureHelper.SelectClass(_name);
        }

        /// <summary>
        /// Creates an encounter between the player and an enemy.
        /// The encounter ends when either the player or the enemy is defeated.
        /// </summary>
        private void Adventure()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n" + MessageConstants.MESSAGE_ENEMY_ENCOUNTER, _enemy.Name);
            Console.ResetColor();

            _enemy.PrintInformation();

            string chosenOption;
            bool runFromEnemy = false;

            do
            {
                AdventureHelper.PrintCombatOptions();
                Console.Write(MessageConstants.PROMPT_ACTION);
                chosenOption = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (chosenOption.ToLower())
                {
                    case CombatConstants.ATTACK_COMMAND:
                    case CombatConstants.ATTACK_COMMAND_NUMBER:
                        AttackTurn();
                        break;

                    case CombatConstants.HEAL_COMMAND:
                    case CombatConstants.HEAL_COMMAND_NUMBER:
                        HealTurn();
                        break;

                    case CombatConstants.USE_POTION_COMMAND:
                    case CombatConstants.USE_POTION_COMMAND_NUMBER:
                        UsePotionTurn();
                        break;

                    case CombatConstants.RUN_COMMAND:
                    case CombatConstants.RUN_COMMAND_NUMBER:
                        runFromEnemy = true;
                        break;

                    // Invalid choices are handled here.
                    // It prints a message and the while loop starts over.
                    default:
                        Console.WriteLine(MessageConstants.MESSAGE_UNKNOWN_CHOICE + "\n");
                        break;
                }

                if (_player.CurrentHP > 0)
                {
                    if (runFromEnemy) // Only display the run away message if running away from the enemy.
                    {
                        Console.WriteLine(MessageConstants.MESSAGE_RUN_AWAY);
                    }
                    Console.WriteLine(MessageConstants.MESSAGE_PRESS_ANY_KEY);
                    Console.ReadKey();
                }
            } while (_player.CurrentHP > 0 &&   // Keep looping while the player and eney are both alive
                _enemy.CurrentHP > 0 &&         // and the player is not running from the enemy.
                !runFromEnemy);

            if (_player.CurrentHP <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(MessageConstants.MESSAGE_PLAYER_KILLED_BY_ENEMY, _enemy.Name);
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Performs one full turn of the player attacking a specified enemy, 
        /// the enemy fighting back and recieveing a reward for defeating the enemy.
        /// </summary>
        private void AttackTurn()
        {
            _player.Attack(_enemy);

            if (_enemy.CurrentHP <= 0)
            {
                int goldReward = _enemy.GoldReward();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(MessageConstants.MESSAGE_ENEMY_DEFEATED, _enemy.Name);
                Console.WriteLine(PlayerConstants.LOOT_MESSAGES
                    [_random.Next(PlayerConstants.LOOT_MESSAGES.Length)]);
                Console.WriteLine(MessageConstants.MESSAGE_RECIEVE_GOLD, goldReward);
                Console.WriteLine(MessageConstants.MESSAGE_ENEMY_POWER_INCREASE + "\n");
                Console.ResetColor();

                _player.RecieveGold(goldReward);
                _player.IncreaseEnemiesDefeatedSinceLastRest();
                _player.IncreaseEnemiesDefeated();
                AdventureHelper.IncreaseDifficultyModifier();
            }
            else
            {
                _enemy.Attack(_player);
            }
        }

        /// <summary>
        /// Performs one full turn of the player healing and the enemy attacking.
        /// </summary>
        private void HealTurn()
        {
            if (_player.Mana > 0)
            {
                _player.ManaHeal();
                _enemy.Attack(_player);
            }
            else
            {
                Console.WriteLine(MessageConstants.MESSAGE_INSUFFICENT_MANA_TO_HEAL);
            }
        }

        /// <summary>
        /// Performs one full turn of the player choosing and using a potion.
        /// </summary>
        private void UsePotionTurn()
        {
            // Only ask the player for input if they have potions to use.
            if (_player.Potions.Count > 0)
            {
                bool isChoosingPotion = true;
                bool usedPotion = false;

                do
                {
                    Console.WriteLine(MessageConstants.MESSAGE_POTIONS_TO_USE + "\n");
                    AdventureHelper.DisplayPotions(_player);
                    Console.WriteLine();

                    Console.Write(MessageConstants.PROMPT_ACTION);
                    string selectedPotion = Console.ReadLine() ?? string.Empty;

                    switch (selectedPotion.ToLower())
                    {
                        case PotionConstants.HEALTH_POTION_COMMAND_NUMBER:
                        case PotionConstants.HEALTH_POTION_COMMAND:
                            usedPotion = FindAndUsePotion(PotionConstants.HEALTH_POTION_NAME);
                            isChoosingPotion = false;
                            break;

                        case PotionConstants.ATTACK_POTION_COMMAND_NUMBER:
                        case PotionConstants.ATTACK_POTION_COMMAND:
                            usedPotion = FindAndUsePotion(PotionConstants.ATTACK_POTION_NAME);
                            isChoosingPotion = false;
                            break;

                        case PotionConstants.CANCEL_COMMAND_NUMBER:
                        case PotionConstants.CANCEL_COMMAND:
                            isChoosingPotion = false;
                            break;

                        // Invalid choices are handled here.
                        // It prints a message that the choice was invalid and waits
                        // for the user to press any key. The while loop the restarts.
                        default:
                            Console.WriteLine("\n" + MessageConstants.MESSAGE_UNKNOWN_CHOICE + "\n");
                            Console.WriteLine(MessageConstants.MESSAGE_PRESS_ANY_KEY + "\n");
                            Console.ReadKey();
                            break;
                    }

                    if (usedPotion)
                    {
                        _enemy.Attack(_player);
                    }
                } while (isChoosingPotion); // Exits loop if the player is not choosing a potion anymore.
            }
            else
            {
                Console.WriteLine(MessageConstants.MESSAGE_NO_POTIONS + "\n");
            }
        }

        /// <summary>
        /// Finds the potion of the specified name in the player's inventory and uses it if found.
        /// The used potion is removed from the players inventory.
        /// Prints a message that the player does not have the specified potion if none were found.
        /// </summary>
        /// <param name="potionName"></param>
        /// <returns>True if the player was able to use a potion, false otherwise.</returns>
        private bool FindAndUsePotion(string potionName)
        {
            IConsumable? potion = _player.Potions.Find(x => x.Name == potionName); // Finds a potion in from the player's
                                                                                   // list of potions that has the specified name.
                                                                                   // Here x represents an IConsumable object.
                                                                                   // In this case, an AbstractPotion object.

            if (potion != null) // If no potion was found the potion variable is null.
                                // In this case there is nothing to do.
            {
                Console.WriteLine();
                potion.ActivateEffect(_player);
                return _player.Potions.Remove(potion);
            }
            else
            {
                Console.WriteLine("\n" + MessageConstants.MESSAGE_NO_POTION_OF_TYPE + "\n");
                return false;
            }
        }

        /// <summary>
        /// Initializes the potions that the player starts with.
        /// </summary>
        /// <param name="player"></param>
        private void InitializePlayerPotions(AbstractPlayer player)
        {
            player.AddPotion(PotionConstants.HEALTH_POTION_NAME);
            player.AddPotion(PotionConstants.ATTACK_POTION_NAME);
        }
    }
}

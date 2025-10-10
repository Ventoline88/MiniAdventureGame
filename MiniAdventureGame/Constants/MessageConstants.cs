namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for text.
    /// </summary>
    internal static class MessageConstants
    {
        // Messages

        /// <summary>
        /// The message to display at the start of the game.
        /// </summary>
        public const string MESSAGE_WELCOME =
            "*********************\n" +
            "*WELCOME TO THE GAME*\n" +
            "*********************\n";
        /// <summary>
        /// The message to display at the end of the game.
        /// </summary>
        public const string MESSAGE_GAME_OVER =
            "*********************\n" +
            "******GAME OVER******\n" +
            "*********************\n";
        /// <summary>
        /// Message to display when the game has been saved.
        /// </summary>
        public const string MESSAGE_GAME_SAVED =
            "*********************\n" +
            "******GAME SAVED*****\n" +
            "*********************\n";
        /// <summary>
        /// The message to display if the user enters a unknown command.
        /// </summary>
        public const string MESSAGE_UNKNOWN_CHOICE =
            "Unknown option.";
        /// <summary>
        /// The message to displsy to prompt the user for any input to continue.
        /// </summary>
        public const string MESSAGE_PRESS_ANY_KEY =
            "Press any key to continue.";
        /// <summary>
        /// The message to display when the player runs away from an enemy.
        /// </summary>
        public const string MESSAGE_RUN_AWAY =
            "You run away from the enemy";
        /// <summary>
        /// The message to display when the enemies power increases.
        /// </summary>
        public const string MESSAGE_ENEMY_POWER_INCREASE =
            "The enemies' power increase.";
        /// <summary>
        /// The message to display if the player has insufficient mana to heal.
        /// </summary>
        public const string MESSAGE_INSUFFICENT_MANA_TO_HEAL =
            "You have insufficient mana to heal!";
        /// <summary>
        /// The message to display when the player attacks an enemy.
        /// </summary>
        public const string MESSAGE_PLAYER_ATTACK =
            "You attack the {0}{1}and deal {2} damage.";
        /// <summary>
        /// The message to display when showing the remaining enemy HP.
        /// </summary>
        public const string MESSAGE_ENEMY_REMAINING_HP =
            "The {0} has {1} HP remaining.";
        /// <summary>
        /// The message to display when an enemy attacks the player.
        /// </summary>
        public const string MESSAGE_ENEMY_ATTACK =
            "The {0} attacks you{1}and deals {2} damage.";
        /// <summary>
        /// The message to display when showing the remaining player HP.
        /// </summary>
        public const string MESSAGE_PLAYER_REMAINING_HP =
            "You have {0} HP left.";
        /// <summary>
        /// The message to display when the player rests and recover HP.
        /// </summary>
        public const string MESSAGE_PLAYER_REST_RECOVERY =
            "You rest and recover {0} HP.";
        /// <summary>
        /// The message to display if the player cannot rest yet.
        /// </summary>
        public const string MESSAGE_ENEMIES_BETWEEN_REST =
            "You must defeat at least 2 enemies between each rest.";
        /// <summary>
        /// The message to display when the player heals.
        /// </summary>
        public const string MESSAGE_PLAYER_HEAL =
            "You heal {0} HP.";
        /// <summary>
        /// The message to display when showing the player HP and mana.
        /// </summary>
        public const string MESSAGE_PLAYER_CURRENT_HP_AND_MANA =
            "You now have {0} HP and {1} mana.";
        /// <summary>
        /// Message to display when an error occurs.
        /// </summary>
        public const string MESSAGE_ERROR = "An error occurred.";
        /// <summary>
        /// Message to display when the class selected is not available.
        /// </summary>
        public const string MESSAGE_CLASS_NOT_AVAILABLE = "The selected class is not available.";
        /// <summary>
        /// Message to display when the player is out of potions.
        /// </summary>
        public const string MESSAGE_NO_POTIONS = "You have no potions.";
        /// <summary>
        /// Message to display when displaying the potions the player has.
        /// </summary>
        public const string MESSAGE_POTIONS_TO_USE = "Which potion do you want to use? (Enter name or number)";
        /// <summary>
        /// Message to display when the user tries to use a potion they do not have.
        /// </summary>
        public const string MESSAGE_NO_POTION_OF_TYPE = "You do not have any of the specified potion.";
        /// <summary>
        /// Message to display when using a health potion.
        /// </summary>
        public const string MESSAGE_HEALTH_POTION_USED =
            $"You used the {PotionConstants.HEALTH_POTION_NAME}.";
        /// <summary>
        /// Message to display when using an attack potion.
        /// </summary>
        public const string MESSAGE_ATTACK_POTION_USED =
            $"You used the {PotionConstants.ATTACK_POTION_NAME}, your max damage is increased.";
        /// <summary>
        /// Message to display when no save file was found to load.
        /// </summary>
        public const string MESSAGE_NO_SAVE_FILE_FOUND = "Could not find a save file to load.";
        /// <summary>
        /// Message to display when the save file is empty.
        /// </summary>
        public const string MESSAGE_SAVE_FILE_EMPTY = "There was no data in the save file.";
        /// <summary>
        /// Message to display when an enemy is defeated.
        /// </summary>
        public const string MESSAGE_ENEMY_DEFEATED = "You defeated the {0}!";
        /// <summary>
        /// Message to display when recieving gold.
        /// </summary>
        public const string MESSAGE_RECIEVE_GOLD = "You recieve {0} gold.";
        /// <summary>
        /// Message to display when the player is killed by an enemy.
        /// </summary>
        public const string MESSAGE_PLAYER_KILLED_BY_ENEMY = "You were killed by the {0}.";
        /// <summary>
        /// Message to display when encountering an enemy.
        /// </summary>
        public const string MESSAGE_ENEMY_ENCOUNTER = "!!! You enounter a {0} !!!";
        /// <summary>
        /// Message to display when displaying the current gold the player has.
        /// </summary>
        public const string MESSAGE_CURRENT_GOLD = "You currently have {0} gold.";
        /// <summary>
        /// Message to display when showing how many enemies the player has currently defeated.
        /// </summary>
        public const string MESSAGE_CURRENT_ENEMIES_DEFEATED =
            "You have currently defeated {0} enemies.";
        /// <summary>
        /// Message to display when showing how much gold the player ended up with at the end of the game.
        /// </summary>
        public const string MESSAGE_END_GOLD_AMOUNT = "You ended up with {0} gold.";
        /// <summary>
        /// Message to display when showing how many eneies killed at the end of the game.
        /// </summary>
        public const string MESSAGE_END_ENEMIES_DEFEATED = "You defeated {0} enemies.";
        /// <summary>
        /// Message to display when showing the available classes.
        /// </summary>
        public const string MESSAGE_AVAILABLE_CLASSES = "Available classes:";

        // Prompts

        /// <summary>
        /// String to prompt the player to eneter their name.
        /// </summary>
        public const string PROMPT_ENTER_NAME = "Enter your name: ";
        /// <summary>
        /// Prompts the player to choose an action.
        /// </summary>
        public const string PROMPT_ACTION = "Action: ";
        /// <summary>
        /// Prompt to display when asking if the user would like to load saved data.
        /// </summary>
        public const string PROMPT_LOAD_SAVE_DATA = "Saved data found, would you like to load it? (yes/no): ";
        /// <summary>
        /// Prompt to display when asking the user to enter the name of their class.
        /// </summary>
        public const string PROMPT_ENTER_CLASS_NAME = "Enter the name of your class: ";
        /// <summary>
        /// Prompts the player for an action name or number.
        /// </summary>
        public const string PROMPT_ENTER_NAME_OR_NUMBER = "Enter the number or name of the action you would like to preform:";
    }
}

namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for the player.
    /// </summary>
    internal static class PlayerConstants
    {
        /// <summary>
        /// The default class for the player.
        /// </summary>
        public const string DEFAULT_PLAYER_CLASS =
            "UNKNOWN_CLASS";

        /// <summary>
        /// The starting amount of gold the player has.
        /// </summary>
        public const int STARTING_GOLD = 0;
        /// <summary>
        /// The number of enemies that must be defeated before the player can rest.
        /// </summary>
        public const int ENEMIES_BETWEEN_RESTS = 2;
        /// <summary>
        /// The starting number of enemies the player has defeated.
        /// </summary>
        public const int STARTING_ENEMIES_DEFEATED = 0;

        /// <summary>
        /// Name of the mage class.
        /// </summary>
        public const string MAGE_CLASS = "Mage";
        /// <summary>
        /// Mage starting HP
        /// </summary>
        public const int MAGE_STARTING_HP = 100;
        /// <summary>
        /// Mage starting max damage.
        /// </summary>
        public const int MAGE_STARTING_MAX_DAMAGE = 30;
        /// <summary>
        /// Mage starting mana.
        /// </summary>
        public const int MAGE_STARTING_MANA = 30;
        /// <summary>
        /// Mage starting amount of HP recovered by resting.
        /// </summary>
        public const int MAGE_REST_RECOVERY_HP = 10;

        /// <summary>
        /// Name of the warrior class.
        /// </summary>
        public const string WARRIOR_CLASS = "Warrior";
        /// <summary>
        /// Warrior starting HP.
        /// </summary>
        public const int WARRIOR_STARTING_HP = 200;
        /// <summary>
        /// Warrior starting max damage.
        /// </summary>
        public const int WARRIOR_STARTING_MAX_DAMAGE = 15;
        /// <summary>
        /// Warrior starting mana.
        /// </summary>
        public const int WARRIOR_STARTING_MANA = 0;
        /// <summary>
        /// Warrior starting amount of HP recovered by resting.
        /// </summary>
        public const int WARRIOR_REST_RECOVERY_HP = 20;

        /// <summary>
        /// The amount of HP to recover when using mana to heal.
        /// </summary>
        public const int MANA_HEALING_AMOUNT = 10;

        /// <summary>
        /// The available classes.
        /// </summary>
        public static readonly string[] AVAILABLE_CLASSES = { WARRIOR_CLASS, MAGE_CLASS };

        /// <summary>
        /// The description of the warrior class.
        /// </summary>
        public const string WARRIOR_DESCRIPTION =
            "Warriors have a higher max health and can\n" +
            "recover more HP by resting but deal less\n" +
            "damage and cannot heal inside of combat.";
        /// <summary>
        /// The description of the mage class.
        /// </summary>
        public const string MAGE_DESCRIPTION =
            "Mages have a lower max health and can\n" +
            "recover less HP by resting but deal more\n" +
            "damage and can heal inside of combat.";

        /// <summary>
        /// Array of the class descriptions.
        /// </summary>
        public static readonly string[] CLASS_DESCRIPTIONS =
        {
            WARRIOR_DESCRIPTION,
            MAGE_DESCRIPTION
        };
        /// <summary>
        /// The messages that can be displayed when a warrior attacks an enemy.
        /// </summary>
        public static readonly string[] WARRIOR_ATTACK_MESSAGES =
        {
            " with a vertical slash ",
            " with a horizontal slash ",
            " with a series of rapid strikes "
        };
        /// <summary>
        /// The messages that can be displayed when a mage attacks an enemy.
        /// </summary>
        public static readonly string[] MAGE_ATTACK_MESSAGES =
        {
            " with fire ",
            " with lightning ",
            " with wind "
        };
        /// <summary>
        /// The messages that can be displayed when the player loots an enemy.
        /// </summary>
        public static readonly string[] LOOT_MESSAGES =
        {
            "You search through the remains and find some gold.",
            "You see some gold that was left behind after the battle.",
            "You find some gold after the battle."
        };
    }
}

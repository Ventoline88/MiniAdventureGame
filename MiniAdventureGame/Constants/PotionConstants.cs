namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for potions.
    /// </summary>
    internal static class PotionConstants
    {
        /// <summary>
        /// The command for a health potion.
        /// </summary>
        public const string HEALTH_POTION_COMMAND = "health potion";
        /// <summary>
        /// The number for a health potion as a string.
        /// </summary>
        public const string HEALTH_POTION_COMMAND_NUMBER = "1";
        /// <summary>
        /// The command for an attack potion.
        /// </summary>
        public const string ATTACK_POTION_COMMAND = "attack potion";
        /// <summary>
        /// The number for an attack potion as a string.
        /// </summary>
        public const string ATTACK_POTION_COMMAND_NUMBER = "2";
        /// <summary>
        /// The command to cancel.
        /// </summary>
        public const string CANCEL_COMMAND = "cancel";
        /// <summary>
        /// The number to cancel as a string.
        /// </summary>
        public const string CANCEL_COMMAND_NUMBER = "3";

        /// <summary>
        /// The name of a health potion.
        /// </summary>
        public const string HEALTH_POTION_NAME = "Health potion";
        /// <summary>
        /// The description of the health potion.
        /// </summary>
        public const string HEALTH_POTION_DESCRIPTION =
            "A potion that restores {0} points of HP.";
        /// <summary>
        /// The amount of health a health potion restores.
        /// </summary>
        public const int HEALTH_POTION_RESTORATION_AMOUNT = 30;

        /// <summary>
        /// The name of the attack potion.
        /// </summary>
        public const string ATTACK_POTION_NAME = "Attack potion";
        /// <summary>
        /// The description of the attack potion.
        /// </summary>
        public const string ATTACK_POTION_DESCRIPTION = "A potion that increases max damage by {0} points.";
        /// <summary>
        /// The amount of that the player's max damage increases by.
        /// </summary>
        public const int ATTACK_POTION_DAMAGE_INCREASE = 10;

        /// <summary>
        /// The potion types that are available.
        /// </summary>
        public static readonly string[] POTION_TYPES =
        {
            HEALTH_POTION_NAME,
            ATTACK_POTION_NAME
        };
    }
}

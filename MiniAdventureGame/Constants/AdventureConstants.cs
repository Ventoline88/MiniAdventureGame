namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for choosing an action outside of combat.
    /// </summary>
    internal static class AdventureConstants
    {
        /// <summary>
        /// The actions available outside of combat.
        /// </summary>
        public static readonly string[] AVAILABLE_ACTIONS = { "Adventure", "Rest", "Status", "Exit", "Save and exit" };
        /// <summary>
        /// The command to adventure.
        /// </summary>
        public const string ADVENTURE_COMMAND = "adventure";
        /// <summary>
        /// The number to adventure as a string.
        /// </summary>
        public const string ADVENTURE_COMMAND_NUMBER = "1";
        /// <summary>
        /// The command to rest.
        /// </summary>
        public const string REST_COMMAND = "rest";
        /// <summary>
        /// The number to rest as a string.
        /// </summary>
        public const string REST_COMMAND_NUMBER = "2";
        /// <summary>
        /// The command to show the player status.
        /// </summary>
        public const string STATUS_COMMAND = "status";
        /// <summary>
        /// The number to show the player status.
        /// </summary>
        public const string STATUS_COMMAND_NUMBER = "3";
        /// <summary>
        /// The command to exit the game.
        /// </summary>
        public const string EXIT_COMMAND = "exit";
        /// <summary>
        /// The number to exit the game as a string.
        /// </summary>
        public const string EXIT_COMMAND_NUMBER = "4";
        /// <summary>
        /// The command to save and exit the game.
        /// </summary>
        public const string SAVE_EXIT_COMMAND = "save and exit";
        /// <summary>
        /// The number to save and exit the game as a string. 
        /// </summary>
        public const string SAVE_EXIT_COMMAND_NUMBER = "5";
    }
}

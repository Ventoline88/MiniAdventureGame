namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for configuration of the game.
    /// </summary>
    internal static class ConfigurationConstants
    {
        /// <summary>
        /// The name of the directory where data is saved.
        /// </summary>
        public const string DATA_DIRECTORY_NAME = "AdventureGameData";
        /// <summary>
        /// The name of the file where data is saved.
        /// </summary>
        public const string DATA_FILE_NAME = "saves.txt";
        /// <summary>
        /// The path of the directory where the data is saved.
        /// </summary>
        public const string DATA_DIRECTORY_PATH = @$"C:\{DATA_DIRECTORY_NAME}";
        /// <summary>
        /// The path of the file where data is saved.
        /// </summary>
        public const string DATA_FILE_PATH = $@"{DATA_DIRECTORY_PATH}\{DATA_FILE_NAME}";
        /// <summary>
        /// Symbol used to separate data values in the save file.
        /// </summary>
        public const string DATA_SEPARATOR = ";";
        /// <summary>
        /// Symbol used to separate the potion list in the save file.
        /// </summary>
        public const string POTION_SEPARATOR = "|";
    }
}

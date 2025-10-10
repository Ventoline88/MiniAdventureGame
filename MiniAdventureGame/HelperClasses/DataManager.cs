using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.CharacterClasses.PlayerClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;
using MiniAdventureGame.PotionClasses;
using System.Text;

namespace MiniAdventureGame.HelperClasses
{
    /// <summary>
    /// Class that contains helper methods for managing save and load data of the game.
    /// </summary>
    internal static class DataManager
    {
        /// <summary>
        /// Saves the current player data to the save file location specified in the configuration.
        /// If the save file directory does not exist, it is created.
        /// </summary>
        /// <param name="player">The player whose data to save.</param>
        public static void SavePlayerData(AbstractPlayer player)
        {
            Directory.CreateDirectory(ConfigurationConstants.DATA_DIRECTORY_PATH);

            StringBuilder potionData = new();
            potionData.Append(ConfigurationConstants.POTION_SEPARATOR);

            foreach (AbstractPotion potion in player.Potions)
            {
                potionData.Append($"{potion.Name}{ConfigurationConstants.DATA_SEPARATOR}");
            }

            string dataString =
                $"{player.PlayerClass}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.Name}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.MaxHP}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.CurrentHP}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.MaxDamage}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.Mana}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.CurrentGold}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.EnemiesDefeatedSinceLastRest}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.RestRecoveryHP}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{player.EnemiesDefeated}{ConfigurationConstants.DATA_SEPARATOR}" +
                $"{potionData.ToString()}";

            File.WriteAllText(ConfigurationConstants.DATA_FILE_PATH, dataString);
        }

        /// <summary>
        /// Checks if the save directory and save file exists.
        /// </summary>
        /// <returns>
        /// True if the save directory and save file exist and the save file is not empty. False otherwise.
        /// </returns>
        public static bool DoesSaveDataExist()
        {
            if (Directory.Exists(ConfigurationConstants.DATA_DIRECTORY_PATH))
            {
                if (File.Exists(ConfigurationConstants.DATA_FILE_PATH))
                {
                    return new FileInfo(ConfigurationConstants.DATA_FILE_PATH).Length > 0; // Returns the file info of the specific file if it exists and is not empty.
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Reads player data from the save file and creates a player according to the data.
        /// Defaults to creating a warrior if the class is unknown.
        /// Clears the save file after reading the values.
        /// </summary>
        /// <returns>A new player object with the specified values set.</returns>
        public static AbstractPlayer LoadPlayerData()
        {
            string[] dataValues = File.ReadAllText(
                ConfigurationConstants.DATA_FILE_PATH).Split(ConfigurationConstants.POTION_SEPARATOR);
            string[] playerValues = dataValues[0].Split(ConfigurationConstants.DATA_SEPARATOR);
            string[] potionValues = dataValues[1].Split(ConfigurationConstants.DATA_SEPARATOR);

            string playerClass = playerValues[0];
            string name = playerValues[1];
            int maxHP = int.Parse(playerValues[2]);
            int currentHP = int.Parse(playerValues[3]);
            int maxDamage = int.Parse(playerValues[4]);
            int mana = int.Parse(playerValues[5]);
            int currentGold = int.Parse(playerValues[6]);
            int enemiesDefeatedSinceLastRest = int.Parse(playerValues[7]);
            int restRecoveryHP = int.Parse(playerValues[8]);
            int enemiesDefeated = int.Parse(playerValues[9]);
            List<IConsumable> potions = LoadPotionData(potionValues);

            File.WriteAllText(ConfigurationConstants.DATA_FILE_PATH, string.Empty);

            switch (playerClass)
            {
                case PlayerConstants.MAGE_CLASS:
                    return new Mage(name, playerClass, maxHP, currentHP, maxDamage, mana, currentGold,
                        enemiesDefeatedSinceLastRest, restRecoveryHP, enemiesDefeated, potions);

                default:
                    return new Warrior(name, playerClass, maxHP, currentHP, maxDamage, mana, currentGold,
                        enemiesDefeatedSinceLastRest, restRecoveryHP, enemiesDefeated, potions);
            }
        }

        /// <summary>
        /// Reads potion data from an array and creates potions based on the information.
        /// If a potion name that is not known appears, no potion is created.
        /// </summary>
        /// <param name="potionValues">The array of potion values</param>
        /// <returns>A list containing zero or many potions</returns>
        private static List<IConsumable> LoadPotionData(string[] potionValues)
        {
            List<IConsumable> potionList = new();

            foreach (string potionName in potionValues)
            {
                switch (potionName)
                {
                    case PotionConstants.HEALTH_POTION_NAME:
                        potionList.Add(new HealthPotion());
                        break;

                    case PotionConstants.ATTACK_POTION_NAME:
                        potionList.Add(new AttackPotion());
                        break;

                    // Does nothing if an invalid potion name is entered.
                    default:
                        break;
                }
            }

            return potionList;
        }
    }
}

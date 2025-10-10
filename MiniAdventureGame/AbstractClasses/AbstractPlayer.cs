using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;
using MiniAdventureGame.PotionClasses;
using System.Text;

namespace MiniAdventureGame.AbstractClasses
{
    /// <summary>
    /// Abstract class for the player.
    /// </summary>
    internal abstract class AbstractPlayer : AbstractCharacter, IAttackable, IHealable
    {
        // Properties

        /// <summary>
        /// The class of the player.
        /// </summary>
        public string PlayerClass { get; private set; }
        /// <summary>
        /// The mana of the player.
        /// </summary>
        public int Mana { get; private set; }
        /// <summary>
        /// The current gold the player has.
        /// </summary>
        public int CurrentGold { get; private set; }
        /// <summary>
        /// The number of enemies the player has defeated since last resting.
        /// </summary>
        public int EnemiesDefeatedSinceLastRest { get; private set; }
        /// <summary>
        /// The amount of HP recovered by resting.
        /// </summary>
        public int RestRecoveryHP { get; private set; }
        /// <summary>
        /// The total number of enemies defeated.
        /// </summary>
        public int EnemiesDefeated { get; private set; }
        /// <summary>
        /// List of the potions the player currently has.
        /// </summary>
        public List<IConsumable> Potions { get; }

        // Constructors

        /// <summary>
        /// Creates a new player with the default values set.
        /// </summary>
        public AbstractPlayer() : base()
        {
            PlayerClass = PlayerConstants.DEFAULT_PLAYER_CLASS;
            Mana = 1;
            CurrentGold = 0;
            EnemiesDefeatedSinceLastRest = 2;
            RestRecoveryHP = 1;
            EnemiesDefeated = 0;
            Potions = new();
        }

        /// <summary>
        /// Creates a new player with the specific values set and other values as default.
        /// </summary>
        /// <param name="name">The name of the player.</param>
        /// <param name="playerClass">The class of the player.</param>
        /// <param name="maxHP">The max HP of the player.</param>
        /// <param name="currentHP">The current HP of the player.</param>
        /// <param name="maxDamage">The max damage of the player.</param>
        /// <param name="mana">The mana of the player.</param>
        /// <param name="restRecoveryHP">The amount of HP recovered by resting.</param>
        public AbstractPlayer(string name, string playerClass, int maxHP, int currentHP,
            int maxDamage, int mana, int restRecoveryHP) : base(name, maxHP, currentHP, maxDamage)
        {
            PlayerClass = playerClass;
            Mana = mana;
            CurrentGold = PlayerConstants.STARTING_GOLD;
            EnemiesDefeatedSinceLastRest = PlayerConstants.ENEMIES_BETWEEN_RESTS;
            RestRecoveryHP = restRecoveryHP;
            EnemiesDefeated = PlayerConstants.STARTING_ENEMIES_DEFEATED;
            Potions = new();
        }

        /// <summary>
        /// Creates a new player with the specific values set.
        /// </summary>
        /// <param name="name">The name of the player.</param>
        /// <param name="playerClass">The class of the player.</param>
        /// <param name="maxHP">The max HP of the player.</param>
        /// <param name="maxDamage">The max damage of the player.</param>
        /// <param name="mana">The mana of the player.</param>
        /// <param name="currentGold">The current gold the player has.</param>
        /// <param name="enemiesDefeatedSinceLastRest">the number of enemies the player has defeated since the last rest.</param>
        /// <param name="restRecoveryHP">The amount of HP recovered by resting.</param>
        /// <param name="enemiesDefeated">The total number of enemies defeated.</param>
        public AbstractPlayer(string name, string playerClass, int maxHP, int currentHP,
            int maxDamage, int mana, int currentGold, int enemiesDefeatedSinceLastRest,
            int restRecoveryHP, int enemiesDefeated, List<IConsumable> potions) :
            base(name, maxHP, currentHP, maxDamage)
        {
            PlayerClass = playerClass;
            Mana = mana;
            CurrentGold = currentGold;
            EnemiesDefeatedSinceLastRest = enemiesDefeatedSinceLastRest;
            RestRecoveryHP = restRecoveryHP;
            EnemiesDefeated = enemiesDefeated;
            Potions = potions;
        }

        // Abstract methods
        /// <summary>
        /// Deals a random amount of damage to the enemy based on the max damage
        /// </summary>
        /// <param name="enemy">The target to attack</param>
        public abstract void Attack(IAttackable enemy);
        /// <summary>
        /// Resets the player attack value to its default value.
        /// </summary>
        public abstract void ResetAttackValue();

        // Methods

        public override void PrintInformation()
        {
            Console.WriteLine("\nThese are your current stats:\n");
            Console.WriteLine(this);
            Console.WriteLine(MessageConstants.MESSAGE_PRESS_ANY_KEY);
            Console.ReadKey();
        }
        /// <summary>
        /// Method to restore the health of the player by 10 HP. 
        /// If the HP of the player would exceed the max HP of the player 
        /// the HP is instead set to the player max HP.
        /// </summary>
        public void Rest()
        {
            if (EnemiesDefeatedSinceLastRest > PlayerConstants.ENEMIES_BETWEEN_RESTS)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                int recoveredHP;
                if (CurrentHP + RestRecoveryHP > MaxHP)
                {
                    recoveredHP = MaxHP - CurrentHP;
                    CurrentHP = MaxHP;
                }
                else
                {
                    recoveredHP = RestRecoveryHP;
                    CurrentHP += RestRecoveryHP;
                }

                Console.WriteLine("\n" + MessageConstants.MESSAGE_PLAYER_REST_RECOVERY, recoveredHP);
                EnemiesDefeatedSinceLastRest = 0;
                Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", CurrentHP);

                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\n" + MessageConstants.MESSAGE_ENEMIES_BETWEEN_REST + "\n");
            }

            Console.WriteLine(MessageConstants.MESSAGE_PRESS_ANY_KEY);
            Console.ReadKey();
        }

        public void Heal(int amount)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            int healthRestored;

            if (CurrentHP + amount > MaxHP)
            {
                healthRestored = MaxHP - CurrentHP;
                CurrentHP = MaxHP;
            }
            else
            {
                healthRestored = amount;
                CurrentHP += amount;
            }

            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_HEAL, healthRestored);

            Console.ResetColor();
        }

        public void ManaHeal()
        {
            if (Mana > 0)
            {
                Heal(PlayerConstants.MANA_HEALING_AMOUNT);

                Mana -= 5;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(MessageConstants.MESSAGE_PLAYER_CURRENT_HP_AND_MANA + "\n", CurrentHP, Mana);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(MessageConstants.MESSAGE_INSUFFICENT_MANA_TO_HEAL);
            }

            Console.ResetColor();
        }

        public void TakeDamage(int damage)
        {
            int newHP = CurrentHP - damage;

            if (newHP < 0)
            {
                CurrentHP = 0;
            }
            else
            {
                CurrentHP = newHP;
            }
        }
        /// <summary>
        /// Adds a specified amount of gold to the players current gold.
        /// Does nothing if the player recieves a negative amount of gold.
        /// </summary>
        /// <param name="gold">The amount of gold recieved</param>
        public void RecieveGold(int gold)
        {
            if (gold >= 0)
            {
                CurrentGold += gold;
            }
        }
        /// <summary>
        /// Increases the max damage of the player by the specified amount.
        /// </summary>
        /// <param name="amount">The amount to increase the player's max damage by.</param>
        public void IncreaseAttackValue(int amount)
        {
            Console.WriteLine();
            MaxDamage += amount;
        }
        /// <summary>
        /// Increases the amount of enemies defeated since the player last rested by 1.
        /// </summary>
        public void IncreaseEnemiesDefeatedSinceLastRest()
        {
            EnemiesDefeatedSinceLastRest++;
        }
        /// <summary>
        /// Increases the number of enemies defeated by 1.
        /// </summary>
        public void IncreaseEnemiesDefeated()
        {
            EnemiesDefeated++;
        }
        /// <summary>
        /// Returns the amount of potions the player currently has as a string.
        /// </summary>
        public string PotionQuantity()
        {
            StringBuilder stringBuilder = new();

            for (int i = 0; i < PotionConstants.POTION_TYPES.Length; i++)
            {
                string potionType = PotionConstants.POTION_TYPES[i];
                int numPotions = 0;

                foreach (AbstractPotion potion in Potions)
                {
                    if (potion.Name == potionType)
                    {
                        numPotions++;
                    }
                }

                stringBuilder.Append($"{potionType} x {numPotions} - {GetPotionDescription(potionType)}");

                if (!(i == PotionConstants.POTION_TYPES.Length - 1)) // A new line character is not appended
                                                                     // after the last potion.
                {
                    stringBuilder.Append('\n');
                }
            }

            return stringBuilder.ToString();
        }
        /// <summary>
        /// Returns the description of a potion by its name.
        /// Returns an empty string if the name was not found.
        /// </summary>
        /// <param name="potionName">The name of the potion to get the description of.</param>
        /// <returns></returns>
        private string GetPotionDescription(string potionName)
        {
            switch (potionName)
            {
                case PotionConstants.HEALTH_POTION_NAME:
                    return string.Format(
                        PotionConstants.HEALTH_POTION_DESCRIPTION, PotionConstants.HEALTH_POTION_RESTORATION_AMOUNT);

                case PotionConstants.ATTACK_POTION_NAME:
                    return string.Format(
                        PotionConstants.ATTACK_POTION_DESCRIPTION, PotionConstants.ATTACK_POTION_DAMAGE_INCREASE);

                default:
                    return string.Empty;
            }
        }
        /// <summary>
        /// Adds the potion with the specified name to the player's inventory.
        /// Does nothing if the specified potion name is not available.
        /// </summary>
        /// <param name="potionName">The name of the potion to add.</param>
        public void AddPotion(string potionName)
        {
            switch (potionName)
            {
                case PotionConstants.HEALTH_POTION_NAME:
                    Potions.Add(new HealthPotion());
                    break;

                case PotionConstants.ATTACK_POTION_NAME:
                    Potions.Add(new AttackPotion());
                    break;

                // If an invalid potion name is entered
                // nothing happens.
                default:
                    break;
            }
        }

        public override string ToString()
        {
            string[] potionQuantities = PotionQuantity().Split("\n"); // Split at new line character to get lines with 
                                                                      // potion quantities of the potion types.

            StringBuilder potionInformation = new();
            potionInformation.Append("Potions:\n");

            foreach (string potionString in potionQuantities)
            {
                potionInformation.Append($"\t{potionString}\n");
            }

            return
                $"Name:                     {Name}\n" +
                $"Class:                    {PlayerClass}\n" +
                $"Max HP:                   {MaxHP}\n" +
                $"Current HP:               {CurrentHP}\n" +
                $"HP recovered by resting:  {RestRecoveryHP}\n" +
                $"Attack power:             {MaxDamage}\n" +
                $"Mana:                     {Mana}\n" +
                $"Enemies defeated:         {EnemiesDefeated}\n" +
                $"Current gold:             {CurrentGold}\n" +
                potionInformation.ToString();
        }
    }
}

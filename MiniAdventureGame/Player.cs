namespace MiniAdventureGame
{
    internal class Player
    {
        /* The name of the player */
        private string name = "Unknown name";
        /* The player class */
        private string playerClass = "Unknown class";
        /* The max HP of the player */
        private int maxHP = 100;
        /* The current HP of the player */
        private int currentHP = 100;
        /* The maximum amount of damage the player can currently deal */
        private int maxDamage = 1;
        /* The amount of mana the player has */
        private int mana = 1;
        /* The amount of gold the player currently has */
        private int currentGold = 0;
        /* The number of enemies that have been defeated since the player last rested, 
         * starts at 2 so that the player can heal from the start. */
        private int enemiesDefeatedSinceLastRest = 2;
        /* The amount of HP the player recovers from resting */
        private int restRecoveryHP = 1;
        /* The number of enemies defeated */
        private int EnemiesDefeated = 0;

        /*
         * Constructs a new player with the default values set.
         */
        public Player()
        {

        }

        /*
         * Constructs a new player with the specified values.
         */
        public Player(string name, string playerClass, int maxHP,
            int maxDamage, int mana, int restRecoveryHP)
        {
            this.name = name;
            this.playerClass = playerClass;
            this.maxHP = maxHP;
            currentHP = maxHP;
            this.maxDamage = maxDamage;
            this.mana = mana;
            this.restRecoveryHP = restRecoveryHP;
        }

        /*
         * Prints out the stats of the player.
         * The player name
         * The player class.
         * The max HP of the player.
         * The current HP of the player.
         * The attack power of the player.
         * The current gold the player has.
         */
        public void PrintPlayerDescription()
        {
            Console.WriteLine(
                "\nThese are your current stats:\n" +
                $"Name:                     {name}\n" +
                $"Class:                    {playerClass}\n" +
                $"Max HP:                   {maxHP}\n" +
                $"Current HP:               {currentHP}\n" +
                $"HP recovered by resting:  {restRecoveryHP}\n" +
                $"Attack power:             {maxDamage}\n" +
                $"Mana:                     {mana}\n" +
                $"Enemies defeated:         {EnemiesDefeated}\n" +
                $"Current gold:             {currentGold}\n");

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        // Methods

        /*
         * The player attacks the enemy and deals a random amount of damage
         * based on the player's max damage
         */
        public void Attack(Enemy enemy, Random random, string[] attackMessages)
        {
            int damage = random.Next(maxDamage) + 1;
            enemy.TakeDamage(damage);

            string playerAttackMessage;


            if (playerClass == "Warrior" || playerClass == "Mage")
            {
                playerAttackMessage = attackMessages[random.Next(attackMessages.Length)];
            }
            else
            {
                playerAttackMessage = "";
            }

            Console.WriteLine($"You attack the {enemy.GetName()} {playerAttackMessage} " +
                $"and deal {damage} damage.");
            Console.WriteLine($"The {enemy.GetName()} has {enemy.GetCurrentHP()} HP remaining.\n");
        }

        /*
         * Method to restore the health of the player by 10 HP.
         * If the HP of the player would exceed the max HP of the
         * player the HP is instead set to the player max HP.
         */
        public void Rest()
        {
            if (enemiesDefeatedSinceLastRest > 1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                if (currentHP + restRecoveryHP > maxHP)
                {
                    Console.WriteLine($"\nYou rest and recover {maxHP - currentHP} HP.");
                    currentHP = maxHP;
                }
                else
                {
                    Console.WriteLine($"\nYou rest and recover {restRecoveryHP} HP");
                    currentHP += restRecoveryHP;
                }

                enemiesDefeatedSinceLastRest = 0;
                Console.WriteLine($"You now have {currentHP} HP.\n");

                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.WriteLine("\nYou must defeat at least 2 enemies between each rest.\n");
            }

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        /*
         * Adds a specified amount of gold to the players current gold.
         * Does nothing if the player recieves a negative amount of gold.
         */
        public void RecieveGold(int gold)
        {
            if (gold >= 0)
            {
                currentGold += gold;
            }
        }

        /*
        * Decreases the player HP by the specified damage.
        * If the HP of the player would fall below 0, the HP is set to 0.
        */
        public void TakeDamage(int damage)
        {
            int newHP = currentHP - damage;

            if (newHP < 0)
            {
                currentHP = 0;
            }
            else
            {
                currentHP = newHP;
            }
        }

        /*
         * Heals the player by 10 HP and decreases mana by 5 if the player has mana remaining.
         * The player HP cannot be increased above the max HP.
         * Prints out the amount healed for and the players current HP.
         */
        public void Heal()
        {
            if (mana > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                int amountToHeal = 10;

                if (currentHP + amountToHeal > maxHP)
                {
                    Console.WriteLine($"You heal {maxHP - currentHP} HP.");
                    currentHP = maxHP;
                }
                else
                {
                    Console.WriteLine($"You heal {amountToHeal} HP.");
                    currentHP += amountToHeal;
                }

                mana -= 5;
                Console.WriteLine($"You now have {currentHP} HP and {mana} mana.\n");

                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.WriteLine($"Insufficient mana to heal, you have {mana} mana.");
            }
        }

        /*
         * Increases the amount of enemies defeated since the player last rested by 1.
         */
        public void IncreaseEnemiesDefeatedSinceLastRest()
        {
            enemiesDefeatedSinceLastRest++;
        }

        /*
         * Increases the number of enemies defeated by 1.
         */
        public void IncreaseEnemiesDefeated()
        {
            EnemiesDefeated++;
        }

        // Getters

        /*
         * Returns the current HP of the player.
         */
        public int GetCurrentHP()
        {
            return currentHP;
        }

        /*
         * Returns the amount of gold the player currently has.
         */
        public int GetCurrentGold()
        {
            return currentGold;
        }

        /*
         * Returns the max damage of the player.
         */
        public int GetMaxDamage()
        {
            return maxDamage;
        }

        /*
         * Returns the current mana of the player.
         */
        public int GetMana()
        {
            return mana;
        }

        /*
         * Returns the number of enemies defeated by the player.
         */
        public int GetEnemiesDefeated()
        {
            return EnemiesDefeated;
        }

        /*
         * Returns the class of the player.
         */
        public string GetClass()
        {
            return playerClass;
        }
    }
}

namespace MiniAdventureGame
{
    internal class Enemy
    {
        /* Modifier to increase the health and damage of all enemies */
        private static int difficultyModifier = 0;

        /* The name of the enemy */
        private string name = "Unknown enemy";
        /* The current HP of the enemy */
        private int currentHP = 1;
        /* The maximum damage the enemy can deal */
        private int maxDamage = 1;
        /* The maximum gold reward the player can recieve for defeating the enemy */
        private int maxGoldReward = 1;

        /*
         * Constructs a new enemy with the default values set.
         */
        public Enemy()
        {

        }

        /*
         * Constructs a new enemy with the specified values.
         */
        public Enemy(string name, int currentHP, int maxDamage, int maxGoldReward)
        {
            this.name = name;
            this.currentHP = currentHP + difficultyModifier;
            this.maxDamage = maxDamage + difficultyModifier;
            this.maxGoldReward = maxGoldReward + difficultyModifier;
        }

        // Methods

        /*
         * Method to decrease the enemy HP by the damage recieved.
         * If the HP of the enemy would fall below 0, the HP is set to 0.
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
         * The enemy attacks the player and deals a random amount of damage
         * based on the enemy's max damage
         */
        public void Attack(Player player, Random random)
        {
            int damage = random.Next(maxDamage) + 1;
            player.TakeDamage(damage);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"The {name} attacks you " +
                $"and deals {damage} damage.");
            Console.WriteLine($"You have {player.GetCurrentHP()} HP left.\n");
            Console.ForegroundColor = ConsoleColor.White;
        }

        /*
         * Increases the difficulty modifier by 1.
         */
        public static void IncreaseDifficultyModifier()
        {
            difficultyModifier++;
        }

        /*
         * Prints out the current HP, max damage and max gold reward of the enemy.
         */
        public void PrintInformation()
        {
            Console.WriteLine(
                $"\nEnemy information:\n" +
                $"Current HP: {currentHP}\n" +
                $"Max damage: {maxDamage}\n" +
                $"Max gold reward: {maxGoldReward}");
        }

        // Getters

        /*
         * Returns the name of the enemy.
         */
        public string GetName()
        {
            return name;
        }

        /*
         * Returns the current HP of the enemy.
         */
        public int GetCurrentHP()
        {
            return currentHP;
        }

        /*
         * Returns the max gold reward the enemy can give.
         */
        public int GetMaxGoldReward()
        {
            return maxGoldReward;
        }

        /*
         * Returns the max damage the enemy can deal.
         */
        public int GetMaxDamage()
        {
            return maxDamage;
        }
    }
}

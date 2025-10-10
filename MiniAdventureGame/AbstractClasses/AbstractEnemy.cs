using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.AbstractClasses
{
    /// <summary>
    /// Abstract class for all enemies.
    /// </summary>
    internal abstract class AbstractEnemy : AbstractCharacter, IAttackable, ILootable
    {
        // Variables

        /// <summary>
        /// Modifier to increase the health and damage of all enemies.
        /// </summary>
        public static int difficultyModifier = 0;

        // Properties

        /// <summary>
        /// The maximum gold reward the player can recieve for defeating the enemy.
        /// </summary>
        public int MaxGoldReward { get; private set; }

        // Constructors

        /// <summary>
        /// Creates a new player with the specific values set.
        /// </summary>
        /// <param name="name">The name of the enemy</param>
        /// <param name="maxHP">The max HP of the enemy</param>
        /// <param name="maxDamage">The max damage of the enemy</param>
        /// <param name="maxGoldReward">The max gold that can be recieved from defeating the enemy</param>
        public AbstractEnemy(string name, int maxHP, int maxDamage, int maxGoldReward)
            : base(name, maxHP + difficultyModifier, maxHP + difficultyModifier, maxDamage + difficultyModifier)
        {
            MaxGoldReward = maxGoldReward + difficultyModifier;
        }

        // Methods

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
        /// Deals a random amount of damage to the player based on the max damage
        /// </summary>
        /// <param name="player">The target to attack</param>
        public void Attack(IAttackable player)
        {
            int damage = Random.Next(MaxDamage) + 1;
            player.TakeDamage(damage);

            string attackMessage = EnemyConstants.ENEMY_ATTACK_MESSAGES[
                Random.Next(EnemyConstants.ENEMY_ATTACK_MESSAGES.Length)];

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_ATTACK, Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", player.CurrentHP);
            Console.ResetColor();
        }

        public virtual int GoldReward()
        {
            return Random.Next(MaxGoldReward) + 1;
        }

        public override void PrintInformation()
        {
            Console.WriteLine($"\nEnemy information:\n");
            Console.WriteLine(this);
        }

        public override string ToString()
        {
            return
                $"Enemy type:       {Name}\n" +
                $"Current HP:       {CurrentHP}\n" +
                $"Max damage:       {MaxDamage}\n" +
                $"Max gold reward:  {MaxGoldReward}";
        }
    }
}

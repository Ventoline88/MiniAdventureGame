using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.CharacterClasses.EnemyClasses
{
    /// <summary>
    /// Class representing a goblin enemy.
    /// </summary>
    internal class Goblin : AbstractEnemy
    {
        /// <summary>
        /// Creates a new goblin enemy with default values.
        /// </summary>
        public Goblin() : base(
            EnemyConstants.ENEMY_GOBLIN,
            EnemyConstants.ENEMY_GOBLIN_DEFAULT_HP,
            EnemyConstants.ENEMY_GOBLIN_MAX_DAMAGE,
            EnemyConstants.ENEMY_GOBLIN_MAX_GOLD_REWARD)
        {

        }

        public override void Attack(IAttackable player)
        {
            int damage = Random.Next(MaxDamage) + 1;
            player.TakeDamage(damage);

            string attackMessage = EnemyConstants.GOBLIN_ATTACK_MESSAGES[
                Random.Next(EnemyConstants.GOBLIN_ATTACK_MESSAGES.Length)];

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_ATTACK, Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", player.CurrentHP);
            Console.ResetColor();
        }
    }
}

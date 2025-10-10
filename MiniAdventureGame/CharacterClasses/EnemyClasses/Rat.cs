using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.CharacterClasses.EnemyClasses
{
    /// <summary>
    /// Class representing a rat enemy.
    /// </summary>
    internal class Rat : AbstractEnemy
    {
        /// <summary>
        /// Creates a new rat enemy with default values.
        /// </summary>
        public Rat() : base(
            EnemyConstants.ENEMY_RAT,
            EnemyConstants.ENEMY_RAT_DEFAULT_HP,
            EnemyConstants.ENEMY_RAT_MAX_DAMAGE,
            EnemyConstants.ENEMY_RAT_MAX_GOLD_REWARD)
        {

        }

        public override void Attack(IAttackable player)
        {
            int damage = Random.Next(MaxDamage) + 1;
            player.TakeDamage(damage);

            string attackMessage = EnemyConstants.RAT_ATTACK_MESSAGES[
                Random.Next(EnemyConstants.RAT_ATTACK_MESSAGES.Length)];

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_ATTACK, Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", player.CurrentHP);
            Console.ResetColor();
        }
    }
}

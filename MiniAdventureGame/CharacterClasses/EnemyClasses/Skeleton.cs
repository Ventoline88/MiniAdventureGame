using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.CharacterClasses.EnemyClasses
{
    /// <summary>
    /// Class representing a skeleton enemy.
    /// </summary>
    internal class Skeleton : AbstractEnemy
    {
        /// <summary>
        /// Creates a new skeleton enemy with default values.
        /// </summary>
        public Skeleton() : base(
            EnemyConstants.ENEMY_SKELETON,
            EnemyConstants.ENEMY_SKELETON_DEFAULT_HP,
            EnemyConstants.ENEMY_SKELETON_MAX_DAMAGE,
            EnemyConstants.ENEMY_SKELETON_MAX_GOLD_REWARD)
        {

        }

        public override void Attack(IAttackable player)
        {
            int damage = Random.Next(MaxDamage) + 1;
            player.TakeDamage(damage);

            string attackMessage = EnemyConstants.SKELETON_ATTACK_MESSAGES[
                Random.Next(EnemyConstants.SKELETON_ATTACK_MESSAGES.Length)];

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_ATTACK, Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", player.CurrentHP);
            Console.ResetColor();
        }
    }
}

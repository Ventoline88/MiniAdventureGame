using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.CharacterClasses.EnemyClasses
{
    /// <summary>
    /// Class representing a bandit enemy.
    /// </summary>
    internal class Bandit : AbstractEnemy
    {
        /// <summary>
        /// Creates a new bandit enemy with default values.
        /// </summary>
        public Bandit() : base(
            EnemyConstants.ENEMY_BANDIT,
            EnemyConstants.ENEMY_BANDIT_DEFAULT_HP,
            EnemyConstants.ENEMY_BANDIT_MAX_DAMAGE,
            EnemyConstants.ENEMY_BANDIT_MAX_GOLD_REWARD)
        {

        }

        public override void Attack(IAttackable player)
        {
            int damage = Random.Next(MaxDamage) + 1;
            player.TakeDamage(damage);

            string attackMessage = EnemyConstants.BANDIT_ATTACK_MESSAGES[
                Random.Next(EnemyConstants.BANDIT_ATTACK_MESSAGES.Length)];

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_ATTACK, Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_REMAINING_HP + "\n", player.CurrentHP);
            Console.ResetColor();
        }
    }
}

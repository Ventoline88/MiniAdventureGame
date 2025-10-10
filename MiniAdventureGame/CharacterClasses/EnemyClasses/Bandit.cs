using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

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
    }
}

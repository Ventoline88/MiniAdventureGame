using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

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
    }
}

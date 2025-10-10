using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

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
    }
}

using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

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
    }
}

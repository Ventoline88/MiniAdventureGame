namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for enemies.
    /// </summary>
    internal static class EnemyConstants
    {
        /// <summary>
        /// String for the rat enemy.
        /// </summary>
        public const string ENEMY_RAT = "Rat";
        /// <summary>
        /// String for the goblin enemy.
        /// </summary>
        public const string ENEMY_GOBLIN = "Goblin";
        /// <summary>
        /// String for the skeleton enemy.
        /// </summary>
        public const string ENEMY_SKELETON = "Skeleton";
        /// <summary>
        /// String for the bandit enemy.
        /// </summary>
        public const string ENEMY_BANDIT = "Bandit";

        /// <summary>
        /// The default HP for a rat enemy.
        /// </summary>
        public const int ENEMY_RAT_DEFAULT_HP = 5;
        /// <summary>
        /// The default HP for a goblin enemy.
        /// </summary>
        public const int ENEMY_GOBLIN_DEFAULT_HP = 10;
        /// <summary>
        /// The default HP for a skeleton enemy.
        /// </summary>
        public const int ENEMY_SKELETON_DEFAULT_HP = 15;
        /// <summary>
        /// The default HP for a bandit enemy.
        /// </summary>
        public const int ENEMY_BANDIT_DEFAULT_HP = 20;

        /// <summary>
        /// The default max damage for a rat enemy.
        /// </summary>
        public const int ENEMY_RAT_MAX_DAMAGE = 3;
        /// <summary>
        /// The default max damage for a goblin enemy.
        /// </summary>
        public const int ENEMY_GOBLIN_MAX_DAMAGE = 5;
        /// <summary>
        /// The default max damage for a skeleton enemy.
        /// </summary>
        public const int ENEMY_SKELETON_MAX_DAMAGE = 7;
        /// <summary>
        /// The default max damage for a bandit enemy.
        /// </summary>
        public const int ENEMY_BANDIT_MAX_DAMAGE = 20;

        /// <summary>
        /// The maximum gold reward for defeating a rat enemy.
        /// </summary>
        public const int ENEMY_RAT_MAX_GOLD_REWARD = 2;
        /// <summary>
        /// The maximum gold reward for defeating a goblin enemy.
        /// </summary>
        public const int ENEMY_GOBLIN_MAX_GOLD_REWARD = 6;
        /// <summary>
        /// The maximum gold reward for defeating a skeleton enemy.
        /// </summary>
        public const int ENEMY_SKELETON_MAX_GOLD_REWARD = 10;
        /// <summary>
        /// The maximum gold reward for defeating a bandit enemy.
        /// </summary>
        public const int ENEMY_BANDIT_MAX_GOLD_REWARD = 15;

        /// <summary>
        /// The available enemies.
        /// </summary>
        public static readonly string[] AVAILABLE_ENEMIES =
        {
            ENEMY_RAT,
            ENEMY_GOBLIN,
            ENEMY_SKELETON,
            ENEMY_BANDIT
        };

        /// <summary>
        /// The messages that can be displayed when being attacked by a rat.
        /// </summary>
        public static readonly string[] RAT_ATTACK_MESSAGES =
        {
            " with a quick bite ",
            " with a deep bite ",
            " with an infectious bite "
        };
        /// <summary>
        /// The messages that can be displayed when being attacked by a goblin.
        /// </summary>
        public static readonly string[] GOBLIN_ATTACK_MESSAGES =
        {
            " with a dagger stab ",
            " with a wooden branch strike ",
            " with a rock throw "
        };
        /// <summary>
        /// The messages that can be displayed when being attacked by a skeleton.
        /// </summary>
        public static readonly string[] SKELETON_ATTACK_MESSAGES =
        {
            " with a spear stab ",
            " with an arrow shot ",
            " with an axe strike "
        };
        /// <summary>
        /// The messages that can be displayed when being attacked by a bandit.
        /// </summary>
        public static readonly string[] BANDIT_ATTACK_MESSAGES =
        {
            " with a sword slash ",
            " with shield bash ",
            " with a heavy punch ",
        };
    }
}

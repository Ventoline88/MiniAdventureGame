namespace MiniAdventureGame.Constants
{
    /// <summary>
    /// Constants for choosing an action inside combat.
    /// </summary>
    internal static class CombatConstants
    {
        /// <summary>
        /// String for the attack command in combat.
        /// </summary>
        private const string COMBAT_ATTACK = "Attack";
        /// <summary>
        /// String for the heal command in combat.
        /// </summary>
        private const string COMBAT_HEAL = "Heal";
        /// <summary>
        /// String for the use potion command.
        /// </summary>
        private const string COMBAT_USE_POTION = "Potion";
        /// <summary>
        /// String for the run command in combat.
        /// </summary>
        private const string COMBAT_RUN = "Run";
        /// <summary>
        /// The actions available inside of combat.
        /// </summary>
        public static readonly string[] AVAILABLE_COMBAT_OPTIONS =
        {
            COMBAT_ATTACK,
            COMBAT_HEAL,
            COMBAT_USE_POTION,
            COMBAT_RUN
        };
        /// <summary>
        /// The command to attack the enemy.
        /// </summary>
        public const string ATTACK_COMMAND = "attack";
        /// <summary>
        /// The number to attack the enemy as a string.
        /// </summary>
        public const string ATTACK_COMMAND_NUMBER = "1";
        /// <summary>
        /// The command to heal in a battle.
        /// </summary>
        public const string HEAL_COMMAND = "heal";
        /// <summary>
        /// The number to heal in a battle as a string.
        /// </summary>
        public const string HEAL_COMMAND_NUMBER = "2";
        /// <summary>
        /// The command to use a potion.
        /// </summary>
        public const string USE_POTION_COMMAND = "potion";
        /// <summary>
        /// The number to use a potion in battle as a string.
        /// </summary>
        public const string USE_POTION_COMMAND_NUMBER = "3";
        /// <summary>
        /// The command to run from a battle.
        /// </summary>
        public const string RUN_COMMAND = "run";
        /// <summary>
        /// The number to run from a battle as a string.
        /// </summary>
        public const string RUN_COMMAND_NUMBER = "4";
    }
}

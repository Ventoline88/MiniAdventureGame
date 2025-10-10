using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;
using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.CharacterClasses.PlayerClasses
{
    /// <summary>
    /// Class representing a warrior player.
    /// </summary>
    internal class Mage : AbstractPlayer
    {
        // Constructors

        /// <summary>
        /// Creates a new mage player with the default values set.
        /// </summary>
        /// <param name="name">The name of the player.</param>
        public Mage(string name) : base(
            name,
            PlayerConstants.MAGE_CLASS,
            PlayerConstants.MAGE_STARTING_HP,
            PlayerConstants.MAGE_STARTING_HP,
            PlayerConstants.MAGE_STARTING_MAX_DAMAGE,
            PlayerConstants.MAGE_STARTING_MANA,
            PlayerConstants.MAGE_REST_RECOVERY_HP
            )
        {

        }

        /// <summary>
        /// Creates a new mage player with the specified values set.
        /// </summary>
        /// <param name="name">The name of the mage.</param>
        /// <param name="playerClass">The class of the mage.</param>
        /// <param name="maxHP">The max HP of the mage.</param>
        /// <param name="currentHP">The current HP of the mage.</param>
        /// <param name="maxDamage">The max damage of the mage.</param>
        /// <param name="mana">The mana of the mage.</param>
        /// <param name="currentGold">The current gold the mage has.</param>
        /// <param name="enemiesDefeatedSinceLastRest">the number of enemies the mage has defeated since the last rest.</param>
        /// <param name="restRecoveryHP">The amount of HP recovered by resting.</param>
        /// <param name="enemiesDefeated">The total number of enemies defeated.</param>
        /// <param name="potions">The list of potions the mage has.</param>
        public Mage(string name, string playerClass, int maxHP, int currentHP,
            int maxDamage, int mana, int currentGold, int enemiesDefeatedSinceLastRest,
            int restRecoveryHP, int enemiesDefeated, List<IConsumable> potions) : base(
                name, playerClass, maxHP, currentHP, maxDamage, mana, currentGold,
                enemiesDefeatedSinceLastRest, restRecoveryHP, enemiesDefeated, potions)
        {

        }

        // Methods

        public override void Attack(IAttackable enemy)
        {
            int damage = Random.Next(MaxDamage) + 1;
            enemy.TakeDamage(damage);
            string attackMessage = PlayerConstants.MAGE_ATTACK_MESSAGES[
                        Random.Next(PlayerConstants.MAGE_ATTACK_MESSAGES.Length)];

            Console.WriteLine(MessageConstants.MESSAGE_PLAYER_ATTACK, enemy.Name, attackMessage, damage);
            Console.WriteLine(MessageConstants.MESSAGE_ENEMY_REMAINING_HP + "\n", enemy.Name, enemy.CurrentHP);
        }

        public override void ResetAttackValue()
        {
            MaxDamage = PlayerConstants.MAGE_STARTING_MAX_DAMAGE;
        }
    }
}

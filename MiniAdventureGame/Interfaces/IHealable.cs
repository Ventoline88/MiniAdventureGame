namespace MiniAdventureGame.Interfaces
{
    /// <summary>
    /// Interface providing a specification for objects that can heal or be healed in various ways.
    /// </summary>
    internal interface IHealable
    {
        /// <summary>
        /// Heals the player by 10 HP and decreases mana by 5 if the player has mana remaining.
        /// The player HP cannot be increased above the max HP.
        /// Prints out the amount healed for and the players current HP.
        /// </summary>
        void ManaHeal();
        /// <summary>
        /// Heals the player by the specified amount.
        /// </summary>
        /// <param name="amount">The amount to heal.</param>
        void Heal(int amount);
    }
}

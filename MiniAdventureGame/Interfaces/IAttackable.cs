namespace MiniAdventureGame.Interfaces
{
    /// <summary>
    /// Interface providing a specification for objects that can be attacked.
    /// </summary>
    internal interface IAttackable
    {
        // Properties

        /// <summary>
        /// The name of the attackable object.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// The current HP of the attackable object.
        /// </summary>
        int CurrentHP { get; }

        // Methods

        /// <summary>
        /// Decreases the HP by the specified damage. 
        /// If the HP would fall below 0, the HP is set to 0.
        /// </summary>
        /// <param name="damage">The amount of damage recieved.</param>
        void TakeDamage(int damage);
    }
}

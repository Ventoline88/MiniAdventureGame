using MiniAdventureGame.Interfaces;

namespace MiniAdventureGame.AbstractClasses
{
    /// <summary>
    /// Abstract class for potions.
    /// </summary>
    internal abstract class AbstractPotion : IConsumable
    {
        // Properties

        public string Name { get; private set; }
        public string Description { get; private set; }

        // Constructors

        /// <summary>
        /// Creates a new abstract potion with the specified values.
        /// </summary>
        /// <param name="name">The name of the potion.</param>
        /// <param name="description">A description of what the potion does.</param>
        public AbstractPotion(string name, string description)
        {
            Name = name;
            Description = description;
        }

        // Methods

        public abstract void ActivateEffect(AbstractPlayer player);
    }
}

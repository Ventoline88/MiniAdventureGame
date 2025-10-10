using MiniAdventureGame.AbstractClasses;

namespace MiniAdventureGame.Interfaces
{
    /// <summary>
    /// Interface providing a specification for objects that can be consumed.
    /// </summary>
    internal interface IConsumable
    {
        // Properties

        /// <summary>
        /// The name of the consumable item.
        /// </summary>
        string Name { get; }

        // Methods

        /// <summary>
        /// Activates the effect of the consumeable item for the player consuming it.
        /// </summary>
        /// <param name="player">The player consuming the item.</param>
        void ActivateEffect(AbstractPlayer player);
    }
}

namespace MiniAdventureGame.Interfaces
{
    /// <summary>
    /// Interface providing a specification for objects that can be looted.
    /// </summary>
    internal interface ILootable
    {
        /// <summary>
        /// Gets the amount of gold rewarded.
        /// </summary>
        /// <returns>
        /// A random amount of gold based on the max gold reward.
        /// </returns>
        int GoldReward();
    }
}

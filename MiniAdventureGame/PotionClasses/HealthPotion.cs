using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

namespace MiniAdventureGame.PotionClasses
{
    /// <summary>
    /// Class representing a health potion.
    /// </summary>
    internal class HealthPotion : AbstractPotion
    {
        // Constructors

        /// <summary>
        /// Creates a new health potion with the specified values.
        /// </summary>
        public HealthPotion() :
            base(
                PotionConstants.HEALTH_POTION_NAME,
                string.Format(PotionConstants.HEALTH_POTION_DESCRIPTION, PotionConstants.HEALTH_POTION_RESTORATION_AMOUNT))
        {

        }

        // Methods

        public override void ActivateEffect(AbstractPlayer player)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(MessageConstants.MESSAGE_HEALTH_POTION_USED, PotionConstants.HEALTH_POTION_NAME);
            Console.ResetColor();
            player.Heal(PotionConstants.HEALTH_POTION_RESTORATION_AMOUNT);
            Console.WriteLine();
        }
    }
}

using MiniAdventureGame.AbstractClasses;
using MiniAdventureGame.Constants;

namespace MiniAdventureGame.PotionClasses
{
    /// <summary>
    /// Class representing an attack potion.
    /// </summary>
    internal class AttackPotion : AbstractPotion
    {
        // Constructors

        /// <summary>
        /// Creates a new attack potion with the specified values.
        /// </summary>
        public AttackPotion() :
            base(
                PotionConstants.ATTACK_POTION_NAME,
                string.Format(PotionConstants.ATTACK_POTION_DESCRIPTION, PotionConstants.ATTACK_POTION_DAMAGE_INCREASE))
        {

        }

        // Methods

        public override void ActivateEffect(AbstractPlayer player)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(MessageConstants.MESSAGE_ATTACK_POTION_USED, PotionConstants.ATTACK_POTION_NAME);
            Console.ResetColor();
            player.IncreaseAttackValue(PotionConstants.ATTACK_POTION_DAMAGE_INCREASE);
        }
    }
}

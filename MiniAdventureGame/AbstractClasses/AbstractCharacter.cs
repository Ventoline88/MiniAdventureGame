using MiniAdventureGame.Constants;

namespace MiniAdventureGame.AbstractClasses
{
    /// <summary>
    /// Abstract class for all characters.
    /// </summary>
    internal abstract class AbstractCharacter
    {
        // Properties

        /// <summary>
        /// Property to generate random numbers for the character.
        /// </summary>
        public Random Random { get; private set; }
        /// <summary>
        /// The name of the character.
        /// </summary>
        public string Name { get; private set; }
        /// <summary>
        /// The max HP of the character.
        /// </summary>
        public int MaxHP { get; private set; }
        /// <summary>
        /// The current HP of the character.
        /// </summary>
        public int CurrentHP { get; protected set; }
        /// <summary>
        /// The max damage of the character.
        /// </summary>
        public int MaxDamage { get; protected set; }

        // Constructors
        /// <summary>
        /// Creates a new abstract character with default values set.
        /// </summary>
        public AbstractCharacter()
        {
            Random = new();
            Name = CharacterConstants.DEFAULT_NAME;
            MaxHP = CharacterConstants.DEFAULT_CHARACTER_MAX_HP;
            CurrentHP = CharacterConstants.DEFAULT_CHARACTER_CURRENT_HP;
            MaxDamage = CharacterConstants.DEFAULT_CHARACTER_MAX_DAMAGE;
        }

        /// <summary>
        /// Creates a new abstract character with the specific values set.
        /// </summary>
        /// <param name="name">The name of the character.</param>
        /// <param name="maxHP">The max HP of the character.</param>
        /// <param name="currentHP">The current HP of the character.</param>
        /// <param name="maxDamage">The max damage of the character.</param>
        public AbstractCharacter(string name, int maxHP, int currentHP, int maxDamage)
        {
            Random = new();
            Name = name;
            MaxHP = maxHP;
            CurrentHP = currentHP;
            MaxDamage = maxDamage;
        }

        // Abstract methods

        /// <summary>
        /// Prints information related to the character.
        /// </summary>
        public abstract void PrintInformation();

        public abstract override string ToString();
    }
}

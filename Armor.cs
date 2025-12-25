using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Armor : Item
    {
        public int Defense { get; private set; }
        public int StrengthBonus { get; private set; }
        public int IntelligenceBonus { get; private set; }
        public int EnduranceBonus { get; private set; }
        public ArmorType Type { get; private set; }
        public CharacterClass RequiredClass { get; private set; }

        public Armor(int maxStack, string name, string description,
                    int defense, int strengthBonus, int intelligenceBonus, int enduranceBonus,
                    ArmorType type, CharacterClass requiredClass = CharacterClass.Any)
                    : base(maxStack, name, description)
        {
            Defense = Math.Max(0, defense);
            StrengthBonus = Math.Max(0, strengthBonus);
            IntelligenceBonus = Math.Max(0, intelligenceBonus);
            EnduranceBonus = Math.Max(0, enduranceBonus);
            Type = type;
            RequiredClass = requiredClass;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Weapon : Item
    {
        public int BaseDamageBonus { get; private set; }
        public int StrengthBonus { get; private set; }
        public int IntelligenceBonus { get; private set; }
        public CharacterClass RequiredClass { get; private set; }

        public Weapon(int maxStack, string name, string description,
                     int baseDamageBonus, int strengthBonus, int intelligenceBonus,
                     CharacterClass requiredClass = CharacterClass.Any)
                     : base(maxStack, name, description)
        {
            BaseDamageBonus = Math.Max(0, baseDamageBonus);
            StrengthBonus = Math.Max(0, strengthBonus);
            IntelligenceBonus = Math.Max(0, intelligenceBonus);
            RequiredClass = requiredClass;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Weapon warriorSword = new Weapon(1, "Меч воина", "Мощный меч для воинов", 10, 5, 0, CharacterClass.Warrior);

            Armor plateArmor = new Armor(1, "Латный доспех", "Тяжелая броня", 15, 3, 0, 2, ArmorType.Body, CharacterClass.Warrior);

            Armor magicRing = new Armor(1, "Кольцо мага", "Кольцо с магической силой", 0, 0, 5, 0, ArmorType.Ring, CharacterClass.Mage);

            Warrior warrior = new Warrior(100, 10, 5, "Воин", new Inventory());
            warrior.EquipWeapon(warriorSword);
            warrior.EquipArmor(plateArmor);
            warrior.DisplayEquipment();
        }
    }
}

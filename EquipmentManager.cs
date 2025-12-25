using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal static class EquipmentManager
    {

        private static Weapon equippedWeapon;
        private static Dictionary<ArmorType, Armor> equippedArmor = new Dictionary<ArmorType, Armor>();

        static EquipmentManager()
        {
            equippedArmor[ArmorType.Head] = null;
            equippedArmor[ArmorType.Body] = null;
            equippedArmor[ArmorType.Hands] = null;
            equippedArmor[ArmorType.Legs] = null;
            equippedArmor[ArmorType.Boots] = null;
            equippedArmor[ArmorType.Ring] = null;
            equippedArmor[ArmorType.Necklace] = null;
        }

        private static List<Armor> equippedRings = new List<Armor>(2);

        public static int GetArmorPoints()
        {
            int totalDefense = 0;

            foreach (var armor in equippedArmor.Values)
            {
                if (armor != null && armor.Type != ArmorType.Ring && armor.Type != ArmorType.Necklace)
                {
                    totalDefense += armor.Defense;
                }
            }

            return totalDefense;
        }

        public static int GetTotalStrengthBonus()
        {
            int totalStrength = 0;

            if (equippedWeapon != null)
            {
                totalStrength += equippedWeapon.StrengthBonus;
            }

            foreach (var armor in equippedArmor.Values)
            {
                if (armor != null)
                {
                    totalStrength += armor.StrengthBonus;
                }
            }

            foreach (var ring in equippedRings)
            {
                if (ring != null)
                {
                    totalStrength += ring.StrengthBonus;
                }
            }

            return totalStrength;
        }

        public static int GetTotalIntelligenceBonus()
        {
            int totalIntelligence = 0;

            if (equippedWeapon != null)
            {
                totalIntelligence += equippedWeapon.IntelligenceBonus;
            }

            foreach (var armor in equippedArmor.Values)
            {
                if (armor != null)
                {
                    totalIntelligence += armor.IntelligenceBonus;
                }
            }

            foreach (var ring in equippedRings)
            {
                if (ring != null)
                {
                    totalIntelligence += ring.IntelligenceBonus;
                }
            }

            return totalIntelligence;
        }

        public static int GetTotalEnduranceBonus()
        {
            int totalEndurance = 0;

            foreach (var armor in equippedArmor.Values)
            {
                if (armor != null)
                {
                    totalEndurance += armor.EnduranceBonus;
                }
            }

            foreach (var ring in equippedRings)
            {
                if (ring != null)
                {
                    totalEndurance += ring.EnduranceBonus;
                }
            }

            return totalEndurance;
        }

        public static int GetWeaponDamageBonus()
        {
            if (equippedWeapon == null)
            {
                return 0;
            }
            else
            {
                return equippedWeapon.BaseDamageBonus;
            }
        }

        public static EquipmentResult EquipWeapon(Weapon weapon, CharacterClass characterClass)
        {
            if (equippedWeapon != null)
            {
                Console.WriteLine("Ошибка: слот оружия уже занят!");
                return EquipmentResult.SlotOccupied;
            }

            if (weapon.RequiredClass != CharacterClass.Any && weapon.RequiredClass != characterClass)
            {
                Console.WriteLine($"Ошибка: это оружие предназначено для {weapon.RequiredClass}");
                return EquipmentResult.WrongClass;
            }

            equippedWeapon = weapon;
            Console.WriteLine($"Оружие '{weapon.Name}' экипировано!");
            return EquipmentResult.Success;
        }

        public static EquipmentResult EquipArmor(Armor armor, CharacterClass characterClass)
        {
            if (armor.RequiredClass != CharacterClass.Any && armor.RequiredClass != characterClass)
            {
                Console.WriteLine($"Ошибка: эта броня предназначена для {armor.RequiredClass}");
                return EquipmentResult.WrongClass;
            }

            switch (armor.Type)
            {
                case ArmorType.Ring:
                    if (equippedRings.Count >= 2)
                    {
                        Console.WriteLine("Ошибка: оба слота для колец заняты!");
                        return EquipmentResult.SlotOccupied;
                    }
                    equippedRings.Add(armor);
                    Console.WriteLine($"Кольцо '{armor.Name}' экипировано в слот {equippedRings.Count}!");
                    return EquipmentResult.Success;

                case ArmorType.Necklace:
                    if (equippedArmor[ArmorType.Necklace] != null)
                    {
                        Console.WriteLine("Ошибка: слот ожерелья уже занят!");
                        return EquipmentResult.SlotOccupied;
                    }
                    equippedArmor[ArmorType.Necklace] = armor;
                    Console.WriteLine($"Ожерелье '{armor.Name}' экипировано!");
                    return EquipmentResult.Success;

                default:
                    if (equippedArmor[armor.Type] != null)
                    {
                        Console.WriteLine($"Ошибка: слот {armor.Type} уже занят!");
                        return EquipmentResult.SlotOccupied;
                    }
                    equippedArmor[armor.Type] = armor;
                    Console.WriteLine($"Броня '{armor.Name}' экипирована в слот {armor.Type}!");
                    return EquipmentResult.Success;
            }
        }

        public static EquipmentResult UnequipWeapon()
        {
            if (equippedWeapon == null)
            {
                Console.WriteLine("Ошибка: в слоте оружия ничего нет!");
                return EquipmentResult.NoItemToUnequip;
            }

            string weaponName = equippedWeapon.Name;
            equippedWeapon = null;
            Console.WriteLine($"Оружие '{weaponName}' снято!");
            return EquipmentResult.Success;
        }

        public static EquipmentResult UnequipArmor(ArmorType type)
        {
            if (type == ArmorType.Ring)
            {
                Console.WriteLine("Для снятия колец используйте метод UnequipRing");
                return EquipmentResult.WrongSlotType;
            }

            if (type == ArmorType.Necklace)
            {
                Console.WriteLine("Для снятия ожерелья используйте метод UnequipNecklace");
                return EquipmentResult.WrongSlotType;
            }

            if (equippedArmor[type] == null)
            {
                Console.WriteLine($"Ошибка: в слоте {type} ничего нет!");
                return EquipmentResult.NoItemToUnequip;
            }

            string armorName = equippedArmor[type].Name;
            equippedArmor[type] = null;
            Console.WriteLine($"Броня '{armorName}' снята со слота {type}!");
            return EquipmentResult.Success;
        }

        public static EquipmentResult UnequipRing(int slot = 1)
        {
            if (slot < 1 || slot > 2)
            {
                Console.WriteLine("Ошибка: номер слота должен быть 1 или 2!");
                return EquipmentResult.WrongSlotType;
            }

            if (equippedRings.Count < slot)
            {
                Console.WriteLine($"Ошибка: в слоте {slot} кольца нет!");
                return EquipmentResult.NoItemToUnequip;
            }

            string ringName = equippedRings[slot - 1].Name;
            equippedRings.RemoveAt(slot - 1);
            Console.WriteLine($"Кольцо '{ringName}' снято со слота {slot}!");
            return EquipmentResult.Success;
        }

        public static EquipmentResult UnequipNecklace()
        {
            if (equippedArmor[ArmorType.Necklace] == null)
            {
                Console.WriteLine("Ошибка: в слоте ожерелья ничего нет!");
                return EquipmentResult.NoItemToUnequip;
            }

            string necklaceName = equippedArmor[ArmorType.Necklace].Name;
            equippedArmor[ArmorType.Necklace] = null;
            Console.WriteLine($"Ожерелье '{necklaceName}' снято!");
            return EquipmentResult.Success;
        }

        public static void DisplayEquipment()
        {
            Console.WriteLine("\n=== Экипировка ===");

            Console.WriteLine($"Оружие: {equippedWeapon?.Name ?? "Пусто"}");

            Console.WriteLine("\nБроня:");
            foreach (var type in new[] { ArmorType.Head, ArmorType.Body, ArmorType.Hands, ArmorType.Legs, ArmorType.Boots })
            {
                Console.WriteLine($"  {type}: {equippedArmor[type]?.Name ?? "Пусто"}");
            }

            Console.WriteLine("\nКольца:");
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"  Слот {i + 1}: {(i < equippedRings.Count ? equippedRings[i].Name : "Пусто")}");
            }

            Console.WriteLine($"\nОжерелье: {equippedArmor[ArmorType.Necklace]?.Name ?? "Пусто"}");

            Console.WriteLine("\nТекущие бонусы:");
            Console.WriteLine($"  Защита: {GetArmorPoints()}");
            Console.WriteLine($"  Бонус силы: {GetTotalStrengthBonus()}");
            Console.WriteLine($"  Бонус интеллекта: {GetTotalIntelligenceBonus()}");
            Console.WriteLine($"  Бонус выносливости: {GetTotalEnduranceBonus()}");
            Console.WriteLine($"  Бонус урона оружия: {GetWeaponDamageBonus()}");
        }
    }
}



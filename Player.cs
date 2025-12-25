using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal abstract class Player : Character
    {
        private int playerLevel;
        private int currentExperience;
        private const int baseRequiredExperience = 100;
        private int endurance;
        private const int enduranceMultiplier = 5;

        private Inventory inventory;

        public int PlayerLevel
        {
            get { return playerLevel; }
        }

        public int CurrentExperience
        {
            get { return currentExperience; }
        }

        public abstract CharacterClass Class { get; }

        protected Player(int maxHealth, int baseDamage, int endurance, string name, Inventory inventory)
            : base(maxHealth, baseDamage, name)
        {
            this.endurance = endurance;
            this.maxHealth = maxHealth + enduranceMultiplier * endurance;
            playerLevel = 1;
            currentExperience = 0;
            this.inventory = inventory;
        }

        public Player(int maxHealth, int baseDamage, string name, Inventory inventory)
            : base(maxHealth, baseDamage, name)
        {
        }

        public override void ApplyDamage(int damage)
        {
            damage = Math.Max(0, damage - EquipmentManager.GetArmorPoints());
            base.ApplyDamage(damage);
        }

        public void Healing(int additiveHealthPoints)
        {
            health = Math.Min(health + additiveHealthPoints, maxHealth);
        }

        public EquipmentResult EquipWeapon(Weapon weapon)
        {
            return EquipmentManager.EquipWeapon(weapon, Class);
        }

        public EquipmentResult EquipArmor(Armor armor)
        {
            return EquipmentManager.EquipArmor(armor, Class);
        }

        public void DisplayEquipment()
        {
            EquipmentManager.DisplayEquipment();
        }
    }
}

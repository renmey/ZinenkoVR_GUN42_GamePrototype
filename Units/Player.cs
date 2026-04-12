using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Items.EquipItems.Armours;
using GamePrototype.Items.EquipItems.Weapons;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {            
        }

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon) 
            {
                return BaseDamage + weapon.Damage;
            }

            if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem) && rangeItem is RangeWeapon rWeapon)
            {
                Console.WriteLine("Using range weapon");
                return BaseDamage + rWeapon.Damage;
            }

            return BaseDamage;
        }

      


        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                if (items[i] is EconomicItem economicItem) 
                {
                    UseEconomicItem(economicItem);
                    Inventory.TryRemove(items[i]);
                }
            }
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                if (_equipment.TryGetValue(equipItem.Slot, out var existingItem)) //проверка является ли предмет уже экипированным 
                {
                    Console.WriteLine($"You already have {existingItem.Name}");
                    Console.WriteLine($"Replace with {equipItem.Name}?");
                


                var input = Console.ReadLine();
                if (input == "yes")
                {
                    _equipment[equipItem.Slot] = equipItem;

                    Console.WriteLine($"{existingItem.Name} changed to {equipItem.Name}");
                }
                else
                {
                    base.AddItemToInventory(item);
                }
            }
            else
            {
                _equipment.Add(equipItem.Slot, equipItem);

                Console.WriteLine($"{equipItem.Name} was equipped");
            }
         

                    // Item was equipped
                    return;
            }
            base.AddItemToInventory(item);
        }
        
        private void UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion) 
            {
                Health += healthPotion.HealthRestore;
            }
            if (economicItem is Grindstone grindstone) // реализация точильного камня
            {
                if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
                {
                    weapon.Repair(5);
                }
                Inventory.TryRemove(grindstone);
            }
            
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour) 
            {
                damage -= (uint)(damage * (armour.Defence / 100f));
                armour.ReduceDurability(1); // при получении урона вызывается метод и у брони отнимается 1 пункт прочности
                if (armour.Durability <= 0)
                {

                    _equipment.Remove(EquipSlot.Armour);
                    Console.WriteLine("armour is broken");
                }
            }
            return damage;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }
    }
}

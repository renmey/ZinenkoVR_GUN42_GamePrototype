using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems.Weapons
{
    public class Weapon : EquipItem
    {
        public Weapon(uint damage, uint durability, string name) : base(durability, name) => Damage = damage;

        public uint Damage { get; }

        public override EquipSlot Slot => EquipSlot.Weapon;
        
    }
}

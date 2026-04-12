using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems.Armours;
using GamePrototype.Items.EquipItems.Weapons;
using GamePrototype.Units;
using GamePrototype.Utils.Factorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils.HardMode
{
    public class HardUnitFactory : UnitFactory
    {

        public override Unit CreateEnemy() => new Goblin(GameConstants.Goblin, 30, 30, 15);

        public override Unit CreatePlayer(string Name)
        {
            var player = new Player(Name, 50, 50, 10);
            player.AddItemToInventory(new Weapon(10, 15, "Sword"));
            player.AddItemToInventory(new Armour(10, 15, "Armour"));
            player.AddItemToInventory(new RangeWeapon(7, 10, "Bow"));
            player.AddItemToInventory(new Helmet(2, 5, "Helmet"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            player.AddItemToInventory(new Grindstone("Grindstone"));
            return player;
        }
    }
}

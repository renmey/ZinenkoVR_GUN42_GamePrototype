using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Utils.EasyMode;
using GamePrototype.Utils.Factorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils.HardMode
{
    public class HardDungeonFactory : DungeonFactory
    {
        public override DungeonRoom BuildDungeon()
        {
            var enemy = new HardUnitFactory();

            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", enemy.CreateEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone("Stone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone1"));

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }

    }
}

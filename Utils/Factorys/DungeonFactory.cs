using GamePrototype.Dungeon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils.Factorys
{
    public abstract class DungeonFactory
    {
        public abstract DungeonRoom BuildDungeon();
    }
}

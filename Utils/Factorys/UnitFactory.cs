using GamePrototype.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils.Factorys
{
    public abstract class UnitFactory
    {
        public abstract Unit CreatePlayer(string Name);
        public abstract Unit CreateEnemy();
    }
}

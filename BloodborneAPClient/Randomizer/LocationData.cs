using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloodborne_AP.Randomizer
{
    public class LocationData
    {
        // plan what data types are needed
        // An items ID and type
        public class ItemKey 
        {
            public readonly ItemType type;
            public readonly int ID;
            public ItemKey(ItemType type, int ID)
            {
                this.type = type;
                this.ID = ID;
            }
            //second ItemKey definition maybe needed?
        }
        // One way to get an item
        public class ItemLocation { }
        // All ways to get any particular item
        public class ItemLocations { }
        // The different ways of getting an item - 
        public class ItemAccess { }
        // All the information on a specific location
        public class LocationKey { }
        // Different conditions for acquiring an item at a given location
        public class LocationAccess { }

        public enum ItemType
        {
            WEAPON,
            PROTECTOR,
            ACCESORY,
            GOODS,
        }
    }
}

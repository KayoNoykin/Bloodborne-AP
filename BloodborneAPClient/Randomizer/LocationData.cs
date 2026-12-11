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
        public enum ItemType
        {
            WEAPON,
            PROTECTOR,
            ACCESORY,
            GOODS,
        }
        // An items ID and type
        public class ItemKey 
        {
            public readonly ItemType Type;
            public readonly int ID;
            public ItemKey(ItemType Type, int ID)
            {
                this.Type = Type;
                this.ID = ID;
            }
            //second ItemKey definition maybe needed?
        }
        // One way to get an item
        public class ItemLocation { }
        // All ways to get any particular item
        public class ItemLocations { }
        // The different ways of getting an item - 
        public class ItemAccess 
        {
            public enum AccessType
            {
                EVENT,
                ENTITY,
                MATERIAL,
                SHOP_INFINITE,
                SHOP_INFINITE_EVENT,
                MODEL, // may not use
                SPECIAL,
            }
            private readonly HashSet<AccessType> eventTypes = new HashSet<AccessType> { AccessType.EVENT, AccessType.SHOP_INFINITE_EVENT };
            private readonly AccessType Type;
            public readonly int ID;
            public readonly int EventID;
            public ItemAccess(AccessType Type, int ID)
            {
                this.Type = Type;
                this.ID = ID;
                this.EventID = eventTypes.Contains(Type) ? ID : -1;
            }
        }
        // All the information on a specific location
        public class LocationKey { }
        // Different conditions for acquiring an item at a given location
        public class LocationAccess { }
    }
}

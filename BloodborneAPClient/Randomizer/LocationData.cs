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
            Weapon = 0,
            Protector = 1,
            Accessory = 2,
            Goods = 3,
            Gem = 4, // potentially needed for blood gems
            Custom = 5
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
        public class ItemLocation 
        {
            public readonly List<LocationKey> Keys;
            public readonly ItemScope Scope;
            public LocationScope LocScope;
            public ItemLocation(ItemScope Scope)
            {
                this.Keys = new List<LocationKey>();
                this.Scope = Scope;
            }
            public SortedSet<string> GetLocations()
            {
                return new SortedSet<string>(Keys.SelectMany(k => k.Entities.Select(e => e.MapName)).Where(m => m != ""));
            }
            public int? ForcedQuantity { get; set; } // used for the AP part of this
            public int Quantity
            {
                get
                {
                    if (ForcedQuantity.HasValue && ForcedQuantity.Value > 0)
                        return ForcedQuantity.Value;

                    int min = Keys.Select(k => k.Quantity).DefaultIfEmpty().Min();
                    return Math.Max(1, min);
                }
            }
        }
        // All ways to get any particular item
        public class ItemLocations { }
        // The different ways of getting an item - 
        public class ItemScope 
        {
            public enum ScopeType
            {
                EVENT,
                ENTITY,
                MATERIAL,
                SHOP_INFINITE,
                SHOP_INFINITE_EVENT,
                MODEL, // may not use
                SPECIAL,
            }
            private readonly HashSet<ScopeType> eventTypes = new HashSet<ScopeType> { ScopeType.EVENT, ScopeType.SHOP_INFINITE_EVENT };
            private readonly ScopeType Type;
            public readonly int ID;
            public readonly int EventID;
            public ItemScope(ScopeType Type, int ID)
            {
                this.Type = Type;
                this.ID = ID;
                this.EventID = eventTypes.Contains(Type) ? ID : -1;
            }
        }
        // All the information on a specific location
        public class LocationKey 
        {
            public enum LocationType
            {
                LOT, SHOP
            }
            public readonly LocationType Type;
            public readonly int ID;
            //debugging only
            public readonly string Text;
            public readonly List<EntityID> Entities;
            public int Quantity;
            public readonly float Chance; // potentially not needed as we are only doing AP stuff for now
            public readonly LocationKey Base;
            public LocationKey(LocationType Type, int ID, string Text, List<EntityID> Entities, int Quantity, float Chance, LocationKey Base)
            {
                this.Type = Type;
                this.ID = ID;
                this.Text = Text;
                this.Entities = Entities;
                this.Quantity = Quantity;
                this.Chance = Chance;
                this.Base = Base;
                if (Base != null && Base.Type != Type)
                {
                    throw new Exception($"Bad base {Base} for {Text}");
                }
                this.maxSlots = 1;
            }
            public int BaseID
            {
                get
                {
                    return Base == null ? ID : Base.ID;
                }
            }
            private int maxSlots;
            public int MaxSlots
            {
                get
                {
                    if (Base != null)
                    {
                        return Base.maxSlots;
                    }
                    return maxSlots;
                }
                set
                {
                    if (Type == LocationType.SHOP || Base != null)
                    {
                        throw new Exception($"{this} can have no properties - not base lot");
                    }
                    if (value < 1)
                    {
                        throw new Exception($"Cannot set {this} to {value} slots");
                    }
                    maxSlots = value;
                }
            }

        }
        // Different conditions for acquiring an item at a given location
        public class LocationScope { }
        public class EntityID { }
    }
}

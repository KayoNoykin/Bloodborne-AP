using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static SoulsIds.GameSpec;

namespace Bloodborne_AP.Randomizer
{
    public class LocationData
        // IComperables may need to be added to most of this
    {
        // Dictionarys
        // Location info for all items
        public readonly SortedDictionary<ItemKey, ItemLocations> Items = new();
        //Index of locations by availability
        public readonly SortedDictionary<LocationScope, List<ItemLocKey>> Locations = new();
        //Boss entity to flag mapping - maybe not needed?
        public Dictionary<uint, uint> BossFlags = new();

        // methods
        public LocationData() { }

        public ItemLocation AddLocations(ItemKey item, ItemScope scope, LocationScope locScope, IEnumerable<Location> locs)
        {
            if (!Items.TryGetValue(item, out ItemLocations itemLocs))
            {
                Items[item] = itemLocs = new ItemLocations();
            }
            if (!itemLocs.Locations.TryGetValue(locScope, out ItemLocation itemLoc))
            {
                itemLocs.Locations[locScope] = itemLoc = new ItemLocation(item, scope, locScope);
            }
            itemLoc.Locs.AddRange(locs);
            if (!Locations.TryGetValue(locScope, out List<ItemLocKey> keys))
            {
                Locations[locScope] = keys = new List<ItemLocKey>();
            }
            keys.Add(itemLoc.Key);
            return itemLoc;
        }

        public ItemLocation AddLocationlessItem(ItemKey item)
        {
            LocationScope locScope = MakeSpecialScope();
            ItemScope scope = new ItemScope(ScopeType.Special, locScope.UniqueID);
            if (!Items.ContainsKey(item))
            {
                // must be done after all locations for an item are added
                Items[item] = new ItemLocations();
                Items[item].Unique = true;
            }
            return AddLocations(item, scope, locScope, Array.Empty<Location>());
        }

        private int specialScopeId = 1;
        private LocationScope MakeSpecialScope()
        {
            return new LocationScope(FromGame.BB, ScopeType.Special, specialScopeId++, new SortedSet<int>(), new SortedSet<int>(), false);
        }

        public ItemLocation this[ItemLocKey key] => Items[key.Item].Locations[key.Scope];

        public ItemLocation GetItemLoc(ItemLocKey key)
        {
            if (!Items.TryGetValue(key.Item, out ItemLocations locs))
            {
                throw new Exception($"Internal error: {key.Item} has no known locations");
            }
            if (!locs.Locations.TryGetValue(key.Scope, out ItemLocation loc))
            {
                throw new Exception($"Internal error: {key.Item} has no locations for {key.Scope}");
            }
            return loc;
        }

        public List<ItemLocKey> GetBaseItemLocs(LocationScope scope)
        {
            Func<ItemLocKey, bool> isTarget = targetKey => GetItemLoc(targetKey).Locs.Any(k => k.OtherBase == null);
            List<ItemLocKey> bases = Locations[scope].Where(isTarget).ToList();
            if (bases.Count() == 0)
            {
                return new List<ItemLocKey> { Locations[scope][0] };
            }
            return bases;
        }

        // Location / Item types
        // One way to get an item
        public class ItemLocation
        {
            public readonly ItemKey Item;
            public readonly List<Location> Locs;
            public readonly ItemScope Scope;
            public LocationScope LocScope;
            public bool DLC { get; set; }
            public bool CreateLocation { get; set; }
            public AreaSilo Silo { get; set; } = AreaSilo.Default;
            public string ItemName { get; set; }
            internal ItemLocation(ItemKey item, ItemScope Scope, LocationScope LocScope)
            {
                Item = item;
                Locs = new List<Location>();
                this.Scope = Scope;
                this.LocScope = LocScope;
            }
            public ItemLocKey Key => new ItemLocKey(Item, LocScope);
            public SortedSet<string> GetLocations()
            {
                return new SortedSet<string>(Locs.SelectMany(k => k.Entities.Select(e => e.MapName)).Where(m => m != ""));
            }
            public int? ForcedQuantity { get; set; } // used for the AP part of this
            public int Quantity // should work, double check later
            {
                get
                {
                    if (ForcedQuantity.HasValue && ForcedQuantity.Value > 0)
                        return ForcedQuantity.Value;

                    return Math.Max(1, Locs.Select(k => k.Quantity).DefaultIfEmpty().Min());
                }
            }
        }
        // All ways to get any particular item
        public class ItemLocations 
        {
            public readonly SortedDictionary<LocationScope, ItemLocation> Locations;
            public bool Unique { get; set; }
            public ItemLocations()
            {
                Locations = new();
                Unique = false;
            }
        }

        // Silos
        // not entirely sure how much is needed for ap only
        public enum AreaSiloType
        {
            None,
            DLC,
            Region,
        }
        // Index is index in region list ///look harder
        public record AreaSilo(AreaSiloType Type, int Index, string Name = null)
        {
            public static readonly AreaSilo Default = new AreaSilo(AreaSiloType.None, 0);
            public static AreaSilo ForDlc(bool dlc) => new AreaSilo(AreaSiloType.DLC, dlc ? 1 : 0, dlc ? "dlc" : "base");
            public bool IsDefault() => Type == AreaSiloType.None;
            public bool IsBaseGame() => Type == AreaSiloType.DLC && Index == 0;
            public bool IsDlc() => Type == AreaSiloType.DLC && Index == 1;
        }
        // maybe even less needed
        public enum ItemSiloType
        {
            None,
            Manual,
            WeaponType,
            ArmorType,
        }
        public record ItemSilo(ItemSiloType Type, int Index, string Name = null)
        {
            public static readonly ItemSilo Default = new ItemSilo(ItemSiloType.None, 0);
            public bool IsDefault() => Type == ItemSiloType.None;
        }

        // Keys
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
            public bool Equals(ItemKey o) => o != null && Type == o.Type && ID == o.ID;
        }

        // Different conditions for acquiring an item at a given location
        public class LocationScope
        {
            public readonly ScopeType Type;
            // event / entity / material ID
            public readonly int UniqueID;
            public readonly SortedSet<int> ShopIDs;
            public readonly SortedSet<int> ModelLots;
            public readonly bool OnlyShops;
            public readonly string IDStr;
            public LocationScope(FromGame game, ScopeType Type, int UniqueID, SortedSet<int> ShopIDs, SortedSet<int> ModelLots, bool OnlyShops)
            {
                this.Type = Type;
                this.UniqueID = UniqueID;
                this.ShopIDs = ShopIDs;
                this.ModelLots = ModelLots;
                this.OnlyShops = OnlyShops;
                int id = UniqueID;
                // Group shops
                if (OnlyShops)
                {
                    id = -1;
                }
                IDStr = $"{(int)Type}:{id}:{string.Join(",", ShopIDs)}:{string.Join(",", ModelLots)}";
            }
        }
        public enum ScopeType
        {
            Event,
            Entity,
            Material,
            ShopInfinite,
            ShopInfiniteEvent,
            Model, // may not use
            Special,
            Asset,
        }
        // The different ways of getting an item
        public class ItemScope
        {
            private readonly HashSet<ScopeType> eventTypes = new HashSet<ScopeType> { ScopeType.Event, ScopeType.ShopInfiniteEvent };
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
        public class ItemLocKey
        {
            public readonly ItemKey Item;
            public readonly LocationScope Scope;
            public ItemLocKey(ItemKey Item, LocationScope Scope)
            {
                this.Item = Item;
                this.Scope = Scope;
            }
        }
        // All the information on a specific location
        public class Location
        {
            public enum LocationType
            {
                Lot, Shop, External
            }
            public readonly LocationType Type;
            public readonly int ID;
            //debugging only
            public readonly string Text;
            public readonly List<Entity> Entities;
            public int Quantity;
            public readonly float Chance; // potentially not needed as we are only doing AP stuff for now
            public readonly string Subtype; // maybe not needed?
            public readonly long ExternalID;
            public readonly Location OtherBase;
            public Location(
                LocationType Type, int ID, string Text,
                List<Entity> Entities, int Quantity, float Chance, Location OtherBase, string Subtype = null, long ExternalID = 0)
            {
                this.Type = Type;
                this.ID = ID;
                this.Text = Text;
                this.Entities = Entities;
                this.Quantity = Quantity;
                this.Chance = Chance;
                this.OtherBase = OtherBase;
                this.Subtype = Subtype;
                this.ExternalID = ExternalID;
                if (OtherBase != null && OtherBase.Type != Type)
                {
                    throw new Exception($"Bad base {OtherBase} for {Text}");
                }
                _maxSlots = 1;
            }
            public int BaseID => BaseLocation.ID;
            public Location BaseLocation => OtherBase ?? this;
            private int _maxSlots;
            public int MaxSlots
            {
                get
                {
                    if (OtherBase != null)
                    {
                        return OtherBase._maxSlots;
                    }
                    return _maxSlots;
                }
                set
                {
                    if (Type == LocationType.Shop || OtherBase != null)
                    {
                        throw new Exception($"{this} can have no properties - not base lot");
                    }
                    if (value < 1)
                    {
                        throw new Exception($"Cannot set {this} to {value} slots");
                    }
                    _maxSlots = value;
                }
            }
            public string ParamName
            {
                get
                {
                    if (Type == LocationType.External) throw new Exception($"Eternal location has no param: {this}");
                    return (Type == LocationType.Lot ? "ItemLotParam" : "ShopLineupParam") + (Subtype == null ? "" : $"_{Subtype}");
                }
            }

        }
        // look over ALL of this bit again
        public class Entity // we will delay as much as possible with anything to do with entities but this is needed for now
        {
            public string Name { get; set; }
            public string MapName { get; set; }
            public uint EntityID { get; set; }
            public int CharaInitID { get; set; }
            // Internal
            public int NPCParamID { get; set; }
            public int AssetID { get; set; }
            public List<uint> GroupIDs { get; set; }
            public string Type { get; set; }
            public Vector3? Position { get; set; }
            public int NameID { get; set; }
            public int TalkID { get; set; }
            // Covers _01 and _02 maps, may be needed for bloodborne, remove later if not
            public string OriginalMapName { get; set; }

            public Entity() { }
            public Entity(
                string MapName, string Name,
                uint EntityID = 0, int NPCParamID = -1, int CharaInitID = 1, List<uint> GroupIDs = null,
                string Type = null)
            {
                this.MapName = MapName;
                this.Name = Name;
                this.EntityID = EntityID;
                this.NPCParamID = NPCParamID;
                this.CharaInitID = CharaInitID;
                this.GroupIDs = GroupIDs;
                this.Type = Type;
            }
            public List<uint> GetEntityIDs()
            {
                List<uint> ids = new();
                if (EntityID > 0)
                {
                    ids.Add(EntityID);
                }
                if (GroupIDs != null)
                {
                    ids.AddRange(GroupIDs);
                }
                return ids;
            }
            public string ModelName
            {
                get
                {
                    int sepIndex = Name.LastIndexOf('_');
                    if (MapName == "" || sepIndex <= 0) return null;
                    string name = Name;
                    if (name.StartsWith("m") && name.Contains("-")) // this bit may not be needed? ER only?
                    {
                        name = name.Split('-')[1];
                        sepIndex = name.LastIndexOf('_');
                    }
                    return name.Substring(0, sepIndex);
                }
            }
            public int GetModelID()
            {
                string model = ModelName;
                if (model == null) return -1;
                else if (model.StartsWith("c")) return int.Parse(model.Substring(1));
                else if (model.StartsWith("AEG")) return int.Parse(model.Substring(3, 3) + model.Substring(7, 3));
                return -1;
            }
            public Entity DeepCopy()
            {
                Entity other = (Entity)MemberwiseClone();
                other.GroupIDs = GroupIDs?.ToList();
                return other;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SoulsFormats;
using static Bloodborne_AP.Randomizer.LocationData;
using static Bloodborne_AP.Randomizer.LocationData.Location;
using static Bloodborne_AP.Randomizer.LocationData.ItemScope;
using static Bloodborne_AP.Randomizer.Utility;

namespace Bloodborne_AP.Randomizer
{
    public class LocationScraper
    {
        private static SortedDictionary<int, string> shopSplits = new SortedDictionary<int, string> { }; // fill in later

        private static readonly Dictionary<int, int> shopEsds = new Dictionary<int, int> { }; // fill in later

        private readonly GameData game;
        private bool logUnused;
        private bool addUnused;

        public LocationScraper(GameData game)
        {
            this.game = game;
            logUnused = false;
            addUnused = false;
        }

        private static int GetShopType(int shopID)
        {
            int shopType = 1;
            foreach (KeyValuePair<int, string> entry in shopSplits)
            {
                if (entry.Key > shopID)
                {
                    break;
                }
                shopType = entry.Key;
            }
            return shopType;
        }

        public LocationData FindItems()
        {
            ItemLocs allLocs = FindItemLocs();
            SortedDictionary<int, List<Entity>> usedItemLots = allLocs.usedItemLots;
            SortedDictionary<int, List<Entity>> usedBaseShops = allLocs.usedBaseShops;

            PARAM shops = game.Param("ShopLineupParam");
            PARAM itemLots = game.Param("ItemLotParam");
            PARAM materials = game.Param("EquipMtrlSetParam");

            // Create lots
            int baseEvent = 52500960; //Unsure what this event number is - just an event large enough to not interfere with vanilla ones?
            foreach (KeyValuePair<int, int> toCreate in allLocs.baseLotsToCreate)
            {
                PARAM.Row baseRow = itemLots[toCreate.Value];
                int newLot = toCreate.Key;
                PARAM.Row row = itemLots[newLot];
                if (row == null)
                {
                    row = game.AddRow("ItemLotParam", newLot);
                    foreach (PARAM.Cell newCell in row.Cells)
                    {
                        newCell.Value = baseRow[newCell.Def.InternalName].Value;
                    }
                }
                row["getItemFlagId"].Value = baseEvent;
                baseEvent++;
            }

            SortedDictionary<ItemKey, Dictionary<ItemScope, List<Location>>> locations = new();

            Location prevLocation = null;
            foreach (KeyValuePair<int, List<Entity>> entry in usedItemLots)
            {
                int itemLot = entry.Key;
                if (prevLocation != null)
                {
                    prevLocation.MaxSlots = Math.Max(Math.Min(itemLot - prevLocation.ID - 1, 8), 1);
                    if (prevLocation.MaxSlots < 1)
                    {
                        Console.WriteLine($"XX Overlapping slots at {itemLot}");
                    }
                    prevLocation = null;
                }
                List<Entity> entities = entry.Value;
                string locs = string.Join(", ", entities.Select(e => game.EntityName(e, true) + (e.MapName == "" ? "" : " " + e.MapName)));
                if (itemLots[itemLot] == null)
                {
                    string text = game.LotName(itemLot);
                    if (logUnused) Console.WriteLine($"MISSING connected item lot!! {itemLot}: {text} @ {locs}");
                    continue;
                }
                Location baseLocation = null;
                while (itemLots[itemLot] != null)
                {
                    bool isBase = itemLot == entry.Key;
                    string text = game.LotName(itemLot);

                    PARAM.Row row = itemLots[itemLot];
                    int eventFlag = (int)row["getItemFlagId"].Value;
                    int totalPoints = 0;
                    for (int i = 1; i <= 8; i++)
                    {
                        totalPoints += (ushort)row[$"lotItemBasePoint0{i}"].Value;
                    }
                    List<string> itemLotOutput = new List<string>();
                    for (int i = 1; i <= 8; i++)
                    {
                        int id = (int)row[$"lotItemId0{i}"].Value;
                        if (id != 0)
                        {
                            uint type = (uint)(int)row[$"lotItemCategory0{i}"].Value;
                            int points = (ushort)row[$"lotItemBasePoint0{i}"].Value;
                            int quantity = (ushort)row[$"lotItemNum0{i}"].Value;
                            if (type == 0xFFFFFFFF) continue;
                            ItemKey item = new ItemKey(game.LotItemTypes[type], id);
                            string itemText = $"{itemLot}[{locs}]";
                            List<string> lotInfo = new List<string>();
                            if (quantity > 1)
                            {
                                lotInfo.Add($"{quantity}x");
                            }
                            if (points != totalPoints)
                            {
                                lotInfo.Add($"{100.0 * points / totalPoints:0.##}%");
                            }
                            PARAM.Row itemRow = game.Item(item);
                            if (itemRow != null && item.Type == ItemType.Goods && (byte)itemRow["goodsType"].Value == 7)
                            {
                                // Items which are not shown in inventory, but having them still does something.
                                lotInfo.Add("(hidden)");
                            }
                            itemLotOutput.Add($"{game.Name(item)} " + string.Join(" ", lotInfo));
                            if (lotInfo.Count() > 0)
                            {
                                itemText += $" {string.Join(", ", lotInfo)}";
                            }
                            if (quantity <= 0)
                            {
                                Console.WriteLine($"XX There is 0! of {itemText}");
                            }
                            ItemScope scope;
                            if (eventFlag != -1)
                            {
                                if (equivalentEvents.ContainsKey(eventFlag))
                                {
                                    eventFlag = equivalentEvents[eventFlag];
                                }
                                scope = new ItemScope(ScopeType.Event, eventFlag);
                                if (points != totalPoints)
                                {
                                    Console.WriteLine($"Has event flag? But random? {itemText}");
                                }
                            }
                            else
                            {
                                if (entities.Count() == 1 && entityItemLots.ContainsKey(entities[0].EntityID) && entityItemLots[entities[0].EntityID] == entry.Key)
                                {
                                    scope = new ItemScope(ScopeType.Entity, (int)entities[0].EntityID);
                                }
                                // nonRespawningEntities may be completely unneeded
                                //else if (entities.All(e => nonRespawningEntities.Contains(e.EntityID)))
                                //{
                                //    scope = new ItemScope(ScopeType.Entity, (int)entities.Select(e => e.EntityID).Min());
                                //}
                                else
                                {
                                    int model = entities.Select(e => e.GetModelID()).Min();
                                    if (model == -1 || points == totalPoints)
                                    {
                                        if (logUnused)
                                        {
                                            Console.WriteLine($"XX Item {game.Name(item)} {itemLot} has no associated event, but is garunteed or global: {itemText}");
                                        }
                                        continue;
                                    }
                                    scope = new ItemScope(ScopeType.Model, model);
                                }
                            }
                            float chance = (float)points / totalPoints;
                            Location location = new Location(LocationType.Lot, itemLot, itemText, entities, quantity, chance, baseLocation);
                            AddMultiNest(locations, item, scope, location);
                            if (baseLocation == null)
                            {
                                baseLocation = location;
                            }
                        }
                    }
                    string lotOutput = string.Join(", ", itemLotOutput);
                    bool simple = false;
                    string text2;
                    if (simple)
                    {
                        SortedSet<string> areas = new SortedSet<string>(entities.Select(e => game.LocationNames[e.MapName]));
                        SortedSet<string> models = new SortedSet<string>(entities.Select(e => e.Name.StartsWith("o") ? "Treasure" : game.EntityName(e))); // is this just treasure carp?
                        text2 = $"{string.Join(", ", models)}: {string.Join(", ", areas)}";
                        if (models.All(x => x == "unknown")) { text2 = "Unused/Unknown"; }
                        if (models.All(x => x == "Unused NPC")) { text2 = "Unused NPC"; }
                        else if (models.Any(x => x == "Unused NPC")) { models.Remove("Unused NPC"); if (areas.Count > 1) areas.Remove("Global"); text2 = $"{string.Join(", ", models)}: {string.Join(", ", areas)}"; }
                    }
                    else
                    {
                        SortedSet<string> models = new SortedSet<string>(entities.Select(e => game.EntityName(e, true) + (e.MapName == "" ? "" : $" in {e.MapName}")));
                        text2 = $"{string.Join(", ", models)}";
                    }

                    //if (itemLot == 2014) break; //this may be sekiro specific, commenting out for now

                    // resource drops, potentially not needed. maybe could be used for blood vials?
                    if ((byte)row["isProgressOffset"].Value == 1)
                    {
                        int curOffset = itemLot % 100;
                        int curBase = itemLot / 100 * 100;
                        int offset;
                        for (offset = curOffset + 10; offset <= 50; offset += 10)
                        {
                            PARAM.Row offRow = itemLots[curBase + offset];
                            if (offRow != null && (byte)offRow["isProgressOffset"].Value == 1)
                            {
                                break;
                            }
                        }
                        if (offset <= 50)
                        {
                            itemLot = curBase + offset;
                        }
                        else
                        {
                            itemLot++;
                        }
                    }
                    else
                    {
                        itemLot++;
                    }
                }
                prevLocation = baseLocation;
            }
            if (prevLocation != null)
            {
                prevLocation.MaxSlots = 5;
            }
            SortedDictionary<int, List<string>> qwcs = new SortedDictionary<int, List<string>>();
            Dictionary<int, Location> baseShops = new Dictionary<int, Location>();
            foreach (PARAM.Row row in shops.Rows) // this whole loop may need to change based on bloodborne shops
            {
                int shopID = (int)row.ID;
                int baseShop = GetShopType(shopID);
                string shopName = shopSplits[baseShop];
                if (shopName == null)
                {
                    if (!addUnused) continue;
                    shopName = "Unknown shop";
                }
                if (shopID >= 9000000) continue; // figure out what this ID is
                int qwc = (int)row["flagId_forRelease"].Value;

                int type = (byte)row["equipType"].Value;
                int id = (int)row["equipId"].Value;
                int quantity = (int)row["sellQuantity"].Value;
                int eventFlag = (int)row["eventFlag"].Value;
                int material = (int)row["mtrlId"].Value;
                int value = (int)row["Value"].Value;
                float priceRate = (float)row["value_Magnification"].Value; // Merchant ticket related? prob unneeded for bloodborne
                string quantityText = quantity == -1 ? "" : $" ({quantity})";
                string qwcText = qwc == -1 ? "" : $" {game.QwcName(qwc)}";
                string costText = "";
                ItemKey item = new ItemKey(game.ShopItemTypes[type], id);
                if (material != -1)
                {
                    PARAM.Row matRow = materials[material];
                    int materialQuant = (sbyte)matRow["itemNum01"].Value;
                    int materialItem = (int)matRow["materialId01"].Value;
                    costText = $" for {materialQuant} {game.Name(new ItemKey(ItemType.Goods, materialItem))}";
                }
                if (value != 0 || costText == "")
                {
                    int actualCost = value;
                    if (actualCost == -1)
                    {
                        actualCost = (int)game.Item(item)["sellValue"].Value;
                    }
                    if (priceRate != 0) actualCost = (int)(actualCost * priceRate);
                    costText = costText == "" ? $" for {actualCost} echoes" : $"{costText} and {actualCost} echoes";
                }
                string shopText = $"{shopName}{qwcText}{quantityText}{costText} - event {eventFlag}";
                string text = $"{shopID}[{shopText}]";
                Location location = new Location(
                    LocationType.Shop, shopID, text,
                    usedBaseShops.ContainsKey(baseShop) ? usedBaseShops[baseShop] : new List<Entity>(),
                    quantity,
                    1,
                    null);
                if (shopID == baseShop)
                {
                    baseShops[baseShop] = location;
                }
                ItemScope scope;
                AddMulti(qwcs, qwc, $"{game.Name(item)}: {text}");
                if (eventFlag != -1)
                {
                    if (equivalentEvents.ContainsKey(eventFlag))
                    {
                        eventFlag = equivalentEvents[eventFlag];
                    }
                    if (quantity <= 0)
                    {
                        Console.WriteLine($"XX No quantity for event flag shop entry {text}");
                    }
                    ScopeType scopeType = ScopeType.Event;
                    if (restrictiveQwcs.Contains(qwc))
                    {
                        // If item becomes unavaiable at some point, it returns in infinite form - this should not happen?
                        scopeType = ScopeType.ShopInfiniteEvent;
                    }
                    scope = new ItemScope(scopeType, eventFlag);
                }
                else if (material != -1)
                {
                    int materialItem = (int)materials[material]["materialId01"].Value;
                    scope = new ItemScope(ScopeType.Material, materialItem);
                }
                else
                {
                    scope = new ItemScope(ScopeType.ShopInfinite, -1);
                }
                AddMultiNest(locations, item, scope, location);
            }
            // Merge infinite and finite shops.
            ItemScope infiniteKey = new ItemScope(ScopeType.ShopInfinite, -1);
            foreach (Dictionary<ItemScope, List<Location>> itemLocs in locations.Values)
            {
                foreach ((ItemScope scope, List<Location> restrict) in itemLocs.ToList())
                {
                    if (scope.Type != ScopeType.ShopInfiniteEvent) continue;
                    if (itemLocs.ContainsKey(infiniteKey))
                    {
                        // combine infinite shops into event
                        List<Location> infinite = itemLocs[infiniteKey];
                        restrict.AddRange(infinite);
                        itemLocs.Remove(infiniteKey);
                    }
                    else
                    {
                        Console.WriteLine($"XX: No 1:1 match between event shops and infinite shops for {restrict}");
                        // No infinite shops, turn this into a regular event shop. (Doesn't happen in base ds3 - does it happen in bloodborne?)
                        ItemScope eventScope = new ItemScope(ScopeType.Event, scope.ID);
                        itemLocs[eventScope] = restrict;
                        itemLocs.Remove(scope);
                    }
                }
            }

            LocationData data = new LocationData();
            //data.NewEntityLots = allLocs.newEntityLots; // should be sekiro specific, so unneeded for bloodborne. leaving here commented out for now

            // Find all location scopes
            List<ScopeType> uniqueTypes = new List<ScopeType> { ScopeType.Event, ScopeType.Entity, ScopeType.Material };
            foreach (KeyValuePair<ItemKey, Dictionary<ItemScope, List<Location>>> entry in locations)
            {
                int unique = 0;
                foreach (KeyValuePair<ItemScope, List<Location>> entry2 in entry.Value)
                {
                    ItemScope scope = entry2.Key;
                    List<Location> locKeys = entry2.Value;
                    int id = uniqueTypes.Contains(scope.Type) ? scope.ID : -1;
                    unique = unique == -1 ? -1 : (id == -1 ? -1 : unique + 1);
                    SortedSet<int> shopIds = new SortedSet<int>(locKeys.Where(k => k.Type == LocationType.Shop).Select(k => GetShopType(k.ID)));
                    SortedSet<int> shopQwcs = new SortedSet<int>(locKeys.Where(k => k.Type == LocationType.Shop).Select(k => (int)shops[k.ID]["flagId_forRelease"].Value)
                        .Select(qwc => equivalentEvents.ContainsKey(qwc) ? equivalentEvents[qwc] : qwc)
                        .Where(qwc => qwc != -1 && !restrictiveQwcs.Contains(qwc)));
                    SortedSet<int> allShop = new SortedSet<int>(shopIds.Union(shopQwcs));
                    if (shopIds.Count() + shopQwcs.Count() != allShop.Count())
                    {
                        Console.WriteLine($"XX Overlapping qwc/shop ids for location {scope}");
                    }
                    SortedSet<int> modelBase = scope.Type == ScopeType.Model ? new SortedSet<int>(locKeys.Select(k => k.BaseID)) : new SortedSet<int>();
                    bool onlyShops = locKeys.All(k => k.Type == LocationType.Shop) && allShop.Count() > 0;
                    LocationScope locationScope = new LocationScope(SoulsIds.GameSpec.FromGame.BB, scope.Type, id, allShop, modelBase, onlyShops);
                    data.AddLocations(entry.Key, scope, locationScope, locKeys);
                }
                if (data.Items.TryGetValue(entry.Key, out ItemLocations itemLocs))
                {
                    itemLocs.Unique = unique > 0;
                }
            }

            if (logUnused)
            {
                Console.WriteLine("---------------------------------------------------------------------------");
                foreach (KeyValuePair<ItemKey, string> entry in game.Names())
                {
                    ItemKey item = entry.Key;
                    if (item.Type == 0)
                    {
                        item = new ItemKey(item.Type, item.ID - (item.ID % 10000));
                    }
                    if (!data.Items.ContainsKey(item))
                    {
                        Console.WriteLine($"Unused item {item.Type}-{entry.Key.ID}: {entry.Value}");
                    }
                }
            }
            return data;
        }

        private class ItemLocs
        {
            public SortedDictionary<int, List<Entity>> usedItemLots { get; set; }
            public SortedDictionary<int, List<Entity>> usedBaseShops { get; set; }
            public Dictionary<int, int> baseLotsToCreate { get; set; }
            //public Dictionary<uint, int> newEntityLots { get; set; } // think sekiro only, so unneeded
        }

        private ItemLocs FindItemLocs() { };

        private static readonly HashSet<uint> nonRespawningEntities = new() { }; // this might be completely unneeded

        public static readonly Dictionary<int, int> equivalentEvents = new Dictionary<int, int>() { };

        private static readonly Dictionary<uint, int> entityItemLots = new() { };
    }
}

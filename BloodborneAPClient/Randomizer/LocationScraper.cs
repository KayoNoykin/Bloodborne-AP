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
            PARAM material = game.Param("EquipMtrlSetParam");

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
                        SortedSet<string> models = new SortedSet<string>(entities.Select(e => e.Name.StartsWith("o") ? "Treasure" : game.EntityName(e)));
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

                    if ((byte)row["isProgressOffest"].Value == 1)
                    {
                        // UNFINISHED FOR NOW 
                    }
                }
            }
        }

        public ItemLocs FindLocations() { }

        public class ItemLocs { }

        private static readonly HashSet<uint> nonRespawningEntities = new() { }; // this might be completely unneeded

        public static readonly Dictionary<int, int> equivalentEvents = new Dictionary<int, int>() { };

        private static readonly Dictionary<uint, int> entityItemLots = new() { };
    }
}

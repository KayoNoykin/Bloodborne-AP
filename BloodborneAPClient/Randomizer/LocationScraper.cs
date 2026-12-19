using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SoulsFormats;
using static Bloodborne_AP.Randomizer.LocationData;
using static Bloodborne_AP.Randomizer.LocationData.Location;
using static Bloodborne_AP.Randomizer.LocationData.ItemScope;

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
        }

        public ItemLocs FindLocations() { }

        public class ItemLocs { }
    }
}

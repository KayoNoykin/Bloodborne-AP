using SoulsIds;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static SoulsIds.GameSpec;
using static Bloodborne_AP.Randomizer.LocationData;
using static Bloodborne_AP.Randomizer.Utility;
using System.Runtime.CompilerServices;

namespace Bloodborne_AP.Randomizer
{
    public class GameData
    {
        public readonly GameEditor Editor;
        public FromGame Type => Editor.Spec.Game;
        public bool Bloodborne => Type == FromGame.BB;

        public readonly string Dir;
        private static readonly Dictionary<string, string> BloodborneLocationNames = new Dictionary<string, string> //double check these later
        {
            { "m21_00_00_00", "dream" },
            { "m21_01_00_00", "workshop" },
            { "m22_00_00_00", "hemwick" },
            { "m23_00_00_01", "oldyharnam" },
            { "m24_00_00_01", "cathedral" },
            { "m24_01_00_01", "centralyharnam" },
            { "m24_02_00_01", "uppercathedral" },
            { "m25_00_00_00", "cainhurst" },
            { "m26_00_00_00", "mensis" },
            { "m27_00_00_01", "woods" },
            { "m28_00_00_01", "village" },
            { "m32_00_00_01", "byrgenwerth" },
            { "m33_00_00_00", "frontier" },
            { "m34_00_00_00", "nightmare" },
            { "m35_00_00_00", "research" },
            { "m36_00_00_00", "hamlet" },
        };
        private static Dictionary<string, string> BloodborneMapNames = new Dictionary<string, string> 
        {
            { "dream", "Hunter's Dream" },
            { "workshop", "Abandoned Old Workshop" },
            { "hemwick", "Hemwick Charnel Lane" },
            { "oldyharnam", "Old Yharnam" },
            { "cathedral", "Cathedral Ward" },
            { "centralyharnam", "Central Yharnam" },
            { "uppercathedral", "Upper Cathedral Ward" },
            { "cainhurst", "Cainhurst Castle" },
            { "mensis", "Nightmare Of Mensis" },
            { "woods", "Forbidden Woods" },
            { "village", "Yahar'Gul, Unseen Village" },
            { "byrgenwerth", "Byrgenwerth" },
            { "frontier", "Nightmare Frontier" },
            { "nightmare", "The Hunter's Nightmare" },
            { "research", "Research Hall" },
            { "hamlet", "Fishing Hamlet" },
        };
        private readonly static Dictionary<uint, ItemType> MaskItemTypes = new()
        {
            [0x0000_0000] = ItemType.Weapon,
            [0x1000_0000] = ItemType.Protector,
            [0x2000_0000] = ItemType.Accessory,
            [0x4000_0000] = ItemType.Goods,
            //gem is also potentially needed
            //[0x8000_0000] = ItemType.Gem,
        };
        private readonly static Dictionary<ItemType, uint> ItemTypeMasks = MaskItemTypes.ToDictionary(e => e.Value, e => e.Key);
        public readonly Dictionary<string, string> Locations;
        public readonly Dictionary<string, string> RevLocations; //unsure what rev is for currently, revised?
        public readonly Dictionary<string, string> LocationNames;
        private readonly static Dictionary<ItemType, string> itemParams = new()
        {
            [ItemType.Weapon] = "EquipParamWeapon",
            [ItemType.Protector] = "EquipParamProtector",
            [ItemType.Accessory] = "EquipParamAccessory",
            [ItemType.Goods] = "EquipParamGoods",
        };

        //Data
        //private Dictionary<string, PARAM.Layout> Layouts = new(); // is this needed?
        private Dictionary<string, PARAMDEF> Defs = new();
        public ParamDictionary Params { get; private set; } = new();
        public Dictionary<string, MSBB> Maps = new();
        public Dictionary<string, EMEVD> Emevds { get; private set; } = new();
        public readonly string EnglishName = "engus";
        public FMGDictionary ItemFMGs => AllItemFMGs[EnglishName];
        public FMGDictionary MenuFMGs => AllMenuFMGs[EnglishName];
        public Dictionary<string, FMGDictionary> AllItemFMGs { get; private set; } = new();
        public Dictionary<string, FMGDictionary> AllMenuFMGs { get; private set; } = new();
        public Dictionary<string, Dictionary<string, ESD>> Talk { get; private set; } = new();
        public Dictionary<string, string> AI { get; private set; } = new(); // likely not needed till enemy rando implemented?

        public IReadOnlyDictionary<string, MSBB> BloodborneMaps { get; private set; }

        // Names?

        private List<string> writtenFiles = new List<string>();
        private List<string> unpackPaths = new();

        public GameData(string dir, FromGame game)
        {
            Dir = dir;
            Editor = new GameEditor(game);
            Editor.Spec.GameDir = $@"{dir}";
            Editor.Spec.NameDir = $@"{dir}\Names";
            Editor.Spec.DefDir = $@"{dir}\Defs"; // unclear if defs are needed with PARAMDEF file, will keep for now /// check this dir path
            Editor.Spec.LayoutDir = $@"{dir}\Layouts";
            //LotItemTypes = MaskLotItemTypes; //unsure what this is currently
            Locations = BloodborneLocationNames;
            LocationNames = BloodborneMapNames;
            RevLocations = Locations.ToDictionary(e => e.Value, e => e.Key);
        }

        //load data

        public void Load()
        {
            LoadNames();
            LoadParams();
            LoadMaps();
            LoadTalks();
            LoadScripts();
            LoadText();
        }

        private void LoadNames() { }
        private void LoadParams()
        {
            string path = $@"{Dir}\param\gameparam\gameparam.parambnd.dcx";
            Defs = Editor.LoadDefs();
            Dictionary<string, PARAM> dict = Editor.LoadParams(path, defs: Defs);
        }
        private void LoadMaps() 
        {
            //this needs to exclude a lot of maps, figure it out
            Maps = Editor.Load(@"map/mapstudio", path => MSBB.Read(path), "*.msb.dcx");
        }
        private void LoadTalks() { }
        private void LoadScripts() { }
        private void LoadText() { }
        //private void LoadLayouts() { } //potentially not needed

        public PARAM Param(string name)
        {
            return Params[name];
        }
        public PARAM.Row Item(ItemKey key)
        {
            key = NormalizeWeapon(key);
            return Params[itemParams[key.Type]][key.ID];
        }

        public PARAM ItemParam(ItemType type) => Params[itemParams[type]];
        public PARAM ItemParam(ItemKey key) => Params[itemParams[key.Type]];
    }
}

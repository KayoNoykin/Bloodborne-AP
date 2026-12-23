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
using System.Windows.Controls;
using System.Numerics;
using System.Diagnostics.Eventing.Reader;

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
            [0x8000_0000] = ItemType.Gem,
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

        // Names
        // do second pass later to check these
        public SortedDictionary<ItemKey, string> ItemNames = new();
        public SortedDictionary<string, List<ItemKey>> RevItemNames = new();
        public SortedDictionary<int, string> LanternNames = new();
        public SortedDictionary<int, string> LanternCats = new();
        public SortedDictionary<int, string> QwcNames = new();
        public SortedDictionary<string, string> ModelNames = new();
        //public Submaps Submaps = new(); //unclear what this is, maybe ER only?

        private SortedDictionary<int, string> lotNames = new();
        private SortedDictionary<int, string> characterSplits = new();

        private List<string> writtenFiles = new();
        private List<string> unpackPaths = new();

        public GameData(string dir)
        {
            Dir = dir;
            Editor = new GameEditor(FromGame.BB);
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
        public PARAM.Row AddRow(string name, int id, int oldId = -1)
        {
            PARAM param = Params[name];
            PARAM.Row row = param[id];
            if (row == null)
            {
                row = new PARAM.Row(id, "", param.AppliedParamdef);
                param.Rows.Add(row);
            }
            else if (oldId < 0)
            {
                throw new Exception($"Trying to add row {id} but it already exists");
            }
            if (oldId >= 0)
            {
                PARAM.Row baseRow = param[oldId];
                if (baseRow == null)
                {
                    throw new Exception($"Could not find {name} {oldId} needed to add row {id}");
                }
                GameEditor.CopyRow(baseRow, row);
            }
            return row;
        }
        
        //not entirely sure why this is needed currently
        public ItemKey NormalizeWeapon(ItemKey key)
        {
            if (key.Type == ItemType.Weapon && key.ID % 100 != 0)
            {
                return new ItemKey(key.Type, key.ID - (key.ID % 100));
            }
            return key;
        }

        public int? GetBaseAccessory(ItemKey key)
        {
            if (key.Type == ItemType.Accessory)
            {
                return key.ID - (key.ID % 10);
            }
            return null;
        }

        public string Name(ItemKey key)
        {
            string suffix = "";
            if (key.Type == ItemType.Weapon && key.ID % 100 != 0)
            {
                suffix = $" +{key.ID % 100}";
                key = new ItemKey(key.Type, key.ID - (key.ID % 100));
            }
            return (ItemNames.ContainsKey(key) ? ItemNames[key] : $"?ITEM?" + $" ({key.Type}:{key.ID})") + suffix;
        }

        // re read this like 5 times
        public string EntityName(Entity entity, bool detail = false, bool mapName = false)
        {
            string mapSuffix = mapName && !string.IsNullOrEmpty(entity.MapName)
                ? " in " + MapLocationName(entity.MapName, entity.OriginalMapName, entity.Position)
                : "";
            if (!ExtractModelName(entity.Name, out string model))
            {
                return entity.Name + mapSuffix;
            }
            string modelName = model;
            if (modelName == "c0000") // find what this model is
            {
                modelName = CharacterName(entity.CharaInitID) ?? "c0000";
            } 
            if (ModelNames.ContainsKey(modelName))
            {
                modelName = ModelNames[modelName];
            }
            if (!detail)
            {
                return modelName + mapSuffix;
            }
            List<string> details = new List<string>();
            if (modelName != model)
            {
                details.Add(modelName);
            }
            if (entity.EntityID > 0)
            {
                details.Add($"id {entity.EntityID}");
            }
            if (entity.GroupIDs != null && entity.GroupIDs.Count > 0)
            {
                details.Add($"group {string.Join(",", entity.GroupIDs)}");
            }
            if (entity.NameID > 0)
            {
                string fmgName = ItemFMGs["NPC名" /* check this */][entity.NameID];
                if (!string.IsNullOrEmpty(fmgName))
                {
                    details.Add($"[{fmgName}]");
                }
            }
            return (entity.Type == null ? "" : $"{entity.Type} ")
                + entity.Name
                + (details.Count > 0 ? $" ({string.Join(" - ", details)})" : "")
                + mapSuffix;
        }

        public string MapLocationName(string mapId, string lowLevelMapId = null, Vector3? pos = null)
        {
            if (LocationName(mapId, out string extra, lowLevelMapId, pos)) 
            {
                extra = $" ({extra})";
            }
            else
            {
                extra = "";
            }
            return $"{lowLevelMapId ?? mapId}" + extra;
        }

        // change if submaps are needed
        public bool LocationName(string mapId, out string extra, string lowLevelMapId = null, Vector3? pos = null)
        {
            extra = null;
            if (LocationNames.TryGetValue(mapId, out string mapName))
            {
                extra = mapName;
            }
            return extra != null;
        }

        // Extract Vanilla Files - maybe recheck later
        private string GetVanillaPath(string bhdPath)
        {
            if (bhdPath.Contains("msgbnd") || bhdPath.Contains("luabnd"))
            {
                bhdPath = bhdPath.TrimStart('/');
            }
            else
            {
                bhdPath = Path.GetFileName(bhdPath);
            }
            return Path.Combine($@"{Dir}\Vanilla", bhdPath);
        }
        private record VanillaFile(string Path, long Length, string Hash);
        public void UnpackVanilla(string gameDir, RandomizerOptions opt, Action notifyExtract = null)
        {
            Dictionary<string, VanillaFile> allPaths = new();
            string fileList = $@"{Dir}\Base\files.txt";
            foreach (var line in File.ReadLines(fileList))
            {
                string[] parts = line.Split(' ');
                if (parts.Length < 3) throw new Exception($"Bad line {line} in {fileList}");
                string path = parts[0];
                long length = long.Parse(parts[1]);
                string hash = parts[2];
                allPaths[parts[0]] = new VanillaFile(path, length, hash);
            }
            bool fileOkay(VanillaFile file)
            {
                FileInfo localFile = new FileInfo(GetVanillaPath(file.Path));
                if (file.Length != localFile.Length) return false;
                return true;
            }
            unpackPaths = allPaths.Keys.ToList();
            Dictionary<string, VanillaFile> fixPaths = new(allPaths.Where(e => !fileOkay(e.Value)));
            if (fixPaths.Count == 0)
            {
                return;
            }
            notifyExtract?.Invoke();
#if DEBUG
            if (Directory.Exists($@"{Dir}\Vanilla"))
            {
                if (opt["runbad"])
                {
                    return;
                }
                throw new Exception(
                    "Incorrect or incomplete files were found in Vanilla directory!"
                    + " Won't overwrite them in development build - delete the Vanilla directory so they can be regenerated."
                    + $"\nFiles: {string.Join(", ", fixPaths.Keys)}");
            }
#endif
            //this bit gets a little weird with no archives, check it out again later
            foreach (VanillaFile file in allPaths.Values)
            {
                FileInfo gameFile = new FileInfo(Path.Combine(gameDir, file.Path.TrimStart('/')));
                // check vanilla files are unmodified
                if (!gameFile.Exists)
                {
                    throw new Exception($"Error: {gameFile.FullName} not found");
                }
                else
                {
                    if (gameFile.Length == file.Length && GetSHA1FileHash(gameFile.FullName) == file.Hash)
                    {
                        string outPath = GetVanillaPath(file.Path);
                        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                        gameFile.CopyTo(outPath, overwrite: true);
                    }
                    else
                    {
                        throw new Exception(
                            $"Error: {gameFile.FullName} is not compatible with this version of the randomizer."
                            + " Make sure your game files are unmodified."
                            + $" (expected {file.Hash}, got {GetSHA1FileHash(gameFile.FullName)})");
                    }
                }
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}

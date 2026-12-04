using SoulsIds;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SoulsIds.GameSpec;
// add static using for LocationData and Util potentially

namespace Bloodborne_AP.Randomizer
{
    public class GameData
    {
        public readonly GameEditor Editor;
        public FromGame Type => Editor.Spec.Game;
        public bool Sekiro => Type == FromGame.SDT;

        public readonly string Dir;
        private static readonly Dictionary<string, string> LocationNames = new Dictionary<string, string> { };
        private static Dictionary<string, string> MapNames = new Dictionary<string, string> { };
        // potentially need MaskLotItemTypes dict

        //Data
        private Dictionary<string, PARAM.Layout> Layouts = new Dictionary<string, PARAM.Layout>(); // is this needed?
        private Dictionary<string, PARAMDEF> Defs = new Dictionary<string, PARAMDEF>();
        public Dictionary<string, PARAM> Params = new Dictionary<string, PARAM>();
        public Dictionary<string, IMsb> Maps = new Dictionary<string, IMsb>();
        public Dictionary<string, EMEVD> Emevds = new Dictionary<string, EMEVD>();
        public Dictionary<string, FMG> ItemFMGs = new Dictionary<string, FMG>();
        public Dictionary<string, Dictionary<string, FMG>> OtherItemFMGs = new Dictionary<string, Dictionary<string, FMG>>();
        public Dictionary<string, FMG> MenuFMGs = new Dictionary<string, FMG>();
        public Dictionary<string, Dictionary<string, FMG>> OtherMenuFMGs = new Dictionary<string, Dictionary<string, FMG>>();
        public Dictionary<string, Dictionary<string, ESD>> Talk = new Dictionary<string, Dictionary<string, ESD>>();




        public GameData(string dir, FromGame game)
        {
            Dir = dir;
            Editor = new GameEditor(game);
            Editor.Spec.GameDir = $@"{dir}"; // check this
            Editor.Spec.NameDir = $@"{dir}\Names"; // check this
            Editor.Spec.LayoutDir = $@"{dir}\Layouts"; // check this
        }

    }
}

using SoulsFormats;
using SoulsIds;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloodborne_AP.Randomizer
{
    public class TestPlacement
    {
        // use MSBB.Event.Treasure type for treasure in msbb
        // if treasure.TreasurePartName is not null, make new entity?

		void Place()
		{
			string? Dir = @"D:\Bloodborne Unpacked\CUSA03173\dvdroot_ps4"; // just hardcode this who cares
            string parampath = $@"{Dir}\param\gameparam\gameparam.parambnd.dcx";
			string paramdefpath = @"\dists\Defs"; // make this correct
			string mapPath = $@"{Dir}\map\mapstudio\m24_01_00_00.msb.dcx";

            // load params and msb

            // Reading custom XML paramdefs
			/// could alternatively use paramdef from game files
            var paramdefs = new List<PARAMDEF>();
			foreach (string path in Directory.GetFiles(paramdefpath, "*.xml"))
			{
				var paramdef = PARAMDEF.XmlDeserialize(path);
				paramdefs.Add(paramdef);
			}
			var parms = new Dictionary<string, PARAM>();
			var parambnd = BND4.Read(parampath);
			foreach (BinderFile file in parambnd.Files)
			{
				string name = Path.GetFileNameWithoutExtension(file.Name);
				var param = PARAM.Read(file.Bytes);

				// Recommended method: checks the list for any match, or you can test them one-by-one
				if (param.ApplyParamdefCarefully(paramdefs))
					parms[name] = param;

				// Alternative method: applies without any additional verification
				//param.ApplyParamdef(paramdefs.Find(def => def.ParamType == param.ParamType));
				//parms[name] = param;

				//load an MSB
				MSBB map = MSBB.Read(mapPath); // provide proper map path here, use central yharnam

				//arbitrarily pick a lot to write a new item to
				///use one of the early ones in central yharnam

				//try to place a weapon maybe?
				///place chikage

				//write to the msb
			}
		}
    }
}

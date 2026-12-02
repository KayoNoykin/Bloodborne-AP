using System;
using System.IO;
using SoulsIds;
using YamlDotNet.Serialization;
using static SoulsIds.GameSpec;

// start writing pseudocode here
// while we start to figure out what the hell we're doing

namespace RandomizerCommon
{
    public class Randomizer
    {
        public void Randomize()
        {
            string distDir = @"dists"; //update when file structure is more concrete
            string gameDir = File.ReadAllText(@"filepath.txt"); //this needs to be set by the user, for now use filepath.txt for testing
            string modDir = @"temp"; //not garunteed to be needed but expected - this is your bloodbornepc mods folder
            if (!Directory.Exists(distDir))
            {
                throw new Exception("Missing data directory");
            }

            //set options

            //load game data

            //check options

            //events

            //enemies

            //items

            //write files
        }
    }
}
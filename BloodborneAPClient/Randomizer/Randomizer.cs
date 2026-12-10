using System;
using System.IO;
using SoulsIds;
using YamlDotNet.Serialization;
using static SoulsIds.GameSpec;

// start writing pseudocode here
// while we start to figure out what the hell we're doing

namespace Bloodborne_AP.Randomizer
{
    public class Randomizer
    {
        public void Randomize()
        {
            string distDir = @"dists"; //update when file structure is more concrete
            string gameDir = File.ReadAllText(@"filepath.txt"); //this needs to be set by the user, for now use filepath.txt for testing
            string modDir = @"temp"; //not garunteed to be needed but expected - this is your bloodbornepc mods folder - alternatively this is outPath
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
            ///needs a file to randomize item placements as provided by AP
            ///which means it first needs a way to get data from ap


            //write files
            ///actually placing things as drafted by previous functions
            ///start here - if this is not solved nothing else matters
            ///we need to be able to move just one item first then work our way up
        }
    }
}
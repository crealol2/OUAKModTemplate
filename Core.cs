// OUAK Mod Template by crealol2. Credit is appreciated, but not required.
// Be sure to change the OUAKMod namespace to something unique (the name of your mod)

using HarmonyLib;
using Il2Cpp;
using Il2CppApp.KatamariSin;
using MelonLoader;
using System.Reflection;
using UnityEngine;


[assembly: MelonInfo(typeof(OUAKMod.Core), "OUAK Mod", "1.0.0", "Your Name Here", "")]
[assembly: MelonGame("Bandai Namco Entertainment Inc.", "Once Upon A KATAMARI")]
// [assembly: MelonAdditionalCredits("Additional credits go here")]
// [assembly: MelonColor(RRR, GGG, BBB, 1)]

namespace OUAKMod
{
    public class Core : MelonMod
    {
        static MelonLogger.Instance OUAKModLogger;
        // const string ModAssetsFolder = "OUAKMod_assets"; // If you need this, uncomment and set the string to the AssemblyName in the csproj, with "_assets" appended. 

        public override void OnInitializeMelon()
        {
            OUAKModLogger = LoggerInstance;
            OUAKModLogger.Msg("OUAK mod initialized.");
        }
    }
}

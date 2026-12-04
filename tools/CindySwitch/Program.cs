using PKHeX.Core;
using PKHeX.Core.AutoMod;
if(args.Length==4 && args[0]=="customer" && Enum.TryParse<GameVersion>(args[1],out var customerGame)) { CindySwitchExport.CustomerRun(customerGame,args[2],args[3]);return 0; }
if(args.Length==4 && args[0]=="pack") { CindySwitchPack.Run(args[1],args[2],args[3]);return 0; }
if(args.Length!=3 || !Enum.TryParse<GameVersion>(args[0],out var version) || args[1] is not ("low" or "max")) return 2;
CindySwitchExport.Run(version,args[1]=="low",args[2]);
return 0;

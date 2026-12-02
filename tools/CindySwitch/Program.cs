using PKHeX.Core;
using PKHeX.Core.AutoMod;
if(args.Length!=3 || !Enum.TryParse<GameVersion>(args[0],out var version) || args[1] is not ("low" or "max")) return 2;
CindySwitchExport.Run(version,args[1]=="low",args[2]);
return 0;

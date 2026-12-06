using PKHeX.Core;
using System.Text.Json;

var v=Enum.Parse<GameVersion>(args[0]);
var save=BlankSaveFile.Get(v,"Cindy",LanguageID.English);
var root=args[1];var output=args[2];Directory.CreateDirectory(output);
EncounterEvent.RefreshMGDB();
ushort[] starters=[1,4,7,152,155,158,252,255,258,387,390,393,495,498,501,650,653,656,722,725,728,810,813,816,906,909,912];
ushort[] pseudos=[147,246,371,374,443,633,704,782,885,996];
bool gg=v is GameVersion.GP or GameVersion.GE;
bool Supported(ushort s)=>s<=save.MaxSpeciesID&&save.Personal.IsSpeciesInGame(s);
bool Special(ushort s)=>SpeciesCategory.IsLegendary(s)||SpeciesCategory.IsSubLegendary(s)||SpeciesCategory.IsMythical(s);
var requested=new List<(ushort s,bool shiny,Nature? nature,string role)>();
void Add(ushort s,bool shiny=false,Nature? n=null,string role="standard"){requested.Add((s,shiny,n,role));}
foreach(var s in gg?new ushort[]{1,4,7}:starters)if(Supported(s))Add(s);
if(gg){requested.RemoveAll(x=>x.s==4);Add(4,false,Nature.Adamant,"physical");Add(4,false,Nature.Modest,"special");Add(130,true);Add(147);}
else {foreach(var s in pseudos)if(Supported(s))Add(s);if(v is GameVersion.SW or GameVersion.SH or GameVersion.BD or GameVersion.SP or GameVersion.SL or GameVersion.VL)Add(448);if(v is GameVersion.SW or GameVersion.SH)Add(865);if(v is GameVersion.SL or GameVersion.VL){Add(935,false,Nature.Modest,"AuspiciousArmor");Add(935,false,Nature.Adamant,"MaliciousArmor");}}
for(ushort s=1;s<=save.MaxSpeciesID;s++)if(Supported(s)&&Special(s))Add(s);
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
int Size(PKM p)=>p is IScaledSize3 a?a.Scale:p is IScaledSize b?b.HeightScalar:-1;
int Weight(PKM p)=>p is IScaledSize b?b.WeightScalar:-1;
bool Valid(PKM p){p.RefreshChecksum();return p.ChecksumValid&&new LegalityAnalysis(p).Valid;}
Nature Preferred(PKM p)=>p.PersonalInfo.ATK>=p.PersonalInfo.SPA?(p.PersonalInfo.SPE>=90?Nature.Jolly:Nature.Adamant):(p.PersonalInfo.SPE>=90?Nature.Timid:Nature.Modest);
var pool=new Dictionary<ushort,List<PKM>>();
int files=0,bad=0;
foreach(var f in Directory.EnumerateFiles(root,"*",SearchOption.AllDirectories)){
 if(Path.GetExtension(f).ToLowerInvariant() is not (".pb7" or ".pk8" or ".pb8" or ".pa8" or ".pk9" or ".pa9"))continue;
 files++;
 try{
 var p=EntityFormat.GetFromBytes(File.ReadAllBytes(f),save.Context);
 if(p is null||p.GetType()!=save.PKMType||p.IsEgg||!p.ChecksumValid||!requested.Any(r=>r.s==p.Species&&r.shiny==p.IsShiny)||!Valid(p)){bad++;continue;}
 if(!pool.TryGetValue(p.Species,out var l))pool[p.Species]=l=[];
 l.Add(p);
 }catch{bad++;}
}
if(files==0)throw new IOException("No candidate files");
var rows=new List<object>();int selected=0,full=0,max=0,missing=0,readback=0;
foreach(var r in requested){
 if(!pool.TryGetValue(r.s,out var candidates)){missing++;rows.Add(new {species=r.s,r.shiny,r.role,status="MISSING"});continue;}
 var options=new List<PKM>();
 foreach(var src in candidates.Where(x=>x.IsShiny==r.shiny).OrderByDescending(IV).ThenByDescending(Size).ThenBy(x=>x.CurrentLevel).Take(64)){
 var enc=new LegalityAnalysis(src).EncounterOriginal;
 var p=src.Clone();
 void Trial(Action<PKM> edit){
  var q=p.Clone();
  try{edit(q);q.ResetPartyStats();if(q is PB7 b7)b7.ResetCalculatedValues();if(Valid(q)&&Equals(enc,new LegalityAnalysis(q).EncounterOriginal))p=q;}catch{}
 }
 if(p is IScaledSize3)Trial(q=>{((IScaledSize3)q).Scale=255;if(q is IScaledSize h){h.HeightScalar=255;h.WeightScalar=255;}if(q is IScaledSizeValue z){z.ResetHeight();z.ResetWeight();}});
 else if(p is IScaledSize)Trial(q=>{var h=(IScaledSize)q;h.HeightScalar=255;h.WeightScalar=255;if(q is IScaledSizeValue z){z.ResetHeight();z.ResetWeight();}});
 if(p is IScaledSize3&&Size(p)!=255&&v==GameVersion.ZA)Trial(q=>((IScaledSize3)q).Scale=255);
 if(p is IDynamaxLevel)Trial(q=>((IDynamaxLevel)q).DynamaxLevel=10);
 if(p is IGigantamax)Trial(q=>((IGigantamax)q).CanGigantamax=true);
 if(p is IAwakened)Trial(q=>((IAwakened)q).AwakeningMaximize());
 if(p is IGanbaru)Trial(q=>{var g=(IGanbaru)q;g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));});
 var desired=r.nature??Preferred(p);
 if(enc is not MysteryGift && enc is not IFixedTrainer {IsFixedTrainer:true}){
 Trial(q=>q.StatAlignment=desired);
 if(qNatureAllowed(p))Trial(q=>q.Nature=desired);
 }
 options.Add(p);
 }
 if(options.Count==0){missing++;rows.Add(new {species=r.s,r.shiny,r.role,status="COLOR_MISSING"});continue;}
 var chosen=options.OrderByDescending(IV).ThenByDescending(Size).ThenByDescending(x=>x.StatAlignment==(r.nature??Preferred(x))).ThenBy(x=>x.CurrentLevel).ThenByDescending(Weight).First();
 var b=new byte[chosen.SIZE_PARTY];chosen.WriteDecryptedDataParty(b);
 var back=EntityFormat.GetFromBytes(b.ToArray(),save.Context);
 if(back is null||!back.ChecksumValid||!new LegalityAnalysis(back).Valid){missing++;rows.Add(new {species=r.s,r.shiny,r.role,status="READBACK_FAILED"});continue;}
 selected++;readback++;if(IV(back)==186)full++;if(Size(back)==255)max++;
 var ext=v switch{GameVersion.GP or GameVersion.GE=>"pb7",GameVersion.BD or GameVersion.SP=>"pb8",GameVersion.SW or GameVersion.SH=>"pk8",GameVersion.SL or GameVersion.VL=>"pk9",GameVersion.PLA=>"pa8",_=>"pa9"};
 File.WriteAllBytes(Path.Combine(output,$"{selected:D3}-{r.s}-{r.role}.{ext}"),b);
 rows.Add(new {species=r.s,r.shiny,r.role,status="LEGAL_CANDIDATE",iv=IV(back),level=back.CurrentLevel,nature=back.Nature.ToString(),effective_nature=back.StatAlignment.ToString(),size=Size(back),weight=Weight(back),alpha=back is IAlpha a&&a.IsAlpha,origin=back.Version.ToString(),held_item=back.HeldItem,original_trainer_verified=false});
}
var json=JsonSerializer.Serialize(new {game=v.ToString(),targets=requested.Count,files,bad,selected,full_6v=full,max_size_255=max,missing,legal_readback=readback,real_save_modified=false,limitations="Candidate audit only; no private save, no bag or final trainer matching. Lowest observed legal candidate, not global minimum. Armor roles require final held-item assignment. Max size not universally attainable.",rows},new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);
static bool qNatureAllowed(PKM p)=>p is PB7;

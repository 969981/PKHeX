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
var dual=v is GameVersion.PLA or GameVersion.ZA;
var targets=requested.SelectMany(r=>(dual?new bool?[]{true,false}:new bool?[]{null}).Select(alpha=>(r.s,r.shiny,r.nature,r.role,alpha))).ToArray();
var rows=new List<object>();int selected=0,full=0,max=0,missing=0,readback=0,alphaSelected=0,nonAlphaSelected=0,alphaMissing=0,nonAlphaMissing=0;
void Missing(bool? alpha){missing++;if(alpha==true)alphaMissing++;else if(alpha==false)nonAlphaMissing++;}
foreach(var r in targets){
 if(!pool.TryGetValue(r.s,out var candidates)){Missing(r.alpha);rows.Add(new {species=r.s,r.shiny,r.role,required_alpha=r.alpha,status="MISSING"});continue;}
 var options=new List<PKM>();
 foreach(var src in candidates.Where(x=>x.IsShiny==r.shiny&&(r.alpha is null||x is IAlpha a&&a.IsAlpha==r.alpha.Value)).OrderByDescending(IV).ThenBy(x=>x.CurrentLevel).ThenByDescending(Size).Take(64)){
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
 if(save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9 or EntityContext.Gen9a)
 Trial(q=>{q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;bool physical=desired is Nature.Adamant or Nature.Jolly or Nature.Brave;if(physical)q.EV_ATK=252;else q.EV_SPA=252;if(q.PersonalInfo.SPE>=75){q.EV_SPE=252;q.EV_HP=6;}else{q.EV_HP=252;q.EV_DEF=6;}});
 Trial(q=>{Span<ushort> moves=stackalloc ushort[4];moves.Clear();new LegalityAnalysis(q).GetSuggestedRelearnMovesFromEncounter(moves);q.SetRelearnMoves(moves);});
 if(p.Move1==0||p.Move2==0||p.Move3==0||p.Move4==0)Trial(q=>{Span<ushort> moves=stackalloc ushort[4];moves.Clear();new LegalityAnalysis(q).GetSuggestedCurrentMoves(moves);int Count(PKM x)=>(x.Move1!=0?1:0)+(x.Move2!=0?1:0)+(x.Move3!=0?1:0)+(x.Move4!=0?1:0);int n=Count(q);q.SetMoves(moves);q.HealPP();if(Count(q)<n)throw new IOException("Move count regressed");});
 if(qTeraAllowed(p))Trial(q=>((ITeraType)q).SetTeraType(TeraTypeUtil.GetTeraTypeImport(q.PersonalInfo.Type1,q.PersonalInfo.Type2)));
 if(save.Context==EntityContext.Gen8&&p is IMemoryHT ht&&p.CurrentHandler==1&&ht.HandlingTrainerMemory==0)Trial(q=>((IMemoryHT)q).SetTradeMemoryHT8());
 }
 if(r.role=="AuspiciousArmor"||r.role=="MaliciousArmor")Trial(q=>q.HeldItem=r.role=="AuspiciousArmor"?2344:2345);
 if(enc is not MysteryGift && enc is not IFixedTrainer {IsFixedTrainer:true}){
 Trial(q=>q.StatAlignment=desired);
 if(qNatureAllowed(p))Trial(q=>q.Nature=desired);
 }
 options.Add(p);
 }
 if(options.Count==0){Missing(r.alpha);rows.Add(new {species=r.s,r.shiny,r.role,required_alpha=r.alpha,status="COLOR_OR_ALPHA_SOURCE_MISSING"});continue;}
 var chosen=options.OrderByDescending(IV).ThenByDescending(x=>x.StatAlignment==(r.nature??Preferred(x))).ThenBy(x=>x.CurrentLevel).ThenByDescending(Size).ThenByDescending(Weight).First();
 var b=new byte[chosen.SIZE_PARTY];chosen.WriteDecryptedDataParty(b);
 var back=EntityFormat.GetFromBytes(b.ToArray(),save.Context);
 if(back is null||!back.ChecksumValid||!new LegalityAnalysis(back).Valid){Missing(r.alpha);rows.Add(new {species=r.s,r.shiny,r.role,required_alpha=r.alpha,status="READBACK_FAILED"});continue;}
 selected++;readback++;if(r.alpha==true)alphaSelected++;else if(r.alpha==false)nonAlphaSelected++;if(IV(back)==186)full++;if(Size(back)==255)max++;
 var ext=v switch{GameVersion.GP or GameVersion.GE=>"pb7",GameVersion.BD or GameVersion.SP=>"pb8",GameVersion.SW or GameVersion.SH=>"pk8",GameVersion.SL or GameVersion.VL=>"pk9",GameVersion.PLA=>"pa8",_=>"pa9"};
 var dir=Path.Combine(output,r.alpha==true?"Alpha":r.alpha==false?"NonAlpha":"Standard");Directory.CreateDirectory(dir);
 File.WriteAllBytes(Path.Combine(dir,$"{selected:D3}-{r.s}-{r.role}.{ext}"),b);
 rows.Add(new {species=r.s,r.shiny,r.role,required_alpha=r.alpha,status="LEGAL_CANDIDATE",iv=IV(back),level=back.CurrentLevel,nature=back.Nature.ToString(),effective_nature=back.StatAlignment.ToString(),size=Size(back),weight=Weight(back),alpha=back is IAlpha a&&a.IsAlpha,origin=back.Version.ToString(),held_item=back.HeldItem,moves=new[]{back.Move1,back.Move2,back.Move3,back.Move4},relearn=new[]{back.RelearnMove1,back.RelearnMove2,back.RelearnMove3,back.RelearnMove4},ev_total=back.EV_HP+back.EV_ATK+back.EV_DEF+back.EV_SPA+back.EV_SPD+back.EV_SPE,original_trainer_verified=false});
}
var json=JsonSerializer.Serialize(new {game=v.ToString(),base_species_requests=requested.Count,targets=targets.Length,dual_alpha_collections=dual,alpha_selected=alphaSelected,nonalpha_selected=nonAlphaSelected,alpha_missing=alphaMissing,nonalpha_missing=nonAlphaMissing,files,bad,selected,full_6v=full,max_size_255=max,missing,legal_readback=readback,real_save_modified=false,limitations="Candidate audit only; no private save, no bag or final trainer matching. Lowest observed legal candidate, not global minimum. Armor roles require final held-item assignment. Max size not universally attainable. Missing alpha or non-alpha candidates are not proof of impossibility; never flip alpha flags.",rows},new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);
static bool qNatureAllowed(PKM p)=>p is PB7;
static bool qTeraAllowed(PKM p)=>p is ITeraType&&TeraTypeUtil.CanChangeTeraType(p.Species);

using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("current-save original-save output");
var input=args[0];var output=args[2];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var original=File.ReadAllBytes(args[1]);
var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown current save");
var o=SaveUtil.GetSaveFile(original.ToArray(),args[1])??throw new IOException("Unknown original save");
if(!s.ChecksumsValid||!s.IsVersionValid()||!o.ChecksumsValid||s.Version!=o.Version||s.ID32!=o.ID32||s.OT!=o.OT||s.Gender!=o.Gender||s.Language!=o.Language)throw new IOException("Carrier mismatch");
EncounterEvent.RefreshMGDB();
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Convert.ToHexString(SHA256.HashData(b));}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
int EV(PKM p)=>p.EV_HP+p.EV_ATK+p.EV_DEF+p.EV_SPA+p.EV_SPD+p.EV_SPE;
int Moves(PKM p)=>(p.Move1!=0?1:0)+(p.Move2!=0?1:0)+(p.Move3!=0?1:0)+(p.Move4!=0?1:0);
bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
bool Same(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.Version==q.Version&&p.IsShiny==q.IsShiny&&p.Ball==q.Ball&&Alpha(p)==Alpha(q)&&p.IV_HP==q.IV_HP&&p.IV_ATK==q.IV_ATK&&p.IV_DEF==q.IV_DEF&&p.IV_SPA==q.IV_SPA&&p.IV_SPD==q.IV_SPD&&p.IV_SPE==q.IV_SPE&&p.EncryptionConstant==q.EncryptionConstant&&p.PID==q.PID&&p.HeldItem==q.HeldItem;
Nature Preferred(PKM p){
 if(p is PB7&&p.Species==4)return p.Nature is Nature.Adamant or Nature.Modest?p.Nature:Nature.Modest;
 if(p.Species==935&&p.HeldItem==2344)return Nature.Modest;
 if(p.Species==935&&p.HeldItem==2345)return Nature.Adamant;
 return p.PersonalInfo.ATK>=p.PersonalInfo.SPA?(p.PersonalInfo.SPE>=90?Nature.Jolly:Nature.Adamant):(p.PersonalInfo.SPE>=90?Nature.Timid:Nature.Modest);
}
void Finish(PKM p){p.HealPP();p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
var copy=s.Clone();var changed=new Dictionary<int,string>();var rows=new List<object>();int lowered=0,evchanged=0,naturechanged=0,moveschanged=0,relearnchanged=0,dynamaxchanged=0,gmaxchanged=0,effortchanged=0,protectedCount=0;
for(int i=0;i<s.SlotCount;i++){
 var src=s.GetBoxSlotAtIndex(i);if(src.Species==0)continue;
 if(!Valid(src))throw new IOException("Invalid baseline "+i);
 if(s.IsBoxSlotOverwriteProtected(i)||o.GetBoxSlotAtIndex(i).Species!=0){protectedCount++;continue;}
 var enc=new LegalityAnalysis(src).EncounterOriginal;var p=src.Clone();var desired=Preferred(p);
 bool fixedSource=enc is MysteryGift||enc is IFixedTrainer{IsFixedTrainer:true};
 var accepted=new List<string>();var rejected=new List<string>();
 bool Trial(string name,Action<PKM> edit){
  try{var q=p.Clone();edit(q);Finish(q);if(!Same(src,q)||q.CurrentLevel>src.CurrentLevel||!Valid(q)||!Equals(enc,new LegalityAnalysis(q).EncounterOriginal)){rejected.Add(name);return false;}if(Digest(q)==Digest(p))return true;p=q;accepted.Add(name);return true;}catch{rejected.Add(name);return false;}
 }
 if(!fixedSource&&p.StatAlignment!=desired)Trial("nature",q=>{if(q is PB7)q.Nature=desired;else q.StatAlignment=desired;});
 if(p.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9 or EntityContext.Gen9a){
  bool physical=desired is Nature.Adamant or Nature.Jolly or Nature.Brave;
  Trial("ev",q=>{q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;if(physical)q.EV_ATK=252;else q.EV_SPA=252;if(q.PersonalInfo.SPE>=75){q.EV_SPE=252;q.EV_HP=6;}else{q.EV_HP=252;q.EV_DEF=6;}});
 }
 if(p is IAwakened)Trial("AV",q=>((IAwakened)q).AwakeningMaximize());
 if(p is IGanbaru)Trial("effort",q=>{var g=(IGanbaru)q;g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));});
 if(p is IDynamaxLevel d&&d.DynamaxLevel!=10)Trial("dynamax",q=>((IDynamaxLevel)q).DynamaxLevel=10);
 if(p is IGigantamax gmax&&!gmax.CanGigantamax)Trial("gmax",q=>((IGigantamax)q).CanGigantamax=true);
 if(!fixedSource){
  Trial("relearn",q=>{Span<ushort> a=stackalloc ushort[4];a.Clear();new LegalityAnalysis(q).GetSuggestedRelearnMovesFromEncounter(a);q.SetRelearnMoves(a);});
  if(Moves(p)<4)Trial("moves",q=>{Span<ushort> a=stackalloc ushort[4];a.Clear();new LegalityAnalysis(q).GetSuggestedCurrentMoves(a);var n=Moves(q);q.SetMoves(a);if(Moves(q)<n)throw new IOException("Move regression");});
  // Preserve the encounter, the entire legal moveset and current form. A lower level is only accepted if all remain legal.
  var start=Math.Max(1,(int)p.MetLevel);
  for(int lv=start;lv<p.CurrentLevel;lv++){
   var candidate=p.Clone();candidate.CurrentLevel=(byte)lv;Finish(candidate);
   if(Same(src,candidate)&&Valid(candidate)&&Equals(enc,new LegalityAnalysis(candidate).EncounterOriginal)){p=candidate;accepted.Add("level");break;}
  }
 }
 var before=Digest(src);
 if(Digest(p)!=before){
  var test=copy.Clone();test.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.Verbatim);var back=test.GetBoxSlotAtIndex(i);
  if(!Valid(back)||!Same(src,back)||Digest(p)!=Digest(back)||!Equals(enc,new LegalityAnalysis(back).EncounterOriginal))throw new IOException("Slot import "+i);
  copy=test;changed[i]=Digest(back);
 }
 if(p.CurrentLevel<src.CurrentLevel)lowered++;
 if(accepted.Contains("ev"))evchanged++;
 if(accepted.Contains("nature"))naturechanged++;
 if(accepted.Contains("moves"))moveschanged++;
 if(accepted.Contains("relearn"))relearnchanged++;
 if(accepted.Contains("dynamax"))dynamaxchanged++;
 if(accepted.Contains("gmax"))gmaxchanged++;
 if(accepted.Contains("AV")||accepted.Contains("effort"))effortchanged++;
 rows.Add(new{slot=i,species=p.Species,form=p.Form,alpha=Alpha(p),shiny=p.IsShiny,fixedSource,old_level=src.CurrentLevel,level=p.CurrentLevel,met=p.MetLevel,iv=IV(p),nature=p.Nature.ToString(),effective_nature=p.StatAlignment.ToString(),preferred=desired.ToString(),ev=EV(p),evs=new[]{p.EV_HP,p.EV_ATK,p.EV_DEF,p.EV_SPA,p.EV_SPD,p.EV_SPE},moves=new[]{p.Move1,p.Move2,p.Move3,p.Move4},relearn=new[]{p.RelearnMove1,p.RelearnMove2,p.RelearnMove3,p.RelearnMove4},dynamax=p is IDynamaxLevel dx?(int?)dx.DynamaxLevel:null,gmax=p is IGigantamax gx?(bool?)gx.CanGigantamax:null,item=p.HeldItem,accepted,rejected});
}
var data=changed.Count>0?copy.Write().ToArray():raw;
var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=s.Version||read.OT!=s.OT||read.Gender!=s.Gender||read.ID32!=s.ID32||read.Language!=s.Language)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changed.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p))throw new IOException("Readback "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input))||!original.SequenceEqual(File.ReadAllBytes(args[1])))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var report=new{game=s.Version.ToString(),count=rows.Count,changed=changed.Count,lowered,evchanged,naturechanged,moveschanged,relearnchanged,dynamaxchanged,gmaxchanged,effortchanged,protectedCount,sha256=Hash(data),rows};
File.WriteAllText(Path.Combine(output,"training-audit.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{report.game,report.count,report.changed,lowered,evchanged,naturechanged,moveschanged,relearnchanged,dynamaxchanged,gmaxchanged,effortchanged,protectedCount,report.sha256}));

using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("current-save original-save output");
var input=args[0];var output=args[2];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var orig=File.ReadAllBytes(args[1]);
var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
var o=SaveUtil.GetSaveFile(orig.ToArray(),args[1])??throw new IOException("Unknown original");
if(!s.ChecksumsValid||!s.IsVersionValid()||!o.ChecksumsValid||s.Version!=o.Version||s.ID32!=o.ID32||s.OT!=o.OT||s.Gender!=o.Gender||s.Language!=o.Language)throw new IOException("Carrier mismatch");
EncounterEvent.RefreshMGDB();
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Convert.ToHexString(SHA256.HashData(b));}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
bool Seen(SaveFile x,ushort sp){try{return x.GetSeen(sp);}catch{return false;}}
bool Caught(SaveFile x,ushort sp){try{return x.GetCaught(sp);}catch{return false;}}
var copy=s.Clone();var changes=new Dictionary<int,string>();var moveRows=new List<object>();var dexRows=new List<object>();var itemRows=new List<object>();
int movesRepaired=0,dexRegistered=0,shortMoves=0,stoneApplied=0;
for(int i=0;i<s.SlotCount;i++){
 var src=s.GetBoxSlotAtIndex(i);if(src.Species==0||o.GetBoxSlotAtIndex(i).Species!=0||s.IsBoxSlotOverwriteProtected(i))continue;
 if(!Valid(src))throw new IOException("Invalid baseline "+i);
 var enc=new LegalityAnalysis(src).EncounterOriginal;
 var p=src.Clone();var old=Moves(src);var current=old.Where(m=>m!=0).ToList();
 if(current.Count<4){
  shortMoves++;var possible=new LegalMoveInfo();possible.ReloadMoves(new LegalityAnalysis(p));
  var allowed=Enumerable.Range(1,p.MaxMoveID).Select(m=>(ushort)m).Where(m=>possible.CanLearn(m)&&!current.Contains(m)).ToArray();
  var accepted=new List<ushort>();int tried=0;
  foreach(var m in allowed){
   if(current.Count>=4)break;tried++;
   var q=p.Clone();var set=current.Append(m).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
   q.SetMoves(set);if(q is ITechRecord tech)tech.SetRecordFlags(set);
   q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
   if(!Valid(q)||!Equals(enc,new LegalityAnalysis(q).EncounterOriginal))continue;
   p=q;current.Add(m);accepted.Add(m);
  }
  if(accepted.Count>0){
   var trial=copy.Clone();trial.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.Verbatim);var back=trial.GetBoxSlotAtIndex(i);
   if(!Valid(back)||Digest(p)!=Digest(back))throw new IOException("Move write");
   copy=trial;changes[i]=Digest(back);movesRepaired++;
  }
  moveRows.Add(new{slot=i,species=p.Species,level=p.CurrentLevel,old_moves=old,new_moves=Moves(p),learnable_additional=allowed.Length,tried,accepted,status=current.Count==4?"FOUR_MOVES": "NO_FURTHER_LEGAL_MOVE_FOUND"});
 }
 if(!copy.HasPokeDex)continue;
 bool seen=Seen(copy,p.Species),caught=Caught(copy,p.Species);bool formBefore=false,alphaBefore=false;
 if(copy is SAV9ZA za){try{var e=za.Zukan.GetEntry(p.Species);formBefore=e.GetIsFormCaught(p.Form);alphaBefore=e.GetIsSeenAlpha();}catch{}}
 // Only register existing imported entities. Never fill all species/forms/shiny flags blindly.
 if(!caught||!seen||(copy is SAV9ZA&&(!formBefore||(p is IAlphaReadOnly{IsAlpha:true}&&!alphaBefore)))){
  var trial=copy.Clone();try{
   var before=Digest(trial.GetBoxSlotAtIndex(i));
   trial.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.FromFlags(EntityImportFlags.Dex));
   var back=trial.GetBoxSlotAtIndex(i);
   if(Digest(back)==before&&Valid(back)){
    bool after=Caught(trial,p.Species),afterSeen=Seen(trial,p.Species);
    bool afterForm=false,afterAlpha=false;
    if(trial is SAV9ZA z){var e=z.Zukan.GetEntry(p.Species);afterForm=e.GetIsFormCaught(p.Form);afterAlpha=e.GetIsSeenAlpha();}
    if((!caught&&after)||(!seen&&afterSeen)||(!formBefore&&afterForm)||(!alphaBefore&&afterAlpha)){copy=trial;dexRegistered++;}
   }
  }catch{}
 }
 bool formAfter=false,alphaAfter=false;if(copy is SAV9ZA z2){try{var e=z2.Zukan.GetEntry(p.Species);formAfter=e.GetIsFormCaught(p.Form);alphaAfter=e.GetIsSeenAlpha();}catch{}}
 dexRows.Add(new{slot=i,species=p.Species,form=p.Form,seen_before=seen,caught_before=caught,seen_after=Seen(copy,p.Species),caught_after=Caught(copy,p.Species),form_before=formBefore,form_after=formAfter,alpha_before=alphaBefore,alpha_after=alphaAfter});
}
if(copy is SAV9ZA z3){
 var used=new HashSet<int>(Enumerable.Range(0,copy.SlotCount).Select(i=>copy.GetBoxSlotAtIndex(i).HeldItem).Concat(Enumerable.Range(0,copy.PartyCount).Select(i=>copy.GetPartySlotAtIndex(i).HeldItem)).Where(i=>i!=0));
 var wanted=new Dictionary<ushort,ushort>{{150,663},{380,684},{381,685},{485,2567},{491,2568},{719,764},{718,2584},{807,2586},{801,2646}};
 foreach(var (species,item) in wanted){
 var bag=z3.Items.GetItem(item);
 var slots=Enumerable.Range(0,copy.SlotCount).Where(i=>copy.GetBoxSlotAtIndex(i).Species==species).ToArray();
 string status=used.Contains(item)?"ALREADY_ASSIGNED":bag.Count==0||!bag.IsValidPouch?"NOT_ACQUIRED":bag.IsHeld||bag.Count!=1?"INCONSISTENT_UNIQUE_ITEM":"AVAILABLE";
 // Audit-only: do not unlock stones or alter story progression.
 itemRows.Add(new{species,item,count=bag.Count,held=bag.IsHeld,pouch=bag.Pouch,slots,status});
 }
}
var data=(changes.Count>0||dexRegistered>0)?copy.Write().ToArray():raw;
var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=s.Version||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p))throw new IOException("Changed slot "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input))||!orig.SequenceEqual(File.ReadAllBytes(args[1])))throw new IOException("Input changed");
foreach(ushort sp in Enumerable.Range(1,s.MaxSpeciesID).Select(x=>(ushort)x)){
 if(Caught(s,sp)&&!Caught(read,sp)||Seen(s,sp)&&!Seen(read,sp))throw new IOException("Dex regression "+sp);
}
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var report=new{game=s.Version.ToString(),shortMoves,movesRepaired,dexRegistered,seen_before=s.SeenCount,caught_before=s.CaughtCount,seen_after=read.SeenCount,caught_after=read.CaughtCount,stoneApplied,sha256=Hash(data),moveRows,dexRows,itemRows};
File.WriteAllText(Path.Combine(output,"completion-audit.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{report.game,shortMoves,movesRepaired,dexRegistered,report.seen_before,report.caught_before,report.seen_after,report.caught_after,stoneApplied,report.sha256}));

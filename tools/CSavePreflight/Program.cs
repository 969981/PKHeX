using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=4)throw new ArgumentException("target-dir sources.tsv targets.tsv output");
EncounterEvent.RefreshMGDB();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
bool Own(PKM p,SaveFile s)=>p.OriginalTrainerName==s.OT&&p.OriginalTrainerGender==s.Gender&&p.ID32==s.ID32&&p.Language==s.Language;
string Clean(string x)=>x.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
var targetDir=args[0];var output=args[3];Directory.CreateDirectory(output);
var sources=new List<(string label,SaveFile sav,string path,string hash)>();
foreach(var line in File.ReadLines(args[1]).Skip(1)){
 var a=line.Split('\t');var bytes=File.ReadAllBytes(a[1]);var s=SaveUtil.GetSaveFile(bytes.ToArray(),a[1])??throw new IOException(a[1]);
 if(!s.ChecksumsValid||!s.IsVersionValid())throw new IOException("Carrier "+a[0]);sources.Add((a[0],s,a[1],Hash(bytes)));
}
var targets=File.ReadLines(args[2]).Skip(1).Select(x=>x.Split('\t')).ToArray();
var species=targets.Select(x=>ushort.Parse(x[2])).ToHashSet();
var pool=new List<(string label,SaveFile sav,int slot,PKM p,IEncounterTemplate enc)>();
foreach(var (label,sav,path,hash) in sources){
 for(int i=0;i<sav.SlotCount;i++){
  var p=sav.GetBoxSlotAtIndex(i);if(!species.Contains(p.Species)||p.IsEgg||!Valid(p)||!Own(p,sav))continue;
  var e=new LegalityAnalysis(p).EncounterOriginal;if(e is MysteryGift)continue;
  pool.Add((label,sav,i,p,e));
 }
}
using var detail=new StreamWriter(Path.Combine(output,"preflight-detail.tsv"));
detail.WriteLine("Kind\tGame\tSpecies\tForm\tSource\tSlot\tSourceOrigin\tSourceIV\tSourceAlpha\tExactTargetID\tTrackerPresent\tTrackerRequired\tConversion\tDestinationValid\tDestination6V\tStatus\tReport");
using var summary=new StreamWriter(Path.Combine(output,"preflight-summary.tsv"));
summary.WriteLine("Kind\tGame\tSpecies\tForm\tCandidates\tTrue6V\tExactID\tTrackerPresent\tTrackerRequiredMissing\tOfflineValid\tOfflineValid6V\tOfflineValidExactID\tStatus");
var dests=new Dictionary<string,(SaveFile sav,string path,string hash)>();
foreach(var t in targets){
 var kind=t[0];var game=t[1];ushort sp=ushort.Parse(t[2]);byte form=byte.Parse(t[3]);
 if(!dests.TryGetValue(game,out var dest)){
  var path=Directory.GetFiles(Path.Combine(targetDir,game)).Single();var bytes=File.ReadAllBytes(path);var sav=SaveUtil.GetSaveFile(bytes.ToArray(),path)??throw new IOException(path);
  if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Target "+game);dest=(sav,path,Hash(bytes));dests.Add(game,dest);
 }
 var s=dest.sav;int matches=0,six=0,exact=0,track=0,blocked=0,valid=0,valid6=0,validExact=0;
 foreach(var row in pool.Where(x=>x.p.Species==sp&&x.p.Form==form&&!x.p.IsShiny)){
  var p=row.p;bool true6=IV(p)==186;if(kind=="fixed"&&!true6)continue;
  if(kind=="fixed"&&s.Context==EntityContext.Gen9a&&Alpha(p))continue;
  bool own=Own(p,s);
  bool tracked=p is IHomeTrack{HasTracker:true};bool required=HomeTrackerUtil.IsRequired(row.enc,s.Context);
  matches++;if(true6)six++;if(own)exact++;if(tracked)track++;
  string state,conv="NOT_ATTEMPTED",report="";bool okay=false,after6=false;
  if(!s.Personal.IsPresentInGame(sp,form))state="NOT_PRESENT";
  else if(required&&!tracked){state="REAL_HOME_TRACKER_REQUIRED";blocked++;}
  else{
   try{
    PKM? q;if(p.GetType()==s.PKMType){q=p.Clone();conv="SAME_FORMAT";}else{q=EntityConverter.ConvertToType(p.Clone(),s.PKMType,out var c);conv=c.ToString();}
    if(q is not null){q.RefreshChecksum();var la=new LegalityAnalysis(q);okay=q.ChecksumValid&&la.Valid&&q.Species==sp&&q.Form==form&&!q.IsShiny&&q.Version==p.Version&&q.ID32==p.ID32&&q.OriginalTrainerName==p.OriginalTrainerName&&q.OriginalTrainerGender==p.OriginalTrainerGender&&q.Language==p.Language&&IV(q)==IV(p)&&la.EncounterOriginal is not MysteryGift&&(s.Context!=EntityContext.Gen9a||!Alpha(q));after6=okay&&IV(q)==186;report=Clean(la.Report());}
    if(okay){valid++;if(after6)valid6++;if(own)validExact++;}
    state=okay?(own?"OFFLINE_VALID_EXACT_ID":"OFFLINE_VALID_SOURCE_ID_ONLY"):"CONVERSION_REJECTED";
   }catch(Exception e){state="ERROR";report=Clean(e.Message);}
  }
  detail.WriteLine($"{kind}\t{game}\t{sp}\t{form}\t{row.label}\t{row.slot}\t{p.Version}\t{IV(p)}\t{Alpha(p)}\t{own}\t{tracked}\t{required}\t{conv}\t{okay}\t{after6}\t{state}\t{report}");
 }
 summary.WriteLine($"{kind}\t{game}\t{sp}\t{form}\t{matches}\t{six}\t{exact}\t{track}\t{blocked}\t{valid}\t{valid6}\t{validExact}\t{(validExact>0?"OFFLINE_EXACT_ID_REFERENCE":matches==0?"NO_CANDIDATE":valid>0?"SOURCE_ID_ONLY":"NO_OFFLINE_CONVERSION")}");
}
foreach(var x in sources)if(Hash(File.ReadAllBytes(x.path))!=x.hash)throw new IOException("Source changed");
foreach(var x in dests.Values)if(Hash(File.ReadAllBytes(x.path))!=x.hash)throw new IOException("Destination changed");
Console.WriteLine(JsonSerializer.Serialize(new{sources=sources.Count,targets=targets.Length,sourcePool=pool.Count,readOnly=true}));

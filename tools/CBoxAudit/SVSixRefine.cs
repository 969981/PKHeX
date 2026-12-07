using PKHeX.Core;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;

internal static class SVSixRefine
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static ulong Mix(ulong x){x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;x=(x^(x>>27))*0x94D049BB133111EBUL;return x^(x>>31);}
 // For a sum to equal 31 modulo 32, the low five bits of the two operands must be complementary.
 // Xoroshiro's state transition is linear over GF(2). Solve these equations for the seed.
 sealed record System64(ulong Particular,ulong[] Basis,int Rank);
 static ulong Outputs(ulong seed,int skip,int n){
  var r=new Xoroshiro128Plus(seed);for(int i=0;i<skip;i++)r.Next();
  ulong v=0;for(int j=0;j<n;j++){var (a,b)=r.GetState();v|=((a^b)&31UL)<<(j*5);r.Next();}return v;
 }
 static System64? Solve(int guaranteed,int extra,int width){
  int n=6-guaranteed,skip=3+guaranteed+extra,m=n*5;
  ulong target=m==0?0:(1UL<<m)-1,baseValue=Outputs(0,skip,n),rhs=target^baseValue;
  ulong[] equations=new ulong[m];bool[] b=new bool[m];
  for(int i=0;i<m;i++)b[i]=((rhs>>i)&1)!=0;
  for(int j=0;j<width;j++){ulong v=Outputs(1UL<<j,skip,n)^baseValue;for(int i=0;i<m;i++)if(((v>>i)&1)!=0)equations[i]|=1UL<<j;}
  int rank=0;var pivots=new List<int>();
  for(int j=0;j<width&&rank<m;j++){
   int p=rank;while(p<m&&((equations[p]>>j)&1)==0)p++;if(p==m)continue;
   (equations[p],equations[rank])=(equations[rank],equations[p]);(b[p],b[rank])=(b[rank],b[p]);
   for(int i=0;i<m;i++)if(i!=rank&&((equations[i]>>j)&1)!=0){equations[i]^=equations[rank];b[i]^=b[rank];}
   pivots.Add(j);rank++;
  }
  for(int i=rank;i<m;i++)if(equations[i]==0&&b[i])return null;
  ulong particular=0;for(int i=0;i<rank;i++)if(b[i])particular|=1UL<<pivots[i];
  var basis=new List<ulong>();for(int j=0;j<width;j++){if(pivots.Contains(j))continue;ulong v=1UL<<j;for(int i=0;i<rank;i++)if(((equations[i]>>j)&1)!=0)v|=1UL<<pivots[i];basis.Add(v);}
  if(Outputs(particular,skip,n)!=target||basis.Any(v=>Outputs(particular^v,skip,n)!=target))throw new IOException("GF2 system check");
  return new(particular,basis.ToArray(),rank);
 }
 static ulong Sample(System64 s,ulong r){ulong v=s.Particular;for(int j=0;j<s.Basis.Length;j++)if(((r>>j)&1)!=0)v^=s.Basis[j];return v;}
 public static int Run(string path,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  if(save.Version is not(GameVersion.SL or GameVersion.VL))throw new IOException("SV only");
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var occupied=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var used=new HashSet<ulong>();var changes=new Dictionary<int,PKM>();
  long limit=long.Parse(Environment.GetEnvironmentVariable("CBOX_SV_TRIALS")??"2000000");ulong salt=ulong.Parse(Environment.GetEnvironmentVariable("CBOX_SV_SALT")??"620001");
  bool apply=Environment.GetEnvironmentVariable("CBOX_SV_APPLY")=="1";
  bool allowNature=Environment.GetEnvironmentVariable("CBOX_SV_ALLOW_NATURE")=="1";
  bool allowTera=Environment.GetEnvironmentVariable("CBOX_SV_ALLOW_TERA")=="1";
  int target=0,pass=0,fixedIV=0,other=0;long trials=0;var types=new Dictionary<string,int>();
  var systems=new Dictionary<(int,int,int),System64?>();
  string? poolPath=Environment.GetEnvironmentVariable("CBOX_SV_POOL");
  var pool=poolPath is null?null:File.ReadLines(poolPath).Skip(1).Select(x=>x.Split('\t')).Select(x=>(F:int.Parse(x[0]),Seed:Convert.ToUInt32(x[1],16),Xor:int.Parse(x[2]))).ToArray();
  using var log=new StreamWriter(Path.Combine(output,"sv-six.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tOrigin\tFlawless\tShinyRule\tTrials\tSeed\tGF2Rank\tEC\tPID\tScaleBefore\tScaleAfter\tOldHash\tCandidateHash\tStatus\tNatureBefore\tNatureAfter\tTeraOriginalBefore\tTeraOriginalAfter\tStatAlignment\tEffectiveTera");
  for(int i=0;i<prior.Length;i++){
   if(prior[i] is not PK9 old||old.Species==0||old.IVTotal==186)continue;
   var a=new LegalityAnalysis(old);if(!a.Valid||!old.ChecksumValid)throw new IOException("Baseline illegal");
   var e=a.EncounterOriginal;if(!RealCarrier.Own(old,save)||old.IsEgg||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i)||a.EncounterMatch is MysteryGift||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true})continue;
   if(e.GetType().GetProperty("IVs")?.GetValue(e) is IndividualValueSet s&&s.IsSpecified){fixedIV++;continue;}
   var st=e as EncounterStatic9;var tera=e as EncounterTera9;var dist=e as EncounterDist9;if(st is null&&tera is null&&dist is null){other++;continue;}
   var pi=PersonalTable.SV[e.Species,e.Form];var f=((IFlawlessIVCount)e).FlawlessIVCount;
   var param=st is not null?new GenerateParam9(e.Species,pi.Gender,f,1,st.FixedBall!=Ball.None?st.Size:(byte)0,st.FixedBall!=Ball.None?st.Size:(byte)0,st.ScaleType,st.Size,st.Ability,st.Shiny)
    :dist is not null?new GenerateParam9(e.Species,pi.Gender,f,1,0,0,dist.ScaleType,dist.Scale,dist.Ability,dist.Shiny,dist.Nature)
    :new GenerateParam9(e.Species,pi.Gender,f,1,0,0,0,0,tera!.Ability,tera.Shiny);
   var gem=((IGemType)e).TeraType;
   var c=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   int width=st is not null?64:32;target++;bool found=false;long count=0;ulong hit=0;int rank=-1;string hash="",ec="",pid="";byte newScale=old.Scale;Nature newNature=old.Nature;MoveType newTera=old.TeraTypeOriginal;
   var g=old.Clone();
   var selected=pool is null?null:pool.Where(x=>x.F==f&&(x.Xor==0)==(old.ShinyXor==0)).Select(x=>x.Seed).Distinct().ToArray();
   for(long j=0;j<(selected is null?limit:selected.Length);j++){
    count++;int extra=(int)(j%4);var key=((int)f,extra,width);if(!systems.TryGetValue(key,out var sys))systems[key]=sys=Solve(f,extra,width);
    ulong mixed=Mix(salt+(ulong)j*0x9E3779B97F4A7C15UL+old.EncryptionConstant);
    // Every eighth trial uses an unrestricted seed to cover other rejection sequences.
    ulong seed=selected is not null?selected[j]:sys is not null&&j%8!=7?Sample(sys,mixed):width==32?(uint)mixed:mixed;
    if(width==32&&seed>=uint.MaxValue||used.Contains(seed))continue;
    if(tera is not null&&!tera.CanBeEncountered((uint)seed)||dist is not null&&!dist.CanBeEncountered((uint)seed))continue;
    var originalTera=(MoveType)Tera9RNG.GetTeraType(seed,gem,e.Species,e.Form);
    if(originalTera!=old.TeraTypeOriginal&&!allowTera)continue;
    if(!Encounter9RNG.GenerateData(g,param,c,seed)||g.IVTotal!=186)continue;
    if(st is not null){if(st.Gender!=FixedGenderUtil.GenderRandom)g.Gender=st.Gender;if(st.Nature.IsFixed)g.Nature=st.Nature;}
    if(g.IsShiny!=old.IsShiny||(g.ShinyXor==0)!=(old.ShinyXor==0)||g.Gender!=old.Gender||!allowNature&&g.Nature!=old.Nature||occupied.Contains((g.EncryptionConstant,g.PID)))continue;
    // Preserve the current ability and mint alignment. Native raid validation allows legal Capsule/Patch changes.
    if((old.Scale==0||old.Scale==255)&&g.Scale!=old.Scale)continue;
    if(st is null&&!Encounter9RNG.IsMatch(g,param,seed))continue;
    var q=old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.Scale=g.Scale;q.Nature=g.Nature;q.TeraTypeOriginal=originalTera;if(q.TeraType!=old.TeraType)q.TeraTypeOverride=old.TeraType;q.ResetPartyStats();
    if(!Valid(q,e)||q.CurrentLevel!=old.CurrentLevel||q.StatAlignment!=old.StatAlignment||q.TeraType!=old.TeraType||st is null&&!Encounter9RNG.IsMatch(q,param,seed))continue;
    var replay=old.Clone();if(!Encounter9RNG.GenerateData(replay,param,c,seed)||replay.IVTotal!=186||replay.PID!=q.PID||replay.EncryptionConstant!=q.EncryptionConstant||replay.HeightScalar!=q.HeightScalar||replay.WeightScalar!=q.WeightScalar||replay.Scale!=q.Scale)throw new IOException("Replay mismatch");
    if(apply){
     var undo=q.Clone();undo.EncryptionConstant=old.EncryptionConstant;undo.PID=old.PID;undo.IV_HP=old.IV_HP;undo.IV_ATK=old.IV_ATK;undo.IV_DEF=old.IV_DEF;undo.IV_SPA=old.IV_SPA;undo.IV_SPD=old.IV_SPD;undo.IV_SPE=old.IV_SPE;undo.HyperTrainFlags=old.HyperTrainFlags;undo.HeightScalar=old.HeightScalar;undo.WeightScalar=old.WeightScalar;undo.Scale=old.Scale;undo.Nature=old.Nature;undo.TeraTypeOriginal=old.TeraTypeOriginal;undo.TeraTypeOverride=old.TeraTypeOverride;undo.ResetPartyStats();undo.RefreshChecksum();var norm=old.Clone();norm.ResetPartyStats();norm.RefreshChecksum();
     if(!Stored(undo).SequenceEqual(Stored(norm)))throw new IOException("Unapproved bytes changed");
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e))throw new IOException("Write mismatch");changes[i]=back;
    }
    hit=seed;rank=sys?.Rank??-1;ec=q.EncryptionConstant.ToString("X8");pid=q.PID.ToString("X8");hash=H(q);newScale=q.Scale;newNature=q.Nature;newTera=q.TeraTypeOriginal;used.Add(seed);occupied.Add((q.EncryptionConstant,q.PID));found=true;pass++;types[e.GetType().Name]=types.GetValueOrDefault(e.GetType().Name)+1;break;
   }
   trials+=count;log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{e.GetType().Name}\t{f}\t{param.Shiny}\t{count}\t{(found?hit.ToString("X16"):"")}\t{rank}\t{ec}\t{pid}\t{old.Scale}\t{newScale}\t{H(old)}\t{hash}\t{(found?"PASS":"BOUNDED_NO_HIT")}\t{old.Nature}\t{newNature}\t{old.TeraTypeOriginal}\t{newTera}\t{old.StatAlignment}\t{old.TeraType}");
  }
  if(apply){
   var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
   if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
   for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
   for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Strict legality");}
   File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  }
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{target,pass,trials,fixedIV,other,changed=changes.Count,types,limit,salt,pool=poolPath is not null,allowNature,allowTera,limitation="Bounded GF2 seed search plus native PKHeX replay. Original level, gender, current ability, mint alignment, effective tera and extreme scale preserved. Native nature/tera can differ only under explicit development options. No simulator or HOME verification."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}
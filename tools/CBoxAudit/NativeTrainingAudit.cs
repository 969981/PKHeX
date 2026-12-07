using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class NativeTrainingAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
 static string Join(IEnumerable<int> x)=>string.Join(",",x);
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
  ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  int occupied=0,legal=0,own=0,eligible=0,avN=0,avFull=0,gvN=0,gvFull=0,evN=0,evFull=0,dynN=0,dynFull=0,gmaxN=0,gmaxOn=0,gmaxEligible=0,teraN=0,teraFixed=0,htN=0,htTrue=0,htEffective=0,formN=0,formNonzero=0,formAlt=0;
  var probes=new Dictionary<string,int>();
  using var log=new StreamWriter(Path.Combine(output,"native-training.tsv"));log.WriteLine("Slot\tSpecies\tForm\tGender\tOrigin\tOwn\tEligible\tLevel\tMetLevel\tIVs\tTrue6V\tEffective6V\tHTFlags\tAV\tAVMax\tGVStored\tGVEffort\tGVMax\tEVTotal\tEVMax\tDynamax\tGmax\tGmaxPossible\tTeraOriginal\tTeraOverride\tTeraEffective\tTeraFixedSpecies\tFormArg\tFormSpecial\tProbes\tHash");
  for(int i=0;i<save.SlotCount;i++){
   var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;var a=new LegalityAnalysis(p);if(!a.Valid||!p.ChecksumValid)throw new IOException($"Strict legality {i}: {a.Report()}");legal++;var e=a.EncounterOriginal;
   bool self=RealCarrier.Own(p,save);if(self)own++;bool allow=self&&a.EncounterMatch is not MysteryGift&&e is not (MysteryGift or IFixedTrainer {IsFixedTrainer:true})&&!p.IsEgg&&p is not IHomeTrack {HasTracker:true}&&!save.IsBoxSlotOverwriteProtected(i);if(allow)eligible++;
   var tests=new List<string>();void Probe(string name,Action<PKM> edit){var q=p.Clone();edit(q);q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();bool ok=Valid(q,e)&&q.CurrentLevel==p.CurrentLevel&&q.IVTotal==p.IVTotal;tests.Add(name+":"+(ok?"PASS":"REJECT"));if(ok)probes[name]=probes.GetValueOrDefault(name)+1;}
   int[] iv=[p.IV_HP,p.IV_ATK,p.IV_DEF,p.IV_SPA,p.IV_SPD,p.IV_SPE];bool true6=iv.All(x=>x==31);bool eff=true6;
   string hf="NA";if(p is IHyperTrain h&&p.Context!=EntityContext.Gen8a){htN++;hf=h.HyperTrainFlags.ToString();bool[] flags=[h.HT_HP,h.HT_ATK,h.HT_DEF,h.HT_SPA,h.HT_SPD,h.HT_SPE];eff=iv.Select((x,j)=>x==31||flags[j]).All(x=>x);if(true6)htTrue++;if(eff)htEffective++;if(allow&&!eff)Probe("HT",q=>{var t=(IHyperTrain)q;t.HT_HP=q.IV_HP!=31;t.HT_ATK=q.IV_ATK!=31;t.HT_DEF=q.IV_DEF!=31;t.HT_SPA=q.IV_SPA!=31;t.HT_SPD=q.IV_SPD!=31;t.HT_SPE=q.IV_SPE!=31;});}
   string av="NA",avMax="NA",gv="NA",gve="NA",gvMax="NA",ev="NA",evMax="NA";
   if(p is IAwakened aw&&p is PB7){avN++;int[] v=[aw.AV_HP,aw.AV_ATK,aw.AV_DEF,aw.AV_SPA,aw.AV_SPD,aw.AV_SPE];av=Join(v);bool full=v.All(x=>x==200);avMax=full.ToString();if(full)avFull++;else if(allow)Probe("AV",q=>{var t=(IAwakened)q;t.AV_HP=t.AV_ATK=t.AV_DEF=t.AV_SPA=t.AV_SPD=t.AV_SPE=200;});}
   if(p is IGanbaru g&&p is PA8){gvN++;int[] v=[g.GV_HP,g.GV_ATK,g.GV_DEF,g.GV_SPA,g.GV_SPD,g.GV_SPE];int[] actual=v.Select((x,j)=>x+GanbaruExtensions.GetBias(iv[j])).ToArray();gv=Join(v);gve=Join(actual);bool full=actual.All(x=>x==10);gvMax=full.ToString();if(full)gvFull++;else if(allow)Probe("GV",q=>{var t=(IGanbaru)q;t.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));t.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));t.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));t.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));t.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));t.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));});}
   if(p is PK8 or PB8 or PK9 or PA9){evN++;ev=p.EVTotal.ToString();bool full=p.EVTotal==510;evMax=full.ToString();if(full)evFull++;}
   string dy="NA",gm="NA",gp="NA";if(p is PK8 d){dynN++;dy=d.DynamaxLevel.ToString();if(d.DynamaxLevel==10)dynFull++;else if(allow)Probe("DYNAMAX",q=>((PK8)q).DynamaxLevel=10);gmaxN++;gm=d.CanGigantamax.ToString();if(d.CanGigantamax){gmaxOn++;gmaxEligible++;gp="True";}else if(allow){var q=d.Clone();q.CanGigantamax=true;bool ok=Valid(q,e);gp=ok.ToString();if(ok){gmaxEligible++;probes["GMAX"]=probes.GetValueOrDefault("GMAX")+1;tests.Add("GMAX:PASS");}}}
   string tor="NA",tov="NA",te="NA",tf="NA";if(p is PK9 t){teraN++;tor=t.TeraTypeOriginal.ToString();tov=t.TeraTypeOverride.ToString();te=t.TeraType.ToString();bool fixedType=!TeraTypeUtil.CanChangeTeraType(p.Species);tf=fixedType.ToString();if(fixedType)teraFixed++;}
   string arg="NA";bool special=p.Form!=0;if(p is IFormArgument f){formN++;arg=f.FormArgument.ToString();if(f.FormArgument!=0){formNonzero++;special=true;}}if(special)formAlt++;
   log.WriteLine(string.Join("\t",new object[]{i,p.Species,p.Form,p.Gender,e.GetType().Name,self,allow,p.CurrentLevel,p.MetLevel,Join(iv),true6,eff,hf,av,avMax,gv,gve,gvMax,ev,evMax,dy,gm,gp,tor,tov,te,tf,arg,special,string.Join(",",tests),H(Stored(p))}));
  }
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{occupied,legal,own,eligible,avN,avFull,gvN,gvFull,evN,evFull,dynN,dynFull,gmaxN,gmaxOn,gmaxEligible,teraN,teraFixed,htN,htTrue,htEffective,formN,formNonzero,formAlt,probes,sourceSHA256=H(bytes),limitation="Read-only audit and same-level clone tests. GmaxPossible reflects PKHeX legality acceptance, not gameplay or soup availability proof. No changes to Tera, form arguments, level or original fields. Strict missing tracker=Invalid; no HOME/emulator test."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}
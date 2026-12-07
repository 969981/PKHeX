using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class CoverageRefine
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p){p.RefreshChecksum();return p.ChecksumValid&&new LegalityAnalysis(p).Valid;}
 static bool Alpha(PKM p)=>p is IAlphaReadOnly {IsAlpha:true};
 static (ushort,byte,uint) Key(PKM p)=>(p.Species,p.Form,p.Species==869&&p is IFormArgument a?a.FormArgument:0u);
 static bool SameOrigin(PKM p,IEncounterable e)=>Equals(e,new LegalityAnalysis(p).EncounterOriginal);
 static bool Pair(GameVersion v,GameVersion w)=>v==w|| (v is GameVersion.GP or GameVersion.GE)&&(w is GameVersion.GP or GameVersion.GE)||(v is GameVersion.BD or GameVersion.SP)&&(w is GameVersion.BD or GameVersion.SP)||(v is GameVersion.SW or GameVersion.SH)&&(w is GameVersion.SW or GameVersion.SH)||(v is GameVersion.SL or GameVersion.VL)&&(w is GameVersion.SL or GameVersion.VL);
 static void Refresh(PKM p){if(p is PA8 la){la.ResetHeight();la.ResetWeight();}p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 static int Mask(byte f)=>FormItem.GetItemOgerpon(f);
 static bool FormSet(PKM p,ushort species,byte form,uint arg,PKM? example){
  bool changed=p.Species!=species||p.Form!=form;int ability=p.AbilityNumber;p.Species=species;p.Form=form;
  if(changed){p.Nickname=SpeciesName.GetSpeciesNameGeneration(species,p.Language,p.Generation);p.IsNicknamed=false;p.RefreshAbility(ability==4?2:ability==2?1:0);}
  if(p is IFormArgument fa){if(species==869)fa.FormArgument=arg;else if(example is IFormArgument ea)fa.FormArgument=ea.FormArgument;}
  if(species==1017){p.HeldItem=Mask(form);if(p is PK9 pk){pk.TeraTypeOverride=form switch{0=>(MoveType)TeraTypeUtil.OverrideNone,1=>MoveType.Water,2=>MoveType.Fire,3=>MoveType.Rock,_=>MoveType.Grass};}}
  else if(example is not null)p.HeldItem=example.HeldItem;
  if(species==649)p.HeldItem=FormItem.GetItemGenesect(form);
  if(species==493&&p is not PA8)p.HeldItem=FormItem.GetItemArceus(form,p.Format);
  if(species==773)p.HeldItem=FormItem.GetItemSilvally(form);
  if(species==487&&p is not PA8)p.HeldItem=form==1?(p.Format>=9?1779:112):0;
  if(species==483&&p is PK9)p.HeldItem=form==1?1777:0;
  if(species==484&&p is PK9)p.HeldItem=form==1?1778:0;
  if(species==647&&form==1&&!p.HasMove((int)Move.SecretSword))p.Move1=(ushort)Move.SecretSword;
  if(changed&&species!=1017){p.SetMoveset();if(species==647&&form==1&&!p.HasMove((int)Move.SecretSword))p.Move1=(ushort)Move.SecretSword;}
  p.HealPP();Refresh(p);return true;
 }
 internal static PKM? Generate(SaveFile save,PKM? example,ushort species,byte form,uint arg,bool wantAlpha,bool wantShiny,HashSet<(uint,uint)> used,out int attempts,byte? requiredGender=null){
  attempts=0;
  var templates=new List<(IEncounterable E,GameVersion V)>();
  if(example is not null){var e=new LegalityAnalysis(example).EncounterOriginal;if(e is not MysteryGift&&e is not IFixedTrainer{IsFixedTrainer:true})templates.Add((e,example.Version));}
  var versions=new[]{save.Version,example?.Version??save.Version,save.Version switch{GameVersion.GP=>GameVersion.GE,GameVersion.GE=>GameVersion.GP,GameVersion.BD=>GameVersion.SP,GameVersion.SP=>GameVersion.BD,GameVersion.SW=>GameVersion.SH,GameVersion.SH=>GameVersion.SW,GameVersion.SL=>GameVersion.VL,GameVersion.VL=>GameVersion.SL,_=>save.Version}}.Distinct().Where(v=>Pair(v,save.Version));
  foreach(var v in versions){
   var tr=new SimpleTrainerInfo(v){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
   foreach(byte gender in new byte[]{0,1,2}){
    var probe=save.BlankPKM;probe.Species=species;probe.Form=form;probe.Gender=gender;probe.CurrentLevel=100;
    foreach(var e in EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),v).Where(e=>e.Context==save.Context&&e is not MysteryGift&&e is not IFixedTrainer{IsFixedTrainer:true}).Distinct())
     templates.Add((e,v));
   }
  }
  var list=templates.Distinct().Where(x=>(x.E is IAlphaReadOnly a&&a.IsAlpha)==wantAlpha&&x.E is not EncounterStatic9{StarterBoxLegend:true}&&(wantShiny?x.E.Shiny!=Shiny.Never:!x.E.Shiny.IsShiny()))
   .OrderByDescending(x=>example is not null&&Equals(x.E,new LegalityAnalysis(example).EncounterOriginal))
   .ThenByDescending(x=>x.E.Species==species&&x.E.Form==form).ThenByDescending(x=>x.E is IFlawlessIVCount f?f.FlawlessIVCount:0)
   .GroupBy(x=>(x.V,x.E.GetType(),x.E.Species,x.E.Form,x.E.Shiny,x.E.LevelMin)).Select(x=>x.First()).Take(12).ToArray();
  PKM? best=null;
  foreach(var (e,v) in list){
   if(e is not IEncounterConvertible conv)continue;
   var tr=new SimpleTrainerInfo(v){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
   var c=EncounterCriteria.Unrestricted with {Shiny=wantShiny?Shiny.Always:Shiny.Never,Gender=requiredGender is {} rg?(Gender)rg:Gender.Random};
   var strict=c with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   foreach(var criterion in new[]{strict,c}){
    attempts++;
    try{
     var p=conv.ConvertToPKM(tr,criterion);
     if(p.IsEgg||p.GetType()!=save.PKMType||p.IsShiny!=wantShiny||requiredGender.HasValue&&p.Gender!=requiredGender.Value||Alpha(p)!=wantAlpha||!RealCarrier.Own(p,save)||used.Contains((p.EncryptionConstant,p.PID)))continue;
     var generatedSpecies=p.Species;var generatedForm=p.Form;
     if(generatedSpecies!=species||generatedForm!=form)p.CurrentLevel=(byte)100;
     FormSet(p,species,form,arg,example);
     if(!Valid(p)||!SameOrigin(p,e))continue;
     // Use minimum tested legal level, without regressing the matched source encounter.
     for(int lv=p.MetLevel;lv<p.CurrentLevel;lv++){var q=p.Clone();q.CurrentLevel=(byte)lv;Refresh(q);if(Valid(q)&&SameOrigin(q,e)){p=q;break;}}
     var q2=p.Clone();
     if(q2 is IAwakened aw)aw.AwakeningMaximize();
     if(q2 is IGanbaru g){g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q2.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q2.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q2.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q2.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q2.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q2.IV_SPE));}
     if(q2 is PK8 or PB8 or PK9 or PA9){q2.EV_HP=q2.EV_ATK=q2.EV_DEF=q2.EV_SPA=q2.EV_SPD=q2.EV_SPE=0;var pi=q2.PersonalInfo;if(pi.ATK>=pi.SPA)q2.EV_ATK=252;else q2.EV_SPA=252;if(pi.SPE>=75){q2.EV_SPE=252;q2.EV_HP=6;}else{q2.EV_HP=252;q2.EV_DEF=6;}q2.StatAlignment=pi.ATK>=pi.SPA?(pi.SPE>=90?Nature.Jolly:Nature.Adamant):(pi.SPE>=90?Nature.Timid:Nature.Modest);}
     q2.CurrentFriendship=255;q2.HealPP();Refresh(q2);if(Valid(q2)&&SameOrigin(q2,e))p=q2;
     if(best is null||p.IVTotal>best.IVTotal)best=p;
     if(p.IVTotal==186)return p;
    }catch(Exception){}
   }
   if(best is not null)return best;
  }
  return best;
 }
 internal static int[] Items(PKM p,SaveFile s){
  if(p.Species==1017&&p.Form!=0)return [Mask(p.Form)];
  if(s.Version==GameVersion.ZA){
   var m=new List<int>();if(p.Form==0||p.Species==670&&p.Form==5){for(byte f=1;f<32;f++){var id=ItemStorage9ZA.GetExpectedMegaStoneOrPrimalOrb(p.Species,f);if(id!=0&&!m.Contains(id))m.Add(id);}}
   m.AddRange(p.PersonalInfo.ATK>=p.PersonalInfo.SPA?new[]{270,234,220,217}:new[]{270,234,279,217});return m.ToArray();
  }
  return p.PersonalInfo.ATK>=p.PersonalInfo.SPA?[270,234,220,217]:[270,234,297,217];
 }
 public static int Run(string path,string peer,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var other=RealCarrier.Load(peer);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  if(!Pair(save.Version,other.Version)||save.Context!=other.Context)throw new IOException("Pair mismatch");
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var originalParty=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var peers=Enumerable.Range(0,other.SlotCount).Select(i=>other.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
  var present=prior.Where(p=>p.Species!=0).GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First());
  var pp=peers.GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First());
  var used=prior.Concat(peers).Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var changes=new Dictionary<int,PKM>();var free=new Queue<int>(Enumerable.Range(0,prior.Length).Where(i=>prior[i].Species==0&&!save.IsBoxSlotOverwriteProtected(i)));
  var targets=new HashSet<(ushort,byte,uint)>(present.Keys.Concat(pp.Keys));
  // Include all persistable species/forms exposed by the current game's personal table.
  for(ushort s=1;s<=save.MaxSpeciesID;s++){if(!save.Personal.IsSpeciesInGame(s))continue;for(byte f=0;f<save.Personal[s].FormCount;f++){if(!save.Personal.IsPresentInGame(s,f)||FormInfo.IsLordForm(s,f,save.Context)||FormInfo.IsBattleOnlyForm(s,f,save.Generation)||FormInfo.IsFusedForm(s,f,save.Generation))continue;targets.Add((s,f,0));if(s==869)for(uint a=1;a<=6;a++)targets.Add((s,f,a));}}
  // Forms of Ogerpon persist in the SV box with their matching mask.
  if(save.Context==EntityContext.Gen9)for(byte f=0;f<4;f++)targets.Add((1017,f,0));
  bool alphaAlbum=Environment.GetEnvironmentVariable("CBOX_ALPHA_ALBUM")=="1";
  int added=0,unresolved=0,attempts=0,nonalphaFallback=0,normalFallback=0,itemAdded=0,mega=0;
  using var log=new StreamWriter(Path.Combine(output,"coverage.tsv"));log.WriteLine("Species\tForm\tFormArg\tStatus\tAttempts\tShiny\tAlpha\tIVTotal\tLevel\tSource\tSlot");
  foreach(var k in targets.OrderBy(k=>k.Item1).ThenBy(k=>k.Item2).ThenBy(k=>k.Item3)){
   if(present.ContainsKey(k)){var x=present[k];log.WriteLine($"{k.Item1}\t{k.Item2}\t{k.Item3}\tPRESENT\t0\t{x.IsShiny}\t{Alpha(x)}\t{x.IVTotal}\t{x.CurrentLevel}\t{new LegalityAnalysis(x).EncounterOriginal.GetType().Name}\t");continue;}
   if(free.Count==0){unresolved++;log.WriteLine($"{k.Item1}\t{k.Item2}\t{k.Item3}\tCAPACITY");continue;}
   PKM? ex=pp.GetValueOrDefault(k)??present.Values.FirstOrDefault(p=>p.Species==k.Item1&&p.Form==k.Item2)??present.Values.FirstOrDefault(p=>p.Species==k.Item1)??peers.FirstOrDefault(p=>p.Species==k.Item1);
   // The paired albums use ordinary fallback for unavailable alpha. No alpha bits are fabricated.
   PKM? q=null;int tried=0;
   foreach(bool a in alphaAlbum?new[]{true,false}:new[]{false}){
    foreach(bool shiny in new[]{true,false}){
     q=Generate(save,ex,k.Item1,k.Item2,k.Item3,a,shiny,used,out int n);tried+=n;if(q is not null)break;
    }
    if(q is not null)break;
   }
   attempts+=tried;
   if(q is null){unresolved++;log.WriteLine($"{k.Item1}\t{k.Item2}\t{k.Item3}\tUNRESOLVED\t{tried}");log.Flush();continue;}
   int slot=free.Peek();copy.SetBoxSlotAtIndex(q,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum|EntityImportFlags.Dex));
   var back=copy.GetBoxSlotAtIndex(slot);
   if(!Valid(back)||Key(back)!=k||!Stored(back).SequenceEqual(Stored(q)))throw new IOException("Insert mismatch");
   free.Dequeue();changes[slot]=back;present[k]=back;used.Add((back.EncryptionConstant,back.PID));added++;
   if(alphaAlbum&&!Alpha(back))nonalphaFallback++;if(!back.IsShiny)normalFallback++;
   log.WriteLine($"{k.Item1}\t{k.Item2}\t{k.Item3}\tADDED\t{tried}\t{back.IsShiny}\t{Alpha(back)}\t{back.IVTotal}\t{back.CurrentLevel}\t{new LegalityAnalysis(back).EncounterOriginal.GetType().Name}\t{slot}");log.Flush();
  }
  var inv=copy.Inventory;
  using var il=new StreamWriter(Path.Combine(output,"items.tsv"));il.WriteLine("Slot\tSpecies\tForm\tItem\tStatus");
  if(save.Context is not (EntityContext.Gen7b or EntityContext.Gen8a)){
   var owned=Enumerable.Range(0,copy.SlotCount).Select(i=>copy.GetBoxSlotAtIndex(i)).Concat(Enumerable.Range(0,copy.PartyCount).Select(i=>copy.GetPartySlotAtIndex(i))).Where(p=>p.Species!=0&&p.HeldItem!=0).Select(p=>p.HeldItem).ToHashSet();
   for(int i=0;i<copy.SlotCount;i++){
    var p=copy.GetBoxSlotAtIndex(i);if(p.Species==0||p.HeldItem!=0||copy.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(p,save))continue;
    var e=new LegalityAnalysis(p).EncounterOriginal;if(e is MysteryGift or IFixedTrainer{IsFixedTrainer:true})continue;
    foreach(int item in Items(p,save)){
     if(item==0)continue;bool unique=save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)item);
     if(unique&&owned.Contains(item))continue;
     var pouch=inv.Pouches.FirstOrDefault(x=>x.CanContain((ushort)item)&&inv.IsLegal(x.Type,(ushort)item,1));if(pouch is null)continue;
     var q=p.Clone();q.HeldItem=item;if(!Valid(q)||!SameOrigin(q,e))continue;
     if(unique){var entry=pouch.Items.FirstOrDefault(x=>x.Index==item&&x.Count>0);if(entry is not null){if(entry.Count==1)entry.Clear();else entry.Count--;}owned.Add(item);mega++;}
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Valid(back)||!Stored(back).SequenceEqual(Stored(q)))throw new IOException("Item write");
     changes[i]=back;itemAdded++;il.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{item}\t{(unique?"UNIQUE_MEGA_OR_ORB":"ORDINARY")}");break;
    }
   }
   inv.CopyTo(copy);
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=originalParty.Length)throw new IOException("Carrier");
  for(int i=0;i<originalParty.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(originalParty[i]))throw new IOException("Party");
  var final=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();if(final.Any(p=>!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Strict readback");
  var expected=Enumerable.Range(0,prior.Length).Select(i=>changes.GetValueOrDefault(i)??prior[i]).Where(p=>p.Species!=0).Select(H).Order().ToArray();
  if(!final.Select(H).Order().SequenceEqual(expected))throw new IOException("Stored readback mismatch");
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var json=JsonSerializer.Serialize(new{game=save.Version.ToString(),alphaAlbum,targets=targets.Count,added,unresolved,attempts,nonalphaFallback,normalFallback,itemAdded,mega,occupied=final.Length,shiny=final.Count(p=>p.IsShiny),alpha=final.Count(Alpha),true6v=final.Count(p=>p.IVTotal==186),held=final.Count(p=>p.HeldItem!=0),limitation="Personal-table and paired-album coverage, bounded encounter generation; unresolved is not proof of impossibility. Offline edited collection; no HOME or game verification. Battle/fused forms excluded. Ordinary items added as requested."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}
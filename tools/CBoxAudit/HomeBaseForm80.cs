using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class HomeBaseForm80 {
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
 static bool Target(PKM p)=>p.Form>0&&p.HeldItem>0&&(p.Species switch{
 483=>p.Format>=9&&p.Form==1&&p.HeldItem==1777,
 484=>p.Format>=9&&p.Form==1&&p.HeldItem==1778,
 487=>p.Form==1&&p.HeldItem==(p.Format>=9?1779:112),
 493=>p.Form==FormItem.GetFormArceus(p.HeldItem,p.Format),
 649=>p.Form==FormItem.GetFormGenesect(p.HeldItem),
 773=>p.Form==FormItem.GetFormSilvally(p.HeldItem),
 1017=>p.Form<4&&p.Form==FormItem.GetFormOgerpon(p.HeldItem),
 _=>false
 });
 public static int Run(string path,string output){
  var raw=File.ReadAllBytes(path);var sav=RealCarrier.Load(path);var copy=sav.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,sav.SlotCount).Select(i=>sav.GetBoxSlotAtIndex(i)).ToArray();
  var bag=sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,sav.PartyCount).Select(i=>Stored(sav.GetPartySlotAtIndex(i))).ToArray();
  var edits=new Dictionary<int,PKM>();int legal=0,invalid=0,abilityChanges=0,occupied=0;
  using var log=new StreamWriter(Path.Combine(output,"form-edits.tsv"));
  log.WriteLine("Slot\tSpecies\tBeforeForm\tAfterForm\tHeldItem\tBeforeAbility\tAfterAbility\tAbilitySlot\tEC\tPID\tBeforeHash\tAfterHash\tAfterLegal\tLegalityReport");
  for(int i=0;i<prior.Length;i++){
   var p=prior[i];if(p.Species==0)continue;occupied++;
   var before=new LegalityAnalysis(p);if(!p.ChecksumValid||!before.Valid)throw new IOException("Baseline illegal "+i);
   if(!Target(p))continue;
   if(p.IsEgg||sav.IsBoxSlotOverwriteProtected(i)||p is IHomeTrack{HasTracker:true})throw new IOException("Protected target "+i);
   var q=p.Clone();q.Form=0;
   // Recalculate native form-dependent ability using the existing ability slot, not a new chosen slot.
   if(q is PK8 or PB8 or PK9 or PA9)q.RefreshAbility(p.AbilityNumber>>1);
   q.ResetPartyStats();q.RefreshChecksum();
   if(q.HeldItem!=p.HeldItem||q.EncryptionConstant!=p.EncryptionConstant||q.PID!=p.PID||q.ID32!=p.ID32||q.Species!=p.Species||q.IV_HP!=p.IV_HP||q.IV_ATK!=p.IV_ATK||q.IV_DEF!=p.IV_DEF||q.IV_SPA!=p.IV_SPA||q.IV_SPD!=p.IV_SPD||q.IV_SPE!=p.IV_SPE||q.CurrentLevel!=p.CurrentLevel||q.IsShiny!=p.IsShiny||q.AbilityNumber!=p.AbilityNumber)throw new IOException("Target invariants");
   var check=new LegalityAnalysis(q);if(check.Valid)legal++;else invalid++;
   if(q.Ability!=p.Ability)abilityChanges++;
   copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
   var back=copy.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(back))||!back.ChecksumValid)throw new IOException("Slot write");
   edits[i]=back;
   log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{q.Form}\t{p.HeldItem}\t{p.Ability}\t{q.Ability}\t{q.AbilityNumber}\t{p.EncryptionConstant:X8}\t{p.PID:X8}\t{Hash(Stored(p))}\t{Hash(Stored(q))}\t{check.Valid}\t{Clean(check.Report())}");
  }
  var data=edits.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=sav.ID32||read.OT!=sav.OT||read.Version!=sav.Version||read.Gender!=sav.Gender||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(edits.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback slot "+i);if(q.Species!=0&&!q.ChecksumValid)throw new IOException("Checksum");}
  if(!raw.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{occupied,changed=edits.Count,legal,invalid,abilityChanges,sourceSha256=Hash(raw),outputSha256=Hash(data),limitation="Intentionally inconsistent held item/base form test copy. Not HOME-validated. No tracker changes. Original save untouched."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}

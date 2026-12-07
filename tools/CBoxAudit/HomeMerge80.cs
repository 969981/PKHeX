using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class HomeMerge80{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static string Clean(string s)=>s.Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');
 public static int Run(string path,string output,string manifest){
  var raw=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var cache=new Dictionary<string,SaveFile>();var rows=File.ReadLines(manifest).Skip(1).Select(l=>l.Split('\t')).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var entries=new List<(PKM p,string[] row)>();var pairs=new HashSet<(uint,uint)>();
  foreach(var r in rows){
   if(!cache.TryGetValue(r[0],out var source)){source=RealCarrier.Load(r[0]);if(!source.ChecksumsValid)throw new IOException("Source checksum");cache[r[0]]=source;}
   var p=source.GetBoxSlotAtIndex(int.Parse(r[1]));
   if(!p.ChecksumValid||p.Species==0||Hash(Stored(p))!=r[2]||p.GetType()!=save.BlankPKM.GetType()||!save.Personal.IsPresentInGame(p.Species,p.Form)||!pairs.Add((p.EncryptionConstant,p.PID)))throw new IOException("Source identity or compatibility "+string.Join(" ",r));
   if(r[3]=="shiny"&&!p.IsShiny)throw new IOException("Not shiny");
   if(p is IAlpha{IsAlpha:true})throw new IOException("Alpha not requested");
   entries.Add((p,r));
  }
  var files=new List<object>();int cursor=0,volume=0;
  using var log=new StreamWriter(Path.Combine(output,"merged.tsv"));log.WriteLine("Volume\tSlot\tSource\tSourceSlot\tKind\tSpecies\tOriginalForm\tForm\tShiny\tHeldItem\tEC\tPID\tHash\tLegal\tReport");
  while(cursor<entries.Count){
   var c=save.Clone();for(int i=0;i<c.SlotCount;i++){if(c.IsBoxSlotOverwriteProtected(i))throw new IOException("Protected destination slot");c.SetBoxSlotAtIndex(c.BlankPKM,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));}
   int n=Math.Min(c.SlotCount,entries.Count-cursor);volume++;
   for(int i=0;i<n;i++){var p=entries[cursor+i].p;c.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));}
   if(c is SAV7b gg)gg.FixStoragePreWrite();
   var data=c.Write().ToArray();var back=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
   if(!back.ChecksumsValid||!back.IsVersionValid()||back.Version!=save.Version||back.ID32!=save.ID32||back.OT!=save.OT||back.PartyCount!=party.Length||!back.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
   for(int i=0;i<party.Length;i++)if(!Stored(back.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
   int legal=0,shiny=0;
   for(int i=0;i<back.SlotCount;i++){
    var p=back.GetBoxSlotAtIndex(i);
    if(i>=n){if(p.Species!=0)throw new IOException("Extra slot");continue;}
    var (old,r)=entries[cursor+i];if(!p.ChecksumValid||!Stored(p).SequenceEqual(Stored(old)))throw new IOException("Slot data changed "+i);
    var a=new LegalityAnalysis(p);if(a.Valid)legal++;if(p.IsShiny)shiny++;
    log.WriteLine($"{volume}\t{i}\t{r[0]}\t{r[1]}\t{r[3]}\t{p.Species}\t{r[4]}\t{p.Form}\t{p.IsShiny}\t{p.HeldItem}\t{p.EncryptionConstant:X8}\t{p.PID:X8}\t{Hash(Stored(p))}\t{a.Valid}\t{Clean(a.Report())}");
   }
   var dir=Path.Combine(output,$"volume-{volume:D2}");Directory.CreateDirectory(dir);var dest=Path.Combine(dir,Path.GetFileName(path));File.WriteAllBytes(dest,data);
   files.Add(new{volume,slots=back.SlotCount,occupied=n,shiny,legal,sha256=Hash(data),name=Path.GetFileName(path)});cursor+=n;
  }
  if(!raw.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Input modified");
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{entries=entries.Count,volumes=volume,files,sourceSha256=Hash(raw),homeVerified=false},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}

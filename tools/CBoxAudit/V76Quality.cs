using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
using System.Reflection;
internal static class V76Quality {
 static readonly Dictionary<int,int> Cat="1:2,2:2,3:2,4:2,5:2,6:2,7:2,8:2,9:2,10:2,11:2,12:2,13:3,14:1,15:2,16:3,17:2,18:1,19:2,20:2,21:2,22:2,23:2,24:2,25:2,26:2,27:2,28:1,29:2,30:2,31:2,32:2,33:2,34:2,35:2,36:2,37:2,38:2,39:1,40:2,41:2,42:2,43:1,44:2,45:1,46:1,47:1,48:1,49:3,50:1,51:3,52:3,53:3,54:1,55:3,56:3,57:3,58:3,59:3,60:3,61:3,62:3,63:3,64:2,65:2,66:2,67:2,68:2,69:2,70:2,71:3,72:3,73:1,74:1,75:2,76:3,77:1,78:1,79:1,80:3,81:1,82:3,83:3,84:3,85:3,86:1,87:3,88:2,89:2,90:2,91:2,92:1,93:3,94:3,95:1,96:1,97:1,98:2,99:2,100:1,101:3,102:1,103:1,104:1,105:1,106:1,107:1,108:1,109:1,110:1,111:1,112:1,113:1,114:1,115:1,116:1,117:2,118:1,119:1,120:2,121:2,122:2,123:3,124:3,125:2,126:3,127:2,128:2,129:3,130:2,131:2,132:2,133:1,134:1,135:1,136:2,137:1,138:3,139:1,140:2,141:2,142:1,143:2,144:1,145:3,146:2,147:1,148:1,149:3,150:1,151:1,152:2,153:2,154:2,155:2,156:1,157:2,158:2,159:1,160:1,161:3,162:2,163:2,164:1,165:2,166:1,167:2,168:2,169:1,170:1,171:1,172:2,173:3,174:1,175:2,176:1,177:3,178:1,179:2,180:1,181:3,182:1,183:2,184:1,185:2,186:1,187:1,188:3,189:3,190:3,191:1,192:3,193:1,194:1,195:1,196:3,197:1,198:2,199:1,200:2,201:1,202:3,203:1,204:1,205:2,206:2,207:1,208:1,209:2,210:2,211:2,212:1,213:1,214:1,215:1,216:2,217:2,218:2,219:1,220:1,221:2,222:2,223:2,224:2,225:3,226:1,227:1,228:2,229:2,230:1,231:2,232:2,233:2,234:1,235:1,236:1,237:3,238:2,239:3,240:1,241:1,242:2,243:3,244:1,245:2,246:3,247:3,248:3,249:2,250:3,251:2,252:2,253:3,254:1,255:3,256:1,257:3,258:1,259:1,260:1,261:1,262:1,263:2,264:2,265:2,266:1,267:1,268:1,269:1,270:1,271:1,272:1,273:1,274:1,275:1,276:2,277:1,278:1,279:2,280:2,281:1,282:2,283:2,284:3,285:1,286:1,287:1,288:1,289:1,290:2,291:2,292:2,293:1,294:1,295:3,296:3,297:1,298:1,299:2,300:1,301:2,302:2,303:1,304:3,305:2,306:2,307:3,308:3,309:2,310:2,311:3,312:1,313:1,314:3,315:3,316:1,317:2,318:3,319:1,320:1,321:1,322:1,323:3,324:3,325:2,326:3,327:2,328:2,329:3,330:3,331:2,332:2,333:2,334:1,335:1,336:1,337:2,338:3,339:1,340:2,341:3,342:2,343:2,344:2,345:3,346:1,347:1,348:2,349:1,350:2,351:3,352:3,353:3,354:3,355:1,356:1,357:1,358:2,359:2,360:2,361:1,362:3,363:2,364:2,365:2,366:1,367:1,368:2,369:2,370:2,371:2,372:2,373:1,374:2,375:1,376:3,377:1,378:3,379:1,380:1,381:1,382:1,383:1,384:1,385:1,386:2,387:2,388:1,389:2,390:1,391:1,392:1,393:1,394:2,395:2,396:3,397:1,398:2,399:3,400:2,401:2,402:2,403:3,404:2,405:3,406:3,407:2,408:3,409:2,410:3,411:3,412:3,413:2,414:3,415:1,416:2,417:1,418:2,419:2,420:2,421:2,422:2,423:2,424:2,425:2,426:3,427:2,428:2,429:3,430:3,431:2,432:1,433:1,434:3,435:3,436:3,437:3,438:2,439:2,440:2,441:2,442:2,443:2,444:2,445:1,446:1,447:3,448:3,449:3,450:2,451:3,452:2,453:2,454:2,455:1,456:1,457:2,458:2,459:3,460:3,461:1,462:2,463:3,464:1,465:3,466:3,467:2,468:1,469:1,470:1,471:1,472:1,473:3,474:3,475:1,476:1,477:1,478:1,479:2,480:2,481:3,482:3,483:1,484:2,485:3,486:3,487:1,488:2,489:1,490:2,491:3,492:2,493:1,494:1,495:1,496:3,497:3,498:2,499:3,500:3,501:1,502:1,503:3,504:1,505:1,506:3,507:2,508:1,509:2,510:3,511:1,512:2,513:1,514:2,515:3,516:1,517:3,518:3,519:3,520:3,521:3,522:3,523:2,524:3,525:2,526:1,527:3,528:2,529:2,530:2,531:2,532:2,533:2,534:2,535:2,536:3,537:2,538:1,539:3,540:3,541:2,542:3,543:2,544:2,545:3,546:3,547:3,548:3,549:3,550:2,551:3,552:3,553:2,554:3,555:3,556:2,557:2,558:3,559:2,560:2,561:1,562:3,563:1,564:1,565:2,566:2,567:1,568:1,569:1,570:3,571:1,572:2,573:3,574:3,575:1,576:1,577:3,578:1,579:1,580:1,581:1,582:1,583:2,584:3,585:3,586:3,587:1,588:1,589:1,590:1,591:2,592:3,593:3,594:3,595:3,596:1,597:1,598:1,599:1,600:1,601:1,602:1,603:1,604:1,605:3,606:1,607:1,608:1,609:2,610:2,611:3,612:2,613:3,614:2,615:2,616:2,617:3,618:3,619:2,620:2,621:2,622:2,623:3,624:2,625:3,626:2,627:3,628:2,629:3,630:2,631:3,632:2,633:3,634:2,635:3,636:2,637:3,638:2,639:3,640:2,641:3,642:2,643:3,644:2,645:3,646:2,647:3,648:2,649:3,650:2,651:3,652:2,653:3,654:2,655:3,656:2,657:3,658:2,659:1,660:2,661:1,662:2,663:2,664:3,665:2,666:1,667:2,668:1,669:2,670:2,671:1,672:1,673:1,674:1,675:2,676:3,677:2,678:1,679:2,680:2,681:2,682:3,683:1,684:2,685:1,686:3,687:3,688:2,689:1,690:2,691:3,692:2,693:2,694:1,695:2,696:2,697:3,698:3,699:2,700:3,701:2,702:1,703:3,704:3,705:3,706:2,707:2,708:2,709:2,710:2,711:3,712:2,713:2,714:3,715:1,716:2,717:3,718:2,719:3,720:3,721:2,722:3,723:3,724:2,725:3,726:2,727:2,728:3,729:2,730:3,731:2,732:3,733:3,734:3,735:2,736:3,737:3,738:2,739:3,740:3,741:2,742:2,743:1,744:3,745:3,746:2,747:1,748:1,749:1,750:1,751:2,752:1,753:1,754:2,755:2,756:1,757:2,758:2,759:2,760:2,761:2,762:2,763:2,764:2,765:2,766:2,767:2,768:2,769:2,770:2,771:2,772:2,773:2,774:2,775:1,776:2,777:1,778:2,779:2,780:2,781:2,782:2,783:2,784:2,785:2,786:3,787:3,788:2,789:2,790:3,791:1,792:1,793:2,794:2,795:3,796:3,797:3,798:2,799:2,800:3,801:3,802:3,803:2,804:3,805:3,806:2,807:3,808:2,809:2,810:1,811:1,812:2,813:2,814:2,815:3,816:1,817:2,818:2,819:3,820:3,821:3,822:3,823:2,824:2,825:3,826:3,827:2,828:2,829:1,830:2,831:3,832:3,833:2,834:2,835:3,836:2,837:1,838:2,839:2,840:3,841:3,842:1,843:2,844:3,845:2,846:3,847:3,848:3,849:1,850:1,851:3,852:1,853:2,854:2,855:3,856:2,857:2,858:1,859:2,860:2,861:2,862:2,863:1,864:2,865:2,866:2,867:1,868:1,869:2,870:2,871:3,872:2,873:2,874:3,875:2,876:3,877:3,878:2,879:3,880:1,881:1,882:1,883:1,884:2,885:2,886:3,887:2,888:3,889:2,890:3,891:2,892:2,893:2,894:2,895:2,896:2,897:2,898:2,899:2,900:2,901:3,902:3,903:3,904:2,905:3,906:3,907:3,908:1,909:3,910:2,911:3,912:2,913:1,914:3,915:2,916:2,917:3,918:2,919:3,920:3".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>int.Parse(x[1]));
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static string Flags(PKM p)=>string.Join(",",p.GetType().GetProperties().Where(x=>x.CanRead&&x.PropertyType==typeof(bool)&&x.GetIndexParameters().Length==0&&(x.Name.StartsWith("Ribbon")||x.Name.StartsWith("Mark"))&&x.GetValue(p) is true).Select(x=>x.Name).Order());
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,668,803,849};
 static bool Status(ushort x)=>Cat.GetValueOrDefault(x)==1;
 static string Issue(PKM p){
  var m=Moves(p).Where(x=>x!=0).ToArray();if(m.Any(x=>!Cat.ContainsKey(x)))return "";
  if(p.Context is EntityContext.Gen7b or EntityContext.Gen8a or EntityContext.Gen9a)return "";
  var h=p.HeldItem;int a=m.Count(x=>Cat[x]==2),b=m.Count(x=>Cat[x]==3),s=m.Count(Status);
  if(p.Species==132&&m.Contains((ushort)144)&&p.Ability==150&&h!=287)return "DITTO_SCARF";
  if(p.Species==25&&h!=236)return "PIKACHU_LIGHT_BALL";
  if(p.Species is 104 or 105&&h!=258)return "MAROWAK_THICK_CLUB";
  if(h==640&&s>0)return "VEST_STATUS";
  if(h is 220 or 297 or 287&&s>0&&p.Species!=132)return "CHOICE_STATUS";
  if(h==220&&a==0||h==297&&b==0)return "CHOICE_WRONG_CATEGORY";
  if(h==269&&!m.Any(x=>x is 113 or 115 or 694))return "LIGHT_CLAY_NO_SCREEN";
  if(h==285&&p.Ability!=2&&!m.Contains((ushort)240)||h==284&&p.Ability!=70&&!m.Contains((ushort)241)||h==283&&p.Ability!=45&&!m.Contains((ushort)201)||h==282&&p.Ability!=117&&!m.Any(x=>x is 258 or 883))return "WEATHER_NO_SOURCE";
  if(h==281&&p.PersonalInfo.Type1!=3&&p.PersonalInfo.Type2!=3)return "BLACK_SLUDGE_NON_POISON";
  if(h==273&&p.Ability is not (62 or 63 or 95 or 98 or 127 or 138 or 144 or 178 or 183 or 194 or 224 or 233 or 260 or 262))return "FLAME_ORB_NO_SYNERGY";
  if(h==272&&p.Ability is not (62 or 63 or 90 or 95 or 98 or 127 or 138 or 144 or 178 or 183 or 194 or 224 or 233 or 260 or 262))return "TOXIC_ORB_NO_SYNERGY";
  return "";
 }
 static IEnumerable<int> Remedies(PKM p,string issue){
  if(issue=="DITTO_SCARF"){yield return 287;yield break;}
  if(issue=="PIKACHU_LIGHT_BALL"){yield return 236;yield break;}
  if(issue=="MAROWAK_THICK_CLUB"){yield return 258;yield break;}
  var m=Moves(p).Where(x=>x!=0).ToArray();int s=m.Count(Status),a=m.Count(x=>Cat.GetValueOrDefault(x)>1);
  if(s>0&&(m.Any(x=>Recovery.Contains(x))||p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=210))yield return 234;
  if(a>=3)yield return 268;
  if(p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165)yield return 275;
  if(a>=2)yield return 270;
  yield return 234;yield return 158;
 }
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();var inv=save.Inventory;
  var bag=inv.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var counts=new Dictionary<string,int>();void Inc(string s)=>counts[s]=counts.GetValueOrDefault(s)+1;
  var changes=new Dictionary<int,PKM>();using var log=new StreamWriter(Path.Combine(output,"quality76.tsv"));log.WriteLine("Slot\tSpecies\tForm\tOrigin\tScaleBefore\tScaleAfter\tSizeStatus\tRibbonsBefore\tRibbonsAfter\tAddedFlags\tRibbonProbe\tItemBefore\tItemAfter\tTacticalIssue\tTacticalStatus\tOldHash\tNewHash");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;Inc("occupied");var la=new LegalityAnalysis(old);if(!la.Valid||!old.ChecksumValid)throw new IOException("Baseline");
   var e=la.EncounterOriginal;var p=old.Clone();string sz="NOT_TARGET",rp="NOT_TARGET",ip="NOT_TARGET";string issue=Issue(old);var added=new List<string>();
   bool protect=old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||old is IHomeTrack{HasTracker:true}||!RealCarrier.Own(old,save)||e is MysteryGift or IFixedTrainer{IsFixedTrainer:true};
   if(!protect){
    // These exact PKHeX native source models generate scale separately from PID, EC and IV.
    // 255 is a reachable sum of the two native scalar draws (128+127); no full console seed claimed.
    if(p is PK9 z&&z.Scale is not(0 or 255)&&p.IVTotal==186&&e is EncounterEgg9 or EncounterSlot9 or EncounterFixed9){
     Inc("size_target");var q=(PK9)p.Clone();q.Scale=255;q.ResetPartyStats();sz="REJECT";
     if(Valid(q,e)){p=q;sz="INDEPENDENT_SCALAR_MODEL";Inc("size_pass");}
    }
    // Native achievements only, no encounter, event or competitive marks. Probe generic applicator,
    // then add only explicitly permitted native flags that individually preserve the source.
    var probe=p.Clone();try{RibbonApplicator.SetAllValidRibbons(probe);probe.RefreshChecksum();rp=Valid(probe,e)?"VALID_PROBE":"PARTIAL_PROBE";}catch{rp="PROBE_ERROR";}
    var allowed=new HashSet<string>();
    if(save.Version is GameVersion.SL or GameVersion.VL){
     allowed.UnionWith(new[]{"RibbonChampionPaldea","RibbonBestFriends","RibbonEffort","RibbonMarkGourmand","RibbonMarkItemfinder","RibbonMarkPartner"});
     if(p is IScaledSize3{Scale:255})allowed.Add("RibbonMarkJumbo");
     if(p is IScaledSize3{Scale:0})allowed.Add("RibbonMarkMini");
    }
    if(save.Version is GameVersion.SW or GameVersion.SH)allowed.UnionWith(new[]{"RibbonChampionGalar","RibbonTowerMaster","RibbonBestFriends","RibbonEffort"});
    if(save.Version is GameVersion.BD or GameVersion.SP)allowed.UnionWith(new[]{"RibbonChampionSinnoh","RibbonBestFriends","RibbonEffort","RibbonTowerMaster","RibbonFootprint","RibbonAlert","RibbonShock","RibbonDowncast","RibbonCareless","RibbonRelax","RibbonSnooze","RibbonSmile","RibbonGorgeous","RibbonRoyal","RibbonGorgeousRoyal"});
    if(save.Version==GameVersion.PLA)allowed.Add("RibbonHisui");
    foreach(var name in allowed.Order()){
     var prop=p.GetType().GetProperty(name);if(prop is null||!prop.CanWrite||prop.PropertyType!=typeof(bool)||prop.GetValue(p) is true)continue;
     if(name=="RibbonMarkPartner"&&p.CurrentFriendship<200||name=="RibbonBestFriends"&&p.CurrentFriendship!=255||name=="RibbonEffort"&&p.EVTotal!=510)continue;
     var q=p.Clone();prop.SetValue(q,true);if(Valid(q,e)){p=q;added.Add(name);Inc(name);}else Inc("flag_rejected");
    }
    if(issue!=""){
     Inc("tactical_target");ip="REJECT";
     foreach(var id in Remedies(p,issue)){
      if(id==p.HeldItem||!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
      var q=p.Clone();q.HeldItem=id;
      if(Valid(q,e)){p=q;ip="PASS";Inc("tactical_pass");break;}
     }
    }
   }else {if(issue!="")ip="PRESERVED_SOURCE";Inc("protected");}
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Valid(p,e)||p.IVTotal!=old.IVTotal||p.PID!=old.PID||p.EncryptionConstant!=old.EncryptionConstant||p.ID32!=old.ID32||p.CurrentLevel!=old.CurrentLevel||p.MetLevel!=old.MetLevel||p.Nature!=old.Nature||p.StatAlignment!=old.StatAlignment||!Moves(p).SequenceEqual(Moves(old)))throw new IOException("Invariant");
    var undo=p.Clone();undo.HeldItem=old.HeldItem;if(undo is PK9 n&&old is PK9 o){n.Scale=o.Scale;n.ResetPartyStats();}
    foreach(string name in added)undo.GetType().GetProperty(name)!.SetValue(undo,false);undo.RefreshChecksum();
    var norm=old.Clone();if(norm is PK9)norm.ResetPartyStats();norm.RefreshChecksum();if(!Stored(undo).SequenceEqual(Stored(norm)))throw new IOException("Unapproved change");
    copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;Inc("changed");
   }
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{e.GetType().Name}\t{(old is IScaledSize3 a?a.Scale:-1)}\t{(p is IScaledSize3 b?b.Scale:-1)}\t{sz}\t{Flags(old)}\t{Flags(p)}\t{string.Join(",",added)}\t{rp}\t{old.HeldItem}\t{p.HeldItem}\t{issue}\t{ip}\t{H(old)}\t{H(p)}");
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Version!=save.Version||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i]))||p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Readback");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{counts,limitation="Independent scalar source model reachability, not full console RNG proof. Native noncompetitive achievement possibilities, not actual play history. Tactical item consistency, not competitive optimization. No HOME validation."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}

using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class V80Joint
{
 static readonly Dictionary<int,(int Cat,int Pow,int Acc,int Priority)> Data="1:2:40:100:0,2:2:50:100:0,3:2:15:85:0,4:2:18:85:0,5:2:80:85:0,6:2:40:100:0,7:2:75:100:0,8:2:75:100:0,9:2:75:100:0,10:2:40:100:0,11:2:55:100:0,12:2:0:30:0,13:3:80:100:0,14:1:0:100:0,15:2:50:95:0,16:3:40:100:0,17:2:60:100:0,18:1:0:100:-6,19:2:90:95:0,20:2:15:85:0,21:2:80:75:0,22:2:45:100:0,23:2:65:100:0,24:2:30:100:0,25:2:120:75:0,26:2:100:95:0,27:2:60:85:0,28:1:0:100:0,29:2:70:100:0,30:2:65:100:0,31:2:15:85:0,32:2:0:30:0,33:2:40:100:0,34:2:85:100:0,35:2:15:90:0,36:2:90:85:0,37:2:120:100:0,38:2:120:100:0,39:1:0:100:0,40:2:15:100:0,41:2:25:100:0,42:2:25:95:0,43:1:0:100:0,44:2:60:100:0,45:1:0:100:0,46:1:0:100:-6,47:1:0:55:0,48:1:0:55:0,49:3:0:90:0,50:1:0:100:0,51:3:40:100:0,52:3:40:100:0,53:3:90:100:0,54:1:0:100:0,55:3:40:100:0,56:3:110:80:0,57:3:90:100:0,58:3:90:100:0,59:3:110:70:0,60:3:65:100:0,61:3:65:100:0,62:3:65:100:0,63:3:150:90:0,64:2:35:100:0,65:2:80:100:0,66:2:80:80:0,67:2:0:100:0,68:2:0:100:-5,69:2:0:100:0,70:2:80:100:0,71:3:20:100:0,72:3:40:100:0,73:1:0:90:0,74:1:0:100:0,75:2:55:95:0,76:3:120:100:0,77:1:0:75:0,78:1:0:75:0,79:1:0:75:0,80:3:120:100:0,81:1:0:95:0,82:3:0:100:0,83:3:35:85:0,84:3:40:100:0,85:3:90:100:0,86:1:0:90:0,87:3:110:70:0,88:2:50:90:0,89:2:100:100:0,90:2:0:30:0,91:2:80:100:0,92:1:0:90:0,93:3:50:100:0,94:3:90:100:0,95:1:0:60:0,96:1:0:100:0,97:1:0:100:0,98:2:40:100:1,99:2:20:100:0,100:1:0:100:-6,101:3:0:100:0,102:1:0:100:0,103:1:0:85:0,104:1:0:100:0,105:1:0:100:0,106:1:0:100:0,107:1:0:100:0,108:1:0:100:0,109:1:0:100:0,110:1:0:100:0,111:1:0:100:0,112:1:0:100:0,113:1:0:100:0,114:1:0:100:0,115:1:0:100:0,116:1:0:100:0,117:2:0:100:1,118:1:0:100:0,119:1:0:100:0,120:2:200:100:0,121:2:100:75:0,122:2:30:100:0,123:3:30:70:0,124:3:65:100:0,125:2:65:85:0,126:3:110:85:0,127:2:80:100:0,128:2:35:85:0,129:3:60:100:0,130:2:130:100:0,131:2:20:100:0,132:2:10:100:0,133:1:0:100:0,134:1:0:80:0,135:1:0:100:0,136:2:130:90:0,137:1:0:100:0,138:3:100:100:0,139:1:0:90:0,140:2:15:85:0,141:2:80:100:0,142:1:0:75:0,143:2:140:90:0,144:1:0:100:0,145:3:40:100:0,146:2:70:100:0,147:1:0:100:0,148:1:0:100:0,149:3:0:100:0,150:1:0:100:0,151:1:0:100:0,152:2:100:90:0,153:2:250:100:0,154:2:18:80:0,155:2:50:90:0,156:1:0:100:0,157:2:75:90:0,158:2:80:90:0,159:1:0:100:0,160:1:0:100:0,161:3:80:100:0,162:2:0:90:0,163:2:70:100:0,164:1:0:100:0,165:2:50:100:0,166:1:0:100:0,167:2:10:90:0,168:2:60:100:0,169:1:0:100:0,170:1:0:100:0,171:1:0:100:0,172:2:60:100:0,173:3:50:100:0,174:1:0:100:0,175:2:0:100:0,176:1:0:100:0,177:3:100:95:0,178:1:0:100:0,179:2:0:100:0,180:1:0:100:0,181:3:40:100:0,182:1:0:100:4,183:2:40:100:1,184:1:0:100:0,185:2:60:100:0,186:1:0:75:0,187:1:0:100:0,188:3:90:100:0,189:3:20:100:0,190:3:65:85:0,191:1:0:100:0,192:3:120:50:0,193:1:0:100:0,194:1:0:100:0,195:1:0:100:0,196:3:55:95:0,197:1:0:100:4,198:2:25:90:0,199:1:0:100:0,200:2:120:100:0,201:1:0:100:0,202:3:75:100:0,203:1:0:100:4,204:1:0:100:0,205:2:30:90:0,206:2:40:100:0,207:1:0:85:0,208:1:0:100:0,209:2:65:100:0,210:2:40:95:0,211:2:70:90:0,212:1:0:100:0,213:1:0:100:0,214:1:0:100:0,215:1:0:100:0,216:2:0:100:0,217:2:0:90:0,218:2:0:100:0,219:1:0:100:0,220:1:0:100:0,221:2:100:95:0,222:2:0:100:0,223:2:100:50:0,224:2:120:85:0,225:3:60:100:0,226:1:0:100:0,227:1:0:100:0,228:2:40:100:0,229:2:50:100:0,230:1:0:100:0,231:2:100:75:0,232:2:50:95:0,233:2:70:100:-1,234:1:0:100:0,235:1:0:100:0,236:1:0:100:0,237:3:60:100:0,238:2:100:80:0,239:3:40:100:0,240:1:0:100:0,241:1:0:100:0,242:2:80:100:0,243:3:0:100:-5,244:1:0:100:0,245:2:80:100:2,246:3:60:100:0,247:3:80:100:0,248:3:120:100:0,249:2:40:100:0,250:3:35:85:0,251:2:0:100:0,252:2:40:100:3,253:3:90:100:0,254:1:0:100:0,255:3:0:100:0,256:1:0:100:0,257:3:95:90:0,258:1:0:100:0,259:1:0:100:0,260:1:0:100:0,261:1:0:85:0,262:1:0:100:0,263:2:70:100:0,264:2:150:100:-3,265:2:70:100:0,266:1:0:100:2,267:1:0:100:0,268:1:0:100:0,269:1:0:100:0,270:1:0:100:5,271:1:0:100:0,272:1:0:100:0,273:1:0:100:0,274:1:0:100:0,275:1:0:100:0,276:2:120:100:0,277:1:0:100:4,278:1:0:100:0,279:2:60:100:-4,280:2:75:100:0,281:1:0:100:0,282:2:65:100:0,283:2:0:100:0,284:3:150:100:0,285:1:0:100:0,286:1:0:100:0,287:1:0:100:0,288:1:0:100:0,289:1:0:100:4,290:2:70:100:0,291:2:80:100:0,292:2:15:100:0,293:1:0:100:0,294:1:0:100:0,295:3:95:100:0,296:3:95:100:0,297:1:0:100:0,298:1:0:100:0,299:2:85:90:0,300:1:0:100:0,301:2:30:90:0,302:2:60:100:0,303:1:0:100:0,304:3:90:100:0,305:2:50:100:0,306:2:75:95:0,307:3:150:90:0,308:3:150:90:0,309:2:90:90:0,310:2:30:100:0,311:3:50:100:0,312:1:0:100:0,313:1:0:100:0,314:3:60:95:0,315:3:130:90:0,316:1:0:100:0,317:2:60:95:0,318:3:60:100:0,319:1:0:85:0,320:1:0:55:0,321:1:0:100:0,322:1:0:100:0,323:3:150:100:0,324:3:75:100:0,325:2:60:100:0,326:3:80:100:0,327:2:85:90:0,328:2:35:85:0,329:3:0:30:0,330:3:90:85:0,331:2:25:100:0,332:2:60:100:0,333:2:25:100:0,334:1:0:100:0,335:1:0:100:0,336:1:0:100:0,337:2:80:100:0,338:3:150:90:0,339:1:0:100:0,340:2:85:85:0,341:3:55:95:0,342:2:50:100:0,343:2:60:100:0,344:2:120:100:0,345:3:60:100:0,346:1:0:100:0,347:1:0:100:0,348:2:90:100:0,349:1:0:100:0,350:2:25:90:0,351:3:60:100:0,352:3:60:100:0,353:3:140:100:0,354:3:140:90:0,355:1:0:100:0,356:1:0:100:0,357:1:0:100:0,358:2:70:100:0,359:2:100:90:0,360:2:0:100:0,361:1:0:100:0,362:3:65:100:0,363:2:0:100:0,364:2:30:100:2,365:2:60:100:0,366:1:0:100:0,367:1:0:100:0,368:2:0:100:0,369:2:70:100:0,370:2:120:100:0,371:2:50:100:0,372:2:60:100:0,373:1:0:100:0,374:2:0:100:0,375:1:0:100:0,376:3:0:100:0,377:1:0:100:0,378:3:0:100:0,379:1:0:100:0,380:1:0:100:0,381:1:0:100:0,382:1:0:100:0,383:1:0:100:0,384:1:0:100:0,385:1:0:100:0,386:2:0:100:0,387:2:140:100:0,388:1:0:100:0,389:2:70:100:1,390:1:0:100:0,391:1:0:100:0,392:1:0:100:0,393:1:0:100:0,394:2:120:100:0,395:2:60:100:0,396:3:80:100:0,397:1:0:100:0,398:2:80:100:0,399:3:80:100:0,400:2:70:100:0,401:2:90:90:0,402:2:80:100:0,403:3:75:95:0,404:2:80:100:0,405:3:90:100:0,406:3:85:100:0,407:2:100:75:0,408:3:80:100:0,409:2:75:100:0,410:3:40:100:1,411:3:120:70:0,412:3:90:100:0,413:2:120:100:0,414:3:90:100:0,415:1:0:100:0,416:2:150:90:0,417:1:0:100:0,418:2:40:100:1,419:2:60:100:-4,420:2:40:100:1,421:2:70:100:0,422:2:65:95:0,423:2:65:95:0,424:2:65:95:0,425:2:40:100:1,426:3:65:85:0,427:2:70:100:0,428:2:80:90:0,429:3:65:85:0,430:3:80:100:0,431:2:90:85:0,432:1:0:100:0,433:1:0:100:-7,434:3:130:90:0,435:3:80:100:0,436:3:80:100:0,437:3:130:90:0,438:2:120:85:0,439:2:150:90:0,440:2:70:100:0,441:2:120:80:0,442:2:80:100:0,443:2:60:100:0,444:2:100:80:0,445:1:0:100:0,446:1:0:100:0,447:3:0:100:0,448:3:65:100:0,449:3:100:100:0,450:2:60:100:0,451:3:50:90:0,452:2:120:100:0,453:2:40:100:1,454:2:90:100:0,455:1:0:100:0,456:1:0:100:0,457:2:150:80:0,458:2:35:90:0,459:3:150:90:0,460:3:100:95:0,461:1:0:100:0,462:2:0:100:0,463:3:100:75:0,464:1:0:50:0,465:3:120:85:0,466:3:60:100:0,467:2:120:100:0,468:1:0:100:0,469:1:0:100:3,470:1:0:100:0,471:1:0:100:0,472:1:0:100:0,473:3:80:100:0,474:3:65:100:0,475:1:0:100:0,476:1:0:100:2,477:1:0:100:0,478:1:0:100:0,479:2:50:100:0,480:2:60:100:0,481:3:70:100:0,482:3:95:100:0,483:1:0:100:0,484:2:0:100:0,485:3:120:100:0,486:3:0:100:0,487:1:0:100:0,488:2:50:100:0,489:1:0:100:0,490:2:65:100:0,491:3:40:100:0,492:2:95:100:0,493:1:0:100:0,494:1:0:100:0,495:1:0:100:0,496:3:60:100:0,497:3:40:100:0,498:2:70:100:0,499:3:50:100:0,500:3:20:100:0,501:1:0:100:3,502:1:0:100:2,503:3:80:100:0,504:1:0:100:0,505:1:0:100:0,506:3:65:100:0,507:2:60:100:0,508:1:0:100:0,509:2:60:90:-6,510:3:60:100:0,511:1:0:100:0,512:2:55:100:0,513:1:0:100:0,514:2:70:100:0,515:3:0:100:0,516:1:0:100:0,517:3:100:50:0,518:3:80:100:0,519:3:80:100:0,520:3:80:100:0,521:3:70:100:0,522:3:50:100:0,523:2:60:100:0,524:3:60:90:0,525:2:60:90:-6,526:1:0:100:0,527:3:55:95:0,528:2:90:100:0,529:2:80:95:0,530:2:40:90:0,531:2:60:100:0,532:2:75:100:0,533:2:90:100:0,534:2:75:95:0,535:2:0:100:0,536:3:65:90:0,537:2:65:100:0,538:1:0:100:0,539:3:85:95:0,540:3:100:100:0,541:2:25:85:0,542:3:110:70:0,543:2:120:100:0,544:2:50:85:0,545:3:100:100:0,546:3:120:100:0,547:3:75:100:0,548:3:85:100:0,549:3:65:95:0,550:2:130:85:0,551:3:130:85:0,552:3:80:100:0,553:2:140:90:0,554:3:140:90:0,555:3:55:95:0,556:2:85:90:0,557:2:180:95:0,558:3:100:100:0,559:2:100:100:0,560:2:100:95:0,561:1:0:100:0,562:3:120:90:0,563:1:0:100:0,564:1:0:100:0,565:2:50:100:0,566:2:90:100:0,567:1:0:100:0,568:1:0:100:0,569:1:0:100:1,570:3:65:100:0,571:1:0:100:0,572:2:90:100:0,573:3:70:100:0,574:3:40:100:0,575:1:0:100:0,576:1:0:100:0,577:3:50:100:0,578:1:0:100:3,579:1:0:100:0,580:1:0:100:0,581:1:0:100:0,582:1:0:100:0,583:2:90:90:0,584:3:40:100:0,585:3:95:100:0,586:3:140:100:0,587:1:0:100:0,588:1:0:100:4,589:1:0:100:0,590:1:0:100:0,591:2:100:95:0,592:3:110:95:0,593:3:80:100:0,594:3:15:100:1,595:3:75:100:0,596:1:0:100:4,597:1:0:100:0,598:1:0:100:0,599:1:0:100:0,600:1:0:100:1,601:1:0:100:0,602:1:0:100:0,603:1:0:100:0,604:1:0:100:0,605:3:80:100:0,606:1:0:100:0,607:1:0:100:0,608:1:0:100:1,609:2:20:100:0,610:2:40:100:0,611:3:20:100:0,612:2:40:100:0,613:3:80:100:0,614:2:90:100:0,615:2:90:100:0,616:2:90:100:0,617:3:140:90:0,618:3:110:85:0,619:2:120:85:0,620:2:120:100:0,621:2:100:100:0,622:2:0:100:0,623:3:0:100:0,624:2:0:100:0,625:3:0:100:0,626:2:0:100:0,627:3:0:100:0,628:2:0:100:0,629:3:0:100:0,630:2:0:100:0,631:3:0:100:0,632:2:0:100:0,633:3:0:100:0,634:2:0:100:0,635:3:0:100:0,636:2:0:100:0,637:3:0:100:0,638:2:0:100:0,639:3:0:100:0,640:2:0:100:0,641:3:0:100:0,642:2:0:100:0,643:3:0:100:0,644:2:0:100:0,645:3:0:100:0,646:2:0:100:0,647:3:0:100:0,648:2:0:100:0,649:3:0:100:0,650:2:0:100:0,651:3:0:100:0,652:2:0:100:0,653:3:0:100:0,654:2:0:100:0,655:3:0:100:0,656:2:0:100:0,657:3:0:100:0,658:2:210:100:0,659:1:0:100:0,660:2:90:100:2,661:1:0:100:4,662:2:80:100:0,663:2:85:100:0,664:3:90:100:0,665:2:100:90:0,666:1:0:100:0,667:2:95:95:0,668:1:0:100:0,669:2:125:100:0,670:2:40:100:0,671:1:0:100:3,672:1:0:100:0,673:1:0:100:0,674:1:0:100:0,675:2:80:100:0,676:3:90:100:0,677:2:80:100:0,678:1:0:100:0,679:2:80:100:0,680:2:80:100:0,681:2:20:100:0,682:3:130:100:0,683:1:0:100:0,684:2:70:100:0,685:1:0:100:0,686:3:90:100:0,687:3:100:100:0,688:2:70:100:0,689:1:0:100:0,690:2:100:100:-3,691:3:110:100:0,692:2:90:100:0,693:2:60:100:0,694:1:0:100:0,695:2:180:100:0,696:2:180:100:0,697:3:195:100:0,698:3:0:100:0,699:2:195:100:0,700:3:175:100:0,701:2:210:100:0,702:1:0:100:0,703:3:185:100:0,704:3:150:100:-3,705:3:130:90:0,706:2:85:100:0,707:2:75:100:0,708:2:85:100:0,709:2:40:100:1,710:2:85:100:0,711:3:160:100:0,712:2:90:100:0,713:2:100:100:0,714:3:100:100:0,715:1:0:100:0,716:2:80:100:0,717:3:0:90:0,718:2:120:100:0,719:3:195:100:0,720:3:150:100:0,721:2:100:100:0,722:3:100:100:0,723:3:200:100:0,724:2:200:100:0,725:3:200:100:0,726:2:190:100:0,727:2:190:100:0,728:3:185:100:0,729:2:80:100:2,730:3:90:100:0,731:2:90:95:0,732:3:0:100:0,733:3:60:100:0,734:3:60:100:0,735:2:60:100:0,736:3:80:95:0,737:3:80:95:0,738:2:100:90:0,739:3:100:90:0,740:3:120:85:0,741:2:0:100:0,742:2:60:100:0,743:1:0:100:4,744:3:100:100:0,745:3:80:100:0,746:2:80:100:0,747:1:0:100:0,748:1:0:100:0,749:1:0:100:0,750:1:0:100:0,751:2:50:100:0,752:1:0:100:0,753:1:0:100:0,754:2:85:100:0,755:2:85:100:0,756:1:0:100:0,757:2:100:100:0,758:2:10:100:0,759:2:10:100:0,760:2:10:100:0,761:2:10:100:0,762:2:10:100:0,763:2:10:100:0,764:2:10:100:0,765:2:10:100:0,766:2:10:100:0,767:2:10:100:0,768:2:10:100:0,769:2:10:100:0,770:2:10:100:0,771:2:10:100:0,772:2:10:100:0,773:2:10:100:0,774:2:10:100:0,775:1:0:100:0,776:2:80:100:0,777:1:0:100:0,778:2:80:100:0,779:2:35:100:0,780:2:120:90:0,781:2:100:100:0,782:2:100:100:0,783:2:110:100:0,784:2:60:100:0,785:2:40:100:0,786:3:80:100:0,787:3:80:100:0,788:2:80:100:0,789:2:75:100:0,790:3:90:95:0,791:1:0:100:0,792:1:0:100:4,793:2:80:100:0,794:2:150:100:0,795:3:160:90:0,796:3:140:95:0,797:3:80:100:0,798:2:130:100:0,799:2:25:90:0,800:3:120:90:0,801:3:90:100:0,802:3:100:100:0,803:2:55:100:0,804:3:70:100:0,805:3:50:100:0,806:2:70:90:0,807:3:70:100:0,808:2:75:100:0,809:2:110:90:0,810:1:0:100:0,811:1:0:100:0,812:2:60:100:0,813:2:20:90:0,814:2:40:90:0,815:3:70:100:0,816:1:0:100:0,817:2:75:100:0,818:2:25:100:0,819:3:80:90:0,820:3:150:100:0,821:3:90:100:0,822:3:90:100:0,823:2:90:100:0,824:2:120:100:0,825:3:120:100:0,826:3:80:100:0,827:2:80:100:0,828:2:70:90:0,829:1:0:100:0,830:2:65:90:0,831:3:100:80:0,832:3:70:90:0,833:2:120:100:0,834:2:120:100:0,835:3:150:95:0,836:2:100:85:0,837:1:0:100:0,838:2:120:100:0,839:2:60:100:0,840:3:80:100:0,841:3:75:100:0,842:1:0:100:0,843:2:90:100:0,844:3:60:100:0,845:2:65:90:0,846:3:100:80:0,847:3:100:80:0,848:3:100:80:0,849:1:0:100:0,850:1:0:100:0,851:3:80:100:0,852:1:0:100:4,853:2:120:90:0,854:2:50:100:0,855:3:80:100:0,856:2:80:100:0,857:2:60:100:1,858:1:0:100:0,859:2:100:100:0,860:2:20:90:0,861:2:80:100:0,862:2:120:100:0,863:1:0:100:0,864:2:40:100:0,865:2:30:95:0,866:2:30:100:0,867:1:0:100:0,868:1:0:100:0,869:2:85:100:0,870:2:70:100:0,871:3:80:100:0,872:2:80:100:0,873:2:90:100:0,874:3:120:100:0,875:2:80:100:0,876:3:80:100:0,877:3:1:90:0,878:2:100:100:0,879:3:100:100:0,880:1:0:100:0,881:1:0:100:0,882:1:0:100:0,883:1:0:100:0,884:2:50:100:0,885:2:50:100:0,886:3:50:100:0,887:2:100:100:0,888:3:40:100:0,889:2:50:100:0,890:3:120:100:0,891:2:90:100:0,892:2:120:100:0,893:2:160:100:0,894:2:1:100:0,895:2:70:100:0,896:2:80:100:0,897:2:80:100:0,898:2:100:100:0,899:2:100:100:0,900:2:100:100:0,901:3:140:100:0,902:3:80:90:0,903:3:60:85:0,904:2:100:100:0,905:3:130:100:0,906:3:120:100:0,907:3:80:100:0,908:1:0:0:4,909:3:70:100:1,910:2:95:100:0,911:3:50:0:0,912:2:0:100:0,913:1:0:0:0,914:3:80:100:0,915:2:75:100:0,916:2:100:95:0,917:3:75:100:0,918:2:65:100:3,919:3:100:100:0,920:3:100:100:0".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4])));
 static readonly Dictionary<int,int[]> Evolutions="1:2,2:3,4:5,5:6,7:8,8:9,10:11,11:12,13:14,14:15,16:17,17:18,19:20,21:22,23:24,172:25,25:26,27:28,29:30,30:31,32:33,33:34,173:35,35:36,37:38,174:39,39:40,41:42,43:44,44:45,46:47,48:49,50:51,52:53,54:55,56:57,58:59,60:61,61:62,63:64,64:65,66:67,67:68,69:70,70:71,72:73,74:75,75:76,77:78,79:80,81:82,84:85,86:87,88:89,90:91,92:93,93:94,96:97,98:99,100:101,102:103,104:105,236:106,236:107,109:110,111:112,440:113,116:117,118:119,120:121,439:122,238:124,239:125,240:126,129:130,133:134,133:135,133:136,138:139,140:141,446:143,147:148,148:149,152:153,153:154,155:156,156:157,158:159,159:160,161:162,163:164,165:166,167:168,42:169,170:171,175:176,177:178,179:180,180:181,44:182,298:183,183:184,438:185,61:186,187:188,188:189,191:192,194:195,133:196,133:197,79:199,360:202,204:205,95:208,209:210,123:212,216:217,218:219,220:221,223:224,458:226,228:229,117:230,231:232,137:233,236:237,113:242,246:247,247:248,252:253,253:254,255:256,256:257,258:259,259:260,261:262,263:264,265:266,266:267,265:268,268:269,270:271,271:272,273:274,274:275,276:277,278:279,280:281,281:282,283:284,285:286,287:288,288:289,290:291,290:292,293:294,294:295,296:297,300:301,304:305,305:306,307:308,309:310,406:315,316:317,318:319,320:321,322:323,325:326,328:329,329:330,331:332,333:334,339:340,341:342,343:344,345:346,347:348,349:350,353:354,355:356,433:358,361:362,363:364,364:365,366:367,366:368,371:372,372:373,374:375,375:376,387:388,388:389,390:391,391:392,393:394,394:395,396:397,397:398,399:400,401:402,403:404,404:405,315:407,408:409,410:411,412:413,412:414,415:416,418:419,420:421,422:423,190:424,425:426,427:428,200:429,198:430,431:432,434:435,436:437,443:444,444:445,447:448,449:450,451:452,453:454,456:457,459:460,215:461,82:462,108:463,112:464,114:465,125:466,126:467,176:468,193:469,133:470,133:471,207:472,221:473,233:474,281:475,299:476,356:477,361:478,495:496,496:497,498:499,499:500,501:502,502:503,504:505,506:507,507:508,509:510,511:512,513:514,515:516,517:518,519:520,520:521,522:523,524:525,525:526,527:528,529:530,532:533,533:534,535:536,536:537,540:541,541:542,543:544,544:545,546:547,548:549,551:552,552:553,554:555,557:558,559:560,562:563,564:565,566:567,568:569,570:571,572:573,574:575,575:576,577:578,578:579,580:581,582:583,583:584,585:586,588:589,590:591,592:593,595:596,597:598,599:600,600:601,602:603,603:604,605:606,607:608,608:609,610:611,611:612,613:614,616:617,619:620,622:623,624:625,627:628,629:630,633:634,634:635,636:637,650:651,651:652,653:654,654:655,656:657,657:658,659:660,661:662,662:663,664:665,665:666,667:668,669:670,670:671,672:673,674:675,677:678,679:680,680:681,682:683,684:685,686:687,688:689,690:691,692:693,694:695,696:697,698:699,133:700,704:705,705:706,708:709,710:711,712:713,714:715,722:723,723:724,725:726,726:727,728:729,729:730,731:732,732:733,734:735,736:737,737:738,739:740,742:743,744:745,747:748,749:750,751:752,753:754,755:756,757:758,759:760,761:762,762:763,767:768,769:770,772:773,782:783,783:784,789:790,790:791,790:792,803:804,808:809,810:811,811:812,813:814,814:815,816:817,817:818,819:820,821:822,822:823,824:825,825:826,827:828,829:830,831:832,833:834,835:836,837:838,838:839,840:841,840:842,843:844,846:847,848:849,850:851,852:853,854:855,856:857,857:858,859:860,860:861,264:862,52:863,222:864,83:865,122:866,562:867,868:869,872:873,878:879,885:886,886:887,891:892,234:899,123:900,217:901,550:902,215:903,211:904,906:907,907:908,909:910,910:911,912:913,913:914,915:916,917:918,919:920,921:922,922:923,924:925,926:927,928:929,929:930,932:933,933:934,935:936,935:937,938:939,940:941,942:943,944:945,946:947,948:949,951:952,953:954,955:956,957:958,958:959,960:961,963:964,965:966,969:970,971:972,974:975,57:979,194:980,203:981,206:982,625:983,996:997,997:998,999:1000,840:1011,1012:1013,884:1018,1011:1019".Split(',').Select(x=>x.Split(':')).GroupBy(x=>int.Parse(x[0])).ToDictionary(g=>g.Key,g=>g.Select(x=>int.Parse(x[1])).ToArray());
 static bool CanEvolve(PKM p,SaveFile s)=>Evolutions.TryGetValue(p.Species,out var next)&&next.Any(x=>s.Personal.IsSpeciesInGame((ushort)x));
 static double AbilityScore(PKM p){var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int ph=a.Count(x=>Data[x].Cat==2),sp=a.Count(x=>Data[x].Cat==3),at=ph+sp;return (p.Ability==WeatherAbility(Role(p))?100:0)+(p.Species==132&&p.Ability==150?100:0)+(p.Species==202&&p.Ability==23?50:0)+(p.Ability switch{62 when ph>=2=>25,90=>22,98 when at>0=>24,101=>a.Count(x=>Data[x].Cat>1&&Data[x].Pow>0&&Data[x].Pow<=60)*10,91 when at>0=>15,125 when at>=2=>15,5=>10,144=>14,26=>8,_=>0});}
 static void SetMoveRecord(PKM p,ushort m){
 if(p is ITechRecord r&&p.Context is EntityContext.Gen8 or EntityContext.Gen9){var permit=r.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))r.SetMoveRecordFlag(j,true);}
 if(p is PA8&&p is IMoveShop8Mastery la){var permit=la.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))la.SetPurchasedRecordFlag(j,true);}
 }
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640,538,158,219,269,281,282,283,284,285,540,1120,1885,150,157,214,253,265,266,267,271,541,639,650,1118,1880,1882,1883,1884,1886};
 static readonly HashSet<int> Hazard=new(){191,390,446,564,830,849};
 static readonly HashSet<int> Removal=new(){229,432,882};
 static readonly HashSet<int> Pivot=new(){369,521,812,881};
 static readonly HashSet<int> Support=new(){86,92,95,109,113,115,137,138,156,182,186,203,204,212,219,227,256,261,270,271,285,286,289,316,321,355,366,374,390,432,433,446,469,476,478,501,505,566,575,578,581,588,589,597,599,668,671,694,791,812,852,882};
 static readonly HashSet<int> PhysicalSetup=new(){14,104,106,110,112,116,133,151,159,164,187,200,339,349,397,468,504,526,673,747,775,837,872};
 static readonly HashSet<int> SpecialSetup=new(){97,104,106,110,112,116,133,151,159,164,187,254,268,322,334,347,417,433,455,475,483,489,504,538,574,602,659,694,741,747,800,811,852,873,887,889};
 static readonly Dictionary<int,string> SpeciesRole=new(){
 [113]="WALL",[242]="WALL",[143]="WALL",[197]="WALL",[205]="HAZARD",[227]="HAZARD",[437]="ROOM",[233]="SETUP_SPECIAL",[474]="SETUP_SPECIAL",[132]="TRANSFORM",[202]="COUNTER",[195]="WALL",[450]="SAND",[248]="SAND",[279]="RAIN",[324]="SUN",[38]="SUN",[460]="SNOW",[584]="SNOW",[36]="SUPPORT",[468]="SUPPORT",[547]="SUPPORT",[700]="WALL",[778]="SETUP_PHYSICAL",[212]="SETUP_PHYSICAL",[461]="FAST_PHYSICAL",[445]="SETUP_PHYSICAL",[149]="SETUP_PHYSICAL",[130]="SETUP_PHYSICAL",[373]="SETUP_PHYSICAL",[483]="ROOM",[487]="WALL",[479]="PIVOT",[462]="PIVOT",[594]="WALL",[598]="HAZARD",[591]="SUPPORT",[630]="WALL",[645]="PIVOT",[658]="FAST_SPECIAL",[663]="PIVOT",[681]="SETUP_PHYSICAL",[748]="WALL",[752]="WALL",[771]="WALL",[798]="SETUP_PHYSICAL",[812]="PIVOT",[823]="HAZARD",[861]="SUPPORT",[869]="SUPPORT",[887]="FAST_PHYSICAL",[895]="SETUP_SPECIAL",[900]="SETUP_PHYSICAL",[903]="FAST_PHYSICAL",[911]="SETUP_SPECIAL",[923]="SETUP_PHYSICAL",[925]="SUPPORT",[934]="WALL",[937]="SETUP_SPECIAL",[940]="PIVOT",[941]="PIVOT",[944]="SUPPORT",[945]="SUPPORT",[950]="WALL",[962]="PIVOT",[968]="HAZARD",[970]="HAZARD",[973]="FAST_PHYSICAL",[977]="WALL",[980]="WALL",[983]="SETUP_PHYSICAL",[984]="HAZARD",[985]="FAST_SPECIAL",[986]="WALL",[987]="FAST_SPECIAL",[988]="SETUP_PHYSICAL",[989]="PIVOT",[990]="HAZARD",[991]="PIVOT",[993]="FAST_SPECIAL",[995]="SETUP_PHYSICAL",[1000]="SETUP_SPECIAL",[1001]="WALL",[1002]="WALL",[1003]="WALL",[1004]="FAST_SPECIAL",[1015]="SUPPORT",[1020]="SETUP_PHYSICAL",[1021]="SETUP_PHYSICAL",[1022]="FAST_PHYSICAL",[1023]="ROOM"};
 static string Role(PKM p){
  string? requested=Environment.GetEnvironmentVariable("CBOX_VARIANT_ROLE");if(requested is not null)return requested;
  var pi=p.PersonalInfo;
  bool phys=pi.ATK>=pi.SPA;
  if(p.Context is EntityContext.Gen8a or EntityContext.Gen9a)return (phys?"ACTION_PHYSICAL":"ACTION_SPECIAL");
  if(p.Species==38&&p.Form==1)return "SNOW";
  if(SpeciesRole.TryGetValue(p.Species,out var role))return role;
  if(pi.HP+(pi.DEF+pi.SPD)/2>=180&&Math.Max(pi.ATK,pi.SPA)<110)return "WALL";
  if(pi.SPE>=95)return phys?"FAST_PHYSICAL":"FAST_SPECIAL";
  if(pi.SPE<=55&&Math.Max(pi.ATK,pi.SPA)>=105)return phys?"SLOW_PHYSICAL":"SLOW_SPECIAL";
  return phys?"SETUP_PHYSICAL":"SETUP_SPECIAL";
 }
 static bool IsSupport(string role)=>role is "WALL" or "HAZARD" or "SUPPORT" or "ROOM" or "RAIN" or "SUN" or "SAND" or "SNOW" or "PIVOT";
 static bool IsSetup(string role)=>role is "SETUP_PHYSICAL" or "SETUP_SPECIAL";
 static int WeatherAbility(string role)=>role switch{"RAIN"=>2,"SUN"=>70,"SAND"=>45,"SNOW"=>117,_=>-1};
 static int WeatherMove(string role)=>role switch{"RAIN"=>240,"SUN"=>241,"SAND"=>201,"SNOW"=>pSnow,_=>-1};
 const int pSnow=883;
 static bool RoleMove(PKM p,ushort m,string role){
  if(role=="TRANSFORM")return m==144;
  if(role=="COUNTER")return m is 68 or 243 or 194 or 227;
  if(role=="WALL")return Recovery.Contains(m)||m is 92 or 261 or 182 or 114 or 149;
  if(role=="HAZARD")return Hazard.Contains(m)||Removal.Contains(m);
  if(role=="SUPPORT")return Support.Contains(m)||Recovery.Contains(m);
  if(role=="ROOM")return m==433||Recovery.Contains(m);
  if(role=="PIVOT")return Pivot.Contains(m)||Removal.Contains(m);
  if(role is "RAIN" or "SUN" or "SAND" or "SNOW")return m==WeatherMove(role)||role=="SNOW"&&m==258||Pivot.Contains(m)||Recovery.Contains(m)||m==694;
  if(role=="SETUP_PHYSICAL")return PhysicalSetup.Contains(m);
  if(role=="SETUP_SPECIAL")return SpecialSetup.Contains(m);
  return false;
 }
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.Version==o.Version&&p.PID==o.PID&&p.EncryptionConstant==o.EncryptionConstant&&p.Nature==o.Nature&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.IsShiny==o.IsShiny&&p.IV_HP==o.IV_HP&&p.IV_ATK==o.IV_ATK&&p.IV_DEF==o.IV_DEF&&p.IV_SPA==o.IV_SPA&&p.IV_SPD==o.IV_SPD&&p.IV_SPE==o.IV_SPE;

 record Sem(int Cat,int Power,int Accuracy,int Priority,HashSet<string> Tags);
 static Dictionary<int,Sem> Semantic=new();
 static bool Tag(int m,string t)=>Semantic.TryGetValue(m,out var s)&&s.Tags.Contains(t);
 static readonly HashSet<string> Heal=new(){"DIRECT_HEAL","DELAYED_HEAL","PASSIVE_HEAL","DRAIN_HEAL"};
 static readonly HashSet<string> Utility=new(){"TEAM_SUPPORT","STATUS_PRESSURE","SPEED_CONTROL","MOVE_CONTROL","HAZARD_SET","HAZARD_REMOVAL","SCREEN","PIVOT","PROTECT","TRICK_ROOM","TEAM_SPEED_CONTROL","FORCE_SWITCH","STAT_RESET","WEATHER","TERRAIN","ITEM_CONTROL"};
 static bool Any(int m,HashSet<string> t)=>Semantic.TryGetValue(m,out var s)&&s.Tags.Overlaps(t);
 static bool BoostP(PKM p,int m)=>Tag(m,"SELF_ATK_BOOST")||Tag(m,"CONDITIONAL_ATK_BOOST")&&m!=174||m==174&&p.PersonalInfo.Type1!=7&&p.PersonalInfo.Type2!=7;
 static bool BoostS(int m)=>Tag(m,"SELF_SPA_BOOST");
 static double Raw(PKM p,int m,bool phys){
  if(!Semantic.TryGetValue(m,out var d))return 0;
  if(d.Cat==1)return 16;
  double pow=d.Power>0?d.Power:Tag(m,"FIXED_OR_CONDITIONAL_DAMAGE")?60:42;
  if(Tag(m,"RECHARGE"))pow*=0.55;if(Tag(m,"CHARGE_TURN"))pow*=0.67;
  if(Tag(m,"SELF_KO"))pow*=0.36;
  double stab=MoveInfo.GetType((ushort)m,p.Context)==p.PersonalInfo.Type1||MoveInfo.GetType((ushort)m,p.Context)==p.PersonalInfo.Type2?1.35:1;
  return pow*d.Accuracy/100.0*stab*(phys==(d.Cat==2)?1:0.62)/2+Math.Max(d.Priority,0)*7;
 }
 static double MoveRank(PKM p,int m,string role,bool phys){
  if(!Semantic.TryGetValue(m,out var d))return -100;
  double n=Raw(p,m,phys);
  if(IsSetup(role)&&(phys?BoostP(p,m):BoostS(m)))n+=65;
  if(Any(m,Heal))n+=IsSupport(role)?49:18;
  if(Any(m,Utility))n+=IsSupport(role)?36:7;
  if(RoleMove(p,(ushort)m,role)&&role is not ("SETUP_PHYSICAL" or "SETUP_SPECIAL"))n+=30;
  if(Tag(m,"RECOIL"))n-=7;if(Tag(m,"SELF_STAT_DROP"))n-=5;
  return n;
 }
 record Features(ushort[] Moves,int Ph,int Sp,int St,int Types,int BoostP,int BoostS,int Heal,int Utility,int Recoil,int NonRepeat,int Acrobatics,int Screen,int Multi,int DefScaling,int FixedDamage,int StatusScaling,int SelfDrop,int Charge,int HPcost,int Pivot,int Hazard,int Room,int Weather,int Drain,int BoostScale,int Protect,int Transform,int Retaliation,int Trick,int Unknown,double Raw);
 static Features FeaturesOf(PKM p,ushort[] moves,string role,bool phys){
  var a=moves.Where(x=>x!=0).ToArray();int Count(string t)=>a.Count(m=>Tag(m,t));int ph=a.Count(x=>Semantic.GetValueOrDefault(x)?.Cat==2),sp=a.Count(x=>Semantic.GetValueOrDefault(x)?.Cat==3),st=a.Count(x=>Semantic.GetValueOrDefault(x)?.Cat==1);
  return new(moves,ph,sp,st,a.Where(x=>Semantic.GetValueOrDefault(x)?.Cat>1).Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count(),a.Count(x=>BoostP(p,x)),a.Count(x=>BoostS(x)),a.Count(x=>Any(x,Heal)),a.Count(x=>Any(x,Utility)),Count("RECOIL"),Count("NO_CONSECUTIVE_USE"),Count("NO_ITEM_SCALING"),Count("SCREEN"),Count("MULTI_HIT"),Count("DEFENSE_SCALING"),Count("FIXED_OR_CONDITIONAL_DAMAGE"),Count("STATUS_SCALING"),Count("SELF_STAT_DROP"),Count("CHARGE_TURN"),Count("HP_COST"),Count("PIVOT"),Count("HAZARD_SET")+Count("HAZARD_REMOVAL"),Count("TRICK_ROOM"),Count("WEATHER"),Count("DRAIN_HEAL"),Count("BOOST_SCALING"),Count("PROTECT"),Count("TRANSFORM"),Count("RETALIATION"),a.Count(x=>x is 271 or 415),a.Count(x=>!Semantic.ContainsKey(x)),a.Sum(x=>Raw(p,x,phys)));
 }
 record Train(int HP,int ATK,int DEF,int SPA,int SPD,int SPE,Nature Nature);
 static Train Current(PKM p)=>new(p.EV_HP,p.EV_ATK,p.EV_DEF,p.EV_SPA,p.EV_SPD,p.EV_SPE,p.StatAlignment);
 static IEnumerable<Train> Trains(PKM p,string role,bool phys,Features f){
  yield return Current(p);
  if(IsSupport(role)){
   yield return new(252,0,252,0,6,0,phys?Nature.Impish:Nature.Bold);
   yield return new(252,0,6,0,252,0,phys?Nature.Careful:Nature.Calm);
   if(role=="ROOM")yield return phys?new(252,252,6,0,0,0,Nature.Brave):new(252,0,6,252,0,0,Nature.Quiet);
   if(role is "PIVOT" or "SUPPORT")yield return new(252,0,6,0,0,252,phys?Nature.Jolly:Nature.Timid);
  }else{
   yield return phys?new(6,252,0,0,0,252,Nature.Jolly):new(6,0,0,252,0,252,Nature.Timid);
   yield return phys?new(252,252,6,0,0,0,Nature.Adamant):new(252,0,6,252,0,0,Nature.Modest);
   if(f.DefScaling>0)yield return new(252,0,252,0,6,0,Nature.Impish);
  }
 }
 static int WeatherItemAbility(int item)=>item switch{285=>2,284=>70,283=>45,282=>117,_=>-1};
 static bool WeatherSource(Features f,int item,int ability)=>WeatherItemAbility(item)==ability||f.Moves.Any(m=>item switch{285=>m==240,284=>m==241,283=>m==201,282=>m is 258 or 883 or 881,_=>false});
 static bool OrbGood(int ability)=>ability is 62 or 63 or 90 or 95 or 98 or 127 or 138 or 144 or 178 or 183 or 194 or 224 or 233 or 260 or 262;
 static (int Hard,int Pen,double Score) Evaluate(PKM p,Features f,string role,bool phys,int ability,int item,Train t){
  int hard=0,pen=0;double value=f.Raw+14*f.Types-12*(f.Ph+f.Sp-f.Types);
  bool support=IsSupport(role),setup=IsSetup(role),choice=item is 220 or 297 or 287;
  int boost=phys?f.BoostP:f.BoostS;int attack=phys?f.Ph:f.Sp;
  if(p.Species==132&&ability==150&&item==287)value+=80;
  if(role=="TRANSFORM"){if(f.Transform==0)pen+=60;value+=75*f.Transform;}
  else if(role=="COUNTER"){if(f.Retaliation==0)pen+=40;value+=30*f.Retaliation;}
  else if(support){
   value+=18*Math.Min(2,f.Utility)+25*Math.Min(1,f.Heal);pen+=Math.Max(0,f.St-3)*15;
   if(role=="WALL"&&f.Heal==0)pen+=12;
   if(role=="SUPPORT"&&f.Utility<2)pen+=8;
   if(role=="HAZARD"){if(f.Hazard==0)pen+=12;else value+=35;}
   if(role=="ROOM"){if(f.Room==0)pen+=15;else value+=35;}
   if(role=="PIVOT"){if(f.Pivot==0)pen+=12;else value+=35;}
   if(role is "RAIN" or "SUN" or "SAND" or "SNOW"){if(ability==WeatherAbility(role))value+=50;else if(f.Weather==0)pen+=15;else value+=25;}
   value+=t.HP/17.0+Math.Max(t.DEF,t.SPD)/25.0;
  }else{
   if(attack<2)pen+=25;
   if(setup){if(boost==0)pen+=12;else value+=50;pen+=Math.Max(0,boost-1)*12;}
   pen+=Math.Max(0,f.St-1)*8;
   if(f.DefScaling>0){value+=t.DEF/18.0;}
   else{value+=(phys?t.ATK:t.SPA)/18.0;if((phys?t.ATK:t.SPA)<(phys?t.SPA:t.ATK))pen+=10;}
   value+=p.PersonalInfo.SPE>=80?t.SPE/23.0:t.HP/23.0;
  }
  if(item==640&&f.St>0)hard+=100;
  if(choice&&f.St>0&&p.Species!=132&&f.Trick==0)hard+=25;
  if(item==220&&f.Ph==0||item==297&&f.Sp==0)hard+=100;
  if(choice&&f.NonRepeat>0)hard+=100;
  if(item==269&&f.Screen==0)hard+=80;
  if(item is 282 or 283 or 284 or 285&&!WeatherSource(f,item,ability))hard+=80;
  if(item is 272 or 273&&!OrbGood(ability)&&f.StatusScaling==0)hard+=25;
  if(item==270&&f.Recoil>0&&ability is not (98 or 69))pen+=4+f.Recoil*3;
  if(item!=0&&f.Acrobatics>0)pen+=4;
  if(item==1886&&f.Multi==0)pen+=8;
  if(p.Species==25&&item!=236||p.Species is 104 or 105&&item!=258)pen+=5;
  if(p.Species==25&&item==236||p.Species is 104 or 105&&item==258||p.Species is 380 or 381&&item==225||p.Species is 83 or 865&&item==259)value+=40;
  if(item==234)value+=support||f.Heal>0?30:14;
  if(item==268)value+=Math.Min(f.Types,4)*6;
  if(item==275)value+=p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165?28:12;
  if(item==270)value+=18+f.Drain*8-f.Recoil*12-(support?16:0);
  if(item is 220 or 297)value+=f.St==0?26:0;
  if(item==287)value+=f.St==0&&p.PersonalInfo.SPE>=65?23:0;
  if(item==640&&f.St==0)value+=support?15:23;
  if(item==269&&f.Screen>0)value+=40;
  if(item is 282 or 283 or 284 or 285&&WeatherSource(f,item,ability))value+=35;
  if(item==273&&ability==62||item==272&&ability==90)value+=44;
  if(item==1886&&f.Multi>0)value+=30;
  if(item==538&&support)value+=32;
  if(item==1120&&role is "PIVOT" or "HAZARD")value+=23;
  if(item==219&&role=="ROOM")value+=18;
  if(item==158)value+=support?22:10;
  if(ability==101)value+=f.Moves.Count(m=>Semantic.TryGetValue(m,out var d)&&d.Cat>1&&d.Power is >0 and <=60)*10;
  if(ability==91)value+=12;if(ability==98)value+=f.Recoil>0?22:12;
  if(ability==62&&f.Ph>=2)value+=12;if(ability==90&&support)value+=25;
  if(f.BoostScale>0&&f.BoostP+f.BoostS>0)value+=20;
  value+=f.Drain*8-f.Recoil*8-f.SelfDrop*5-f.HPcost*5;
  var knowledge=V80Knowledge.Score(p,f.Moves,ability,item,role,phys,t.HP,t.ATK,t.DEF,t.SPA,t.SPD,t.SPE,t.Nature,Tag,m=>Semantic.GetValueOrDefault(m)?.Cat??0);
  return (hard+knowledge.Hard,pen+knowledge.Pen,value-hard*3-pen*2+knowledge.Score);
 }
 static string Spread(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
 static bool Fits(Features f,string role)=>role switch{
 "FAST_PHYSICAL"=>f.Ph>=2&&f.Ph>=f.Sp,"FAST_SPECIAL"=>f.Sp>=2&&f.Sp>=f.Ph,
 "SETUP_PHYSICAL"=>f.Ph>=2&&f.BoostP>0,"SETUP_SPECIAL"=>f.Sp>=2&&f.BoostS>0,
 "WALL"=>f.Heal>0&&f.Ph+f.Sp>0,"SUPPORT"=>f.Utility>=2,
 _=>true};
 static IEnumerable<int> ItemPool(PKM p,Features f,string role,SaveFile save,HashSet<int> allowed){
  yield return p.HeldItem;
  // Preserve uncommon original items: they may have a source or species-specific use not covered by this model.
  if(p.HeldItem!=0&&!Generic.Contains(p.HeldItem)&&p.HeldItem is not (236 or 258 or 259 or 225 or 1886))yield break;
  int[] ids=[234,268,275,270,220,297,287,640,158,538,269,282,283,284,285,272,273,1120,219,1886,236,258,259,225,150,157,214,253,265,266,267,271,281,540,541,639,650,1118,1880,1882,1883,1884,1885];
  foreach(int id in ids){
   if(!allowed.Contains(id))continue;
   if(id==538&&!CanEvolve(p,save)||id==236&&p.Species!=25||id==258&&p.Species is not (104 or 105)||id==259&&p.Species is not (83 or 865)||id==225&&p.Species is not (380 or 381))continue;
   if(id==1880&&p.Context!=EntityContext.Gen9)continue;
   if(id==1118&&!f.Moves.Any(m=>m!=0&&Semantic.ContainsKey(m)))continue;
   if(id==271&&f.Charge==0||id==150&&!f.Moves.Contains((ushort)156)||id==281&&p.PersonalInfo.Type1!=3&&p.PersonalInfo.Type2!=3)continue;
   if(id==1886&&f.Multi==0||id==269&&f.Screen==0||id==219&&role!="ROOM"||id==1120&&role is not ("HAZARD" or "PIVOT"))continue;
   if(id is 282 or 283 or 284 or 285&&f.Weather==0&&WeatherItemAbility(id)!=WeatherAbility(role))continue;
   if(id is 220 or 297 or 287 or 640&&f.St>0&&p.Species!=132&&f.Trick==0)continue;
   yield return id;
  }
 }
 record Choice(Features F,int Ability,int AbilitySlot,Train T,int Item,int Hard,int Pen,double Score);
 static void ApplyTrain(PKM q,Train t){q.EV_HP=t.HP;q.EV_ATK=t.ATK;q.EV_DEF=t.DEF;q.EV_SPA=t.SPA;q.EV_SPD=t.SPD;q.EV_SPE=t.SPE;q.StatAlignment=t.Nature;}
 public static int Run(string path,string output){
  V80Knowledge.Load();
  Semantic=File.ReadLines(Environment.GetEnvironmentVariable("CBOX_SEMANTICS")??throw new IOException("Missing semantics TSV")).Skip(1).Select(x=>x.Split('\t')).ToDictionary(x=>int.Parse(x[0]),x=>new Sem(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4]),x[5].Split(';',StringSplitOptions.RemoveEmptyEntries).ToHashSet()));
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var inv=save.Inventory;
  var learn=GameData.GetLearnSource(save.Version);var changes=new Dictionary<int,PKM>();bool variant=Environment.GetEnvironmentVariable("CBOX_VARIANT_ROLE") is not null;
  var allowed=new[]{234,268,275,270,220,297,287,640,158,538,269,282,283,284,285,272,273,1120,219,1886,236,258,259,225,150,157,214,253,265,266,267,271,281,540,541,639,650,1118,1880,1882,1883,1884,1885}.Where(id=>inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1))).ToHashSet();
  int occupied=0,eligible=0,protectedCount=0,unsupported=0,tests=0,rejected=0,moveChanged=0,evChanged=0,natureChanged=0,itemChanged=0,abilityChanged=0;long joint=0,hardPruned=0,moveSets=0;
  using var log=new StreamWriter(Path.Combine(output,"variants80.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tAbility\tNatureBefore\tNatureAfter\tEVBefore\tEVAfter\tMovesBefore\tMovesAfter\tItemBefore\tItemAfter\tNativePool\tTests\tRole\tScoreBefore\tScoreAfter\tStatus\tOldHash\tNewHash\tAbilityAfter\tAbilitySlotBefore\tAbilitySlotAfter\tMachinePool\tEggPool\tTutorPool\tPreEvolutionPool\tCanEvolve\tHardBefore\tHardAfter\tPenaltyBefore\tPenaltyAfter\tJointCandidates\tHardPruned\tMoveSets");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline illegal");
   var e=la.EncounterOriginal;var p=old.Clone();string role=Role(old);bool phys=role.EndsWith("PHYSICAL")||!role.EndsWith("SPECIAL")&&old.PersonalInfo.ATK>=old.PersonalInfo.SPA;
   var oldF=FeaturesOf(old,Moves(old),role,phys);var baseline=Evaluate(old,oldF,role,phys,old.Ability,old.HeldItem,Current(old));var final=baseline;
   int local=0,native=0,machine=0,egg=0,tutor=0,pre=0,sets=0;long candidates=0,pruned=0;string state="UNCHANGED";
   void Log()=>log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.Ability}\t{old.StatAlignment}\t{p.StatAlignment}\t{Spread(old)}\t{Spread(p)}\t{string.Join(",",Moves(old))}\t{string.Join(",",Moves(p))}\t{old.HeldItem}\t{p.HeldItem}\t{native}\t{local}\t{role}\t{baseline.Score:F2}\t{final.Score:F2}\t{state}\t{H(old)}\t{H(p)}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{machine}\t{egg}\t{tutor}\t{pre}\t{CanEvolve(old,save)}\t{baseline.Hard}\t{final.Hard}\t{baseline.Pen}\t{final.Pen}\t{candidates}\t{pruned}\t{sets}");
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(old,save)||old is IHomeTrack{HasTracker:true}||e is MysteryGift or IFixedTrainer{IsFixedTrainer:true}){protectedCount++;state="PRESERVED_SOURCE";Log();continue;}
   if(old is not(PK8 or PB8 or PK9)||oldF.Unknown>0){unsupported++;state="PRESERVED_UNSUPPORTED_CONTEXT";Log();continue;}
   eligible++;
   var pool=new HashSet<ushort>(Moves(old).Where(x=>x!=0));Span<ushort> temp=stackalloc ushort[4];
   for(int lv=1;lv<=old.CurrentLevel;lv++){temp.Clear();learn.SetEncounterMoves(old.Species,old.Form,(byte)lv,temp);foreach(var m in temp)if(m!=0)pool.Add(m);}
   bool[] flags=new bool[2048];
   foreach(var evo in la.Info.EvoChainsAllGens.Get(old.Context))foreach(var kind in new[]{MoveSourceType.AllMachines,MoveSourceType.SharedEggMove,MoveSourceType.AllTutors,MoveSourceType.LevelUp|MoveSourceType.Evolve|MoveSourceType.RelearnMoves}){
    Array.Clear(flags);learn.GetAllMoves(flags,old,evo,kind);
    for(int j=1;j<flags.Length;j++)if(flags[j]){
     if(kind==MoveSourceType.AllMachines)machine++;else if(kind==MoveSourceType.SharedEggMove)egg++;else if(kind==MoveSourceType.AllTutors)tutor++;
     if(pool.Add((ushort)j)&&evo.Species!=old.Species)pre++;
    }
   }
   temp.Clear();la.GetSuggestedCurrentMoves(temp);foreach(var m in temp)if(m!=0)pool.Add(m);native=pool.Count;
   var ranks=pool.Where(m=>Semantic.ContainsKey(m)&&!MoveInfo.IsDummiedMove(old,m)).OrderByDescending(m=>MoveRank(old,m,role,phys)).ThenBy(m=>m).ToArray();
   // Role-diverse shortlists retain attack, setup, recovery, and control candidates.
   var shortlist=ranks.Take(14).Concat(ranks.Where(m=>Semantic[m].Cat==(phys?2:3)).Take(6)).Concat(ranks.Where(m=>phys?BoostP(old,m):BoostS(m)).Take(3)).Concat(ranks.Where(m=>Any(m,Heal)).Take(3)).Concat(ranks.Where(m=>Any(m,Utility)).Take(4)).Concat(Moves(old).Where(m=>m!=0)).Distinct().ToArray();
   var all=new Dictionary<string,Features>();string Key(ushort[] m)=>string.Join(",",m.Where(x=>x!=0).Order());
   void Add(ushort[] m){var k=Key(m);if(!all.ContainsKey(k))all[k]=FeaturesOf(old,m,role,phys);}
   Add(Moves(old));
   var beam=new List<ushort[]>{Array.Empty<ushort>()};
   for(int depth=0;depth<4;depth++){
    var next=new Dictionary<string,Features>();
    foreach(var b in beam)foreach(var m in shortlist){
     if(b.Contains(m))continue;var arr=b.Append(m).ToArray();string key=Key(arr);
     if(!next.ContainsKey(key))next[key]=FeaturesOf(old,arr,role,phys);
    }
    if(next.Count==0)break;
    double BeamScore(Features f)=>f.Raw+f.Types*14+Math.Min(f.Heal,1)*(IsSupport(role)?45:10)+Math.Min(f.Utility,2)*(IsSupport(role)?25:5)+Math.Min(phys?f.BoostP:f.BoostS,1)*(IsSetup(role)?65:10)+f.Transform*(role=="TRANSFORM"?100:0)+f.Retaliation*(role=="COUNTER"?70:0)+f.Room*(role=="ROOM"?65:0)+f.Hazard*(role=="HAZARD"?40:0)+f.Pivot*(role=="PIVOT"?40:0)-Math.Max(0,f.St-(IsSupport(role)?3:1))*20-f.Recoil*6;
    beam=next.Values.OrderByDescending(BeamScore).ThenBy(x=>Key(x.Moves)).Take(10).Select(x=>x.Moves).ToList();
   }
   foreach(var b in beam)Add(b.Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray());
   // Keep one-slot neighbors, enabling legal fallback when a whole new set is incompatible.
   var one=new List<Features>();
   foreach(var m in shortlist)for(int j=0;j<4;j++){var b=Moves(old);if(b.Contains(m))continue;b[j]=m;b=b.Where(x=>x!=0).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();one.Add(FeaturesOf(old,b,role,phys));}
   foreach(var f in one.OrderByDescending(x=>x.Raw+x.Types*14+(IsSetup(role)?Math.Min(phys?x.BoostP:x.BoostS,1)*65:0)+(IsSupport(role)?x.Utility*25+x.Heal*30:0)).Take(6))Add(f.Moves);
   sets=all.Count;moveSets+=sets;
   var ab=new List<(int ID,int Slot)>{(old.Ability,-1)};
   for(int slot=0;slot<3;slot++){if(old is PK8&&old.AbilityNumber==4&&slot!=2)continue;var q=old.Clone();q.RefreshAbility(slot);if(q.Ability!=0&&q.AbilityNumber!=old.AbilityNumber&&!ab.Any(x=>x.ID==q.Ability))ab.Add((q.Ability,slot));}
   var options=new List<Choice>();
   foreach(var f in all.Values){
    if(variant&&!Fits(f,role))continue;
    var items=ItemPool(old,f,role,save,allowed).Distinct().ToArray();
    foreach(var a in ab)foreach(var t in Trains(old,role,phys,f).Distinct())foreach(int item in items){
     candidates++;var v=Evaluate(old,f,role,phys,a.ID,item,t);
     if(v.Hard>0){pruned++;continue;}
     if(!variant&&(v.Hard>baseline.Hard||v.Pen>baseline.Pen||v.Score<=baseline.Score+8))continue;
     options.Add(new(f,a.ID,a.Slot,t,item,v.Hard,v.Pen,v.Score));
    }
   }
   joint+=candidates;hardPruned+=pruned;
   // Limit expensive PKHeX calls, keep diverse movesets and try best complete legal configurations.
   var best=options.GroupBy(x=>Key(x.F.Moves)).SelectMany(g=>g.OrderByDescending(x=>x.Score).ThenBy(x=>x.Pen).Take(6)).OrderByDescending(x=>x.Score).ThenBy(x=>x.Pen).Take(48);
   foreach(var v in best){
    var q=old.Clone();q.SetMoves(v.F.Moves);foreach(var m in v.F.Moves.Where(m=>m!=0))SetMoveRecord(q,m);
    if(v.AbilitySlot>=0)q.RefreshAbility(v.AbilitySlot);ApplyTrain(q,v.T);q.HeldItem=v.Item;
    if(Legal.IsPPUpAvailable(q)){ushort[] mm=Moves(q);for(int j=0;j<4;j++)if(mm[j]!=0&&Legal.IsPPUpAvailable(mm[j]))q.GetType().GetProperty($"Move{j+1}_PPUps")!.SetValue(q,3);}
    q.HealPP();q.ResetPartyStats();local++;tests++;
    if(!Same(q,old)||!Valid(q,e)){rejected++;continue;}
    p=q;final=(v.Hard,v.Pen,v.Score);state=Stored(p).SequenceEqual(Stored(old))?"VERIFIED_EXISTING_ROLE":"VERIFIED_WRITE";break;
   }
   if(state=="UNCHANGED"&&variant)state=Fits(oldF,role)&&baseline.Hard==0?"VERIFIED_EXISTING_ROLE":"NO_ROLE_FIT";
   if(!Stored(p).SequenceEqual(Stored(old))){
    copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;
    if(!Moves(old).SequenceEqual(Moves(p)))moveChanged++;if(Spread(old)!=Spread(p))evChanged++;if(old.StatAlignment!=p.StatAlignment)natureChanged++;if(old.HeldItem!=p.HeldItem)itemChanged++;if(old.AbilityNumber!=p.AbilityNumber)abilityChanged++;
   }
   Log();
  }
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i]))||q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{occupied,eligible,protectedCount,unsupported,changed=changes.Count,moveChanged,evChanged,natureChanged,itemChanged,abilityChanged,tests,rejected,joint,hardPruned,moveSets,variant,limitation="V8.0 typed mechanism tags, native species stats, type coverage, joint bounded beam; conservative heuristic, not battle simulation. Traditional PK8/PB8/PK9 only."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}

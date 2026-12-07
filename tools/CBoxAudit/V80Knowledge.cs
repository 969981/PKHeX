using PKHeX.Core;
using System.Text.Json;
internal static class V80Knowledge{
 static Dictionary<(string,int),HashSet<string>> Tags=new();
 static Dictionary<int,HashSet<string>> Flags=new();
 static int[,] Type=new int[18,18];
 static HashSet<int> Secondaries=new();
 static string[] Names=[];
 public static void Load(){
  var root=Environment.GetEnvironmentVariable("CBOX_KNOWLEDGE")??Path.Combine(AppContext.BaseDirectory,"Knowledge80");
  Tags=File.ReadLines(Path.Combine(root,"mechanics.tsv")).Skip(1).Select(l=>l.Split('\t')).GroupBy(x=>(x[0],int.Parse(x[1]))).ToDictionary(g=>g.Key,g=>g.Select(x=>x[2]).ToHashSet());
  var map=File.ReadLines(Path.Combine(root,"move_flags.csv")).Skip(1).Select(l=>l.Split(',')).ToDictionary(x=>int.Parse(x[0]),x=>x[1]);
  Flags=File.ReadLines(Path.Combine(root,"move_flag_map.csv")).Skip(1).Select(l=>l.Split(',')).GroupBy(x=>int.Parse(x[0])).ToDictionary(g=>g.Key,g=>g.Select(x=>map[int.Parse(x[1])]).ToHashSet());
  foreach(var l in File.ReadLines(Path.Combine(root,"type_efficacy.csv")).Skip(1)){var a=l.Split(',').Select(int.Parse).ToArray();if(a[0] is >=1 and <=18&&a[1] is >=1 and <=18)Type[a[0]-1,a[1]-1]=a[2];}
  Names=File.ReadAllLines(Path.Combine(root,"native_items.txt"));
  // The effect chance is an upstream candidate filter, not a complete Sheer Force eligibility table.
  // Only a curated whitelist is scored, to avoid treating self drops and chance self boosts as eligible.
  Secondaries=new(){7,8,9,23,34,44,52,53,58,59,60,61,62,85,87,93,94,122,123,126,157,158,161,172,188,196,225,242,247,257,292,304,305,306,310,314,326,330,331,332,340,341,344,352,398,399,403,404,406,408,411,412,414,417,422,423,424,428,430,435,436,437,441,442,443,444,451,463,482,488,491,506,510,522,523,528,534,555,556,573,574,577,585,605,609,610,611,664,667,668,675,684,706,710,715};
  if(Type[0,7]!=0||Type[9,11]!=200||!Has("ABILITY",69,"DIRECT_RECOIL_IMMUNE")||!Has("ITEM",1880,"PARADOX_TRIGGER")||Names[1886]!="Loaded Dice"||!Flag(7,"punch"))throw new IOException("Knowledge identity selftest");
 }
 public static bool Has(string k,int i,string tag)=>Tags.TryGetValue((k,i),out var t)&&t.Contains(tag);
 static bool Flag(int move,string t)=>Flags.TryGetValue(move,out var x)&&x.Contains(t);
 static int BaseStat(int baseStat,int ev,int nature,int index){
  int up=nature/5,down=nature%5;int val=2*baseStat+31+ev/4+5;
  if(nature is >=0 and <25&&up!=down){if(up==index)val=val*110/100;else if(down==index)val=val*90/100;}
  return val;
 }
 public static (int Hard,int Pen,double Score) Score(PKM p,ushort[] moves,int ability,int item,string role,bool physical,int hp,int atk,int def,int spa,int spd,int spe,Nature nature,Func<int,string,bool> tag,Func<int,int> cat){
  if(p.Context is not (EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9))return (0,0,0);
  var m=moves.Where(x=>x!=0).ToArray();var attack=m.Where(x=>cat(x)>1).ToArray();int hard=0,pen=0;double score=0;
  bool A(string x)=>Has("ABILITY",ability,x);bool I(string x)=>Has("ITEM",item,x);int N(string x)=>m.Count(y=>tag(y,x));int F(string x)=>attack.Count(y=>Flag(y,x));bool M(int x)=>m.Contains((ushort)x);
  bool support=role is "WALL" or "SUPPORT" or "HAZARD" or "ROOM" or "PIVOT" or "RAIN" or "SUN" or "SAND" or "SNOW";
  bool sun=A("SUN_SET")||M(241),rain=A("RAIN_SET")||M(240),electric=M(604)||ability==226,hasWeather=rain||sun||A("SAND_SET")||A("SNOW_SET")||M(201)||M(258)||M(883);
  if(A("PUNCH_BOOST"))score+=F("punch")*12;
  if(A("BITE_BOOST"))score+=F("bite")*15;
  if(A("PULSE_BOOST"))score+=F("pulse")*16;
  if(A("SOUND_BOOST"))score+=F("sound")*13;
  if(A("CONTACT_BOOST"))score+=F("contact")*10;
  if(A("DOUBLE_ATK"))score+=attack.Count(x=>cat(x)==2)*14;
  if(A("REVERSE_STAGE")){score+=N("SELF_STAT_DROP")*30;pen+=N("SELF_ATK_BOOST")*12+N("SELF_SPA_BOOST")*12;}
  if(A("DOUBLE_STAGE"))score+=Math.Min(2,N("SELF_ATK_BOOST")+N("SELF_SPA_BOOST")+N("SELF_DEF_BOOST"))*13-N("SELF_STAT_DROP")*13;
  if(A("DIRECT_RECOIL_IMMUNE"))score+=N("RECOIL")*18;
  if(A("INDIRECT_DAMAGE_IMMUNE"))score+=N("RECOIL")*12+(I("LIFE_ORB")?18:0);
  if(A("RECOIL_BOOST"))score+=N("RECOIL")*8;
  if(A("SECONDARY_FORCE"))score+=attack.Count(x=>Secondaries.Contains(x))*9;
  if(A("MAX_HITS")){score+=N("MULTI_HIT")*21;if(I("MULTI_HIT_FLOOR"))pen+=12;}
  if(A("CONSUMED_ITEM_SPEED"))score+=I("CONSUMABLE_HEAL")||I("FULL_HP_SURVIVE")||I("SOUND_CONSUME_SPA")||I("WEAKNESS_TRIGGER")?28:0;
  if(A("SWITCH_HEAL"))score+=support?17:7; if(A("SWITCH_HEAL")&&N("PIVOT")>0)score+=22;
  if(A("STATUS_PRIORITY"))score+=m.Count(x=>cat(x)==1)*7;
  if(A("FULL_HP_SURVIVE")&&I("FULL_HP_SURVIVE"))pen+=14;
  if(A("FULL_HP_DAMAGE_REDUCE")&&I("PASSIVE_HEAL"))score+=12;
  if(A("POISON_HEAL")&&I("SELF_POISON"))score+=25;
  if(A("STATUS_ATK")&&I("SELF_BURN")&&physical)score+=22;
  if(I("SELF_BURN")&&attack.Count(x=>cat(x)==2)>0&&!A("STATUS_ATK")&&!A("INDIRECT_DAMAGE_IMMUNE"))pen+=18; // Magic Guard still suffers Attack penalty, handled below.
  if(I("SELF_BURN")&&A("INDIRECT_DAMAGE_IMMUNE")&&!A("STATUS_ATK")&&physical)pen+=18;
  if(I("SOUND_CONSUME_SPA")){if(F("sound")==0)hard+=50;else score+=physical?5:30;}
  if(I("PARADOX_TRIGGER")){if(!A("SUN_OR_BOOSTER")&&!A("ELECTRIC_OR_BOOSTER"))hard+=100;else score+=30;}
  if(A("SUN_OR_BOOSTER")&&sun||A("ELECTRIC_OR_BOOSTER")&&electric)score+=18;
  if(I("SKIP_CHARGE")&&N("CHARGE_TURN")==0)hard+=45;
  if(I("RESTORE_NEGATIVE_STAGE")&&N("SELF_STAT_DROP")==0&&!M(504))pen+=8;
  if(I("PUNCH_BOOST_NONCONTACT")){if(F("punch")==0)hard+=50;else score+=F("punch")*7;}
  if(I("SLEEP_CURE")&&!M(156))pen+=8; if(I("SLEEP_CURE")&&M(156))score+=24;
  if(A("SUN_SPEED")&&sun||A("RAIN_SPEED")&&rain||A("SAND_SPEED")&&(M(201)||A("SAND_SET"))||A("SNOW_SPEED")&&(M(258)||M(883)||A("SNOW_SET")))score+=32;
  if(A("SUN_SPA")&&sun&&!physical)score+=20;
  if((A("SUN_SPEED")||A("RAIN_SPEED")||A("SUN_SPA"))&&!hasWeather)score+=0; // Team weather is unknown; no hard penalty.
  if(I("POISON_TYPE_HEAL")&&p.PersonalInfo.Type1!=3&&p.PersonalInfo.Type2!=3)hard+=60;
  if(I("OPPONENT_DROP_BLOCK")&&support)score+=5;
  if(I("CONTACT_PUNISH")&&support)score+=20;
  if(I("SECONDARY_BLOCK")&&support)score+=13;
  if(I("HAZARD_IMMUNE")){int t1=p.PersonalInfo.Type1,t2=p.PersonalInfo.Type2;double weakness=t1<18&&t2<18?Type[5,t1]/100.0*(t1==t2?1:Type[5,t2]/100.0):1;score+=8+Math.Max(0,weakness-1)*11;}
  // Native species/form stats: use level-independent normalized stats as a role-oriented proxy.
  var pi=p.PersonalInfo;int nt=(int)nature;int at=BaseStat(pi.ATK,atk,nt,0),df=BaseStat(pi.DEF,def,nt,1),speed=BaseStat(pi.SPE,spe,nt,2),sa=BaseStat(pi.SPA,spa,nt,3),sd=BaseStat(pi.SPD,spd,nt,4);double h=2*pi.HP+31+hp/4+110;
  if(A("DOUBLE_ATK"))at*=2;
  if(I("PIKACHU_DOUBLE_OFFENSE")&&p.Species==25){at*=2;sa*=2;}
  if(I("CUBONE_MAROWAK_ATK")&&p.Species is 104 or 105)at*=2;
  if(I("CHOICE_PHYSICAL"))at=at*3/2;if(I("CHOICE_SPECIAL"))sa=sa*3/2;if(I("CHOICE_SPEED"))speed=speed*3/2;
  if(A("PHYSICAL_BULK"))df*=2;if(A("SPECIAL_BULK"))sd*=2;
  if(I("SPECIAL_BULK_NO_STATUS"))sd=sd*3/2;
  if(N("DEFENSE_SCALING")>0)score+=Math.Min(26,df/15.0);
  if(role=="ROOM"){score+=Math.Min(14,(350-speed)/20.0);}
  else if(!support)score+=Math.Min(35,(physical?at:sa)/15.0)+Math.Min(13,speed/35.0);
  if(support)score+=Math.Min(30,h*(df+sd)/7500.0);
  // Neutral 18-monotype coverage proxy, not a real opponent or damage simulation.
  for(int opponent=0;opponent<18;opponent++){
   int best=0;foreach(var x in attack){int t=MoveInfo.GetType(x,p.Context);if(t<18)best=Math.Max(best,Type[t,opponent]);}
   score+=best==200?1.6:best==100?.5:best==0?-1.0:0;
   if(I("SUPER_EFFECTIVE_BOOST")&&best==200)score+=.5;
  }
  return(hard,pen,score-hard*3-pen*2);
 }
 public static void WritePersonal(StreamWriter w,PKM p,int slot){
  var pi=p.PersonalInfo;var a=new List<string>();for(int j=0;j<3;j++){var q=p.Clone();q.RefreshAbility(j);a.Add(q.Ability.ToString());}
  w.WriteLine($"{slot}\t{p.Species}\t{p.Form}\t{pi.HP}\t{pi.ATK}\t{pi.DEF}\t{pi.SPA}\t{pi.SPD}\t{pi.SPE}\t{pi.Type1}\t{pi.Type2}\t{string.Join(",",a)}\t{p.Context}");
 }
 public static int Audit(string path,string output){
  Load();var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  using var w=new StreamWriter(Path.Combine(output,"native-personal.tsv"));w.WriteLine("Slot\tSpecies\tForm\tHP\tATK\tDEF\tSPA\tSPD\tSPE\tType1\tType2\tAbilitySlots\tContext");
  int n=0;for(int i=0;i<save.SlotCount;i++){var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;if(!p.ChecksumValid||!new LegalityAnalysis(p).Valid)throw new IOException("Baseline");WritePersonal(w,p,i);n++;}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{occupied=n,mechanicRows=Tags.Count,moveFlagMoves=Flags.Count,itemNames=Names.Length,source="Actual game PersonalInfo; native IDs; conservative curated traditional mechanics, no real opponent simulation."}));return 0;
 }
}

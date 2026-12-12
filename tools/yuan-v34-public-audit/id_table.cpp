#include <Core/Gen3/Generators/IDGenerator3.hpp>
#include <Core/Gen3/States/IDState3.hpp>
#include <Core/Gen4/Generators/IDGenerator4.hpp>
#include <Core/Gen4/States/IDState4.hpp>
#include <Core/Parents/Filters/IDFilter.hpp>
#include <Core/RNG/LCRNG.hpp>
#include <Core/RNG/MTFast.hpp>
#include <algorithm>
#include <array>
#include <cstdint>
#include <fstream>
#include <iostream>
#include <string>
#include <vector>
using namespace std;
struct Calendar { int month=0,day=0,minute=0,second=0; };
int main(int argc,char**argv){
 if(argc<3)return 2;
 const string output=argv[1];
 vector<u16> tids;
 for(int i=2;i<argc;i++)tids.push_back(static_cast<u16>(stoul(argv[i])));
 // Generic lookup tables only. No save, original OT, or individual input data.
 for(u16 tid:tids){
  array<int,65536> first;first.fill(-1);
  PokeRNG rng(tid);
  for(u32 i=0;i<1000000;i++){
   u16 sid=rng.nextUShort();
   if(first[sid]<0)first[sid]=i;
  }
  ofstream out(output+"/gen3_"+to_string(tid)+".csv");
  out<<"sid,advance\n";
  int found=0;
  for(int sid=0;sid<65536;sid++)if(first[sid]>=0){
   out<<sid<<","<<first[sid]<<"\n";found++;
  }
  cout<<"Gen3 FRLGE generic table TID "<<tid<<": "<<found<<" SID values\n";
 }
 Calendar cal[256];
 for(int m=1;m<=12;m++)for(int d=1;d<=28;d++)
 for(int n=0;n<60;n++)for(int s=0;s<60;s++){
  int a=(m*d+n+s)&255;if(!cal[a].month)cal[a]={m,d,n,s};
 }
 vector<vector<bool>> seen(tids.size(),vector<bool>(65536,false));
 ofstream out(output+"/gen4_witness.csv");
 out<<"tid,sid,seed,year,month,day,hour,minute,second,delay\n";
 size_t count=0;
 for(int a=0;a<256;a++){auto c=cal[a];if(!c.month)continue;
  for(int h=0;h<24;h++)for(u32 delay=500;delay<=8191;delay++){
   u32 efgh=delay+10,seed=(u32(a)<<24)|(u32(h)<<16)|efgh;
   MTFast<2> mt(seed,1);u32 value=mt.next();u16 tid=value&65535,sid=value>>16;
   auto it=find(tids.begin(),tids.end(),tid);if(it==tids.end())continue;
   size_t j=it-tids.begin();if(seen[j][sid])continue;
   IDFilter filter({tid},{sid},{});IDGenerator4 generator(efgh,efgh,2010,c.month,c.day,h,c.minute,filter);
   auto states=generator.generate();
   bool ok=any_of(states.begin(),states.end(),[&](auto &x){return x.getSeed()==seed&&x.getSeconds()==c.second&&x.getTID()==tid&&x.getSID()==sid;});
   if(!ok)continue;seen[j][sid]=true;count++;
   out<<tid<<","<<sid<<","<<hex<<seed<<dec<<",2010,"<<c.month<<","<<c.day<<","<<h<<","<<c.minute<<","<<c.second<<","<<delay<<"\n";
  }
 }
 cout<<"Gen4 generic bounded witnesses: "<<count<<"\n";
 return 0;
}

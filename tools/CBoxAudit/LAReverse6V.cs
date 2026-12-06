using System.Numerics;
using PKHeX.Core;

// Six consecutive 5-bit outputs equal 31 iff the two xoroshiro state
// words are bitwise complementary in their low five bits.
// The transition is GF(2)-linear; solve the 30 constraints on the
// initial 64-bit seed with the fixed second state word.
internal static class LAReverse6V
{
    sealed record SystemRows(ulong[] Rows, bool[] Rhs, int[] Pivots, bool Consistent);
    static readonly Dictionary<int,SystemRows> Cache = new();
    static uint Mask(ulong seed,int first)
    {
        var r=new Xoroshiro128Plus(seed);
        for(int i=0;i<first;i++)r.Next();
        uint x=0;
        for(int i=0;i<6;i++){
            var (a,b)=r.GetState();
            x|=(uint)((a^b)&31)<<(5*i);
            r.Next();
        }
        return x;
    }
    static SystemRows Build(int first)
    {
        uint offset=Mask(0,first);
        var rows=new ulong[30];var rhs=new bool[30];
        for(int i=0;i<30;i++)rhs[i]=((offset>>i)&1)==0;
        for(int b=0;b<64;b++){
            uint delta=Mask(1UL<<b,first)^offset;
            for(int i=0;i<30;i++)if(((delta>>i)&1)!=0)rows[i]|=1UL<<b;
        }
        var pivots=new List<int>();int rank=0;
        for(int b=0;b<64&&rank<30;b++){
            int k=rank;while(k<30&&(rows[k]&(1UL<<b))==0)k++;
            if(k==30)continue;
            (rows[k],rows[rank])=(rows[rank],rows[k]);
            (rhs[k],rhs[rank])=(rhs[rank],rhs[k]);
            for(int i=0;i<30;i++)if(i!=rank&&(rows[i]&(1UL<<b))!=0){rows[i]^=rows[rank];rhs[i]^=rhs[rank];}
            pivots.Add(b);rank++;
        }
        for(int i=rank;i<30;i++)if(rows[i]==0&&rhs[i])return new(rows,rhs,pivots.ToArray(),false);
        return new(rows,rhs,pivots.ToArray(),true);
    }
    public static bool TrySample(int first,ulong random,out ulong seed)
    {
        if(!Cache.TryGetValue(first,out var s))Cache[first]=s=Build(first);
        seed=random;if(!s.Consistent)return false;
        for(int i=0;i<s.Pivots.Length;i++)if(((BitOperations.PopCount(seed&s.Rows[i])&1)!=0)!=s.Rhs[i])seed^=1UL<<s.Pivots[i];
        return true;
    }
    public static int SelfTest()
    {
        int tests=0;
        for(int first=3;first<=33;first++){
            var rng=new Xoroshiro128Plus((ulong)first);
            for(int i=0;i<128;i++){
                if(!TrySample(first,rng.Next(),out ulong seed))continue;
                var r=new Xoroshiro128Plus(seed);
                for(int j=0;j<first;j++)r.Next();
                for(int j=0;j<6;j++)if(r.NextInt(32)!=31)throw new InvalidOperationException("Reverse6V constraint mismatch");
                tests++;
            }
        }
        return tests;
    }
}
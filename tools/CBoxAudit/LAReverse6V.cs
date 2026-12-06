using System.Numerics;
using PKHeX.Core;

// Six consecutive 5-bit outputs equal 31 iff the two xoroshiro state
// words are bitwise complementary in their low five bits.
// The transition is GF(2)-linear; solve the 30 constraints on the
// initial 64-bit seed with the fixed second state word.
internal static class LAReverse6V
{
    sealed record SystemRows(ulong[] Rows, bool[] Rhs, int[] Pivots, bool Consistent);
    static readonly Dictionary<(int First,int Count),SystemRows> Cache = new();
    static uint Mask(ulong seed,int first,int count)
    {
        var r=new Xoroshiro128Plus(seed);
        for(int i=0;i<first;i++)r.Next();
        uint x=0;
        for(int i=0;i<count;i++){
            var (a,b)=r.GetState();
            x|=(uint)((a^b)&31)<<(5*i);
            r.Next();
        }
        return x;
    }
    static SystemRows Build(int first,int count)
    {
        int bits=5*count;uint offset=Mask(0,first,count);
        var rows=new ulong[bits];var rhs=new bool[bits];
        for(int i=0;i<bits;i++)rhs[i]=((offset>>i)&1)==0;
        for(int b=0;b<64;b++){
            uint delta=Mask(1UL<<b,first,count)^offset;
            for(int i=0;i<bits;i++)if(((delta>>i)&1)!=0)rows[i]|=1UL<<b;
        }
        var pivots=new List<int>();int rank=0;
        for(int b=0;b<64&&rank<bits;b++){
            int k=rank;while(k<bits&&(rows[k]&(1UL<<b))==0)k++;
            if(k==bits)continue;
            (rows[k],rows[rank])=(rows[rank],rows[k]);
            (rhs[k],rhs[rank])=(rhs[rank],rhs[k]);
            for(int i=0;i<bits;i++)if(i!=rank&&(rows[i]&(1UL<<b))!=0){rows[i]^=rows[rank];rhs[i]^=rhs[rank];}
            pivots.Add(b);rank++;
        }
        for(int i=rank;i<bits;i++)if(rows[i]==0&&rhs[i])return new(rows,rhs,pivots.ToArray(),false);
        return new(rows,rhs,pivots.ToArray(),true);
    }
    public static bool TrySample(int first,ulong random,out ulong seed,int count=6)
    {
        if(count is <1 or >6)throw new ArgumentOutOfRangeException(nameof(count));var key=(first,count);if(!Cache.TryGetValue(key,out var s))Cache[key]=s=Build(first,count);
        seed=random;if(!s.Consistent)return false;
        for(int i=0;i<s.Pivots.Length;i++)if(((BitOperations.PopCount(seed&s.Rows[i])&1)!=0)!=s.Rhs[i])seed^=1UL<<s.Pivots[i];
        return true;
    }
    public static int SelfTest()
    {
        int tests=0;
        for(int count=1;count<=6;count++)for(int first=3;first<=64;first++){
            var rng=new Xoroshiro128Plus((ulong)first);
            for(int i=0;i<64;i++){
                if(!TrySample(first,rng.Next(),out ulong seed,count))continue;
                var r=new Xoroshiro128Plus(seed);
                for(int j=0;j<first;j++)r.Next();
                for(int j=0;j<count;j++)if(r.NextInt(32)!=31)throw new InvalidOperationException("Reverse6V constraint mismatch");
                tests++;
            }
        }
        return tests;
    }
}
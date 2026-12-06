using System.Numerics;
using PKHeX.Core;

// Raw xoroshiro draws: six-IV constraints and size 128+127.
// NextInt rejection can shift actual draw positions; native generator is final authority.
internal static class MaxSizeConstraint
{
    sealed record Rows(ulong[] A,bool[] B,int[] P,bool Consistent);
    static readonly Dictionary<(int First,int Count,int Size,int Carry),Rows> Cache=new();
    static (ulong a,ulong b) State(ulong seed,int index){
        var r=new Xoroshiro128Plus(seed);for(int i=0;i<index;i++)r.Next();return r.GetState();
    }
    static Rows Build(int first,int count,int size,int carry){
        var constraints=new List<(int Index,int Word,int Bit,bool Value)>();
        void Add(int index,int word,int bit,bool value)=>constraints.Add((index,word,bit,value));
        for(int j=0;j<count;j++)for(int k=0;k<5;k++)Add(first+j,2,k,true);
        // (a+b)&255 == 128. Branch by first carry from the low seven bits.
        for(int k=0;k<7;k++){
            if(k<carry){Add(size,0,k,false);Add(size,1,k,false);}
            else if(k==carry){Add(size,0,k,true);Add(size,1,k,true);}
            else Add(size,2,k,true);
        }
        Add(size,2,7,carry==7);
        // (a+b)&127 == 127 iff low seven bits of a,b are complementary.
        for(int k=0;k<7;k++)Add(size+1,2,k,true);
        bool Bit(ulong seed,(int Index,int Word,int Bit,bool Value) c){
            var (a,b)=State(seed,c.Index);ulong v=c.Word==0?a:c.Word==1?b:a^b;return ((v>>c.Bit)&1)!=0;
        }
        var a=new ulong[constraints.Count];var b=new bool[a.Length];
        for(int i=0;i<a.Length;i++){var c=constraints[i];bool offset=Bit(0,c);b[i]=c.Value!=offset;
            for(int k=0;k<64;k++)if(Bit(1UL<<k,c)!=offset)a[i]|=1UL<<k;}
        var pivots=new List<int>();int rank=0;
        for(int k=0;k<64&&rank<a.Length;k++){
            int row=rank;while(row<a.Length&&(a[row]&(1UL<<k))==0)row++;if(row==a.Length)continue;
            (a[row],a[rank])=(a[rank],a[row]);(b[row],b[rank])=(b[rank],b[row]);
            for(int j=0;j<a.Length;j++)if(j!=rank&&(a[j]&(1UL<<k))!=0){a[j]^=a[rank];b[j]^=b[rank];}
            pivots.Add(k);rank++;
        }
        for(int i=rank;i<a.Length;i++)if(a[i]==0&&b[i])return new(a,b,pivots.ToArray(),false);
        return new(a,b,pivots.ToArray(),true);
    }
    public static bool TrySample(int first,int count,int size,int carry,ulong random,out ulong seed){
        if(count is <1 or >6||size<first+count||carry is <0 or >7)throw new ArgumentOutOfRangeException();
        var key=(first,count,size,carry);if(!Cache.TryGetValue(key,out var rows))Cache[key]=rows=Build(first,count,size,carry);
        seed=random;if(!rows.Consistent)return false;
        for(int i=0;i<rows.P.Length;i++)if(((BitOperations.PopCount(seed&rows.A[i])&1)!=0)!=rows.B[i])seed^=1UL<<rows.P[i];
        return true;
    }
    public static int SelfTest(){
        int checkedCount=0;var r=new Xoroshiro128Plus(0x13579BDFUL);
        for(int count=1;count<=6;count++)for(int first=3;first<=9;first++)for(int offset=2;offset<=5;offset++)for(int carry=0;carry<8;carry++){
            int size=first+count+offset;
            for(int j=0;j<8;j++){
                if(!TrySample(first,count,size,carry,r.Next(),out ulong s))continue;
                for(int k=0;k<count;k++){var(a,b)=State(s,first+k);if(((a+b)&31)!=31)throw new IOException("IV constraint mismatch");}
                var(x,y)=State(s,size);var(u,v)=State(s,size+1);
                if(((x+y)&255)!=128||((u+v)&127)!=127)throw new IOException("Size constraint mismatch");
                checkedCount++;
            }
        }
        if(checkedCount==0)throw new IOException("No solvable systems");
        return checkedCount;
    }
}
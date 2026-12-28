using UnityEngine;

namespace TileTrioL3
{
    [DisallowMultipleComponent]
    public sealed class TrioTilePlayer : MonoBehaviour
    {
        [System.Serializable] public class Art
        {
            public string name;
            public int fps;
            public bool loop;
            public string[] files;
            public float[] boxes;
            public Sprite[] images;
        }
        [System.Serializable] public class Track
        {
            public int index, group, clock, rate;
            public float delay;
            public bool back;  // Give rear decorations extra movement on contact.
            public float[] keys;
            [System.NonSerialized] public SpriteRenderer[] parts;
            [System.NonSerialized] public int used;
        }
        [System.Serializable] public class Library
        {
            public string skin;
            // Optional. Zero keeps the original Trio burst clock and all existing prefabs.
            public int holdBurstVariants;
            public Art[] sprites;
            public Track[] tracks;
        }
        [HideInInspector] public Library data;
        public bool automaticTime = true;
        public bool previewSequence;
        [Header("Layer visibility")]
        public bool frame = true, ornament = true, idleEffect = true, tap = true;
        public bool hold = true, release = true, fragments = true, dust = true;
        [Header("Burst")]
        [Tooltip("Size of the particles thrown by a tap or a hold. 1 = the original art; their paths do not change.")]
        [Range(.5f,3f)] public float fragmentSize = 1.5f;
        public float Speed { get; private set; } = 1;
        const int Count=3;
        struct Burst { public double time; public float scale, mirror, lift; }
        readonly Burst[] jets=new Burst[Count];
        readonly double[] taps=new double[Count];
        readonly bool[] visible=new bool[8];
        static readonly double[] Demo={1.25,2.35,2.57,2.79,3.90,7.35,7.53,8.90,10.35};
        int jetIndex, tapIndex, cue;
        double elapsed, phase, hit=-100, released=-100, since, emission;
        float strength, entry, exit, sx, sy, dy, rearX, rearY, rearOffset;
        bool down, ready;
        void Awake()
        {
            if(data==null || data.sprites==null || data.tracks==null || data.tracks.Length==0)
            {
                Debug.LogError("Use Tools > Tile Trio L3 > Build prefabs.",this);
                enabled=false;
                return;
            }
            for(int i=0;i<Count;i++){ jets[i].time=-100;taps[i]=-100; }
            var root=new GameObject("Visual").transform;
            root.SetParent(transform,false);
            root.localPosition=new Vector3(0,.11f,0);
            int order=0;
            foreach(var b in data.tracks)
            {
                int slots=b.clock==1 && data.sprites[b.index].images.Length>1 ? 2 : (b.clock==2 || b.clock==5) ? Count : 1;
                b.parts=new SpriteRenderer[slots];
                for(int k=0;k<slots;k++)
                {
                    var obj=new GameObject(data.sprites[b.index].name);
                    obj.transform.SetParent(root,false);
                    var sr=obj.AddComponent<SpriteRenderer>();
                    sr.enabled=false;
                    sr.sortingOrder=order++;
                    b.parts[k]=sr;
                }
            }
            ready=true;
            Draw();
        }
        static float Smooth(double q)
        {
            float x=Mathf.Clamp01((float)q);
            return x*x*(3-2*x);
        }
        void Emit(float power)
        {
            int n=jetIndex++;
            jets[n%Count]=new Burst {time=elapsed,scale=power*(1-.043f*(n%3)),mirror=n%2==0?1:-1,lift=-4*(n%3)};
        }
        [ContextMenu("Tap")] public void Tap()
        {
            if(!ready)return;
            hit=elapsed;
            taps[tapIndex++%Count]=elapsed;
            if(data.holdBurstVariants==0)Emit(.83f);
        }
        [ContextMenu("Begin hold")] public void BeginHold()
        {
            if(!ready||down)return;
            down=true;
            since=elapsed;
            entry=strength;
            Emit(1);
            emission=elapsed+.5;
        }
        [ContextMenu("End hold")] public void EndHold()
        {
            if(!ready||!down)return;
            down=false;
            released=elapsed;
            exit=strength;
        }
        void Update(){ if(automaticTime)Advance(Time.deltaTime); }
        // Use a positive song-time delta, with automaticTime disabled.
        public void Advance(float seconds)
        {
            if(!ready || !(seconds>0) || float.IsInfinity(seconds))return;
            double rest=seconds;
            while(rest>1e-8)
            {
                double step=System.Math.Min(1.0/120,rest);
                rest-=step;
                elapsed+=step;
                int k=cue%Demo.Length;
                if(previewSequence && elapsed+1e-7 >= 12.0*(cue/Demo.Length)+Demo[k])
                {
                    if(k==4||k==7)BeginHold();
                    else if(k==5||k==8)EndHold();
                    else Tap();
                    cue++;
                }
                if(down && elapsed+1e-7>=emission){Emit(1);emission+=.5;}
                strength=down?Mathf.Lerp(entry,1,Smooth((elapsed-since)/.3)):exit*(1-Smooth((elapsed-released)/.42));
                Speed=1+4*strength;
                for(int i=0;i<Count;i++)
                {
                    double a=elapsed-taps[i];
                    if(a<.5)Speed=Mathf.Max(Speed,1+1.5f*Smooth(a/.05)*(1-Smooth((a-.115)/.285)));
                }
                phase+=step*Speed;
            }
            Draw();
        }
        void Draw()
        {
            double a=elapsed-hit,u=elapsed-since,z=elapsed-released;
            float q=Mathf.Max(0,(float)a-.044f);
            float tick=strength*(.5f+.5f*Mathf.Cos(4*Mathf.PI*(float)(u%1)));
            float push=Smooth(a/.044)*Mathf.Exp(-13*q)*Mathf.Cos(q*28.3f)+.38f*strength+.05f*tick;
            sx=1+.049f*push;
            sy=1-.132f*push;
            dy=12*push;
            float impact=(1-Mathf.Pow(1-Mathf.Clamp01((float)a/.039f),3))*(1-Smooth((a-.044)/.21));
            rearX=sx*(1+.044f*impact);
            rearY=sy*(1+.12f*impact);
            rearOffset=dy-sy*(4.8f*impact+2.4f*tick);
            visible[0]=frame;visible[1]=ornament;visible[2]=idleEffect;visible[3]=tap;
            visible[4]=hold;visible[5]=release;visible[6]=fragments;visible[7]=dust;
            foreach(var b in data.tracks)
            {
                int previous=b.used;
                b.used=0;
                if(visible[b.group])switch(b.clock)
                {
                    case 0: Pose(b,elapsed);break;
                    case 1: Pose(b,phase);break;
                    case 2:
                        for(int j=0;j<Count;j++){
                            double age=elapsed-taps[(tapIndex+j)%Count];
                            if(age<.5)Pose(b,age);
                        }
                        break;
                    case 3: Pose(b,u,Smooth(strength*1.4));break;
                    case 4: if(z<.25)Pose(b,z,exit);break;
                    case 5:
                        // A sustained effect plays two overlapping 1 s paths plus one release path.
                        int variants=data.holdBurstVariants;
                        int limit=variants>0 ? 2 : Count;
                        for(int j=limit;j>0;j--)
                        {
                            int serial=jetIndex-j;
                            if(serial<0)continue;
                            Burst burst=jets[serial%Count];
                            double age=elapsed-burst.time;
                            if(variants>0)
                            {
                                if(age<1)Pose(b,age,1,1,burst.mirror,0,serial%variants);
                            }
                            else if(age<.8)Pose(b,age,1,burst.scale,burst.mirror,burst.lift);
                        }
                        if(variants>0 && z<1)Pose(b,z,1,1,1,0,variants);
                        break;
                    case 6: Pose(b,phase,Smooth(strength*2.4));break;
                    case 7: Pose(b,elapsed,Mathf.Min(1,.83f*Smooth(a/.04)*(1-Smooth((a-.05)/.19))+.32f*strength+.21f*tick));break;
                }
                for(int j=b.used;j<previous;j++)b.parts[j].enabled=false;
            }
        }
        void Pose(Track b,double time,float alpha=1,float weight=1,float mirror=1,float lift=0,int block=0)
        {
            if(alpha<=.002f)return;
            Art art=data.sprites[b.index];
            int c=b.clock;
            float[] v=b.keys;
            int count=c==5 && data.holdBurstVariants>0 ? b.rate : v.Length/6-1;
            double f=count==0?0:(c==2||c==5?System.Math.Min(count,time*b.rate):time*b.rate%count);
            int k=(int)f*6, next=System.Math.Min(k+6,6*count);
            float mix=(float)(f-k/6);
            int offset=block*(count+1)*6;
            k+=offset;
            next+=offset;
            alpha*=Mathf.Lerp(v[k+5],v[next+5],mix);
            if(alpha<=.002f)return;
            float x=Mathf.Lerp(v[k],v[next],mix)*weight*mirror;
            float y=Mathf.Lerp(v[k+1],v[next+1],mix)*weight+lift;
            float w=Mathf.Lerp(v[k+2],v[next+2],mix)*weight*mirror;
            float h=Mathf.Lerp(v[k+3],v[next+3],mix)*weight;
            float angle=Mathf.Lerp(v[k+4],v[next+4],mix)*mirror;
            if(c==5){w*=fragmentSize;h*=fragmentSize;}
            if(c==6)
            {
                float m=.46f+.54f*strength;
                x=4+(x-4)*m;y=-16+(y+16)*m+24*(1-strength);w*=m;h*=m;
            }
            if(b.back){x*=rearX;y=y*rearY+rearOffset;w*=rearX;h*=rearY;}
            else if(c!=5 && c!=4 && !(c==2 && art.name=="Shock")){x*=sx;y=y*sy+dy;w*=sx;h*=sy;}
            int length=art.images.Length;
            double cursor=(time+b.delay)*art.fps+1e-7;
            int index=art.loop?(int)(cursor%length):(int)System.Math.Min(length-1,cursor);
            if(length==1)
            {
                float dx=art.boxes[0]*w, dy0=art.boxes[1]*h;
                x+=Mathf.Cos(angle)*dx-Mathf.Sin(angle)*dy0;
                y+=Mathf.Sin(angle)*dx+Mathf.Cos(angle)*dy0;
            }
            Paint(b.parts[b.used++],art.images[index],x,y,w,h,alpha,angle);
            if(c==1 && length>1)Paint(b.parts[b.used++],art.images[(index+1)%length],x,y,w,h,alpha*(float)(cursor%1),angle);
        }
        static void Paint(SpriteRenderer sr,Sprite img,float x,float y,float w,float h,float alpha,float angle)
        {
            if(sr.sprite!=img)sr.sprite=img;
            sr.enabled=alpha>.002f;
            sr.color=new Color(1,1,1,alpha);
            var t=sr.transform;
            t.localPosition=new Vector3(.01f*x,-.01f*y,0);
            t.localScale=new Vector3(w,h,1);
            t.localRotation=Quaternion.Euler(0,0,-angle*Mathf.Rad2Deg);
        }
    }
}

using UnityEngine;
namespace Flux {
[CreateAssetMenu(menuName="Flux/League")]
public class FluxRules : ScriptableObject {
 [System.Serializable] public class Blade {
  public string name; public float attack,radius,mass; public int wings; public Color tint;
  public Blade(string n,float a,float r,float m,int w,Color c){name=n; attack=a;radius=r;mass=m;wings=w;tint=c;}
 }
 [System.Serializable] public class Lock {
  public string name; public float height,center,resistance;
  public Lock(string n,float h,float c,float r){name=n;height=h;center=c;resistance=r;}
 }
 [System.Serializable] public class Tip {
  public string name; public float speed,grip,loss,curve;
  public Tip(string n,float s,float g,float l,float c){name=n;speed=s;grip=g;loss=l;curve=c;}
 }
 public Blade[] blades={new("Raptor",1.35f,.74f,1,3,new(1,.13f,.035f)),new("Bastion",.88f,.72f,1.32f,8,new(.03f,.57f,1)),new("Halo",.82f,.67f,.98f,12,new(.12f,1,.61f)),new("Vector",1.1f,.7f,1.13f,5,new(.72f,.22f,1))};
 public Lock[] locks={new("Lift",.36f,.12f,15),new("Vault",.22f,-.1f,22),new("Axis",.29f,0,18)};
 public Tip[] tips={new("Drift",12,.21f,4.4f,.75f),new("Anchor",8,.55f,3.2f,0),new("Needle",9,.13f,2.65f,-.32f)};
 public float slope=1.35f,dash=13,cooldown=1f,railSpeed=16;
 [Range(5,6.1f)] public float railEntry=5.58f;
 [Range(6,6.6f)] public float railRadius=6.25f;
 [Range(26,40)] public float railDash=34;
 [Range(1,2)] public float railImpact=1.45f;
 [Range(0,10)] public float aimAssist=6;
 [Range(5,22)] public float wobbleDrain=13;
 [Range(.1f,1)] public float spinDrain=.48f;
 [Range(.05f,1)] public float hitDrain=.21f;
 [Range(.01f,.2f)] public float lockWear=.035f;
 [Range(.1f,1)] public float peakImpact=.31f;
 [Header("Signature")]
 [Range(0,1)] public float initialCharge=.52f;
 [Min(1)] public float chargeSeconds=10;
 [Min(.05f)] public float parryWindow=.24f;
 [Range(5,55)] public float parryCone=30;
 [Range(.1f,.5f)] public float perfectSlowSeconds=.29f;
 [Range(.02f,.24f)] public float perfectWindow=.09f;
 [Min(.3f)] public float parryWarning=.72f;
 [Min(1)] public float vortexRadius=8;
 [Header("Arenas")]
 [Range(5,20)] public float bumperKick=14;
 [Range(2,20)] public float currentForce=10;
 [Range(2,5)] public float flowSplit=3.45f;
 [Min(2)] public float flowPeriod=5,wavePeriod=4;
 [Range(5,23)] public float waveKick=16;
 public int target=5;
 [Min(1)] public int xpPerRank=100;
 public int roundXP=18,winXP=12,matchXP=24;
 public int[] bladeLevels={1,1,1,1,2,3,4,5,6,7,8,9};
 public int[] lockLevels={1,1,1,2,4,5,7,9};
 public int[] bitLevels={1,1,1,3,4,6,8,9};
 [Range(.2f,1)] public float openingImpact=.51f;
 [Range(0,3)] public float openingSeconds=1.25f;
 [Range(.1f,1)] public float impulseScale=.24f;
 [Range(0,1)] public float blur=.7f;
}
[System.Serializable] public struct Kit {
 public int b,r,t;
 public PaintJob bladePaint,lockPaint,bitPaint;
 public int Id(int part)=>part==0?b:part==1?r:t;
 public void Select(int part,int index){if(part==0)b=index;else if(part==1)r=index;else t=index;}
 public PaintJob Style(int part)=>part==0?bladePaint:part==1?lockPaint:bitPaint;
 public void Paint(int part,PaintJob job){if(part==0)bladePaint=job;else if(part==1)lockPaint=job;else bitPaint=job;}
 public bool Valid=>b>=0&&b<12&&r>=0&&r<8&&t>=0&&t<8&&bladePaint.Valid&&lockPaint.Valid&&bitPaint.Valid;
}
[System.Serializable] public struct Command {
 public Kit kit; public float aim,tilt,power,x,z,dashX,dashZ; public bool ready,dash,rim,special;
 public Vector3 Move=>Vector3.ClampMagnitude(new Vector3(x,0,z),1);
}
}

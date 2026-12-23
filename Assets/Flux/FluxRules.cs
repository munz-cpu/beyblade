using UnityEngine;
namespace Flux {
[CreateAssetMenu(menuName="Flux/League")]
public class FluxRules : ScriptableObject {
 [System.Serializable] public class Blade {
  public PartType type;
  public string Trait=>type switch {
   PartType.Attack=>"고속 충돌 시 상대 밀어내기 강화",
   PartType.Defense=>"피격 시 추가 반동 감소",
   PartType.Stamina=>"충돌할 때 잃는 회전력 감소",
   _=>"충돌 후 기울어짐 감소"};
  public string name; public float attack,radius,mass; public int wings; public Color tint;
  public Blade(string n,float a,float r,float m,int w,Color c,PartType role=PartType.Balance){type=role;name=n; attack=a;radius=r;mass=m;wings=w;tint=c;}
 }
 [System.Serializable] public class Lock {
  public PartType type;
  public string Trait=>type switch {
   PartType.Attack=>"강한 충돌로 상대의 잠금 장치에 추가 충격",
   PartType.Defense=>"잠금 장치의 누적 손상 감소",
   PartType.Stamina=>"안정적인 자세에서 회전 소모 감소",
   _=>"충돌 후 자세를 빠르게 회복"};
  public string name; public float height,center,resistance;
  public Lock(string n,float h,float c,float r,PartType role=PartType.Balance){type=role;name=n;height=h;center=c;resistance=r;}
 }
 public enum PartType { Balance, Attack, Defense, Stamina }
 [System.Serializable] public class Tip {
  public PartType driver;
  public string TypeName=>TypeLabel(driver);
  public static string TypeLabel(PartType type)=>type switch {
   PartType.Attack=>"공격형",PartType.Defense=>"방어형",
   PartType.Stamina=>"스태미나형",_=>"밸런스형"};
  public string Trait=>driver switch {
   PartType.Attack=>"가속·돌진 강화 / 조작 시 회전 소모 증가",
   PartType.Defense=>"손을 떼면 중앙 복귀 / 충돌 후 빠른 제동",
   PartType.Stamina=>"관성 주행 시 회전 절약 / 느린 가속",
   _=>"방향 전환 시 옆 미끄러짐 감소"};
  public string name; public float speed,grip,loss,curve;
  public Tip(string n,float s,float g,float l,float c,PartType type=PartType.Balance){driver=type;name=n;speed=s;grip=g;loss=l;curve=c;}
 }
 public Blade[] blades={new("Raptor",1.35f,.74f,1,3,new(1,.13f,.035f),PartType.Attack),new("Bastion",.88f,.72f,1.32f,8,new(.03f,.57f,1),PartType.Defense),new("Halo",.82f,.67f,.98f,12,new(.12f,1,.61f),PartType.Stamina),new("Vector",1.1f,.7f,1.13f,5,new(.72f,.22f,1))};
 public Lock[] locks={new("Lift",.36f,.12f,15,PartType.Attack),new("Vault",.22f,-.1f,22,PartType.Defense),new("Axis",.29f,0,18)};
 public Tip[] tips={new("Drift",12,.21f,4.4f,.75f),new("Anchor",8,.55f,3.2f,0,PartType.Defense),new("Needle",9,.13f,2.65f,-.32f,PartType.Stamina)};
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
 [Range(16,34)] public float bankSpeed=26;
 [Range(.1f,.8f)] public float strikeWindup=.35f;
 [Min(.05f)] public float parryWindow=.24f;
 [Range(5,55)] public float parryCone=30;
 [Range(.1f,.5f)] public float perfectSlowSeconds=.29f;
 [Range(0,.55f)] public float perfectEdgeShade=.29f;
 [Range(.02f,.24f)] public float perfectWindow=.09f;
 [Min(.3f)] public float parryWarning=.72f;
 [Range(0,30)] public float perfectSpinGain=12;
 [Range(0,30)] public float partialSpinGain=5;
 [Range(0,1)] public float spinEqualization=.36f;

 [Header("Arenas")]
 [Range(5,20)] public float bumperKick=14;
 [Range(2,20)] public float currentForce=10;
 [Range(2,5)] public float flowSplit=3.45f;
 [Min(2)] public float flowPeriod=5,wavePeriod=4;
 [Range(5,23)] public float waveKick=16;
 public int target=5;
 [Header("Gear mastery")]
 [Min(1)] public int masterySecond=4;
 [Min(2)] public int masteryThird=12;
 [Min(1)] public float masteryImpact=10;
 public MasterMove[] masteryMoves=GearBook.Create();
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
 public int b,r,t,tiers;
 public int Tier(int part)=>1+Mathf.Min(2,(tiers>>(part*2))&3);
 public PaintJob bladePaint,lockPaint,bitPaint;
 public int Id(int part)=>part==0?b:part==1?r:t;
 public void Select(int part,int index){if(part==0)b=index;else if(part==1)r=index;else t=index;}
 public PaintJob Style(int part)=>part==0?bladePaint:part==1?lockPaint:bitPaint;
 public void Paint(int part,PaintJob job){if(part==0)bladePaint=job;else if(part==1)lockPaint=job;else bitPaint=job;}
 public bool Valid=>tiers>=0&&tiers<=42&&(tiers&3)!=3&&(tiers&12)!=12&&b>=0&&b<12&&r>=0&&r<8&&t>=0&&t<8&&bladePaint.Valid&&lockPaint.Valid&&bitPaint.Valid;
}
[System.Serializable] public struct Command {
 public Kit kit; public float aim,tilt,power,x,z,dashX,dashZ; public bool ready,dash,rim,special,mouseShot,reverseSpin;
 public Vector3 Move=>Vector3.ClampMagnitude(new Vector3(x,0,z),1);
}
}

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
 public float slope=1.35f,dash=8,cooldown=2.4f,railSpeed=16;
 public int target=5,port=27851;
 [Range(.2f,1)] public float openingImpact=.51f;
 [Range(0,3)] public float openingSeconds=1.25f;
 [Range(.1f,1)] public float impulseScale=.24f;
 [Range(0,1)] public float blur=.7f;
}
[System.Serializable] public struct Kit {
 public int b,r,t;
 public bool Valid=>b>=0&&b<4&&r>=0&&r<3&&t>=0&&t<3;
}
[System.Serializable] public struct Command {
 public Kit kit; public float aim,tilt,power,x,z; public bool ready,dash;
 public Vector3 Move=>Vector3.ClampMagnitude(new Vector3(x,0,z),1);
}
}

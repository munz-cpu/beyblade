using UnityEngine;
namespace Flux {
public enum ParryGrade { None, Partial, Perfect }
public partial class Rotor {
 public ParryGrade lastParry;
 public Vector3 remoteVelocity;
 bool consumed;
 ParryGrade Timing=>guard<=0?ParryGrade.None:
  rules.parryWindow-guard+Time.fixedDeltaTime<=rules.perfectWindow+.0001f?ParryGrade.Perfect:ParryGrade.Partial;

 // Only the defender earns spin, once per guard even on simultaneous contacts.
 static float CounterSpin(ParryGrade grade,int sign,int otherSign,bool used,float perfect,float partial){
  if(used||sign==otherSign)return 0;
  return grade==ParryGrade.Perfect?perfect:grade==ParryGrade.Partial?partial:0;
 }

 // Keep guard intact until both contact callbacks have read the same result.
 bool Redirect(Rotor foe,Vector3 normal,float speed){
  var mine=Timing;
  var theirs=foe.Timing;
  if(mine==ParryGrade.None&&theirs==ParryGrade.None)return false;
  if(theirs!=ParryGrade.None){art=0;bankNormal=Vector3.zero;}
  normal.y=0;normal.Normalize();
  float strength=Mathf.Clamp(speed,6,34);
  if(mine!=ParryGrade.None){
   consumed=true;
   body.linearVelocity=normal*(mine==ParryGrade.Perfect?1.5f+strength*.055f:5+strength*.31f);
  }else if(theirs==ParryGrade.Perfect){
   body.linearVelocity=normal*(13+strength*.28f);
  }else{
   Vector3 side=Vector3.Cross(Vector3.up,normal);
   if(Vector3.Dot(side,P)>0)side=-side;
   body.linearVelocity=normal*2+side*(8+strength*.3f);
  }
  return true;
 }
 // Solve time to first contact of two moving collider circles on the arena plane.
 public float Incoming(Rotor foe,bool remote){
  Vector3 delta=foe.P-P;
  Vector3 attack=remote?foe.remoteVelocity:foe.V;
  Vector3 v=attack-(remote?remoteVelocity:V);
  float gap=delta.sqrMagnitude-Mathf.Pow(blade.radius+foe.blade.radius,2);
  float closing=-Vector3.Dot(delta,v);
  if(gap<=0||closing<=0||Vector3.Dot(-delta.normalized,attack)<2)return -1;
  float disc=closing*closing-v.sqrMagnitude*gap;
  return disc<0?-1:gap/(closing+Mathf.Sqrt(disc));
 }
}
public partial class League {
 void DrawParry(float scale){
  if(!b||Event.current.type!=EventType.Repaint)return;
  var me=Mine;
  var foe=free?Nearest(me):Guest?a:b;
  if(!foe)return;
  float eta=me.Incoming(foe,Guest);
  if(eta<0||eta>rules.parryWarning)return;
  var p=cam.WorldToScreenPoint(foe.model.position+Vector3.up*.48f);
  if(p.z<=0)return;
  var center=new Vector3(640+(p.x-Screen.width*.5f)/scale,360+(Screen.height*.5f-p.y)/scale,0);
  float radius=Screen.height*foe.blade.radius/(2*scale*p.z*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f))+9;
  bool available=me.cd<=0&&!me.Casting&&me.spin>12;
  // Estimate contact after a head-on dash, including retained forward speed.
  var delta=foe.P-me.P;
  var dir=delta.normalized;
  float dash=me.RailReady?rules.railDash:rules.dash+Mathf.Max(0,Vector3.Dot(Guest?me.remoteVelocity:me.V,dir));
  float closing=dash-Vector3.Dot(Guest?foe.remoteVelocity:foe.V,dir);
  float hitIn=(delta.magnitude-me.blade.radius-foe.blade.radius)/Mathf.Max(.01f,closing);
  Color color=!available?Color.gray:hitIn<=rules.perfectWindow?cyan:hitIn<=rules.parryWindow?gold:new Color(1,.32f,.28f);
  var saved=GUI.matrix;
  var origin=saved*Matrix4x4.Translate(center);
  float outer=radius+62*eta/rules.parryWarning;
  for(int i=0;i<64;i++){
   GUI.matrix=origin*Matrix4x4.Rotate(Quaternion.Euler(0,0,i*360f/64));
   if(i%4!=0)Box(radius,-radius*.055f,2,radius*.11f,Color.white);
   Box(outer-1,-outer*.055f,6,outer*.11f,panel);
   Box(outer,-outer*.055f,4,outer*.11f,color);
  }
  GUI.matrix=saved;
  if(available){
   Box(center.x-39,center.y+outer+7,78,25,panel);
   Text(center.x-39,center.y+outer+4,78,"우클릭",16,color,true);
  }
 }
}
}

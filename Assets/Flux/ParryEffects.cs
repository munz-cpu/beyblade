using UnityEngine;
namespace Flux {
public partial class League {

 ParryGrade parryHit;
 float perfectAt=-10;
 Vector3 perfectPoint;
 float PerfectAge=>Time.unscaledTime-perfectAt;

 void ParryImpact(Vector3 pos,ParryGrade grade){
  Vector3 center=pos+Vector3.up*(Track.Height(pos)+.62f);
  if(grade==ParryGrade.Partial){
   Flash(center,gold,20,7);
   Play(Sfx.Deflect,.48f);
   return;
  }
  perfectAt=Time.unscaledTime;
  perfectPoint=center;
  slow=rules.perfectSlowSeconds;
  shake=.12f;
  source.pitch=1;
  Play(Sfx.Perfect,.87f);
  Flash(center,Color.white,48,23);
  Flash(center,cyan,62,13);
  Flash(center,new Color(.38f,.42f,1),36,8);
 }
 void PerfectWaves(){
  float t=PerfectAge;
  if(t<0||t>.6f)return;
  Ring(perfectPoint,Color.white,t,.22f,3.1f);
  Ring(perfectPoint,cyan,t-.045f,.44f,4.4f);
  Ring(perfectPoint,new Color(.53f,.42f,1),t-.11f,.48f,2.7f);
 }
 Texture2D parryFalloff;
 void PerfectShade(){
  if(stage!=Stage.Fight||Event.current.type!=EventType.Repaint||rules.perfectEdgeShade<=0)return;
  float u=PerfectAge/rules.perfectSlowSeconds;
  if(u<0||u>=1)return;
  var p=cam.WorldToViewportPoint(perfectPoint);
  if(p.z<=0)return;
  if(!parryFalloff)parryFalloff=Resources.Load<Texture2D>("ParryFalloff");
  if(!parryFalloff)return;
  // The center stays transparent at the impact. Sample half the mask to cover every aspect ratio.
  var uv=new Rect(.5f*(1-Mathf.Clamp01(p.x)),.5f*(1-Mathf.Clamp01(p.y)),.5f,.5f);
  float fade=Mathf.SmoothStep(0,1,u/.19f)*Mathf.SmoothStep(0,1,(1-u)/.58f);
  var tint=GUI.color;
  GUI.color=new Color(.012f,.026f,.07f,rules.perfectEdgeShade*fade);
  GUI.DrawTextureWithTexCoords(new Rect(0,0,Screen.width,Screen.height),parryFalloff,uv);
  GUI.color=tint;
 }
 void PerfectBurst(float scale){
  float t=PerfectAge;
  if(t<0||t>.37f||Event.current.type!=EventType.Repaint)return;
  var p=cam.WorldToScreenPoint(perfectPoint);
  if(p.z<=0)return;
  float k=1-t/.37f;
  var saved=GUI.matrix;
  var origin=saved*Matrix4x4.Translate(new Vector3(640+(p.x-Screen.width*.5f)/scale,360+(Screen.height*.5f-p.y)/scale));
  Box(0,0,1280,720,new Color(.55f,1,1,.23f*Mathf.Clamp01(1-t/.095f)));
  for(int j=0;j<24;j++){
   GUI.matrix=origin*Matrix4x4.Rotate(Quaternion.Euler(0,0,j*15+17));
   float length=(j%6==0?260:j%3==0?130:65)*k;
   float start=(1-k)*(j%6==0?55:178);
   Box(start,-4*k,length,8*k,new Color(.04f,.94f,1,.76f*k));
   Box(start,-1.6f*k,length*.88f,3.2f*k,new Color(1,1,1,k));
  }
  GUI.matrix=saved;
 }
}
}

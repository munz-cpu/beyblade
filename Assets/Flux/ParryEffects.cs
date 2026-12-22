using UnityEngine;
namespace Flux {
public partial class League {
 AudioClip perfectChime;
 ParryGrade parryHit;
 float perfectAt=-10;
 Vector3 perfectPoint;
 float PerfectAge=>Time.unscaledTime-perfectAt;

 void ParryImpact(Vector3 pos,ParryGrade grade){
  Vector3 center=pos+Vector3.up*(Track.Height(pos)+.62f);
  if(grade==ParryGrade.Partial){
   Flash(center,gold,20,7);
   source.pitch=1.24f;source.PlayOneShot(strike,volume*.47f);
   return;
  }
  perfectAt=Time.unscaledTime;
  perfectPoint=center;
  slow=rules.perfectSlowSeconds;
  shake=.12f;
  source.pitch=1;
  source.PlayOneShot(perfectChime,volume);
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

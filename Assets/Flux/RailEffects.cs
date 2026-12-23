using UnityEngine;
namespace Flux {
public partial class League {
 [SerializeField] Mesh shockwave;
 MaterialPropertyBlock pulseBlock;
 MaterialPropertyBlock pulseTint=>pulseBlock??=new MaterialPropertyBlock();
 Vector3 hitFocus;
 bool railHit,wasBlue,wasGold;
 float impactAt=-10,blueStart=-10,goldStart=-10;
 Vector3 blueOrigin,goldOrigin;
 float SinceHit=>Time.unscaledTime-impactAt;
 void ResetShotFx(){
  lastClack=lastRush=-1;
  perfectAt=-10;parryHit=ParryGrade.None;
  impactAt=blueStart=goldStart=-10;
  wasBlue=wasGold=railHit=false;
  if(sparks)sparks.Clear();
 }
 void Flash(Vector3 point,Color tint,int count,float speed){
  for(int j=0;j<count;j++){
   var radial=Quaternion.Euler(0,360f*j/count,0)*Vector3.forward;
   sparks.Emit(new ParticleSystem.EmitParams{
    position=point+radial*.25f,
    velocity=radial*Random.Range(speed*.55f,speed)+Vector3.up*Random.Range(.7f,5),
    startSize=Random.Range(.038f,.102f),startColor=j%3==0?Color.white:tint,
    startLifetime=Random.Range(.12f,.32f)
   },1);
  }
 }
 void Ring(Vector3 point,Color tint,float age,float life,float size){
  if(!shockwave||age<0||age>=life)return;
  float t=age/life;
  tint.a=1-t;
  pulseTint.SetColor("_Tint",tint);
  var matrix=Matrix4x4.TRS(point,Quaternion.Euler(0,92*t,0),Vector3.one*(.22f+size*t*(2-t)));
  Graphics.DrawMesh(shockwave,matrix,sparkFinish,0,cam,0,pulseTint,UnityEngine.Rendering.ShadowCastingMode.Off,false);
 }
 void BoostFx(Rotor rotor,Color tint,ref bool was,ref float stamp,ref Vector3 start){
  var point=rotor.model.position+Vector3.up*.48f;
  if(rotor.Boosted&&stage==Stage.Fight){
   if(!was){
    Remember(point,Sfx.Rail,tint,.73f);
    stamp=Time.unscaledTime;start=point;Flash(point,tint,32,9);
    Play(Sfx.Rail,.58f);
   }
   for(int k=0;k<3;k++){
    float phase=Time.time*40+2.0944f*k;
    var direction=new Vector3(Mathf.Cos(phase),.2f,Mathf.Sin(phase));
    sparks.Emit(new ParticleSystem.EmitParams{
     position=point+direction*.52f,velocity=direction*2.3f+Vector3.up*1.7f,
     startColor=k==0?Color.white:tint,startLifetime=.14f,startSize=.078f},1);
   }
   Ring(point,tint,Time.unscaledTime-stamp,.47f,.78f);
  }
  was=rotor.Boosted;
  Ring(start,tint,Time.unscaledTime-stamp,.26f,1.8f);
 }
 void BattleCamera(){
  // Blend coincident rail and lock impacts into a single camera move.
  PerfectWaves();
  float t=SinceHit;
  float pulse=Mathf.SmoothStep(0,1,t/.13f)*(1-Mathf.SmoothStep(0,1,(t-.27f)/.46f));
  float Weight(Cue cue){
   if(!cue.cracked||stage!=Stage.Fight)return 0;
   float age=Time.unscaledTime-cue.crackedAt;
   return Mathf.SmoothStep(0,1,age/.21f)*(1-Mathf.SmoothStep(0,1,(age-.51f)/.59f));
  }
  float wa=free?0:Weight(first),wb=!free&&b?Weight(second):0;
  float broken=Mathf.Max(wa,wb);
  Vector3 focus=Vector3.Lerp(Vector3.up*.8f,hitFocus,.89f*pulse);
  if(broken>0){
   Vector3 target=(a.model.position*wa+(b?b.model.position*wb:Vector3.zero))/(wa+wb);
   focus=Vector3.Lerp(focus,target+Vector3.up*.52f,broken*.74f);
  }
  float zoom=22*Track.Scale*(1-Mathf.Max(.43f*pulse,.31f*broken));
  var dest=focus+new Vector3(0,.86f,-.55f)*zoom;
  cam.transform.position=dest+Random.insideUnitSphere*shake*motion;
  cam.transform.LookAt(focus);
  Ring(hitFocus,Color.white,t,.22f,2.65f);
  Ring(hitFocus,gold,t-.048f,.36f,3.4f);
  Ring(hitFocus,cyan,t-.106f,.39f,2.22f);
 }
}
}

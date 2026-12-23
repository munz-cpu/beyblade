using UnityEngine;
namespace Flux {
public partial class League {
 // Sample only rendered poses. Playback never reruns physics, inputs, scoring or network events.
 struct PoseSample {
  public Vector3 p,velocity;
  public Quaternion q;
  public float spin;
  public int locks;
  public bool boost,strike;
  public PoseSample(Rotor r){
   velocity=r.body.isKinematic?r.finishVelocity:r.V;
   p=r.model.position;q=r.model.rotation;spin=r.spin;locks=r.Locks;boost=r.Boosted;strike=r.Striking;
  }
  public static PoseSample Blend(PoseSample x,PoseSample y,float t){
   x.p=Vector3.Lerp(x.p,y.p,t);x.q=Quaternion.Slerp(x.q,y.q,t);
   x.spin=Mathf.Lerp(x.spin,y.spin,t);
   return t>=1?y:x;
  }
 }
 struct Sample {public float time,field;public PoseSample blue,orange;}
 const int Capacity=144;
 readonly Sample[] tape=new Sample[Capacity];
 int replayCount,head;
 float reelStart,clipLength;
 bool showReplay,secondBlast;
 Sample current;
 Sample Back(int n)=>tape[(head-1-n+Capacity)%Capacity];
 // Presentation events use the same unscaled clock as the pose tape.
 struct ReplayCue {
  public float time,power;
  public Vector3 point;
  public Sfx sound;
  public Color color;
  public bool left;
 }
 readonly ReplayCue[] highlights=new ReplayCue[96];
 int fxHead,fxCount;
 bool reviewing;
 float playedUntil;
 Cue replayBlue,replayGold;
 void Remember(Vector3 p,Sfx sound,Color tint,float power,bool blue=false){
  if(stage!=Stage.Fight&&!(showReplay&&Time.unscaledTime-reelStart<.1f))return;
  highlights[fxHead]=new ReplayCue{time=stage==Stage.Fight?Time.unscaledTime-pausedSeconds:Back(0).time,
   point=p,sound=sound,color=tint,power=power,left=blue};
  fxHead=(fxHead+1)%highlights.Length;
  fxCount=Mathf.Min(fxCount+1,highlights.Length);
 }
 void ClearReelFx(){
  reviewing=false;
  replayBlue=replayGold=default;
  if(sparks){var main=sparks.main;main.simulationSpeed=1;sparks.Clear();}
  void StopTrail(Rotor r){
   if(!r)return;
   r.trail.Clear();r.trail.time=0;r.trail.emitting=true;
  }
  StopTrail(a);StopTrail(b);
 }
 void ReelTrail(Rotor r,PoseSample pose,float after){
  if(!r)return;
  var trail=r.trail;
  if(after>=0)return;
  bool fast=pose.boost||pose.strike;
  trail.time=fast?.32f:.12f;
  trail.startWidth=fast?.27f:.095f;
  var center=pose.p+Vector3.up*.55f;
  trail.AddPosition(center);
  if(fast){
   var color=pose.strike?strikeColor:r==a?cyan:gold;
   Ring(center,color,Mathf.Repeat(after,.22f),.22f,.93f);
  }
 }
 void PlayHighlights(float after){
  float clock=Back(0).time+after;
  if(!reviewing){
   reviewing=true;playedUntil=Back(0).time-clipLength-.001f;
   sparks.Clear();var main=sparks.main;main.simulationSpeed=.72f;
   a.trail.emitting=false;a.trail.Clear();
   if(b){b.trail.emitting=false;b.trail.Clear();}
  }
  ReelTrail(a,current.blue,after);ReelTrail(b,current.orange,after);
  for(int i=fxCount;i>0;i--){
   var e=highlights[(fxHead-i+highlights.Length)%highlights.Length];
   float t=clock-e.time;
   if(t<0||t>.64f||e.time<Back(0).time-clipLength)continue;
   bool perfect=e.sound==Sfx.Perfect;
   bool crack=e.sound==Sfx.Crack;
   if(e.time>playedUntil){
    Flash(e.point,e.color,Mathf.RoundToInt(12+e.power*41),4+e.power*10);
    Play(e.sound,.22f+.42f*e.power);
    if(perfect)Flash(e.point,Color.white,36,18);
    if(crack){
     var cue=new Cue{cracked=true,crackedAt=Time.unscaledTime,below=e.left};
     if(e.left)replayBlue=cue;else replayGold=cue;
    }
   }
   Ring(e.point,e.color,t,.17f+.19f*e.power,.62f+1.64f*e.power);
   if(e.power>.72f)Ring(e.point,Color.white,t-.042f,.24f,1.74f);
   if(perfect)Ring(e.point,cyan,t-.08f,.47f,3.1f);
  }
  playedUntil=clock;
  if(after>=0&&!secondBlast){
   secondBlast=true;BreakFlash();
   if(!HasBurst){
    if(a.spin<=Rotor.StopSpin)Flash(current.blue.p+Vector3.up*.15f,cyan,16,3);
    if(b&&b.spin<=Rotor.StopSpin)Flash(current.orange.p+Vector3.up*.15f,gold,16,3);
    Play(Sfx.Light0,.28f);
   }
  }
 }
 void ResetReplay(){
  ClearReelFx();fxHead=fxCount=0;
  replayCount=head=0;showReplay=secondBlast=false;
 }
 void RecordReplay(bool final){
  float now=Time.unscaledTime-pausedSeconds;
  if(!final&&replayCount>0&&now-Back(0).time<.013f)return;
  tape[head]=new Sample{time=now,field=fieldTime,blue=new PoseSample(a),orange=b?new PoseSample(b):default};
  head=(head+1)%Capacity;replayCount=Mathf.Min(Capacity,replayCount+1);
 }
 float exitTime;
 Vector3 exitCamera;
 Quaternion exitRotation;
 void BeginReplay(){
  exitTime=0;exitRotation=cam.transform.rotation;exitCamera=cam.transform.position;
  if(Guest){a.finishVelocity=a.remoteVelocity;if(b)b.finishVelocity=b.remoteVelocity;}
  a.Pose();a.trail.Clear();a.trail.time=0;
  if(b){b.Pose();b.trail.Clear();b.trail.time=0;}
  RecordReplay(true);current=Back(0);
  clipLength=Mathf.Min(1.6f,current.time-Back(replayCount-1).time);
  reelStart=Time.unscaledTime;
  showReplay=true;secondBlast=false;
  BreakFlash();
 }
 void BreakFlash(){
  if(!a.burst&&(!b||!b.burst))return;
  if(a.burst)Flash(Back(0).blue.p+Vector3.up*.5f,cyan,62,11);
  if(b&&b.burst)Flash(Back(0).orange.p+Vector3.up*.5f,gold,62,11);
  Play(Sfx.Burst,.78f);
 }
 void SkipReplay(){
  if(!showReplay)return;
  float elapsed=Time.unscaledTime-reelStart;
  exitTime=elapsed<Lead?elapsed:Mathf.Max(0,(elapsed-Lead)*.72f-clipLength);
  exitCamera=cam.transform.position;exitRotation=cam.transform.rotation;
  showReplay=false;scoreFlash=Time.unscaledTime;
  ClearReelFx();
 }
 bool HasBurst=>a.burst||(b&&b.burst);
 float Lead=>HasBurst?1.05f:.56f;
 float ReelDuration=>Lead+clipLength/.72f+(HasBurst?1.68f:.87f);
 Sample Review(float time){
  for(int i=1;i<replayCount;i++){
   var prev=Back(i);
   if(prev.time>time)continue;
   var next=Back(i-1);
   float f=Mathf.InverseLerp(prev.time,next.time,time);
   return new Sample{field=Mathf.Lerp(prev.field,next.field,f),blue=PoseSample.Blend(prev.blue,next.blue,f),orange=PoseSample.Blend(prev.orange,next.orange,f)};
  }
  return Back(replayCount-1);
 }
 void PlayEnding(){
  float age=Time.unscaledTime-reelStart;
  if(showReplay&&age>=ReelDuration)SkipReplay();
  bool replay=showReplay&&age>=Lead;
  float after=replay?(age-Lead)*.72f-clipLength:showReplay?age:exitTime+Time.unscaledTime-scoreFlash;

  current=after<0?Review(Back(0).time+after):Back(0);
  FieldView(arena,current.field);
  PlaceEnding(a,current.blue,after);
  if(b)PlaceEnding(b,current.orange,after);
  if(replay)PlayHighlights(after);
  var one=a.model.position;var two=b?b.model.position:one;
  Shader.SetGlobalVector("_FluxContact",after>=0&&a.burst?Vector4.zero:new Vector4(one.x,one.z,0,1));
  Shader.SetGlobalVector("_FluxRival",!b||after>=0&&b.burst?Vector4.zero:new Vector4(two.x,two.z,0,1));
  Vector3 focus=Vector3.up*.8f;
  Vector3 offset=new Vector3(0,.86f,-.55f)*22*Track.Scale;
  if(replay){
   var loser=roundWinner==1?two:roundWinner==-1?one:(one+two)*.5f;
   float close=Mathf.SmoothStep(0,1,(after+.42f)/.94f);
   focus=Vector3.Lerp((one+two)*.5f,loser,close)+Vector3.up*.72f;
   float distance=Mathf.Lerp(Mathf.Max(12,9+Vector3.Distance(one,two)*1.42f),11,close);
   offset=new Vector3(.49f,.74f,-.57f).normalized*distance;
  }
  float blend=showReplay?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-scoreFlash)/.64f);
  cam.transform.position=Vector3.Lerp(exitCamera,focus+offset,blend);
  cam.transform.rotation=Quaternion.Slerp(exitRotation,Quaternion.LookRotation(-offset),blend);
 }
 // Integrate a decaying velocity from the immutable finish pose, independent of frame rate.
 static void Coast(Rotor r,PoseSample pose,float time){
  bool stopped=pose.spin<=Rotor.StopSpin;
  float life=stopped?.68f:Mathf.Lerp(2.8f,6,Mathf.Clamp01(pose.spin/135));
  float u=Mathf.Clamp01(time/life);
  float turn=(stopped?Rotor.StopSpin:pose.spin)*life*(1-Mathf.Pow(1-u,3))/3;
  float drag=stopped?6:3.4f;
  var v=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(pose.velocity,Vector3.up),10);
  var p=pose.p+v*((1-Mathf.Exp(-drag*time))/drag);
  p.y=0;
  float limit=Track.Edge(p)-r.blade.radius;
  if(p.magnitude>limit)p=p.normalized*(limit-(p.magnitude-limit)*.28f);
  float fall=Mathf.SmoothStep(0,1,(u-.18f)/.82f);
  float wobble=9*Mathf.Sin(12*u)*Mathf.Sin(Mathf.PI*u);
  var lean=Quaternion.AngleAxis((pose.p.x<0?1:-1)*(64*fall+wobble),Vector3.forward);
  p.y=Track.Height(p)+.55f*fall;
  r.model.SetPositionAndRotation(p,lean*pose.q*Quaternion.AngleAxis(r.SpinSign*turn*Mathf.Rad2Deg,Vector3.up));
 }
 void PlaceEnding(Rotor r,PoseSample pose,float after){
  var root=r.model;
  root.SetPositionAndRotation(pose.p,pose.q);
  if(!r.burst){
   if(after>0)Coast(r,pose,after);
   return;
  }
  if(after>=0&&after<.61f){
   Ring(pose.p+Vector3.up*.4f,Color.white,after,.34f,2.3f);
   Ring(pose.p+Vector3.up*.18f,r==a?cyan:gold,after-.06f,.55f,3.4f);
  }
  for(int i=0;i<3;i++){
   var part=root.GetChild(i);
   float h=i==0?.29f+r.ratchet.height:i==1?.29f:0;
   part.SetLocalPositionAndRotation(Vector3.up*h,Quaternion.identity);
   if(after<=0)continue;
   // Separate along three distinct arcs, then bounce and settle against the bowl.
   float t=Mathf.Clamp01(after);
   float flight=i==0?.78f:i==1?.61f:.49f;
   float u=Mathf.Clamp01(t/flight);
   float bounce=Mathf.Clamp01((t-flight)/.19f);
   Vector3 dir=Quaternion.Euler(0,i*120+24,0)*Vector3.forward;
   Vector3 ground=new Vector3(pose.p.x,0,pose.p.z);
   if(ground.magnitude>4)dir=Quaternion.AngleAxis((i-1)*62,Vector3.up)*(-ground.normalized);
   Vector3 p=ground+dir*((2.85f-i*.32f)*(1-(1-t)*(1-t)));
   p.y=Track.Height(p)+Mathf.Lerp(h,i==0?.2f:.14f,u)+(2.5f-.54f*i)*4*u*(1-u)+.8f*bounce*(1-bounce);
   if(t<flight){
    sparks.Emit(new ParticleSystem.EmitParams{
     position=p,velocity=-dir*1.8f+Vector3.up*.65f,startLifetime=.21f,
     startColor=i==1?Color.white:r==a?cyan:gold,startSize=.11f},2);
   }
   float roll=(i+1)*360*u+(i==2?87:8)*u;
   float align=Mathf.Clamp01(t*10);
   part.SetPositionAndRotation(Vector3.Lerp(part.position,p,align),
    Quaternion.Slerp(part.rotation,Quaternion.Euler(roll,650*t+i*45,0),align));
  }
 }
}
}

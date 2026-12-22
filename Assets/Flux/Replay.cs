using UnityEngine;
namespace Flux {
public partial class League {
 // Sample only rendered poses. Playback never reruns physics, inputs, scoring or network events.
 struct PoseSample {
  public Vector3 p;
  public Quaternion q;
  public float spin;
  public int locks;
  public PoseSample(Rotor r){
   p=r.model.position;q=r.model.rotation;spin=r.spin;locks=r.Locks;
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
 void ResetReplay(){
  replayCount=head=0;showReplay=secondBlast=false;
 }
 void RecordReplay(bool final){
  float now=Time.unscaledTime;
  if(!final&&replayCount>0&&now-Back(0).time<.013f)return;
  tape[head]=new Sample{time=now,field=fieldTime,blue=new PoseSample(a),orange=b?new PoseSample(b):default};
  head=(head+1)%Capacity;replayCount=Mathf.Min(Capacity,replayCount+1);
 }
 void BeginReplay(){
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
  showReplay=false;scoreFlash=Time.unscaledTime;
  sparks.Clear();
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
  float after=replay?(age-Lead)*.72f-clipLength:showReplay?age:2;
  if(replay&&!secondBlast){
   if(after<0)sparks.Clear();
   else{secondBlast=true;BreakFlash();}
  }
  current=after<0?Review(Back(0).time+after):Back(0);
  FieldView(arena,current.field);
  PlaceEnding(a,current.blue,after);
  if(b)PlaceEnding(b,current.orange,after);
  var one=current.blue.p;var two=b?current.orange.p:one;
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
  cam.transform.position=focus+offset;cam.transform.LookAt(focus);
 }
 void PlaceEnding(Rotor r,PoseSample pose,float after){
  var root=r.model;
  root.SetPositionAndRotation(pose.p,pose.q);
  if(!r.burst){
   if(after>0&&r.spin<=Rotor.StopSpin){
    float fall=Mathf.SmoothStep(0,1,after/.44f);
    root.rotation=Quaternion.AngleAxis(65*fall,Vector3.forward)*pose.q;
    root.position+=Vector3.up*(.57f*fall);
   }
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

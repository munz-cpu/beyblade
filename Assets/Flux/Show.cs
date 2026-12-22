using UnityEngine;
namespace Flux {
public partial class League {
 AudioClip strike,beep,surge;
 AudioSource source;
 ParticleSystem sparks;
 float volume=.62f,motion=.7f,angle,swap;
 bool replaced,manualView,dragView;
 float viewZoom=1;
 Quaternion inspection=Quaternion.identity;
 void InspectPart(){
  Event e=Event.current;
  bool inside=new Rect(470,32,790,564).Contains(e.mousePosition);
  if(inside&&e.type==EventType.MouseDown&&e.button==0){
   dragView=true;
   if(!manualView)inspection=Quaternion.Euler(0,angle,0);
   manualView=true;e.Use();
  }
  if(e.rawType==EventType.MouseUp)dragView=false;
  if(dragView&&e.type==EventType.MouseDrag&&e.button==0){
   inspection=Quaternion.AngleAxis(e.delta.y*.55f,cam.transform.right)
    *Quaternion.AngleAxis(-e.delta.x*.55f,cam.transform.up)*inspection;
   e.Use();
  }
  if(inside&&e.type==EventType.ScrollWheel){
   viewZoom=Mathf.Clamp(viewZoom+e.delta.y*.025f,.86f,1.45f);
   e.Use();
  }
  if(Button(1080,38,159,"시점 초기화",false,38)){
   manualView=dragView=false;angle=0;viewZoom=1;
  }
 }
 void PlacePreview(){
  var pivot=Vector3.up*(.29f+rules.locks[user.kit.r].height*.75f);
  var rotation=manualView?inspection:Quaternion.Euler(0,angle,0);
  var center=Vector3.right*(.53f*viewZoom)+Vector3.up*.49f;
  preview.SetLocalPositionAndRotation(center-rotation*pivot,rotation);
 }
 Kit pending;

 void InitFx(){
  viewZoom=1;inspection=Quaternion.identity;manualView=dragView=false;
  pulseTint=new MaterialPropertyBlock();
  volume=PlayerPrefs.GetFloat("flux.sound",volume);
  motion=PlayerPrefs.GetFloat("flux.shake",motion);
  source=GetComponent<AudioSource>();
  strike=Resources.Load<AudioClip>("Strike");
  surge=Resources.Load<AudioClip>("Surge");
  beep=Resources.Load<AudioClip>("Pulse");
  sparks=GetComponent<ParticleSystem>();sparks.Stop();
  var emission=sparks.emission;emission.enabled=false;
  var main=sparks.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=2;
  var renderer=sparks.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Stretch;
  renderer.velocityScale=.055f;renderer.sharedMaterial=sparkFinish;
  var block=new MaterialPropertyBlock();block.SetFloat("_Particles",1);
  renderer.SetPropertyBlock(block);
 }
 void ReleaseFx(){Shader.SetGlobalVector("_FluxContact",Vector4.zero);Shader.SetGlobalVector("_FluxRival",Vector4.zero);if(font)Destroy(font);}
 void Tone(float gain,float pitch){source.pitch=pitch;source.PlayOneShot(beep,gain*volume);}
 void Won(bool win){Tone(.84f,win?1.65f:.61f);}
 void Hit(Vector3 pos,float force,bool boosted){
  lastPoint=pos;lastForce=force;railHit=boosted;eventId++;
  Effects(pos,force,boosted);
 }
 void Effects(Vector3 pos,float force,bool boosted){
  if(boosted&&SinceHit>=.95f){
   slow=.36f;impactAt=Time.unscaledTime;
   hitFocus=pos+Vector3.up*(Track.Height(pos)+.6f);
   Flash(hitFocus,gold,62,17);Flash(hitFocus,cyan,42,11);
  }
  float intensity=Mathf.Clamp01(force/16);
  source.pitch=1.42f-.7f*intensity;source.PlayOneShot(strike,volume*(.19f+.81f*intensity));
  shake=intensity*(boosted?.125f:.025f);
  for(int i=0;i<8+intensity*32;i++){
   sparks.Emit(new ParticleSystem.EmitParams{position=pos+Vector3.up*(.65f+Track.Height(pos)),velocity=(Random.onUnitSphere+Vector3.up)*Random.Range(2,9),startLifetime=Random.Range(.13f,.46f),startColor=new Color(1,.53f,.07f),startSize=.045f},1);
  }
 }
 void Scatter(Rotor r){
  for(int i=0;i<3;i++){
   StartCoroutine(Eject(r,i));
  }
 }
 System.Collections.IEnumerator Eject(Rotor r,int index){
  int token=epoch;
  var part=r.model.GetChild(index);
  var velocity=Quaternion.Euler(0,index*120,0)*Vector3.forward*3+Vector3.up*(6-index);
  var axis=Random.onUnitSphere;
  yield return null;
  while(r.burst && r.gameObject.activeInHierarchy && (epoch==token||epoch==token+1)){
   velocity+=Physics.gravity*Time.deltaTime;
   part.position+=velocity*Time.deltaTime;
   part.Rotate(axis,500*Time.deltaTime);
   if(part.position.y<Track.Height(part.position)+.06f && velocity.y<0){
    part.position=new Vector3(part.position.x,Track.Height(part.position)+.06f,part.position.z);
    if(velocity.y> -1)yield break;
    velocity=Vector3.Scale(velocity,new Vector3(.63f,-.36f,.63f));
   }
   yield return null;
  }
 }
 void LateUpdate(){
  arrow.gameObject.SetActive(stage==Stage.Aim);
  if(preview){
   if(!manualView)angle+=Time.deltaTime*19;
   PlacePreview();
   if(swap>0){
    swap=Mathf.Max(0,swap-Time.deltaTime*1.65f);
    if(swap<.5f&&!replaced){user.kit=pending;ShowKit();replaced=true;PlacePreview();}
    float gap=Mathf.Sin(swap*Mathf.PI)*.31f;
    preview.GetChild(0).localPosition=Vector3.up*(.29f+rules.locks[user.kit.r].height+gap);
    preview.GetChild(2).localPosition=Vector3.down*gap;
   }
   cam.transform.position=Vector3.up*.49f+new Vector3(0,1.7f,-2.36f)*viewZoom;cam.transform.LookAt(Vector3.up*.49f);return;
  }
  if(!a)return;
  Shader.SetGlobalVector("_FluxContact",new Vector4(a.P.x,a.P.z,0,1));
  Shader.SetGlobalVector("_FluxRival",b?new Vector4(b.P.x,b.P.z,0,1):Vector4.zero);
  void Draw(Rotor r){
   r.Pose();if(stage==Stage.Fight)r.Blur(cam);r.trail.time=stage==Stage.Fight?(r.Casting?.32f:r.Boosted?.21f:r.spin*.00057f):0;
   r.trail.startWidth=r.Striking?.92f:r.Boosted?.64f:.13f;
  }
  Draw(a);if(b)Draw(b);
  if(stage==Stage.Fight){
   SignatureFX(a,ref first);
   if(b)SignatureFX(b,ref second);
  }
  BoostFx(a,cyan,ref wasBlue,ref blueStart,ref blueOrigin);
  if(b)BoostFx(b,gold,ref wasGold,ref goldStart,ref goldOrigin);
  arrow.position=(Guest?b:a).transform.position;arrow.rotation=Quaternion.Euler(0,(locked?user.aim:pull.Angle*(Guest?-1:1))+(Guest?180:0),0);
  shake=Mathf.MoveTowards(shake,0,Time.unscaledDeltaTime*.95f);
  BattleCamera();
 }
}
}

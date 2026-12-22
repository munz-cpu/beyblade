using UnityEngine;
namespace Flux {
public partial class League {
 AudioClip strike,beep;
 AudioSource source;
 ParticleSystem sparks;
 float volume=.62f,motion=.7f,angle,swap;
 bool replaced;
 Kit pending;

 void InitFx(){
  volume=PlayerPrefs.GetFloat("flux.sound",volume);
  motion=PlayerPrefs.GetFloat("flux.shake",motion);
  source=GetComponent<AudioSource>();
  strike=Resources.Load<AudioClip>("Strike");
  beep=Resources.Load<AudioClip>("Pulse");
  sparks=GetComponent<ParticleSystem>();sparks.Stop();
  var emission=sparks.emission;emission.enabled=false;
  var main=sparks.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=2;
  var renderer=sparks.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Stretch;
  renderer.velocityScale=.055f;renderer.sharedMaterial=sparkFinish;
 }
 void ReleaseFx(){Shader.SetGlobalVector("_FluxContact",Vector4.zero);Shader.SetGlobalVector("_FluxRival",Vector4.zero);if(font)Destroy(font);}
 void Tone(float gain,float pitch){source.pitch=pitch;source.PlayOneShot(beep,gain*volume);}
 void Won(bool win){Tone(.84f,win?1.65f:.61f);}
 void Hit(Vector3 pos,float force){
  lastPoint=pos;lastForce=force;eventId++;Effects(pos,force);
  if(force>=13)slow=.32f;
 }
 void Effects(Vector3 pos,float force){
  float intensity=Mathf.Clamp01(force/16);
  source.pitch=1.42f-.7f*intensity;source.PlayOneShot(strike,volume*(.19f+.81f*intensity));
  shake=intensity*.24f;
  for(int i=0;i<8+intensity*32;i++){
   sparks.Emit(new ParticleSystem.EmitParams{position=pos+Vector3.up*(.65f+Track.Height(pos)),velocity=(Random.onUnitSphere+Vector3.up)*Random.Range(2,9),startLifetime=Random.Range(.13f,.46f),startSize=.045f},1);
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
   angle+=Time.deltaTime*19;
   preview.localRotation=Quaternion.Euler(0,angle,0);
   preview.localPosition=Vector3.right*.53f;
   if(swap>0){
    swap=Mathf.Max(0,swap-Time.deltaTime*1.65f);
    if(swap<.5f&&!replaced){user.kit=pending;ShowKit();replaced=true;preview.localPosition=Vector3.right*.53f;preview.localRotation=Quaternion.Euler(0,angle,0);}
    float gap=Mathf.Sin(swap*Mathf.PI)*.31f;
    preview.GetChild(0).localPosition=Vector3.up*(.29f+rules.locks[user.kit.r].height+gap);
    preview.GetChild(2).localPosition=Vector3.down*gap;
   }
   cam.transform.position=new Vector3(0,2.19f,-2.36f);cam.transform.LookAt(Vector3.up*.49f);return;
  }
  if(!a)return;
  Shader.SetGlobalVector("_FluxContact",new Vector4(a.P.x,a.P.z,0,1));
  Shader.SetGlobalVector("_FluxRival",b?new Vector4(b.P.x,b.P.z,0,1):Vector4.zero);
  void Draw(Rotor r){
   r.Pose();if(stage==Stage.Fight)r.Blur(cam);r.trail.time=stage==Stage.Fight?r.spin*.00057f:0;
  }
  Draw(a);if(b)Draw(b);
  arrow.position=(Guest?b:a).transform.position;arrow.rotation=Quaternion.Euler(0,user.aim+(Guest?180:0),0);
  shake=Mathf.MoveTowards(shake,0,Time.unscaledDeltaTime*.95f);
  Vector3 center=b?(a.P+b.P)*.5f:a.P;
  float range=b?(a.P-b.P).magnitude:5;
  float zoom=stage==Stage.Fight?Mathf.Clamp(8+range*1.52f,11,23):22;
  Vector3 focus=center*(stage==Stage.Fight?.76f:.25f);
  Vector3 dest=focus+new Vector3(0,.86f,-.55f)*zoom;
  cam.transform.position=Vector3.Lerp(cam.transform.position,dest,1-Mathf.Exp(-Time.unscaledDeltaTime*7))+Random.insideUnitSphere*shake*motion;
  cam.transform.LookAt(focus);
 }
}
}

using UnityEngine;
namespace Flux {
public partial class Rotor:MonoBehaviour {
 public Rigidbody body; public TrailRenderer trail;
 public Transform model;
 public FluxRules.Blade blade;
 public FluxRules.Lock ratchet;
 public FluxRules.Tip bit;
 public float spin,stress,cd,lean,rail,phase;
 public bool burst,primary,riding;
 float orbitSign,coast,boostTime,grace;
 bool spent;
 public bool Boosted=>boostTime>0; public void SetRemoteBoost(bool active)=>boostTime=active?1:0;
 public bool RailReady=>(riding||grace>0)&&cd<=0&&spin>12;
 bool assisted;
 public System.Action<Vector3,float,bool,ParryGrade> impact;
 FluxRules rules;
 float inertia,hitTime=-1,launched;
 Mesh bladeMesh;
 Material blurMaterial;
 public void Blur(Camera cam){
  if(spin<32||burst||rules.blur<=0)return;
  var bladePart=model.GetChild(0);
  for(int i=1;i<=3;i++){
   var rot=bladePart.rotation*Quaternion.Euler(0,-i*spin*.084f*rules.blur,0);
   var matrix=Matrix4x4.TRS(bladePart.position,rot,Vector3.one);
   for(int s=0;s<bladeMesh.subMeshCount;s++)
    Graphics.DrawMesh(bladeMesh,matrix,blurMaterial,0,cam,s,null,UnityEngine.Rendering.ShadowCastingMode.Off,false);
  }
 }
 public Vector3 P=>body.position;
 public Vector3 V=>body.linearVelocity;
 public const float StopSpin=5;
 public int Locks=>burst?0:stress>=ratchet.resistance*.5f?1:2;
 public void DamageLocks(float shock){
  if(burst||shock<=0)return;
  float cell=ratchet.resistance*.5f;
  // Wear accumulates within the current lock. Even a critical hit can break only that lock.
  float boundary=Locks==2?cell:ratchet.resistance;
  float damage=shock*rules.lockWear+Mathf.Max(0,shock*rules.peakImpact-cell*.4f);
  stress=Mathf.Min(boundary,stress+damage);
  burst=stress>=ratchet.resistance;
 }
 public float Stability=>Mathf.Clamp01(1-lean/48);
 public void Setup(FluxRules f,Kit k,Vector3 p,PartsLibrary parts){
  spin=stress=cd=lean=rail=phase=0;
  hitTime=-1;burst=primary=riding=assisted=spent=false;coast=boostTime=grace=0;
  Freeze();
  transform.SetPositionAndRotation(p,Quaternion.identity);
  body.position=p;body.rotation=Quaternion.identity;
  model.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
  trail.Clear();trail.time=0;trail.startWidth=.13f;trail.endWidth=0;
  rules=f; ResetArt(k.skill); blade=f.blades[k.b]; ratchet=f.locks[k.r]; bit=f.tips[k.t];
  GetComponent<SphereCollider>().radius=blade.radius;
  body.useGravity=false;
  body.mass=blade.mass;body.centerOfMass=Vector3.up*ratchet.center;
  inertia=.65f*blade.mass*blade.radius*blade.radius;
  body.inertiaTensor=Vector3.one*inertia;body.inertiaTensorRotation=Quaternion.identity;
  body.constraints=RigidbodyConstraints.FreezePositionY|RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
  body.maxAngularVelocity=200; body.angularDamping=0;

  parts.Fit(model,k,f);
  bladeMesh=model.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
  blurMaterial=parts.motion;
 }
 public void Freeze(){
  body.collisionDetectionMode=CollisionDetectionMode.Discrete;
  body.isKinematic=true;
 }
 public void Launch(Command u,int side){
  launched=Time.time;primary=side==1;body.isKinematic=false;
  // Sphere sweeps ignore spin, avoiding speculative contacts far outside the blade.
  body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
  spin=(90+u.power*48)/Mathf.Sqrt(inertia/.34f);
  lean=u.tilt;phase=side;
  float launchScale=u.mouseShot?Mathf.Lerp(.08f,1.25f,u.power):.39f+u.power*.49f;
  body.linearVelocity=Quaternion.Euler(0,u.aim,0)*Vector3.forward*side*bit.speed*launchScale*Mathf.Cos(u.tilt*Mathf.Deg2Rad);
  body.angularVelocity=Vector3.up*spin;
 }
 public static Vector3 Assist(Vector3 input,Vector3 offset,float maxDegrees){
  if(maxDegrees<=0||offset.sqrMagnitude<.001f)return input;
  float angle=Vector3.Angle(input,offset);
  if(angle>=20)return input;
  float correction=Mathf.Min(maxDegrees,angle*.55f)*Mathf.InverseLerp(20,11,angle);
  return Vector3.RotateTowards(input,offset.normalized,correction*Mathf.Deg2Rad,0);
 }
 public void Step(Command u,float dt,Rotor target=null,float? approach=null){
  if(spent){spent=false;boostTime=0;}
  boostTime-=dt;grace-=dt;
  cd=Mathf.Max(0,cd-dt);
  if(cd<.0001f)cd=0;
  rail-=dt;
  float speed=V.magnitude;
  // Integrate angular work against the effective bearing friction.
  float energy=.5f*inertia*spin*spin;
  float torque=rules.spinDrain*.34f*(bit.loss+.075f*speed+.055f*lean+u.Move.magnitude*2);
  spin=Mathf.Sqrt(Mathf.Max(0,2*(energy-spin*torque*dt)/inertia));
  // At low angular velocity the tilted shell starts dragging on the floor.
  float wobble=Mathf.InverseLerp(42,22,spin);
  spin=Mathf.Max(0,spin-rules.wobbleDrain*wobble*dt);
  body.angularVelocity=Vector3.up*spin;
  float tiltTarget=Mathf.Lerp(2,43,Mathf.InverseLerp(52,5,spin))+speed*(.18f+ratchet.center);
  lean=Mathf.MoveTowards(lean,tiltTarget,dt*(lean>tiltTarget?18:12));
  phase+=dt*(4+lean*.22f);
  Vector3 tangent=Vector3.Cross(Vector3.up,V);
  Vector3 a=Track.Downhill(P,rules.slope)-V*bit.grip+tangent*(bit.curve+Mathf.Sin(phase)*lean*.014f);
  // Apply the same bounded steering and lateral braking to humans and AI.
  Vector3 drive=u.Move;
  a+=drive*bit.speed*1.65f-V*(drive.magnitude*.92f);
  a+=new Vector3(Mathf.Sin(phase),0,Mathf.Cos(phase))*lean*.14f;
  Technique(u,target,dt);
  if(!Casting&&u.dash&&cd<=0&&spin>12){
   var heading=new Vector3(u.dashX,0,u.dashZ);
   if(heading.sqrMagnitude<.01f)heading=u.Move.sqrMagnitude>.01f?u.Move:V;
   heading.Normalize();
   bool boosted=RailReady;
   if(target&&Vector3.Angle(heading,target.P-P)<=rules.parryCone){
    float eta=approach??Incoming(target,false);
    if(eta>=0&&eta<=rules.parryWarning)guard=rules.parryWindow;
   }
   if(target&&u.dashX*u.dashX+u.dashZ*u.dashZ>.01f){
    var offset=target.P-P;
    float lead=Mathf.Min(.12f,offset.magnitude/(boosted?rules.railDash:rules.dash));
    heading=Assist(heading,offset+target.V*lead,rules.aimAssist);
   }
   boostTime=boosted?.46f:0;grace=0;
   body.linearVelocity=heading*(boosted?rules.railDash:rules.dash+Mathf.Max(0,Vector3.Dot(V,heading)));
   riding=assisted=false;rail=boosted?.5f:.15f;
   spin-=3; cd=rules.cooldown;
  }
  if(Casting){body.linearVelocity=Vector3.ClampMagnitude(V,rules.railDash*1.16f);return;}
  if(Boosted)body.AddForce(-V*.22f,ForceMode.Acceleration);
  else if(!FollowRail(u,dt))body.AddForce(a,ForceMode.Acceleration);
  body.linearVelocity=Vector3.ClampMagnitude(V,Boosted?rules.railDash:23);
 }
 // Capture tangential motion on entry. Holding the outer band sustains the orbit.
 bool FollowRail(Command input,float dt){
  float radius=P.magnitude;
  var outward=P.normalized;
  float entry=Track.Entry(P,rules.railEntry);
  float lane=Track.Rail(P,rules.railRadius);
  var tangent=Vector3.Cross(Vector3.up,outward);
  if(riding){
   coast-=dt;
   bool leaving=assisted&&!input.rim;
   if(leaving||radius<entry-.4f||spin<=15||(!input.rim&&coast<=0)){
    if(leaving)grace=.14f;
    riding=assisted=false;rail=.55f;
    if(leaving&&input.Move.sqrMagnitude>.01f)
     body.linearVelocity=Vector3.Lerp(V,input.Move.normalized*rules.railSpeed,.72f);
    return false;
   }
  }else{
   if(rail>0||spin<=15)return false;
   bool approaching=Vector3.Dot(V,outward)>0;
   if(input.rim){
    if(radius<entry||Vector3.Dot(input.Move,outward)<-.55f)return false;
   }else if(radius<lane||!approaching||Vector3.Dot(input.Move,outward)<-.25f)return false;
   float along=Vector3.Dot(V,tangent);
   orbitSign=Mathf.Sign(Mathf.Abs(along)>1.4f?along:Vector3.Dot(input.Move,tangent));
   riding=true;coast=.65f;
   spin=Mathf.Max(0,spin-1);
  }
  assisted=input.rim;
  // Preserve tangential speed along a non-circular rail.
  float correction=Mathf.MoveTowards(radius-lane,0,dt*4);
  float speed=rules.railSpeed*Mathf.Lerp(.65f,1,Mathf.InverseLerp(5,40,spin));
  float arc=orbitSign*speed*dt/lane;
  var direction=outward*Mathf.Cos(arc)+tangent*Mathf.Sin(arc);
  var next=direction*(Track.Rail(direction,rules.railRadius)+correction);
  body.linearVelocity=(next-P)/dt;
  return true;
 }
 void OnCollisionEnter(Collision c){
  if(body.isKinematic)return;
  Rotor other=c.gameObject.GetComponent<Rotor>();
  if(!Boosted&&Time.time-hitTime<.055f&&!(other&&(guard>0||other.guard>0)))return;
  if(Boosted)spent=true;
  hitTime=Time.time;
  var point=c.GetContact(0);
  float force=Mathf.Abs(Vector3.Dot(c.relativeVelocity,point.normal));
  if(other){
   grace=0;
   if(riding){riding=assisted=false;rail=.38f;}
   float shock=(force*.66f+other.spin*.028f)*other.blade.attack*other.blade.mass/blade.mass;
   shock*=1+ratchet.center+(other.ratchet.height-ratchet.height)*.65f;
   // The launch clutch cushions the opening head-on impact.
   if(Time.time-launched<rules.openingSeconds)shock*=rules.openingImpact;
   // Keep this flag until both collision callbacks have consumed the same impact.
   if(other.Boosted)shock*=rules.railImpact;
   else if(Boosted)shock*=.5f;
   shock=Clash(other,shock);
   DamageLocks(shock);
   lean=Mathf.Min(48,lean+shock*.8f);
   spin=Mathf.Max(0,spin-shock*rules.hitDrain);
   if(!Redirect(other,point.normal,force))body.AddForce(point.normal*shock*rules.impulseScale,ForceMode.Impulse);
   if(primary)impact?.Invoke(point.point,force,Boosted||other.Boosted,(ParryGrade)Mathf.Max((int)Timing,(int)other.Timing));
  }else spin=Mathf.Max(0,spin-force*.055f);
 }
 public void Pose(){
  float height=Track.Height(transform.position);
  model.localPosition=Vector3.up*height;
  trail.transform.localPosition=new Vector3(0,height+.62f,.56f);
  model.localRotation=Quaternion.AngleAxis(lean,new Vector3(Mathf.Cos(phase),0,Mathf.Sin(phase)));
 }
}
}

using UnityEngine;
namespace Flux {
public class Rotor:MonoBehaviour {
 public Rigidbody body; public TrailRenderer trail;
 public Transform model;
 public FluxRules.Blade blade;
 public FluxRules.Lock ratchet;
 public FluxRules.Tip bit;
 public float spin,stress,cd,lean,rail,phase;
 public bool burst,primary;
 public System.Action<Vector3,float> impact;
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
 public float Stability=>Mathf.Clamp01(1-lean/48);
 public void Setup(FluxRules f,Kit k,Vector3 p,PartsLibrary parts){
  spin=stress=cd=lean=rail=phase=0;
  hitTime=-1;burst=primary=false;
  body.isKinematic=true;
  transform.SetPositionAndRotation(p,Quaternion.identity);
  body.position=p;body.rotation=Quaternion.identity;
  model.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
  trail.Clear();trail.time=0;trail.startWidth=.13f;trail.endWidth=0;
  rules=f; blade=f.blades[k.b]; ratchet=f.locks[k.r]; bit=f.tips[k.t];
  GetComponent<SphereCollider>().radius=blade.radius;
  body.useGravity=false;
  body.mass=blade.mass;body.centerOfMass=Vector3.up*ratchet.center;
  inertia=.65f*blade.mass*blade.radius*blade.radius;
  body.inertiaTensor=Vector3.one*inertia;body.inertiaTensorRotation=Quaternion.identity;
  body.constraints=RigidbodyConstraints.FreezePositionY|RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
  body.maxAngularVelocity=200; body.angularDamping=0;
  body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
  body.isKinematic=true;
  parts.Fit(model,k,f);
  bladeMesh=model.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
  blurMaterial=parts.motion;
 }
 public void Launch(Command u,int side){
  launched=Time.time;primary=side==1;body.isKinematic=false;
  spin=(90+u.power*48)/Mathf.Sqrt(inertia/.34f);
  lean=u.tilt;phase=side;
  body.linearVelocity=Quaternion.Euler(0,u.aim,0)*Vector3.forward*side*bit.speed*(.39f+u.power*.49f)*Mathf.Cos(u.tilt*Mathf.Deg2Rad);
  body.angularVelocity=Vector3.up*spin;
 }
 public void Step(Command u,float dt){
  cd-=dt;rail-=dt;
  float speed=V.magnitude;
  // Integrate angular work against the effective bearing friction.
  float energy=.5f*inertia*spin*spin;
  float torque=.34f*(bit.loss+.075f*speed+.055f*lean+u.Move.magnitude*2);
  spin=Mathf.Sqrt(Mathf.Max(0,2*(energy-spin*torque*dt)/inertia));
  body.angularVelocity=Vector3.up*spin;
  lean=Mathf.MoveTowards(lean,Mathf.Clamp(40-spin*.51f,2,40)+speed*(.18f+ratchet.center),dt*5);
  phase+=dt*(4+lean*.22f);
  Vector3 tangent=Vector3.Cross(Vector3.up,V);
  Vector3 a=-P*rules.slope-V*bit.grip+tangent*(bit.curve+Mathf.Sin(phase)*lean*.014f);
  a+=u.Move*bit.speed+new Vector3(Mathf.Sin(phase),0,Mathf.Cos(phase))*lean*.14f;
  body.AddForce(a,ForceMode.Acceleration);
  if(u.dash&&cd<=0&&spin>12){
   body.AddForce((u.Move.sqrMagnitude>.01f?u.Move.normalized:V.normalized)*rules.dash,ForceMode.VelocityChange);
   spin-=7; cd=rules.cooldown;
  }
  if(P.magnitude>5.23f&&rail<=0&&!Track.Gate(P)){
   var dir=Vector3.Cross(Vector3.up,P.normalized);
   body.linearVelocity=(dir*Mathf.Sign(Vector3.Dot(dir,V))-.76f*P.normalized).normalized*rules.railSpeed;
   rail=1.9f;spin=Mathf.Max(0,spin-3);
  }
  body.linearVelocity=Vector3.ClampMagnitude(V,23);
 }
 void OnCollisionEnter(Collision c){
  if(body.isKinematic||Time.time-hitTime<.055f)return;
  hitTime=Time.time;
  Rotor other=c.gameObject.GetComponent<Rotor>();
  var point=c.GetContact(0);
  float force=Mathf.Abs(Vector3.Dot(c.relativeVelocity,point.normal));
  if(other){
   float shock=(force*.66f+other.spin*.028f)*other.blade.attack*other.blade.mass/blade.mass;
   shock*=1+ratchet.center+(other.ratchet.height-ratchet.height)*.65f;
   // The launch clutch cushions the opening head-on impact.
   if(Time.time-launched<rules.openingSeconds)shock*=rules.openingImpact;
   stress+=shock*.135f;
   burst=shock+stress>ratchet.resistance;
   lean=Mathf.Min(48,lean+shock*.8f);
   spin=Mathf.Max(0,spin-shock*.92f);
   body.AddForce(point.normal*shock*rules.impulseScale,ForceMode.Impulse);
   if(primary)impact?.Invoke(point.point,force);
  }else spin=Mathf.Max(0,spin-force*.27f);
 }
 public void Pose(){
  model.localPosition=Vector3.up*Track.Height(transform.position);
  model.localRotation=Quaternion.AngleAxis(lean,new Vector3(Mathf.Cos(phase),0,Mathf.Sin(phase)));
 }
}
}

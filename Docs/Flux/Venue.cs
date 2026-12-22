using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||!L||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var report="";
var mode=Physics.simulationMode;
try{
 Physics.simulationMode=SimulationMode.Script;
 for(int i=0;i<4;i++){
  Set("arena",i);L.Begin(true);Physics.SyncTransforms();
  var shell=(MeshCollider)Get("shell");
  var a=(Flux.Rotor)Get("a");
  var cmd=(Flux.Command)Get("user");cmd.rim=true;
  var rules=(Flux.FluxRules)Get("rules");
  int missing=0,picked=0;float worst=0,angle=0;
  var cam=Camera.main;
  typeof(Flux.League).GetMethod("LateUpdate",flags).Invoke(L,null);
  for(int k=0;k<360;k++){
   var dir=Quaternion.Euler(0,k,0)*Vector3.forward;
   float radius=Flux.Track.Edge(dir);
   if(!shell.Raycast(new Ray(Vector3.zero,dir),out var hit,14))missing++;
   else worst=Mathf.Max(worst,Mathf.Abs(hit.distance-radius));
   var dest=dir*Flux.Track.Rail(dir,rules.railRadius);
   var screen=cam.WorldToScreenPoint(dest+Vector3.up*Flux.Track.Height(dest));
   if(Flux.Track.Pick(cam.ScreenPointToRay(screen),out var point,1.05f)&&(point-dest).magnitude<.12f)picked++;
  }
  a.Launch(cmd,1);a.body.position=Vector3.right*Flux.Track.Rail(Vector3.right,rules.railRadius);
  a.body.linearVelocity=Vector3.back*12;
  for(int k=0;k<500;k++){
   var old=a.P;
   var dir=old.normalized;cmd.x=dir.x;cmd.z=dir.z;
   a.Step(cmd,.01f);Physics.Simulate(.01f);
   angle+=Vector3.SignedAngle(old,a.P,Vector3.up);
  }
  report+=$"{i} wall misses {missing}, diff {worst:F3}, pick {picked}, rail {angle:F0}° riding {a.riding}\n";
  Call("Home","");
 }
}finally{Physics.simulationMode=mode;Call("Home","");}
return report;

using Flux;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

var oldMode=Physics.simulationMode;
var log="";
try{
 Physics.simulationMode=SimulationMode.Script;
 foreach(int n in new[]{0,1,2,3,4}){
  Set("launchOnly",n!=0);
  L.Begin(false);
  var a=(Rotor)Get("a");var b=(Rotor)Get("b");
  var u=(Command)Get("user");
  var rules=(FluxRules)Get("rules");
  // Isolate spin transfer from on-hit traits such as Quill's first strike.
  u.kit=new Kit{b=6,r=2,t=2};
  a.Setup(rules,u.kit,Vector3.back*2,(PartsLibrary)Get("library"));
  typeof(Rotor).GetField("allowSpinTransfer",flags).SetValue(a,n!=0);
  b.Setup(rules,u.kit,new Vector3(0,0,2),(PartsLibrary)Get("library"));
  typeof(Rotor).GetField("allowSpinTransfer",flags).SetValue(b,n!=0);
  float radius=a.GetComponent<SphereCollider>().radius;
  a.transform.position=Vector3.back*(radius+.035f);
  b.transform.position=Vector3.forward*(radius+.035f);
  Physics.SyncTransforms();Physics.Simulate(.01f);
  u.mouseShot=true;u.reverseSpin=false;a.Launch(u,1);
  u.reverseSpin=n!=1;b.Launch(u,-1);
  a.spin=n==3?140:60;b.spin=n>=3?60:140;
  float first=a.spin,second=b.spin;
  a.body.angularVelocity=Vector3.up*a.spin;b.body.angularVelocity=Vector3.up*(b.spin*b.SpinSign);
  a.body.linearVelocity=Vector3.forward*6;b.body.linearVelocity=Vector3.back*6;
  for(int j=0;j<4&&a.stress==0;j++)Physics.Simulate(.01f);
  float expected=n==2||n==3?(second-first)*rules.spinEqualization*.5f:0;
  log+=$"{n} {a.spin:F2}/{b.spin:F2} ";
  if(a.stress<=0||Mathf.Abs(a.spin-first-expected)>2||Mathf.Abs(b.spin-second+expected)>2||
     Mathf.Sign(b.body.angularVelocity.y)!=b.SpinSign)throw new System.Exception(log);
  Call("Home","");
 }
}finally{Physics.simulationMode=oldMode;Call("Home","");}
return log;

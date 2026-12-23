using UnityEngine;
using UnityEditor;
using System.Linq;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||!L)return "Enter Play Mode";
var old=(Flux.Command)Get("user");
var mode=Physics.simulationMode;
try{
 Physics.simulationMode=SimulationMode.Script;
 string log="driver / acceleration / lateral / center / loss / dash\n";
 for(int i=0;i<8;i++){
  var c=old;c.kit.t=i;c.power=1;c.tilt=3;c.dash=c.special=c.rim=false;c.x=c.z=0;
  Set("user",c);L.Begin(true);var a=(Flux.Rotor)Get("a");
  void Run(int frames){for(int j=0;j<frames;j++){a.Step(c,.02f);Physics.Simulate(.02f);}}
  a.Launch(c,1);a.body.position=Vector3.zero;a.body.linearVelocity=Vector3.zero;
  c.x=1;Run(10);float accel=a.V.x;
  a.body.position=Vector3.zero;a.body.linearVelocity=Vector3.forward*6;Run(10);float side=a.V.z;
  c.x=0;a.body.position=Vector3.right*3;a.body.linearVelocity=Vector3.zero;
  float start=a.spin;Run(50);
  float dist=a.P.magnitude,loss=start-a.spin;
  a.body.position=Vector3.zero;a.body.linearVelocity=Vector3.zero;
  c.dash=true;c.dashX=1;c.dashZ=0;a.Step(c,.02f);
  log+=$"{a.bit.name} {a.bit.driver} {accel:F2} {side:F2} {dist:F2} {loss:F2} {a.V.x:F2}\n";
 }
 return log;
}finally{Physics.simulationMode=mode;Set("user",old);Call("Home","");}

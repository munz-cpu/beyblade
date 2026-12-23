using UnityEngine;
using System.Linq;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var mode=Physics.simulationMode;
var clips=(AudioClip[])Get("clips");
var log=$"{clips.Count(c=>c&&c.samples>0)} clips, spin {((AudioSource)Get("blueSpin")).clip.length:F2}\n";
try{
 Physics.simulationMode=SimulationMode.Script;
 for(int i=0;i<4;i++){
  Set("arena",i);L.Begin(true);Physics.SyncTransforms();
  var a=(Flux.Rotor)Get("a");var c=(Flux.Command)Get("user");c.special=true;c.dash=false;c.x=c.z=0;
  a.Launch(c,1);a.body.position=new Vector3(2,0,-2);
  int count=0;float velocity=0;
  var rules=(Flux.FluxRules)Get("rules");
  int release=-1;
  for(int j=0;j<135;j++){
   bool before=a.Striking;
   a.Step(c,.01f);
   if(j==0){
    var wire=JsonUtility.FromJson<Flux.Frame>(JsonUtility.ToJson(new Flux.Frame(a)));
    if(!a.WindingUp||wire.art<=Flux.Rotor.BankStart)throw new System.Exception("missing windup");
   }
   if(a.WindingUp&&a.V.magnitude>=rules.bankSpeed)throw new System.Exception("early rush");
   if(release<0&&!a.WindingUp)release=j;
   if(!before&&a.Striking){count++;velocity=Vector3.Dot(a.V,-a.P.normalized);}
   Physics.Simulate(.01f);
  }
  if(Mathf.Abs(release*.01f-rules.strikeWindup)>.011f)throw new System.Exception("windup "+release);
  log+=$"{i}: delay {release*.01f:F2}s {count} inward {velocity:F1} charge {a.charge:F2}\n";
  if(count!=1||velocity<20)throw new System.Exception(log);
  Call("Home","");
 }
 L.Begin(true);var top=(Flux.Rotor)Get("a");top.Launch((Flux.Command)Get("user"),1);
 Set("stage",Flux.Stage.Fight);top.DamageLocks(1000);
 Call("LateUpdate");
 var cue=Get("first");log+="locks "+top.Locks+" fx "+cue.GetType().GetField("cracked").GetValue(cue);
 return log;
}finally{Physics.simulationMode=mode;Call("Home","");}

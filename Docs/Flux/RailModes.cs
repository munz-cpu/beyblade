using Flux;
using System.Linq;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

var mode=Physics.simulationMode;
var original=(Command)Get("user");
var rules=(FluxRules)Get("rules");
var log="";
try{
 Physics.simulationMode=SimulationMode.Script;
 foreach(int count in new[]{2,6})foreach(bool passive in new[]{true,false}){
  Set("launchOnly",passive);
  if(count==2)L.Begin(false);
  else{
   var link=new Link();typeof(Link).GetProperty("host").SetValue(link,true);
   Set("link",link);Set("stage",Stage.Room);Call("LobbyStart");
   var cmd=original;cmd.ready=true;
   for(int i=1;i<count;i++)Call("SyncRoom",i,cmd);
   Set("user",cmd);Call("Advance");
  }
  var tops=count==2?new[]{(Rotor)Get("a"),(Rotor)Get("b")}:(Rotor[])Get("fighters");
  for(int i=0;i<count;i++){
   var dir=Quaternion.Euler(0,360f*i/count,0)*Vector3.forward;
   var r=tops[i];r.Launch(original,i==0?1:-1);
   r.body.position=dir*(Track.Rail(dir,rules.railRadius)+.04f);
   r.body.linearVelocity=dir*4+Vector3.Cross(Vector3.up,dir)*2;
  }
  Physics.SyncTransforms();Set("stage",Stage.Fight);Call("FixedUpdate");
  int riding=tops.Count(r=>r.riding);
  log+=$"{count} passive={passive} riding={riding} speed={tops[0].V.magnitude:F2} ";
  if(passive?(riding!=0||tops.Any(r=>r.V.magnitude>5)):!tops[0].riding)throw new System.Exception(log);
  Call("Home","");
 }
}finally{Physics.simulationMode=mode;Set("user",original);Call("Home","");}
return log;

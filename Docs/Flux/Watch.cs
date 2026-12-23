using Flux;
using System.Linq;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

var old=(Command)Get("user");var mode=Physics.simulationMode;
var pref=(bool)Get("preferLaunchOnly");
var log="";
try{
 Set("preferLaunchOnly",true);
 ScreenCapture.CaptureScreenshot("Docs/Flux/NewHome.png");
 await System.Threading.Tasks.Task.Delay(220);
 Set("stage",Stage.Room);
 ScreenCapture.CaptureScreenshot("Docs/Flux/NewRoom.png");
 await System.Threading.Tasks.Task.Delay(220);
 Call("Home","");
 Physics.simulationMode=SimulationMode.Script;
 foreach(int players in new[]{1,2,6}){
  Set("launchOnly",true);
  if(players==1)L.Begin(false);
  else{
   var link=new Link();typeof(Link).GetProperty("host").SetValue(link,true);
   Set("link",link);Set("stage",Stage.Room);Call("LobbyStart");
   var cmd=old;cmd.ready=true;
   for(int i=1;i<players;i++)Call("SyncRoom",i,cmd);
   Set("user",cmd);Call("Advance");
  }
  Set("timer",0f);
  if(players==1)Call("Update");else{Call("Change",Stage.Aim);Call("OpenShot");}
  if((Stage)Get("stage")!=Stage.Aim)throw new System.Exception("auto shot");
  for(int i=1;i<players;i++)Call("Read",new Packet{slot=i,epoch=(int)Get("epoch"),stage=Stage.Aim,drag=Vector2.up*.34f,duration=.12f});
  ((Ripcord)Get("pull")).SetDrag(Vector2.up*.34f,.12f,true);Call("CommitShot");
  Call(players>2?"ResolveFree":"ResolveShot");
  var tops=players>2?(Rotor[])Get("fighters"):new[]{(Rotor)Get("a"),(Rotor)Get("b")};
  if(tops[0].SpinSign!=-1||tops.Any(r=>r.body.isKinematic))throw new System.Exception("launch");
  var input=old;input.dash=input.special=input.rim=true;input.x=input.dashX=1;Set("user",input);
  foreach(var r in tops)r.charge=1;
  for(int i=1;i<players;i++)Call("Read",new Packet{input=input,stage=Stage.Fight,slot=i,epoch=(int)Get("epoch")});
  Call("FixedUpdate");
  if(tops.Any(r=>r.cd>0||r.Casting||r.guard>0))throw new System.Exception("control");
  var packet=(Packet)typeof(League).GetMethod("Write",flags).Invoke(L,null);
  if(!JsonUtility.FromJson<Packet>(JsonUtility.ToJson(packet)).launchOnly)throw new System.Exception("sync");
  log+=players+" OK ";
  Call("Home","");
 }
}finally{Physics.simulationMode=mode;Set("user",old);Set("preferLaunchOnly",pref);Call("Home","");}
return log;

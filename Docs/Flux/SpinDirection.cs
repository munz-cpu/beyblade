using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Flux;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var log="";

var mouse=InputSystem.AddDevice<Mouse>();
try{
 foreach(ushort button in new ushort[]{1,2}){
  L.Begin(true);Set("stage",Stage.Aim);Call("OpenShot");
  InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(Screen.width*.5f,Screen.height*.75f),buttons=button});
  await System.Threading.Tasks.Task.Delay(110);
  InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(Screen.width*.5f,Screen.height*.4f)});
  await System.Threading.Tasks.Task.Delay(220);
  var a=(Rotor)Get("a");var cmd=(Command)Get("user");
  var pull=(Ripcord)Get("pull");
  var p=new Packet{input=cmd,drag=pull.Drag,duration=pull.Seconds};
  if(!Ripcord.Decode(JsonUtility.FromJson<Packet>(JsonUtility.ToJson(p)),out var decoded))throw new System.Exception("decode");
  Command remote=default;decoded.Apply(ref remote,true);
  var frame=JsonUtility.FromJson<Frame>(JsonUtility.ToJson(new Frame(a)));
  log+=$"{button} {Get("stage")} omega {a.body.angularVelocity.y} guest {remote.reverseSpin} frame {frame.reverseSpin} ";
  if(a.body.angularVelocity.y*(button==1?1:-1)<=0||remote.reverseSpin!=(button==2)||frame.reverseSpin!=remote.reverseSpin)throw new System.Exception(log);
  Call("Home","");
 }
}finally{InputSystem.RemoveDevice(mouse);Call("Home","");}
return log;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Flux;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!Application.isPlaying||!L||Get("source")==null)return "idle";
void Call(string k,params object[] args)=>typeof(League).GetMethod(k,flags).Invoke(L,args);
void Set(string k,object v)=>typeof(League).GetField(k,flags).SetValue(L,v);
var mouse=InputSystem.AddDevice<Mouse>();
void Send(float x,float y,bool held){
 var state=new MouseState{position=new Vector2(x*Screen.width,y*Screen.height)};
 InputSystem.QueueStateEvent(mouse,state.WithButton(MouseButton.Left,held));
}
var log="";
var raw=InputSystem.settings.disableRedundantEventsMerging;
var test=new Ripcord();
if(test.SetDrag(Vector2.up*.01f,.1f)||test.SetDrag(Vector2.down,.1f))throw new System.Exception("invalid");
test.SetDrag(Vector2.up*.16f,.06f);if(!Mathf.Approximately(test.Power,.5f))throw new System.Exception("half");
test.SetDrag(Vector2.up*.32f,.4f);if(test.Power>=.8f)throw new System.Exception("slow");
try{
 var clips=(AudioClip[])Get("clips");
 foreach(var c in clips)if(!c||c.length<=0)throw new System.Exception("clip");
 log+=clips.Length+" clips ";
 Call("WatchLesson");
 await System.Threading.Tasks.Task.Delay(500);ScreenCapture.CaptureScreenshot("Docs/Flux/MouseLesson.png");
 await System.Threading.Tasks.Task.Delay(240);
 Send(.45f,.72f,true);Send(.55f,.39f,false);
 await System.Threading.Tasks.Task.Delay(140);
 var pull=(Ripcord)Get("pull");
 if(!pull.MouseShot||pull.Angle<=0)throw new System.Exception("tutorial");
 Call("Home","");
 foreach(float dx in new[]{0f,-.12f,.12f}){
  L.Begin(true);Set("timer",.02f);
  await System.Threading.Tasks.Task.Delay(180);
  Send(.45f,.77f,true);Send(.45f,.76f,false);
  await System.Threading.Tasks.Task.Delay(80);
  if((Stage)Get("stage")!=Stage.Aim)throw new System.Exception("short");
  Send(.45f,.77f,true);Send(.45f+dx,.41f,true);
  if(dx==0){await System.Threading.Tasks.Task.Delay(120);ScreenCapture.CaptureScreenshot("Docs/Flux/Dragging.png");await System.Threading.Tasks.Task.Delay(140);}
  Send(.45f+dx,.41f,false);
  await System.Threading.Tasks.Task.Delay(170);
  var shot=(Command)Get("user");
  if((Stage)Get("stage")!=Stage.Fight||!pull.MouseShot||Mathf.Sign(dx)!=Mathf.Sign(shot.aim))throw new System.Exception($"drag {Get("originPixel")} {Get("tipPixel")} {dx} {Get("stage")} {pull.Angle}");
  var p=JsonUtility.FromJson<Packet>(JsonUtility.ToJson(new Packet{drag=pull.Drag,duration=pull.Seconds}));
  if(!Ripcord.Decode(p,out var guest)||guest.Power!=shot.power)throw new System.Exception("packet");
  log+=$"{shot.aim:F1}° {shot.power:P0} ";
  Call("Home","");
 }
}finally{InputSystem.RemoveDevice(mouse);Call("Home","");}
await System.Threading.Tasks.Task.Delay(100);
if(InputSystem.settings.disableRedundantEventsMerging!=raw)throw new System.Exception("restore");
return log;


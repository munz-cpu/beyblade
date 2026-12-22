using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Flux;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!L||!Application.isPlaying)return "idle";
L.Begin(true);
var a=(Rotor)Get("a");
a.Launch((Command)Get("user"),1);
a.body.linearVelocity=Vector3.zero;
typeof(League).GetField("stage",flags).SetValue(L,Stage.Fight);
var mouse=InputSystem.AddDevice<Mouse>();
try{
 await System.Threading.Tasks.Task.Delay(800);
 async System.Threading.Tasks.Task<float> Point(float x,ushort buttons){
  var p=new Vector3(x,0,0);
  var screen=Camera.main.WorldToScreenPoint(p+Vector3.up*Track.Height(p));
  InputSystem.QueueStateEvent(mouse,new MouseState{position=screen,buttons=buttons});
  await System.Threading.Tasks.Task.Delay(100);
  return ((Command)Get("user")).x;
 }
 float right=await Point(3,1),left=await Point(-3,1),released=await Point(-3,0);
 var speed=a.V.magnitude;
 if(right<=0||left>=0||released!=0||(bool)Get("steering")||speed<=0)throw new System.Exception($"steering {right} {left} {released} {speed}");
 return $"right {right:F2} left {left:F2} released {released:F2} coasting {speed:F2}";
}finally{
 InputSystem.RemoveDevice(mouse);
 typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}

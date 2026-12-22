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
 void Hold(Vector3 p){
  var xy=Camera.main.WorldToScreenPoint(p+Vector3.up*Track.Height(p));
  InputSystem.QueueStateEvent(mouse,new MouseState{position=xy,buttons=1});
 }
 Hold(Vector3.right*6.5f);
 var first=(Command)Get("user");
 await System.Threading.Tasks.Task.Delay(1600);
 var u=(Command)Get("user");
 var pos=a.P;var riding=a.riding;
 await System.Threading.Tasks.Task.Delay(800);
 var orbit=a.riding;
 float distance=Vector3.Distance(pos,a.P),radius=a.P.magnitude;
 Hold(Vector3.zero);
 await System.Threading.Tasks.Task.Delay(280);
 return $"edge={u.rim} riding={riding}/{orbit} r={radius:F2} distance={distance:F2} after center riding={a.riding} r={a.P.magnitude:F2}";
}finally{
 InputSystem.RemoveDevice(mouse);
 typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}

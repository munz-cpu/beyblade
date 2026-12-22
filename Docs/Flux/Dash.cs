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
var keyboard=InputSystem.AddDevice<Keyboard>();
try{
 await System.Threading.Tasks.Task.Delay(650);
 InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space));
 InputSystem.QueueStateEvent(keyboard,new KeyboardState());
 await System.Threading.Tasks.Task.Delay(100);
 if(a.cd>0)throw new System.Exception("Space triggered dash");
 var target=new Vector3(3,0,-2);
 var screen=Camera.main.WorldToScreenPoint(target+Vector3.up*Track.Height(target));
 var heading=(target-a.P).normalized;
 float start=a.spin;
 InputSystem.QueueStateEvent(mouse,new MouseState{position=screen,buttons=2});
 await System.Threading.Tasks.Task.Delay(105);
 float alignment=Vector3.Dot(a.V.normalized,heading);
 float cd=a.cd,loss=start-a.spin;
 if(cd<=0||alignment<.9f||loss<3||(bool)Get("steering"))throw new System.Exception($"dash {alignment}, cooldown {cd}, loss {loss}");
 InputSystem.QueueStateEvent(mouse,new MouseState{position=screen,buttons=0});
 await System.Threading.Tasks.Task.Delay(60);
 InputSystem.QueueStateEvent(mouse,new MouseState{position=Vector2.zero,buttons=2});
 await System.Threading.Tasks.Task.Delay(80);
 if(a.cd>=cd)throw new System.Exception("repeat");
 return $"alignment {alignment:F3}, cooldown {cd:F2} -> {a.cd:F2}, spin lost {loss:F2}";
}finally{
 InputSystem.RemoveDevice(mouse);InputSystem.RemoveDevice(keyboard);
 typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}

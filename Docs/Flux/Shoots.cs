using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Flux;
using System.Threading.Tasks;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!Application.isPlaying||!L)return "idle";
void Set(string name,object value)=>typeof(League).GetField(name,flags).SetValue(L,value);
void Home()=>typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
foreach(var path in new[]{"5B","TG","5TG","TGB","5TGB","5TYHN","4RTGHN"}){
 foreach(var pair in new[]{(0f,1f),(.05f,1f),(.1f,1f),(.2f,.5f),(.4f,.25f)}){
  if(!Ripcord.Decode(path,pair.Item1,out var check)||!Mathf.Approximately(check.Power,pair.Item2*Mathf.Min(4,path.Length)/4f))
   throw new System.Exception($"Power mismatch {path} {pair.Item1}");
 }
}
foreach(var path in new[]{"TGB","RGN","HN","JV","YGV","TB","5B","4RV","6HN","5TYB","5GJHN","4N","6V"}){
 if(!Ripcord.Decode(path,.2f,out var shot)||!Mathf.Approximately(shot.Power,.5f*Mathf.Min(4,path.Length)/4f))
  throw new System.Exception("Dropped key test "+path);
}
if(Ripcord.Decode("VN",.1f,out _)||Ripcord.Decode("5",.1f,out _)||Ripcord.Decode("5B",2.01f,out _))
 throw new System.Exception("Incomplete or late stroke");
int accepted=0;
foreach(char a in "456")foreach(char b in "RTY")foreach(char c in "FGHJ")foreach(char d in "VBN"){
 var path=new string(new[]{a,b,c,d});
 if(!Ripcord.Decode(path,.24f,out var shot))throw new System.Exception(path);
 accepted++;
}
var test=InputSystem.AddDevice<Keyboard>();
var log=new System.Collections.Generic.List<string>();
log.Add($"zones {accepted}/108");
async Task Stroke(int delay,params Key[] keys){
 foreach(var k in keys){
  InputSystem.QueueStateEvent(test,new KeyboardState(k));
  InputSystem.QueueStateEvent(test,new KeyboardState());
  if(delay>0)await Task.Delay(delay);
 }
 await Task.Delay(215);
 var pull=(Ripcord)Get("pull");
 log.Add($"{pull.Path} {pull.Angle} {pull.Power:F2} {Get("stage")}");
}
try{
 Home();typeof(League).GetMethod("WatchLesson",flags).Invoke(L,null);
 await Stroke(50,Key.T,Key.G,Key.B);
 await Stroke(50,Key.R,Key.G,Key.N);
 await Stroke(100,Key.H,Key.N);
 await Stroke(200,Key.Digit5,Key.B);
 await Stroke(80,Key.Digit4,Key.R,Key.V);
 await Stroke(80,Key.Digit6,Key.H,Key.N);
 await Stroke(0,Key.Digit4,Key.R,Key.F,Key.V);
 await Stroke(45,Key.Digit6,Key.T,Key.G,Key.V);
 await Stroke(100,Key.Digit4,Key.R,Key.T,Key.G,Key.H,Key.N);
 await Stroke(30,Key.Digit5,Key.T,Key.H,Key.N);
 await Stroke(40,Key.Digit5,Key.T,Key.R,Key.F,Key.V);
 await Stroke(30,Key.Digit7,Key.U,Key.J,Key.M);
 Home();L.Begin(false);Set("timer",.001f);
 await Task.Delay(180);
 await Stroke(0,Key.T,Key.Y,Key.H,Key.N);
 if((Stage)Get("stage")!=Stage.Fight)throw new System.Exception("fast pass");
 L.Begin(false);Set("timer",.001f);
 await Task.Delay(180);
 InputSystem.QueueStateEvent(test,new KeyboardState(Key.H,Key.N));
 InputSystem.QueueStateEvent(test,new KeyboardState());
 await Task.Delay(120);
 log.Add($"simultaneous {Get("stage")}");
 if((Stage)Get("stage")!=Stage.Fight)throw new System.Exception("overlap");
 L.Begin(false);Set("timer",.001f);
 await Task.Delay(180);
 await Stroke(0,Key.Digit5,Key.T,Key.G);
 if((Stage)Get("stage")!=Stage.Fight||((Ripcord)Get("pull")).Power>.75f)throw new System.Exception("missing bottom key");
 L.Begin(false);Set("timer",.001f);
 await Task.Delay(2350);
 log.Add($"{Get("stage")} {Get("result")} {Get("right")}");
 Home();typeof(League).GetMethod("WatchLesson",flags).Invoke(L,null);
}finally{InputSystem.RemoveDevice(test);}
return string.Join(" / ",log);



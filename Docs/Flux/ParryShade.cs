using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

try{
 L.Begin(true);
 var a=(Flux.Rotor)Get("a");
 a.Launch((Flux.Command)Get("user"),1);
 Set("stage",Flux.Stage.Fight);
 await System.Threading.Tasks.Task.Delay(450);
 float before=(float)Get("perfectAt");
 Call("ParryImpact",a.P,Flux.ParryGrade.Partial);
 if((float)Get("perfectAt")!=before)throw new System.Exception("partial activated shade");
 await System.Threading.Tasks.Task.Delay(300);
 Call("ParryImpact",a.P,Flux.ParryGrade.Perfect);
 await System.Threading.Tasks.Task.Delay(72);
 ScreenCapture.CaptureScreenshot("Docs/Flux/PerfectShade.png");
 float scale=Time.timeScale;
 await System.Threading.Tasks.Task.Delay(430);
 return $"partial unchanged, perfect scale {scale}, restored {Time.timeScale}, mask {Get("parryFalloff")}";
}finally{Call("Home","");}

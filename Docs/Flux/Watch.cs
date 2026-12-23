using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return $"busy {Get("stage")}";
int xp=(int)Get("xp");
try{
 Set("spectating",true);L.Begin(false);Set("timer",.02f);
 await System.Threading.Tasks.Task.Delay(300);
 if((Flux.Stage)Get("stage")!=Flux.Stage.Fight)throw new System.Exception("auto launch");
 var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
 a.charge=b.charge=1;a.DamageLocks(1000);
 await System.Threading.Tasks.Task.Delay(395);
 ScreenCapture.CaptureScreenshot("Docs/Flux/WatchDamage.png");
 await System.Threading.Tasks.Task.Delay(145);
 if(a.Casting||b.Casting||a.cd>0||b.cd>0)throw new System.Exception("skill");
 b.spin=0;
 await System.Threading.Tasks.Task.Delay(200);
 if((Flux.Stage)Get("stage")!=Flux.Stage.Result)throw new System.Exception("result");
 Call("SkipReplay");Set("scoreFlash",Time.unscaledTime-3);
 await System.Threading.Tasks.Task.Delay(200);
 return $"{Get("stage")} round {Get("round")} score {Get("left")} xp delta {(int)Get("xp")-xp}";
}finally{Call("Home","");}

var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var t=typeof(Flux.League);
object Get(string name)=>t.GetField(name,flags).GetValue(L);
void Set(string name,object v)=>t.GetField(name,flags).SetValue(L,v);
if(!L)return "idle";
var log=new System.Collections.Generic.List<string>();
for(int i=0;i<3;i++){
 Set("level",i);L.Begin(false);
 var u=(Flux.Command)Get("user");u.ready=true;Set("user",u);
 await System.Threading.Tasks.Task.Delay(150);
 Set("timer",.1f);
 await System.Threading.Tasks.Task.Delay(4100);
 if(!L)return "stopped";
 var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
 log.Add($"{i}: {Get("stage")} {Get("result")} spins={a.spin:F1}/{b.spin:F1} stress={a.stress:F1}/{b.stress:F1}");
}
return string.Join(", ",log);

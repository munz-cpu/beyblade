using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
var log=new System.Collections.Generic.List<string>();
for(int j=0;j<2;j++){
 L.Begin(false);
 var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
 var cmd=(Flux.Command)Get("user");
 var rules=(Flux.FluxRules)Get("rules");
 b.Setup(rules,cmd.kit,new Vector3(0,0,-3.45f),(Flux.PartsLibrary)Get("library"));
 a.Launch(cmd,1); b.Launch(cmd,-1);
 a.body.position=new Vector3(0,0,-6.25f);a.body.linearVelocity=b.body.linearVelocity=Vector3.zero;
 a.riding=j==1;
 cmd.dash=true;cmd.dashZ=1;cmd.dashX=0;
 a.Step(cmd,.01f,b);
 await System.Threading.Tasks.Task.Delay(240);
 log.Add($"rail={Get("railHit")} stress={b.stress:F3} time={Time.timeScale:F2} camera={Camera.main.transform.position.y:F2}");
 await System.Threading.Tasks.Task.Delay(630);
 log.Add($"return={Camera.main.transform.position.y:F2} time={Time.timeScale:F2}");
}
typeof(Flux.League).GetMethod("Home",flags).Invoke(L,new object[]{""});
return string.Join(", ",log);

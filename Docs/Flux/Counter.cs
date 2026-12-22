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
 cmd.parry=j==1;b.Step(cmd,.01f,a);cmd.parry=false;
 cmd.dash=true;cmd.dashZ=1;cmd.dashX=0;
 a.Step(cmd,.01f,b);
 await System.Threading.Tasks.Task.Delay(230);
 log.Add($"{j}: stress={b.stress:F3} attacker={a.stress:F3} counter={b.counters}");
}
typeof(Flux.League).GetMethod("Home",flags).Invoke(L,new object[]{""});
return string.Join(", ",log);

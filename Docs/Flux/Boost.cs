using UnityEngine;
using Flux;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!Application.isPlaying||!L)return "idle";
var stats=new System.Collections.Generic.List<string>();
var flags2=flags;
void Set(string k,object v)=>typeof(League).GetField(k,flags2).SetValue(L,v);
var rules=(FluxRules)Get("rules");
var aim=Rotor.Assist(Vector3.forward,Quaternion.Euler(0,12,0)*Vector3.forward,rules.aimAssist);
stats.Add($"aim {Vector3.Angle(aim,Vector3.forward):F2} max {rules.aimAssist}");
try{
 for(int test=0;test<2;test++){
  L.Begin(true);
  var a=(Rotor)Get("a");
  var u=(Command)Get("user");
  a.Launch(u,1);a.body.position=new Vector3(0,0,-rules.railRadius);a.body.linearVelocity=Vector3.zero;
  a.riding=test==1;
  u.dash=true;u.dashZ=1;u.dashX=0;
  a.Step(u,.01f);
  stats.Add($"boost={a.Boosted} speed={a.V.magnitude:F2} cooldown={a.cd}");
 }
 L.Begin(true);
 var top=(Rotor)Get("a");top.Launch((Command)Get("user"),1);top.spin=35;top.lean=25;
 Set("stage",Stage.Fight);
 float start=Time.time;
 while((Stage)Get("stage")==Stage.Fight&&Time.time-start<6)await System.Threading.Tasks.Task.Yield();
 stats.Add($"spin 35 to finish {Time.time-start:F2}s {Get("result")}");
}finally{
 typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}
return string.Join(", ",stats);

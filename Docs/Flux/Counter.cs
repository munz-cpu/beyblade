using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

var log=new System.Collections.Generic.List<string>();
var mode=Physics.simulationMode;
try{
 Physics.simulationMode=SimulationMode.Script;
 foreach(int delay in new[]{-1,0,12,26}){
  L.Begin(false);
  var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
  var cmd=(Flux.Command)Get("user");
  var rules=(Flux.FluxRules)Get("rules");
  b.Setup(rules,cmd.kit,Vector3.zero,(Flux.PartsLibrary)Get("library"));
  a.Launch(cmd,1);b.Launch(cmd,-1);
  a.body.position=new Vector3(0,0,-2);
  b.body.linearVelocity=Vector3.zero;a.body.linearVelocity=Vector3.forward*13;
  if(!(b.Incoming(a,false)>0)||a.Incoming(b,false)>=0)throw new System.Exception("approach");
  b.guard=delay<0?0:Mathf.Max(0,rules.parryWindow-delay*.01f);
  for(int i=0;i<10&&b.stress==0;i++){
   b.Step(cmd,.01f,a);a.Step(cmd,.01f,b);Physics.Simulate(.01f);
  }
  b.Step(cmd,.01f,a);a.Step(cmd,.01f,b);Physics.Simulate(.01f);
  var frame=JsonUtility.FromJson<Flux.Frame>(JsonUtility.ToJson(new Flux.Frame(b)));
  log.Add($"{delay}: {frame.grade} stress={b.stress:F3} me={b.V.magnitude:F2} attacker={a.V:F2}");
 }
}finally{
 Physics.simulationMode=mode;
 typeof(Flux.League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}
return string.Join(" / ",log);


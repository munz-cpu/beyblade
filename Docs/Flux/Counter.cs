using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!Application.isPlaying||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "needs idle menu";
var log=new System.Collections.Generic.List<string>();
var mode=Physics.simulationMode;
try{
 Physics.simulationMode=SimulationMode.Script;
 foreach(bool reverse in new[]{false,true})
 foreach(int distance in new[]{-3,3,5,7}){
  L.Begin(false);
  var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
  var cmd=(Flux.Command)Get("user");
  var rules=(Flux.FluxRules)Get("rules");
  b.Setup(rules,cmd.kit,Vector3.zero,(Flux.PartsLibrary)Get("library"));
  a.transform.position=new Vector3(0,0,-Mathf.Abs(distance));Physics.SyncTransforms();Physics.Simulate(.01f);
  a.Launch(cmd,1);cmd.mouseShot=cmd.reverseSpin=reverse;b.Launch(cmd,-1);
  a.body.position=new Vector3(0,0,-Mathf.Abs(distance));
  b.body.linearVelocity=Vector3.zero;a.body.linearVelocity=Vector3.forward*(distance==7?9:13);
  if(!(b.Incoming(a,false)>0)||a.Incoming(b,false)>=0)throw new System.Exception("approach");
  cmd.dash=true;cmd.dashZ=distance<0?1:-1;cmd.dashX=0;
  float beforeHit=b.spin;
  for(int i=0;i<42&&b.stress==0;i++){
   b.Step(cmd,.01f,a);cmd.dash=false;a.Step(cmd,.01f,b);beforeHit=b.spin;Physics.Simulate(.01f);
  }
  float delta=b.spin-beforeHit;
  b.Step(cmd,.01f,a);cmd.dash=false;a.Step(cmd,.01f,b);Physics.Simulate(.01f);
  var frame=JsonUtility.FromJson<Flux.Frame>(JsonUtility.ToJson(new Flux.Frame(b)));
  var expected=distance==3?Flux.ParryGrade.Perfect:distance==5?Flux.ParryGrade.Partial:Flux.ParryGrade.None;
  float gain=!reverse?0:expected==Flux.ParryGrade.Perfect?rules.perfectSpinGain:expected==Flux.ParryGrade.Partial?rules.partialSpinGain:0;
  if(gain>0?Mathf.Abs(delta-gain)>.01f:delta>.01f)throw new System.Exception($"reverse={reverse} {distance} delta={delta} gain={gain}");
  float slow=(float)Get("slow");
  if((distance>0&&b.stress<=0)||frame.grade!=expected||(slow>0)!=(distance==3))throw new System.Exception($"{distance} grade={frame.grade} slow={slow}");
  log.Add($"reverse={reverse} delta={delta:F2} {distance}: slow={slow}  {frame.grade} stress={b.stress:F3} me={b.V.magnitude:F2} attacker={a.V:F2}");
 }
}finally{
 Physics.simulationMode=mode;
 typeof(Flux.League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}
return string.Join(" / ",log);

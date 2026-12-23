using Flux;
using System.Linq;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

var rules=(FluxRules)Get("rules");
if(rules.masteryMoves.Length!=84)throw new System.Exception("catalog "+rules.masteryMoves.Length);
var old=(Command)Get("user");var oldSave=Get("mastery");var mode=Physics.simulationMode;
var oldXp=(int)Get("xp");const string key="flux.gear.mastery.v1";
var previous=PlayerPrefs.GetString(key,"");bool hasXp=PlayerPrefs.HasKey("flux.career.xp");
string log="";
try{
 Physics.simulationMode=SimulationMode.Script;
 var cmd=old;cmd.kit=new Kit{b=10,r=2,t=3};
 Set("user",cmd);
 Set("mastery",System.Activator.CreateInstance(oldSave.GetType(),true));
 Set("stage",Stage.Result);Set("roundWinner",1);Set("practice",false);
 for(int i=1;i<=6;i++){
  Call("AwardRound");
  Set("mastery",System.Activator.CreateInstance(oldSave.GetType(),true));
  Call("LoadMastery");
  var kit=((Command)Get("user")).kit;
  if(kit.tiers!=(i==1?0:i<6?21:42))throw new System.Exception("earn "+kit.tiers);
 }
 var saved=PlayerPrefs.GetString(key);
 Set("practice",true);Call("AwardRound");
 if(saved!=PlayerPrefs.GetString(key))throw new System.Exception("practice");
 log+="progress OK ";
 Call("Workshop");Set("details",true);
 ScreenCapture.CaptureScreenshot("Docs/Flux/Mastery.png");
 await System.Threading.Tasks.Task.Delay(200);
 Call("Home","");
 L.Begin(false);
 var a=(Rotor)Get("a");var b=(Rotor)Get("b");
 var library=(PartsLibrary)Get("library");
 var activate=typeof(Rotor).GetMethod("Activate",flags);
 int checkedCount=0;
 for(int slot=0;slot<3;slot++)for(int i=0;i<(slot==0?12:8);i++){
  var kit=new Kit{tiers=42};kit.Select(slot,i);
  a.Setup(rules,kit,Vector3.left,library);b.Setup(rules,default,Vector3.right,library);
  a.Launch(cmd,1);b.Launch(cmd,-1);
  foreach(When w in System.Enum.GetValues(typeof(When)))activate.Invoke(a,new object[]{w,b});
  var state=JsonUtility.FromJson<Frame>(JsonUtility.ToJson(new Frame(a)));
  if(state.procs!=511)throw new System.Exception("activation "+slot+" "+i);
  a.Step(default,.01f,b);b.Step(default,.01f,a);
  if(!float.IsFinite(a.spin+a.V.x+b.spin+b.V.z))throw new System.Exception("physics");
  checkedCount+=3;
 }
 log+=checkedCount+" moves ";
 // Quill's first, second and third effects are separate, with no fourth trigger.
 for(int level=1;level<=3;level++){
  var kit=new Kit{b=10,r=3,t=2,tiers=level-1};
  a.Setup(rules,kit,Vector3.left,library);b.Setup(rules,default,Vector3.right,library);
  a.Launch(cmd,1);b.Launch(cmd,-1);
  var hit=typeof(Rotor).GetMethod("MasteryContact",flags);
  float start=b.spin;
  for(int j=0;j<4;j++)hit.Invoke(a,new object[]{b,8f});
  if(Mathf.Abs(start-b.spin-6)>.01f)throw new System.Exception("repeat");
  var wire=new Frame(a);
  if((wire.procs&7)!=((1<<level)-1))throw new System.Exception("locked");
  float middle=b.spin;
  for(int j=0;j<310;j++)typeof(Rotor).GetMethod("MasteryStep",flags).Invoke(b,new object[]{.01f});
  if(Mathf.Abs(middle-b.spin-(level==3?9:0))>.02f)throw new System.Exception("sap");
 }
 log+="Quill tiers OK ";
 foreach(int blade in new[]{6,10}){
  var kit=new Kit{b=blade};
  a.Setup(rules,kit,Vector3.back*3,library);b.Setup(rules,default,Vector3.forward*3,library);
  a.Launch(cmd,1);b.Launch(cmd,-1);
  a.body.linearVelocity=Vector3.forward*6;b.body.linearVelocity=Vector3.zero;
  for(int j=0;j<35;j++){a.Step(default,.01f,b);Physics.Simulate(.01f);}
  float loss=b.spin;
  typeof(Rotor).GetMethod("MasteryContact",flags).Invoke(a,new object[]{b,7f});
  log+=$"{blade} vx={a.V.x:F2} loss={loss-b.spin:F2} ";
  if(blade==6&&Mathf.Abs(a.V.x)<1||blade==10&&Mathf.Abs(loss-b.spin-6)>.01f)throw new System.Exception(log);
 }
}finally{
 Physics.simulationMode=mode;
 if(previous=="")PlayerPrefs.DeleteKey(key);else PlayerPrefs.SetString(key,previous);
 if(hasXp)PlayerPrefs.SetInt("flux.career.xp",oldXp);else PlayerPrefs.DeleteKey("flux.career.xp");
 Set("xp",oldXp);Set("mastery",oldSave);Set("user",old);Call("Home","");PlayerPrefs.Save();
}
return log;

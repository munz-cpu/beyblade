using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var log="";
var key="flux.career.xp";bool saved=PlayerPrefs.HasKey(key);int xp=PlayerPrefs.GetInt(key);
const string masteryKey="flux.gear.mastery.v1";
var priorMastery=PlayerPrefs.GetString(masteryKey,"");
try{
 for(int i=0;i<3;i++){
  L.Begin(false);
  var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
  a.Launch((Flux.Command)Get("user"),1);b.Launch((Flux.Command)Get("remote"),-1);
  Set("stage",Flux.Stage.Fight);
  var winner=i==0?a:b;var loser=i==0?b:a;
  winner.body.linearVelocity=Vector3.right*4;
  loser.spin=0;if(i==2)winner.spin=0;
  Call("FixedUpdate");
  if(i!=1)Call("SkipReplay");
  await System.Threading.Tasks.Task.Delay(i==1?1650:700);
  var q=winner.model.rotation;
  await System.Threading.Tasks.Task.Delay(180);
  float motion=Quaternion.Angle(q,winner.model.rotation);
  await System.Threading.Tasks.Task.Delay(1400);
  ScreenCapture.CaptureScreenshot("Docs/Flux/"+new[]{"NewResult","Defeat","Draw"}[i]+".png");
  await System.Threading.Tasks.Task.Delay(180);
  float angle=motion;
  log+=$"{Get("roundWinner")} xp {Get("gained")} count {Get("shownXP")} sounds {Get("tallySounds")} angle {angle:F1} replay {Get("showReplay")} ";
  if(i<2&&angle<.02f)throw new System.Exception("frozen");
  Call("Home","");
 }
}finally{
 if(priorMastery=="")PlayerPrefs.DeleteKey(masteryKey);else PlayerPrefs.SetString(masteryKey,priorMastery);
 Call("LoadMastery");
 if(saved)PlayerPrefs.SetInt(key,xp);else PlayerPrefs.DeleteKey(key);
 PlayerPrefs.Save();Set("xp",xp);Call("Home","");
}
return log;

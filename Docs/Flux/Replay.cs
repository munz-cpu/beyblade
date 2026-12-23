using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

void Set(string name,object value)=>typeof(Flux.League).GetField(name,flags).SetValue(L,value);
void Call(string name,params object[] args)=>typeof(Flux.League).GetMethod(name,flags).Invoke(L,args);
if(!Application.isPlaying||!L||Get("source")==null)return "Enter Play Mode first";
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
  if(i==0){
   await System.Threading.Tasks.Task.Delay(800);
   b.DamageLocks(500);
   if(b.Locks!=1||b.burst)throw new System.Exception("first lock");
   await System.Threading.Tasks.Task.Delay(200);
   b.DamageLocks(500);
   if(b.Locks!=0||!b.burst)throw new System.Exception("second lock");
  }else{
   if(a.Locks!=2||b.Locks!=2)throw new System.Exception("reset");
   a.spin=4.97f;if(i==2)b.spin=2;
  }
  Call("FixedUpdate");
  log+=$"{Get("roundWinner")} {Get("result")} score={Get("left")}-{Get("right")} replay={Get("showReplay")} ";
  if(i==0){
   var duration=(float)typeof(Flux.League).GetProperty("ReelDuration",flags).GetValue(L);
   await System.Threading.Tasks.Task.Delay((int)((duration-1.09f)*1000));
   ScreenCapture.CaptureScreenshot("Docs/Flux/BurstReplay.png");
   await System.Threading.Tasks.Task.Delay(1500);
   if((bool)Get("showReplay")||(int)Get("left")!=2)throw new System.Exception("replay end");
  }else{
   if(a.spin!=0)throw new System.Exception("spin");
   Call("SkipReplay");
   if(i==1){await System.Threading.Tasks.Task.Delay(180);ScreenCapture.CaptureScreenshot("Docs/Flux/Outcome.png");}
   await System.Threading.Tasks.Task.Delay(220);
  }
 }
}finally{
 if(priorMastery=="")PlayerPrefs.DeleteKey(masteryKey);else PlayerPrefs.SetString(masteryKey,priorMastery);
 Call("LoadMastery");
 if(saved)PlayerPrefs.SetInt(key,xp);else PlayerPrefs.DeleteKey(key);
 PlayerPrefs.Save();Set("xp",xp);Call("Home","");
}
return log;

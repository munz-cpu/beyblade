using UnityEngine;
using Flux;
using System.Threading.Tasks;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!Application.isPlaying||!L)return "idle";
var old=Time.captureDeltaTime;
var log=new System.Collections.Generic.List<string>();
void Set(string key,object value)=>typeof(League).GetField(key,flags).SetValue(L,value);
var rng=Random.state;
try{
 Time.captureDeltaTime=.1f;
 Random.InitState(73);
 for(int j=0;j<4;j++){
  Set("level",j%3);
  L.Begin(j==3);
  var me=(Rotor)Get("a");var foe=(Rotor)Get("b");
  var u=(Command)Get("user");
  u.power=1;u.aim=0;u.tilt=3;
  Set("user",u);
  me.Launch(u,1);if(foe)foe.Launch((Command)Get("remote"),-1);
  Set("stage",Stage.Fight);
  float start=Time.time,max=0;
  while((Stage)Get("stage")==Stage.Fight&&Time.time-start<135){
   max=Mathf.Max(max,me.P.magnitude,foe?foe.P.magnitude:0);
   await Task.Yield();
  }
  log.Add($"{j}: {Time.time-start:F1}s {Get("result")} maxR={max:F2}");
 }
}finally{
 Time.captureDeltaTime=old;
 Random.state=rng;
 typeof(League).GetMethod("Home",flags).Invoke(L,new object[]{""});
}
return string.Join(" / ",log);

using Flux;
using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";

var original=(Command)Get("user");
int initial=L.DebugXP;
var oldData=JsonUtility.ToJson(Get("mastery"));
string[] keys={"flux.career.xp","flux.gear.mastery.v1","flux.kit"};
var saved=System.Array.ConvertAll(keys,k=>PlayerPrefs.HasKey(k));
string master=PlayerPrefs.GetString(keys[1]),kit=PlayerPrefs.GetString(keys[2]);
int stored=PlayerPrefs.GetInt(keys[0]);
try{
 L.DebugSetRank(1);
 if(L.DebugRank!=1)throw new System.Exception("rank down");
 L.DebugSetRank(9);
 if(L.DebugRank!=9)throw new System.Exception("rank up");
 var rules=(FluxRules)Get("rules");
 int count=0;
 for(int s=0;s<3;s++)for(int i=0;i<L.DebugPartCount(s);i++){
  int required=(int)typeof(League).GetMethod("Requirement",flags).Invoke(L,new object[]{s,i});
  if(required>L.DebugRank)throw new System.Exception("locked");
  L.DebugSetPoints(s,i,i%3==0?0:i%3==1?L.DebugMasteryMid:L.DebugMasteryMax);
  count++;
 }
 Call("LoadCareer");
 for(int s=0;s<3;s++)for(int i=0;i<L.DebugPartCount(s);i++)
  if(L.DebugTier(s,i)!=i%3+1)throw new System.Exception("reload");
 Call("Workshop");
 L.DebugSetPoints(0,10,7);
 if(L.DebugPoints(0,10)!=7)throw new System.Exception("garage");
 Set("stage",Stage.Room);L.DebugSetRank(2);L.DebugSetPoints(0,10,1);
 if(L.DebugPoints(0,10)!=7||L.DebugRank!=9)throw new System.Exception("online lock");
 return $"rank 1-9, {count} gear unlocked, 3 tiers, save/load, garage and lock OK";
}finally{
 Set("xp",initial);Set("mastery",JsonUtility.FromJson(oldData,Get("mastery").GetType()));Set("user",original);Call("Home","");
 PlayerPrefs.SetInt(keys[0],stored);PlayerPrefs.SetString(keys[1],master);PlayerPrefs.SetString(keys[2],kit);
 for(int i=0;i<3;i++)if(!saved[i])PlayerPrefs.DeleteKey(keys[i]);
 PlayerPrefs.Save();
}

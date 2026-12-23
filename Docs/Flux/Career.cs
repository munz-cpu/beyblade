using UnityEngine;
using Flux;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

if(!L||!Application.isPlaying)return "idle";
void Set(string name,object v)=>typeof(League).GetField(name,flags).SetValue(L,v);
void Call(string name)=>typeof(League).GetMethod(name,flags).Invoke(L,null);
int Rank()=>(int)typeof(League).GetProperty("Rank",flags).GetValue(L);
const string key="flux.career.xp";
bool had=PlayerPrefs.HasKey(key);int prev=PlayerPrefs.GetInt(key);
var original=(Command)Get("user");
var paintKey="flux.paint.0.4";
bool hadPaint=PlayerPrefs.HasKey(paintKey);var oldJob=PlayerPrefs.GetString(paintKey);
const string masteryKey="flux.gear.mastery.v1";
var priorMastery=PlayerPrefs.GetString(masteryKey,"");
try{
 Set("xp",90);Set("practice",false);Set("roundWinner",1);Set("stage",Stage.Result);
 int before=Rank();Call("AwardRound");
 var job=new PaintJob{dye=6,trim=9,pattern=2,finish=3};
 PlayerPrefs.SetString(paintKey,JsonUtility.ToJson(job));
 var cmd=original;cmd.kit.b=4;Set("user",cmd);
 Call("LoadCareer");
 var after=(Command)Get("user");
 var wire=JsonUtility.FromJson<Packet>(JsonUtility.ToJson(new Packet{input=after}));
 var xp=(int)Get("xp");Set("practice",true);Call("AwardRound");
 if(xp!=(int)Get("xp")||before!=1||Rank()!=2||wire.input.kit.b!=4||wire.input.kit.bladePaint.dye!=6)throw new System.Exception("Progression failure");
 var lines=new System.Collections.Generic.List<string>();
 for(int i=2;i<=9;i++)lines.Add((string)typeof(League).GetMethod("Unlocks",flags).Invoke(L,new object[]{i}));
 return $"LV {before}->{Rank()}, {xp} XP, paint and packet OK, unlocks "+string.Join(" / ",lines);
}finally{
 if(priorMastery=="")PlayerPrefs.DeleteKey(masteryKey);else PlayerPrefs.SetString(masteryKey,priorMastery);
 Call("LoadMastery");
 if(had)PlayerPrefs.SetInt(key,prev);else PlayerPrefs.DeleteKey(key);
 if(hadPaint)PlayerPrefs.SetString(paintKey,oldJob);else PlayerPrefs.DeleteKey(paintKey);
 PlayerPrefs.Save();
 Set("xp",prev);Set("user",original);Set("gained",0);Set("practice",false);Set("stage",Stage.Menu);Set("roundWinner",0);
}

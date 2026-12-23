using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var log="";

var clips=(AudioClip[])Get("clips");
foreach(var clip in clips)if(!clip||clip.samples==0)throw new System.Exception("empty clip");
try{
 var src=(AudioSource)Get("source");
 L.Begin(false);
 foreach(int beat in new[]{3,2,1,0}){
  for(int i=0;i<120&&(int)Get("lastBeat")!=beat;i++)await System.Threading.Tasks.Task.Delay(20);
  if((int)Get("lastBeat")!=beat)throw new System.Exception("missing "+beat);
  log+=$"{beat} playing={src.isPlaying} ";
 }
 Call("Home","");
 Call("Workshop");
 var cmd=(Flux.Command)Get("user");Set("pending",cmd.kit);
 Set("replaced",false);Set("swap",1f);
 await System.Threading.Tasks.Task.Delay(690);
 log+=$"swap={Get("swap")} latched={Get("replaced")} playing={src.isPlaying}";
}finally{Call("Home","");}
return clips.Length+" loaded "+log;

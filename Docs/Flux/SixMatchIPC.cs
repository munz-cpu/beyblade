using UnityEngine;
using Flux;
using System.Linq;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Stage)Get("stage")!=Stage.Menu)return "busy";
var guest=Enumerable.Range(0,5).Select(n=>new Link()).ToArray();
var state=new Packet[5];var seen=new bool[5];var results=new bool[5];
var old=(Command)Get("user");var start=Time.realtimeSinceStartup;
int opened=0;bool started=false,shot=false,captured=false;
try{
 Call("LobbyStart");var host=new Link();host.OpenTest(true,28722);Set("link",host);Set("stage",Stage.Room);
 while(Application.isPlaying&&Time.realtimeSinceStartup-start<15){
  if(Get("link")==null)return "closed "+Get("message");
  if(host.code!=null&&opened<5)guest[opened++].OpenTest(false,28722);
  for(int j=0;j<opened;j++){
   guest[j].Tick(p=>{
    state[j]=p;
    if(p.stage==Stage.Fight&&p.free&&p.roster.Length==6&&p.roster.All(x=>x.launched))seen[j]=true;
    if(p.stage==Stage.Result&&p.winner==6&&p.roster[5].points==1)results[j]=true;
   },()=>{
    var cmd=new Command{ready=true,kit=new Kit{b=j+1,t=j,r=j}};
    var p=new Packet{stage=state[j]?.stage??Stage.Room,epoch=state[j]?.epoch??0,input=cmd};
    if(p.stage==Stage.Aim){p.drag=Vector2.up*.34f;p.duration=.12f;}
    return p;
   });
  }
  var stage=(Stage)Get("stage");
  if(!started&&stage==Stage.Room&&state.All(p=>p!=null&&p.roster.All(x=>x.joined))){
   var cmd=old;cmd.ready=true;Set("user",cmd);started=true;
  }
  if(!shot&&stage==Stage.Aim){
   ((Ripcord)Get("pull")).SetDrag(Vector2.up*.34f,.12f);Call("CommitShot");shot=true;
  }
  if(!captured&&stage==Stage.Fight){
   ScreenCapture.CaptureScreenshot("Docs/Flux/SixBattle.png");captured=true;
  }
  if(seen.All(x=>x)&&stage==Stage.Fight){
   var tops=(Rotor[])Get("fighters");
   var seats=(Seat[])Get("seats");
   seats[0].launched=false; // no XP on test host
   for(int j=0;j<5;j++)tops[j].spin=0;
  }
  if(results.All(x=>x))break;
  await System.Threading.Tasks.Task.Delay(12);
 }
 return $"IPC: joined {opened} start={started} launched={shot} in fight={seen.Count(x=>x)} P6 score confirmed={results.Count(x=>x)} stage={Get("stage")}";
}catch(System.Exception ex){return $"{ex.Message} opened={opened} started={started} shot={shot} stage={Get("stage")} seen={seen.Count(x=>x)} message={Get("message")} peers="+string.Join(",",state.Select(p=>p==null?"none":p.slot+"-"+p.stage+"-"+p.roster?.Count(x=>x.joined)));}finally{
 if(Application.isPlaying){Set("user",old);Call("Home","");}
 foreach(var item in guest)item.Dispose();
}

using UnityEngine;
using System.Linq;
if(!Application.isPlaying)return "enter Play mode";
var links=Enumerable.Range(0,6).Select(i=>new Flux.Link()).ToArray();
try{
 var host=links[0];host.OpenTest(true,28731);
 var seat=new Flux.Seat[6];var got=new bool[6];var seen=new bool[6];var left=0;
 host.Left=i=>left=i;
 for(int i=0;i<6;i++){seat[i].joined=true;seat[i].points=i;seat[i].kit.b=i;seat[i].state.p=new Vector3(i,0,-i);}
 var round=new Flux.Packet{free=true,stage=Flux.Stage.Fight,scale=1,roster=seat};
 int opened=0;
 float start=Time.realtimeSinceStartup;
 while(Application.isPlaying&&Time.realtimeSinceStartup-start<19){
  host.Tick(p=>{int i=p.slot;got[i]=p.input.kit.b>0&&p.input.ready;},()=>round);
  if(host.code!=null&&opened<5){links[++opened].OpenTest(false,28731);}
  for(int j=1;j<=opened;j++){
   if(links[j]==null)continue;
   var cmd=new Flux.Packet();cmd.input.kit.b=j;cmd.input.ready=true;
   links[j].Tick(p=>{if(p.roster.Length==6&&p.roster[5].state.p.x==5&&p.roster[4].points==4)seen[p.slot]=true;},()=>cmd);
  }
  if(got.Count(x=>x)==5&&seen.Count(x=>x)==5&&links[5]!=null){
   links[5].Dispose();links[5]=null;
  }
  if(left>0)break;
  await System.Threading.Tasks.Task.Delay(16);
 }
 return $"IPC: clients {opened}, unique inputs {got.Count(x=>x)}, full snapshots {seen.Count(x=>x)}, bytes {System.Text.Encoding.UTF8.GetByteCount(JsonUtility.ToJson(round))}, left {left}";
}finally{foreach(var item in links)item?.Dispose();}

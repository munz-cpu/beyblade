using UnityEngine;
if(!Application.isPlaying)return "Enter Play Mode first";
using(var host=new Flux.Link())
using(var guest=new Flux.Link()){
host.Open("",true);
var h=new Flux.Packet{stage=Flux.Stage.Room,scale=1};
var g=new Flux.Packet{stage=Flux.Stage.Room,scale=1};
g.drag=new Vector2(-.12f,.34f);g.duration=.15f;g.input.kit.b=2;g.input.ready=true;g.input.special=true;h.a.charge=.73f;h.b.counters=3;h.parryHit=Flux.ParryGrade.Perfect;
h.arena=3;h.fieldTime=3.5f;h.fieldEvent=7;h.winner=-1;h.a.burst=true;h.b.stress=10;h.scale=.2f;h.result=new string('a',2400);
bool joined=false,received=false,returned=false;
float start=Time.realtimeSinceStartup;
while(Time.realtimeSinceStartup-start<55){
 host.Tick(p=>received=Flux.Ripcord.Decode(p,out var drag)&&drag.Angle<0&&drag.Power==1&&p.input.special&&p.input.ready&&p.input.kit.b==2,()=>h);
 if(host.code!=null&&!joined){
  guest.Open(host.code.ToLowerInvariant(),false);joined=true;
 }
 if(joined)guest.Tick(p=>returned=p.arena==3&&p.fieldTime==3.5f&&p.fieldEvent==7&&p.winner==-1&&p.a.burst&&p.b.stress==10&&p.scale==.2f&&p.parryHit==Flux.ParryGrade.Perfect&&p.a.charge==.73f&&p.b.counters==3&&p.result?.Length==2400,()=>g);
 if(received&&returned)return $"Relay code length={host.code.Length}, result, locks, special, charge, counter, ready and fragmented data OK";
 await System.Threading.Tasks.Task.Delay(15);
}
return $"Timeout joined={joined} host={received} guest={returned}";
}






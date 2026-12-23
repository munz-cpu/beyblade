using UnityEngine;
using System.Linq;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var oldMode=Physics.simulationMode;var old=(Flux.Command)Get("user");
var link=new Flux.Link();
typeof(Flux.Link).GetProperty("host").SetValue(link,true);
try{
 Physics.simulationMode=SimulationMode.Script;
 Set("link",link);Set("stage",Flux.Stage.Room);Call("LobbyStart");
 var cmd=old;cmd.ready=true;Set("user",cmd);
 for(int j=1;j<=5;j++){
  var guest=cmd;guest.kit.b=j;
  Call("SyncRoom",j,guest);
 }
 Set("user",cmd);Call("Advance");
 var tops=(Flux.Rotor[])Get("fighters");
 if(tops.Any(t=>!t||!t.gameObject.activeSelf)||tops.Select(x=>x.P).Distinct().Count()!=6)throw new System.Exception("setup");
 var slots=(Flux.Seat[])Get("seats");
 Call("Change",Flux.Stage.Aim);Call("OpenShot");
 for(int j=1;j<=5;j++)Call("Read",new Flux.Packet{slot=j,epoch=(int)Get("epoch"),stage=Flux.Stage.Aim,drag=Vector2.up*.34f,duration=.12f});
 cmd.ready=false;cmd.power=1;cmd.aim=0;Set("user",cmd);Set("locked",true);Call("ResolveFree");
 if(tops.Any(t=>t.body.isKinematic||Vector3.Dot(t.P,t.V)>=0))throw new System.Exception("launch");
 Physics.SyncTransforms();
 for(int j=0;j<12;j++){Call("FixedUpdate");Physics.Simulate(.01f);}
 Call("LateUpdate");
 var packet=(Flux.Packet)typeof(Flux.League).GetMethod("Write",flags).Invoke(L,null);
 var bytes=System.Text.Encoding.UTF8.GetByteCount(JsonUtility.ToJson(packet));
 Call("LeaveSeat",3);
 for(int j=0;j<5;j++)if(j!=3)tops[j].spin=0;
 slots[0].launched=false;
 Call("FixedUpdate");
 if((Flux.Stage)Get("stage")!=Flux.Stage.Result||slots[5].points!=1)throw new System.Exception("scoring");
 for(int i=1;i<6;i++)slots[i].ready=true;
 cmd.ready=true;Set("user",cmd);Call("Advance");
 return $"6 inward launches, {bytes} bytes; winner P6; next round {Get("round")} active {tops.Count(x=>x.gameObject.activeSelf)}";
}finally{Physics.simulationMode=oldMode;Set("user",old);Call("Home","");}

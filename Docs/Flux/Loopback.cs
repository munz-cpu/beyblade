var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var t=typeof(Flux.League);
object Get(string name)=>t.GetField(name,flags).GetValue(L);
void Set(string name,object v)=>t.GetField(name,flags).SetValue(L,v);
if(!L)return "idle";
void Home()=>t.GetMethod("Home",flags).Invoke(L,new object[]{""});
Home();
Set("address","127.0.0.1");
t.GetMethod("Connect",flags).Invoke(L,new object[]{true});
var host=(Flux.Link)Get("link");
var seen=new System.Collections.Generic.List<string>();
using(var guest=new Flux.Link()){
 guest.Open(host.code,0,false);
 Flux.Packet last=new Flux.Packet{stage=Flux.Stage.Room};
 var kit=new Flux.Kit{b=2,r=1,t=2};
 int previous=-1;
 for(int i=0;i<260;i++){
  guest.Tick(p=>last=p,()=>new Flux.Packet{epoch=last.epoch,stage=last.stage,stroke="6TGV",duration=.23f,input=new Flux.Command{kit=kit,power=.82f,ready=true}});
  if(previous!=last.epoch){
   seen.Add($"{last.stage} {last.left}:{last.right}");previous=last.epoch;
   if(last.stage==Flux.Stage.Count&&seen.Count>5)break;
  }
  if(last.stage==(Flux.Stage)Get("stage")){
   var cmd=(Flux.Command)Get("user");cmd.ready=true;Set("user",cmd);
   if(last.stage==Flux.Stage.Count)Set("timer",.001f);
   if(last.stage==Flux.Stage.Aim&&!(bool)Get("locked")){
    foreach(var key in new[]{UnityEngine.InputSystem.Key.Digit4,UnityEngine.InputSystem.Key.R,UnityEngine.InputSystem.Key.F,UnityEngine.InputSystem.Key.V}){
     UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState(key));
     UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState());
    }
   }
   if(last.stage==Flux.Stage.Fight){
    var b=(Flux.Rotor)Get("b");
    if(b.blade.name!="Halo")return "loadout mismatch";
    Set("left",4);b.spin=0;
   }
  }
  await System.Threading.Tasks.Task.Delay(45);
 }
}
await System.Threading.Tasks.Task.Delay(400);
return string.Join(" -> ",seen)+" disconnected="+Get("stage");

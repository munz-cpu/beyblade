using UnityEngine;
using System.Linq;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var rules=(Flux.FluxRules)Get("rules");
var contact=typeof(Flux.Rotor).GetMethod("ApplyContact",flags);
var report="";
try{
 L.Begin(false);
 var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
 var c=(Flux.Command)Get("user");c.power=1;c.x=c.z=0;c.dash=c.special=false;
 a.Launch(c,1);b.Launch(c,-1);
 b.blade=rules.blades[3];b.ratchet=rules.locks[2];
 for(int j=0;j<4;j++){
  a.blade=rules.blades[j];a.ratchet=rules.locks[2];a.lean=0;a.spin=100;a.stress=0;
  float Hit(Flux.Rotor x,Flux.Rotor y)=>(float)contact.Invoke(x,new object[]{y,18f,20f});
  float received=Hit(a,b),sent=Hit(b,a);
  report+=$"{a.blade.type} push {sent:F2} recoil {received:F2} spin loss {100-a.spin:F2} lean {a.lean:F2}\n";
 }
 a.blade=b.blade;
 for(int j=0;j<4;j++){
  a.ratchet=rules.locks[j];a.lean=0;a.spin=100;a.stress=b.stress=0;
  contact.Invoke(a,new object[]{b,18f,20f});contact.Invoke(b,new object[]{a,18f,20f});
  a.lean=20;a.Step(c,.02f);float recovery=20-a.lean;a.lean=2;a.spin=100;a.Step(c,.02f);
  report+=$"{a.ratchet.type} wear {a.stress:F2} dealt {b.stress:F2} recovery {recovery:F2} drain {100-a.spin:F4}\n";
 }
 return report;
}finally{Call("Home","");}

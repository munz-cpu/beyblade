var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var t=typeof(Flux.League);
object Get(string name)=>t.GetField(name,flags).GetValue(L);
void Set(string name,object v)=>t.GetField(name,flags).SetValue(L,v);
if(!L)return "idle";
var reports=new System.Collections.Generic.List<string>();
for(int i=1;i<=4;i++){
 L.Begin(false);
 var a=(Flux.Rotor)Get("a");var b=(Flux.Rotor)Get("b");
 a.Launch((Flux.Command)Get("user"),1);b.Launch((Flux.Command)Get("remote"),-1);
 if(i==1)b.spin=0;if(i==2)b.burst=true;
 if(i==3)b.body.position=new UnityEngine.Vector3(0,0,7);
 if(i==4)b.body.position=new UnityEngine.Vector3(7,0,0);
 Set("stage",Flux.Stage.Fight);Set("left",4);
 t.GetMethod("FixedUpdate",flags).Invoke(L,null);
 reports.Add($"{Get("result")} = {Get("left")} {Get("stage")}");
}
return string.Join(", ",reports);

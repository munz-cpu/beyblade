using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);

void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Home()=>typeof(Flux.League).GetMethod("Home",flags).Invoke(L,new object[]{""});
var log="";
for(int i=0;i<4;i++){
 Home(); L.Begin(true);
 var r=(Flux.Rotor)Get("a");var u=(Flux.Command)Get("user");u.kit.b=i;
 r.Setup((Flux.FluxRules)Get("rules"),u.kit,Vector3.zero,(Flux.PartsLibrary)Get("library"));
 r.Launch(u,1);r.charge=1;u.special=true;Set("user",u);Set("stage",Flux.Stage.Fight);
 await System.Threading.Tasks.Task.Delay(310);
 log+=$"{i}:art={r.art:F2} guard={r.Blocking} ";
 if(i==2)ScreenCapture.CaptureScreenshot("Docs/Flux/Vortex.png");
 await System.Threading.Tasks.Task.Delay(260);
 log+=$"speed={r.V.magnitude:F1} ";
}
Home();return log;

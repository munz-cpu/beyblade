using UnityEngine;
var L=UnityEngine.Object.FindAnyObjectByType<Flux.League>();
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
object Get(string k)=>typeof(Flux.League).GetField(k,flags).GetValue(L);
void Set(string k,object v)=>typeof(Flux.League).GetField(k,flags).SetValue(L,v);
void Call(string k,params object[] args)=>typeof(Flux.League).GetMethod(k,flags).Invoke(L,args);
if(!Application.isPlaying||Get("source")==null||(Flux.Stage)Get("stage")!=Flux.Stage.Menu)return "busy";
var mode=Physics.simulationMode;
string output="";
try{
 Physics.simulationMode=SimulationMode.Script;
 for(int i=0;i<4;i++){
  Set("arena",i);L.Begin(true);
  var a=(Flux.Rotor)Get("a");a.Launch((Flux.Command)Get("user"),1);
  Vector3 Run(Vector3 p,Vector3 v,float clock){
   a.body.position=p;a.body.linearVelocity=v;Set("fieldTime",clock);
   Call("FieldStep");Physics.Simulate(.01f);return a.V;
  }
  var u=Run(new Vector3(1.23f,0,2.62f),Vector3.right*9,0);
  if(i==0&&Mathf.Abs(u.x-9)>.1f)throw new System.Exception("classic");
  if(i==1&&u.x>=-10)throw new System.Exception("bumper "+u);
  if(i==2){
   float inner=Run(Vector3.right*2,Vector3.zero,0).z;
   float outer=Run(Vector3.right*4,Vector3.zero,0).z;
   float reverse=Run(Vector3.right*2,Vector3.zero,5).z;
   if(inner*outer>=0||inner*reverse>=0)throw new System.Exception("flow");
   output+=$"flow {inner:F2}/{outer:F2}/{reverse:F2} ";
  }
  if(i==3){
   float safe=Run(Vector3.right*5.7f,Vector3.zero,3.95f).x;
   float kick=Run(Vector3.right*2,Vector3.zero,3.36f).x;
   float repeat=Run(Vector3.right*2,Vector3.zero,3.37f).x;
   if(safe!=0||kick<10||repeat!=0)throw new System.Exception("pulse");
   output+=$"pulse {safe}/{kick}/{repeat} ";
  }
  output+=$"map{i} {u.x:F1} ";
  Call("Home","");
 }
}finally{Physics.simulationMode=mode;Call("Home","");}
return output;

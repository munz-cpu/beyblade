using UnityEngine;
using UnityEngine.InputSystem;
namespace Flux {
public partial class League:MonoBehaviour {
 [SerializeField] PartsLibrary library;
 [SerializeField] Rotor player, opponent;
 [SerializeField] Transform display, track, arrow;
 [SerializeField] FluxRules rules;
 [SerializeField] Material sparkFinish;
 Stage stage;
 Command user=new(){power=.92f,tilt=6},remote;
 Rotor a,b;
 int left,right,round,level=1,epoch,eventId;
 float scoreFlash;
 float timer,shake,lastForce,slow;
 Vector3 lastPoint;
 string result="",message="",address="",roomCode="";
 bool practice;
 Pilot pilot=new();
 Link link;
 Packet latest;
 bool Guest=>link!=null&&!link.host;
 Camera cam;
 Transform preview;
 float oldStep,oldScale;
 void Start(){

  oldStep=Time.fixedDeltaTime;oldScale=Time.timeScale;Time.fixedDeltaTime=.01f;
  user.kit=JsonUtility.FromJson<Kit>(PlayerPrefs.GetString("flux.kit","{}"));
  if(!user.kit.Valid)user.kit=default;
  cam=Camera.main;

  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new(.018f,.035f,.076f);
  cam.fieldOfView=39;

  InitFx();Home();
 }
 void OnDestroy(){
  link?.Dispose();Time.timeScale=oldScale;Time.fixedDeltaTime=oldStep;
  ReleaseFx();
 }
 void Clean(){
  player.gameObject.SetActive(false);
  opponent.gameObject.SetActive(false);
  display.gameObject.SetActive(false);
  a=b=null;preview=null;
  slow=0;Time.timeScale=1;shake=0;
 }
 void Home(string note=""){
  link?.Dispose();link=null;latest=null;Clean();epoch=eventId=0;
  stage=Stage.Menu;message=note;left=right=round=0;remote=default;
  swap=0;user.ready=user.dash=practice=false;track.gameObject.SetActive(false);
  ShowKit();
 }
 void ShowKit(){
  preview=display;
  display.gameObject.SetActive(true);
  library.Fit(preview,user.kit,rules);
  PlayerPrefs.SetString("flux.kit",JsonUtility.ToJson(user.kit));
 }
 void Connect(bool host){
  try{link=new Link();link.Open(host?address:roomCode,rules.port,host);stage=Stage.Room;message="";}
  catch(System.Exception e){Home(e.Message);}
 }
 void Change(Stage s){
  stage=s;epoch++;user.ready=remote.ready=false;user.dash=remote.dash=false;
 }
 Rotor Equip(Kit k,int side){
  var rot=side==1?player:opponent;
  rot.gameObject.SetActive(true);
  rot.Setup(rules,k,new Vector3(0,0,-3.9f*side),library);
  rot.impact=Hit;
  return rot;
 }
 void Board(){
  Clean();track.gameObject.SetActive(true);
  a=Equip(Guest?remote.kit:user.kit,1);
  if(!practice)b=Equip(Guest?user.kit:remote.kit,-1);
 }
 public void Begin(bool solo){
  practice=solo;round=left=right=0;
  if(link==null){
   int type=Random.Range(0,4);
   remote.kit=new Kit{b=type,r=type%3,t=type%3};
  }
  Next();
 }
 void Next(){
  round++;result="";Change(Stage.Aim);Board();
  if(link==null){
   remote.aim=Random.Range(-18f,18f)*(1-level*.38f);
   remote.power=Random.Range(.65f+level*.13f,1);remote.tilt=Random.Range(2,17);
  }
 }
 void Advance(){
  if(!user.ready||link!=null&&!remote.ready)return;
  switch(stage){
   case Stage.Room:case Stage.Final:Begin(practice);break;
   case Stage.Aim:Change(Stage.Count);timer=3;break;
   case Stage.Result:Next();break;
  }
 }
 static int Finish(Rotor r){
  if(!r)return 0;
  if(r.burst)return 2;
  if(r.P.magnitude>6.8f)return Mathf.Abs(r.P.x)<1.85f?3:4;
  return r.spin<=5?1:0;
 }
 void FixedUpdate(){
  if(Guest||stage!=Stage.Fight)return;
  int x=Finish(a),y=Finish(b);
  if(x+y!=0){
   int f=x!=0?x:y;
   int pts=f==4?2:f;
   bool tie=x*y!=0;
   if(!tie&&!practice){if(x!=0)right+=pts;else left+=pts;}
   result=tie?"DRAW":new[]{"","SPIN","BURST","XTREME","OVER"}[f]+" FINISH"+(practice?"":"   +"+pts);
   if(x==2)Scatter(a);if(y==2)Scatter(b);
   a.body.isKinematic=true;if(b)b.body.isKinematic=true;
   scoreFlash=Time.unscaledTime;
   Change(practice||Mathf.Max(left,right)>=rules.target?Stage.Final:Stage.Result);
   Won(x==0);return;
  }
  a.Step(user,Time.fixedDeltaTime);user.dash=false;
  if(b){b.Step(link==null?pilot.Think(level,b,a,remote.kit.b):remote,Time.fixedDeltaTime);remote.dash=false;}
 }
 void Update(){
  var k=Keyboard.current;
  if(k!=null){
   if(k.escapeKey.wasPressedThisFrame){Home();return;}
   user.x=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0);
   user.z=(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0);
   if(k.spaceKey.wasPressedThisFrame){
    if(stage==Stage.Fight)user.dash=true;
    else if(stage>=Stage.Aim&&stage!=Stage.Count)user.ready=true;
   }
  }
  if(link!=null){
   try{link.Tick(Read,Write);}
   catch(System.Exception e){Home(e.Message);return;}
  }
  if(Guest){
   if(latest!=null&&a){
    latest.a.Apply(a,false);latest.b.Apply(b,false);
   }
   return;
  }
  Advance();
  if(stage==Stage.Count){
   int old=Mathf.CeilToInt(timer);timer-=Time.deltaTime;
   if(Mathf.CeilToInt(timer)!=old)Tone(.4f,timer<=0?2:1);
   if(timer<=0){Change(Stage.Fight);a.Launch(user,1);if(b)b.Launch(remote,-1);}
  }
  slow-=Time.unscaledDeltaTime;Time.timeScale=slow>0?.32f:1;
 }
 Packet Write(){
  var p=new Packet{stage=stage,epoch=epoch,input=user};
  if(Guest){user.dash=false;return p;}
  p.left=left;p.right=right;p.round=round;p.clock=timer;p.result=result;p.scale=Time.timeScale;
  if(a){p.a=new Frame(a);p.b=new Frame(b);}
  p.eventId=eventId;p.point=lastPoint;p.force=lastForce;
  return p;
 }
 void Read(Packet p){
  if(!Guest){
   if(p.epoch!=epoch||p.stage!=stage)return;
   bool pending=remote.dash;var kit=remote.kit;remote=p.input;
   remote.dash|=pending;
   if(stage!=Stage.Room)remote.kit=kit;
   if(stage!=Stage.Fight)remote.dash=false;
   return;
  }
  if(p.stage<Stage.Room||p.stage>Stage.Final||!(p.scale>=.3f&&p.scale<=1))throw new System.FormatException();
  remote=p.input;latest=p;timer=p.clock;left=p.left;right=p.right;round=p.round;result=p.result;
  if(epoch!=p.epoch){
   epoch=p.epoch;stage=p.stage;user.ready=user.dash=false;
   if(stage==Stage.Aim||!a&&stage>Stage.Room)Board();
   if(a){p.a.Apply(a,true);p.b.Apply(b,true);}
   if(stage>=Stage.Result){
    scoreFlash=Time.unscaledTime;
    if(a.burst)Scatter(a);if(b.burst)Scatter(b);Won(Finish(a)!=0);
   }
  }
  if(p.eventId!=eventId){Effects(p.point,p.force);eventId=p.eventId;}
  Time.timeScale=p.scale;
 }
}
}

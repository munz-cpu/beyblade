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
 string result="",message="",roomCode="";
 bool practice;
 Pilot pilot=new(),watchPilot=new();
 bool spectating;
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
  LoadCareer();
  cam=Camera.main;

  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=coal;
  cam.fieldOfView=39;

  InitVenue();InitFx();Home();
 }
 void OnDestroy(){
  ResetField();link?.Dispose();Time.timeScale=oldScale;Time.fixedDeltaTime=oldStep;
  ReleaseFx();
 }
 void Clean(){
  if(extras!=null)foreach(var extra in extras)if(extra)extra.gameObject.SetActive(false);
  player.gameObject.SetActive(false);
  opponent.gameObject.SetActive(false);
  display.gameObject.SetActive(false);
  steering=false;user.x=user.z=0;
  ResetField();ResetReplay();a=b=null;preview=null;
  slow=0;Time.timeScale=1;shake=0;ResetShotFx();first=second=default;bannerAt=-10;
 }
 void Home(string note=""){
  link?.Dispose();link=null;latest=null;Clean();LobbyStart();epoch=eventId=0;
  arena=Mathf.Clamp(PlayerPrefs.GetInt(CourtKey),0,courts.Length-1);
  if(tutorial)StopLesson();
  draggingShot=tutorial=locked=rivalLocked=false;pull.Reset();stage=Stage.Menu;message=note;left=right=round=0;remote=default;
  spectating=false;swap=0;user.ready=user.dash=user.special=practice=false;track.gameObject.SetActive(false);
  ShowKit();
 }
 void ShowKit(){
  preview=display;
  display.gameObject.SetActive(true);
  library.Fit(preview,user.kit,rules);
  PlayerPrefs.SetString("flux.kit",JsonUtility.ToJson(user.kit));
 }
 void Connect(bool host){
  try{LobbyStart();link=new Link();link.Left=LeaveSeat;link.Open(roomCode,host);stage=Stage.Room;message="";}
  catch(System.Exception e){Home(e.Message);}
 }
 void Change(Stage s){
  stage=s;epoch++;user.ready=remote.ready=false;user.special=user.dash=remote.dash=remote.special=false;
 }
 Rotor Equip(Kit k,int side){
  var rot=side==1?player:opponent;
  rot.gameObject.SetActive(true);
  rot.Setup(rules,k,new Vector3(0,0,-3.9f*Track.Scale*side),library);
  rot.impact=Hit;
  return rot;
 }
 void Board(){
  ResetShot();
  Clean();LoadVenue(arena);track.gameObject.SetActive(true);
  a=Equip(Guest?remote.kit:user.kit,1);
  if(practice)a.charge=1;
  if(!practice)b=Equip(Guest?user.kit:remote.kit,-1);
 }
 public void Begin(bool solo){
  practice=solo;round=left=right=0;
  if(link==null){
   int type=Random.Range(0,rules.blades.Length);
   remote.kit=new Kit{b=type,r=Random.Range(0,rules.locks.Length),t=Random.Range(0,rules.tips.Length)};
  }
  Next();
 }
 void Next(){
  if(spectating){pilot=new Pilot();watchPilot=new Pilot();}
  gained=roundWinner=0;round++;result="";Change(Stage.Count);timer=3;Board();
  if(link==null){
   remote.mouseShot=false;remote.aim=Random.Range(-18f,18f)*(1-level*.38f);
   remote.power=Random.Range(.65f+level*.13f,1);remote.tilt=Random.Range(2,17);
  }
 }
 void Advance(){
  if(link!=null&&(stage==Stage.Room||free)){OnlineAdvance();return;}
  if(!user.ready||link!=null&&!remote.ready)return;
  switch(stage){
   case Stage.Room:case Stage.Final:Begin(practice);break;

   case Stage.Result:Next();break;
  }
 }
 static int Finish(Rotor r){
  if(!r)return 0;
  if(r.burst)return 2;
  return r.spin<=Rotor.StopSpin?1:0;
 }
 void FixedUpdate(){
  if(Guest||stage!=Stage.Fight)return;
  if(free){FreeStep();return;}
  int x=Finish(a),y=Finish(b);
  if(x+y!=0){
   int f=x!=0?x:y;
   int pts=f;
   bool tie=x*y!=0;
   if(!tie&&!practice){if(x!=0)right+=pts;else left+=pts;}
   result=tie?"DRAW":(f==2?"BURST":"SPIN")+" FINISH"+(practice?"":"   +"+pts);
   if(x!=0)a.spin=0;if(y!=0)b.spin=0;
   a.Freeze();if(b)b.Freeze();
   scoreFlash=Time.unscaledTime;
   Change(practice||Mathf.Max(left,right)>=rules.target?Stage.Final:Stage.Result);
   roundWinner=tie?2:x==0?1:-1;
   if(!spectating)AwardRound();
   Won(spectating||x==0);BeginReplay();return;
  }
  // Sample both approaches before either player changes velocity.
  var rivalInput=b&&link==null?pilot.Think(level,b,a,remote.kit.b,arena,fieldTime,rules):remote;
  var localInput=user;
  if(spectating){
   localInput=watchPilot.Think(level,a,b,user.kit.b,arena,fieldTime,rules);
   localInput.dash=localInput.special=rivalInput.dash=rivalInput.special=false;
  }
  float incomingB=b&&rivalInput.dash?b.Incoming(a,false):-1;
  a.Step(localInput,Time.fixedDeltaTime,b);user.dash=user.special=false;
  if(b){b.Step(rivalInput,Time.fixedDeltaTime,a,incomingB);remote.dash=remote.special=false;}
  FieldStep();
 }
 void Update(){
  if(tutorial)TickLesson();
  if(!spectating&&!WatchingOut)ReadDestination();
  var k=Keyboard.current;
  if(k!=null){
   if(k.escapeKey.wasPressedThisFrame){Home();return;}

   if(!spectating&&!WatchingOut&&stage==Stage.Fight){
    user.special|=k.spaceKey.wasPressedThisFrame;

   }
   if(k.spaceKey.wasPressedThisFrame&&stage>=Stage.Result){
    if(showReplay)SkipReplay();else user.ready=true;
   }
  }
  if(draggingShot&&!tutorial&&stage==Stage.Aim&&Remaining<=0)ReleaseMouse(opened+Ripcord.Window);
  if((tutorial||stage==Stage.Aim)&&!locked&&!draggingShot&&pull.TryRelease(Now,!tutorial&&Remaining<=0))
   CommitShot();
  if(link!=null){
   try{link.Tick(Read,Write);}
   catch(System.Exception e){Home(e.Message);return;}
  }
  if(Guest){
   if(free){if(stage==Stage.Fight)ApplyFree(false);return;}
   if(latest!=null&&a&&stage<Stage.Result){
    latest.a.Apply(a,false);latest.b.Apply(b,false);
   }
   return;
  }
  if(spectating&&stage==Stage.Result&&!showReplay&&Time.unscaledTime-scoreFlash>=2)user.ready=true;
  Advance();
  if(stage==Stage.Count){
   int old=Mathf.CeilToInt(timer);timer-=Time.unscaledDeltaTime;
   if(Mathf.CeilToInt(timer)!=old)Play(timer<=0?Sfx.Go:Sfx.Count,.39f);
   if(timer<=0){
    if(spectating){
     var launch=user;
     launch.aim=Random.Range(-18f,18f)*(1-level*.38f);
     launch.power=Random.Range(.65f+level*.13f,1);launch.tilt=Random.Range(2,17);launch.mouseShot=false;
     Change(Stage.Fight);a.Launch(launch,1);b.Launch(remote,-1);Play(Sfx.Launch,.67f);
    }else{Change(Stage.Aim);OpenShot();}
   }
  }else if(stage==Stage.Aim){if(free)ResolveFree();else ResolveShot();}
  slow-=Time.unscaledDeltaTime;Time.timeScale=slow>0?(PerfectAge<rules.perfectSlowSeconds?.2f:.32f):1;
 }
 Packet Write(){
  var p=new Packet{stage=stage,epoch=epoch,input=user};
  if(Guest){
   if(stage==Stage.Aim&&locked){p.stroke=pull.Path;p.duration=pull.Seconds;p.drag=pull.Drag;}
   user.dash=user.special=false;return p;
  }
  p.arena=arena;p.fieldTime=fieldTime;p.fieldEvent=fieldEvent;p.fieldPoint=fieldPoint;
  p.left=left;p.right=right;p.round=round;p.clock=timer;p.result=result;p.scale=Time.timeScale;
  FillRoster(p);
  if(!free&&a){p.a=new Frame(a);p.b=new Frame(b);}
  p.eventId=eventId;p.point=lastPoint;p.force=lastForce;p.railHit=railHit;p.parryHit=parryHit;p.winner=roundWinner;
  return p;
 }
 void Read(Packet p){
  if(!Guest){
   if(p.epoch!=epoch||p.stage!=stage)return;
   if(stage==Stage.Room){SyncRoom(p.slot,p.input);return;}
   if(free){FreeRead(p);return;}
   if(stage==Stage.Aim){
    if(!rivalLocked&&Now-opened<=Ripcord.Window+.24&&Ripcord.Decode(p,out var shot)){
     shot.Apply(ref remote,true);rivalLocked=true;
    }
    return;
   }
   var previous=remote;var kit=remote.kit;remote=p.input;
   remote.special|=previous.special;
   if(previous.dash){
    remote.dash=true;remote.dashX=previous.dashX;remote.dashZ=previous.dashZ;
   }
   if(stage!=Stage.Room)remote.kit=kit;
   if(stage!=Stage.Fight)remote.dash=remote.special=false;
   return;
  }
  if(p.stage<Stage.Room||p.stage>Stage.Final||!(p.scale>=.2f&&p.scale<=1))throw new System.FormatException();
  if(p.arena<0||p.arena>=courts.Length||!(p.fieldTime>=0&&p.fieldTime<86400))throw new System.FormatException();
  arena=p.arena;ReceiveRoster(p);if(free)return;
  remote=p.input;latest=p;timer=p.clock;left=p.left;right=p.right;round=p.round;result=p.result;
  if(epoch!=p.epoch){
   epoch=p.epoch;stage=p.stage;user.ready=user.dash=user.special=false;
   if(stage==Stage.Count){gained=roundWinner=0;}
   if(stage==Stage.Count||!a&&stage>Stage.Room)Board();
   if(stage==Stage.Aim)OpenShot();
   if(stage==Stage.Fight)shotFeedback=Time.unscaledTime+1.1f;
   if(a){p.a.Apply(a,true);p.b.Apply(b,true);}
   if(stage>=Stage.Result){
    roundWinner=p.winner;
    if(!result.Contains("실격"))AwardRound();
    scoreFlash=Time.unscaledTime;
    Won(roundWinner==-1);
    if(!result.Contains("실격"))BeginReplay();
   }
  }
  fieldTime=p.fieldTime;
  if(fieldEvent!=p.fieldEvent){fieldEvent=p.fieldEvent;if(stage==Stage.Fight)FieldFlash(p.fieldPoint);}
  if(p.eventId!=eventId){Effects(p.point,p.force,p.railHit,p.parryHit);eventId=p.eventId;}
  Time.timeScale=p.scale;
 }
}
}

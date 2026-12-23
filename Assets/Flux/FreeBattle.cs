using UnityEngine;
namespace Flux {
public partial class League {
 const int N=Link.Seats;
 [SerializeField] Rotor[] extras;
 readonly AudioSource[] seatAudio=new AudioSource[N];
 readonly Command[] commands=new Command[N];
 readonly Rotor[] fighters=new Rotor[N];
 readonly int[] waves=new int[N];
 readonly float[] bearings=new float[N],approach=new float[N];
 readonly Rotor[] opponents=new Rotor[N];
 readonly Cue[] cues=new Cue[N];
 readonly bool[] boosts=new bool[N];
 readonly float[] boostStamp=new float[N];
 readonly Vector3[] origins=new Vector3[N];
 Seat[] seats=new Seat[N];
 bool free;
 int localSeat;
 static readonly Color[] tags={new Color32(255,224,60,255),new Color32(255,113,80,255),new Color32(76,209,255,255),new Color32(180,141,255,255),new Color32(103,244,163,255),new Color32(255,132,210,255)};
 Rotor Mine=>free?fighters[localSeat]:Guest?b:a;
 bool ActiveSeat(int i)=>seats[i].joined&&seats[i].outcome==0;
 bool WatchingOut=>free&&!ActiveSeat(localSeat);
 int Joined{
  get{int n=0;foreach(var s in seats)if(s.joined)n++;return n;}
 }
 bool EveryoneReady(){
  for(int i=1;i<N;i++)if(seats[i].joined&&!seats[i].ready)return false;
  return Joined>=2;
 }
 void LobbyStart(){
  free=false;localSeat=0;
  System.Array.Clear(seats,0,N);System.Array.Clear(commands,0,N);
  seats[0].joined=true;seats[0].kit=user.kit;
 }
 void LeaveSeat(int i){
  if(!seats[i].joined)return;
  if(stage!=Stage.Room&&!free)throw new System.Exception("상대가 나갔습니다.");
  if(free&&fighters[i])fighters[i].gameObject.SetActive(false);
  seats[i]=default;commands[i]=default;
  if(stage==Stage.Room){user.ready=false;remote=default;return;}
  if(Joined<2)throw new System.Exception("다른 참가자가 모두 나갔습니다.");
 }
 void SyncRoom(int id,Command input){
  if(!seats[id].joined)user.ready=false;
  seats[id].joined=true;seats[id].kit=input.kit;seats[id].ready=input.ready;
  commands[id]=input;remote=input;
 }
 void OnlineAdvance(){
  if(!user.ready||!EveryoneReady())return;
  if(stage==Stage.Room){
   link.Joinable=false;
   free=Joined>2;
   if(!free){
    for(int i=1;i<N;i++)if(seats[i].joined)remote=commands[i];
    Begin(false);return;
   }
  }
  if(stage==Stage.Room||stage==Stage.Final){
   round=0;
   for(int i=0;i<N;i++)seats[i].points=0;
  }else if(stage!=Stage.Result)return;
  round++;result="";gained=roundWinner=0;
  Change(Stage.Count);timer=3;
  seats[0].kit=user.kit;
  for(int i=0;i<N;i++){
   seats[i].ready=seats[i].launched=false;seats[i].outcome=0;
   commands[i]=new Command{kit=seats[i].kit};
  }
  FreeBoard();
 }
 void FreeBoard(){
  Clean();ResetShot();LoadVenue(arena);track.gameObject.SetActive(true);
  int order=0,count=Joined;
  for(int i=0;i<N;i++){
   fighters[i]=i==0?player:i==1?opponent:extras[i-2];
   var top=fighters[i];
   cues[i]=default;waves[i]=-1;boosts[i]=false;boostStamp[i]=-10;
   if(!seats[i].joined)continue;
   bearings[i]=360f*order++/count;
   var start=Quaternion.Euler(0,bearings[i],0)*Vector3.back*4.68f;
   top.gameObject.SetActive(true);
   seatAudio[i]=top.GetComponent<AudioSource>();
   if(seatAudio[i])seatAudio[i].clip=blueSpin.clip;
   top.Setup(rules,seats[i].kit,start,library);
   top.allowSpinTransfer=launchOnly&&!Guest;
   top.impact=Hit;top.seat=i;
  }
  a=fighters[0];b=Nearest(a);
 }
 Rotor Nearest(Rotor top){
  Rotor best=null;float distance=float.MaxValue;
  for(int i=0;i<N;i++){
   var r=fighters[i];
   if(!ActiveSeat(i)||!r||r==top)continue;
   float d=(r.P-top.P).sqrMagnitude;
   if(d<distance){best=r;distance=d;}
  }
  return best;
 }
 void FreeRead(Packet p){
  int i=p.slot;
  if(!seats[i].joined)return;
  if(stage==Stage.Aim){
   if(!seats[i].launched&&Now-opened<=Ripcord.Window+.24&&Ripcord.Decode(p,out var shot)){
    shot.Apply(ref commands[i],false);seats[i].launched=true;
   }
  }else if(stage==Stage.Fight&&ActiveSeat(i)){
   var prev=commands[i];var input=p.input;
   if(prev.dash){input.dash=true;input.dashX=prev.dashX;input.dashZ=prev.dashZ;}
   input.special|=prev.special;input.kit=seats[i].kit;commands[i]=input;
  }else if(stage>=Stage.Result){
   seats[i].ready=p.input.ready;
   if(p.input.ready)seats[i].kit.tiers=p.input.kit.tiers;
  }
 }
 void ResolveFree(){
  timer=Remaining;seats[0].launched=locked;
  bool all=true;
  foreach(var s in seats)if(s.joined&&!s.launched)all=false;
  if(!all&&Now-opened<Ripcord.Window+.24)return;
  commands[0]=user;Change(Stage.Fight);shotFeedback=Time.unscaledTime+1;
  for(int i=0;i<N;i++){
   if(!seats[i].joined)continue;
   if(!seats[i].launched){Eliminate(i,3);continue;}
   var launch=commands[i];launch.aim+=bearings[i];
   fighters[i].Launch(launch,1);
  }
  CheckFreeEnd();
 }
 void Eliminate(int i,int reason){
  seats[i].outcome=reason;
  var r=fighters[i];r.spin=0;r.Freeze();r.gameObject.SetActive(false);
 }
 void FreeStep(){
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   int finish=Finish(fighters[i]);if(finish!=0)Eliminate(i,finish);
  }
  if(CheckFreeEnd())return;
  commands[0]=user;
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   var r=fighters[i];var other=Nearest(r);
   if(launchOnly)commands[i]=default;
   if(commands[i].dash){
    float dot=-1;
    for(int j=0;j<N;j++)if(j!=i&&ActiveSeat(j)){
     float d=Vector3.Dot((fighters[j].P-r.P).normalized,new Vector3(commands[i].dashX,0,commands[i].dashZ));
     if(d>dot){dot=d;other=fighters[j];}
    }
   }
   opponents[i]=other;approach[i]=r.Incoming(other,false);
  }
  if(arena!=0)fieldTime+=Time.fixedDeltaTime;
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   fighters[i].Step(commands[i],Time.fixedDeltaTime,opponents[i],approach[i],allowRail:!launchOnly);
   commands[i].dash=commands[i].special=false;
   if(arena!=0)Affect(fighters[i],ref waves[i]);
  }
  user.dash=user.special=false;
 }
 bool CheckFreeEnd(){
  int last=-1;
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   if(last>=0)return false;
   last=i;
  }
  if(last>=0){seats[last].points++;fighters[last].Freeze();}
  roundWinner=last+1;result=last<0?"무승부":"P"+(last+1)+"  최후 생존  +1";
  Change(last>=0&&seats[last].points>=rules.target?Stage.Final:Stage.Result);
  for(int i=0;i<N;i++)seats[i].ready=false;
  FreeResult();return true;
 }
 PoseSample lastStanding;
 void FreeResult(){
  if(roundWinner>0){
   var winner=fighters[roundWinner-1];
   if(Guest)winner.finishVelocity=winner.remoteVelocity;
   winner.Pose();lastStanding=new PoseSample(winner);
  }
  bool win=roundWinner==localSeat+1;
  Won(win);scoreFlash=Time.unscaledTime;
  if(seats[localSeat].launched)AwardRound();
 }
 void FillRoster(Packet p){
  seats[0].ready=user.ready;seats[0].kit=user.kit;
  if(stage==Stage.Room||free)p.roster=seats;
  p.free=free;
  if(free)for(int i=0;i<N;i++)if(seats[i].joined)seats[i].state=new Frame(fighters[i]);
 }
 void ReceiveRoster(Packet p){
  if(!p.free&&p.stage!=Stage.Room)return;
  if(p.roster==null||p.roster.Length!=N||p.slot<1||p.slot>=N)throw new System.FormatException("방 버전을 확인하세요.");
  foreach(var seat in p.roster)if(seat.joined&&!seat.kit.Valid)throw new System.FormatException();
  localSeat=p.slot;seats=p.roster;free=p.free;
  if(!free)return;
  if(!seats[localSeat].joined)throw new System.FormatException();
  bool changed=epoch!=p.epoch;
  timer=p.clock;round=p.round;fieldTime=p.fieldTime;result=p.result;roundWinner=p.winner;
  if(changed){
   stage=p.stage;epoch=p.epoch;user.ready=user.dash=user.special=false;
   if(stage==Stage.Count||!a){FreeBoard();gained=0;}
   if(stage==Stage.Aim)OpenShot();
   if(stage==Stage.Fight)shotFeedback=Time.unscaledTime+1;
  }
  ApplyFree(changed);
  if(changed&&stage>=Stage.Result)FreeResult();
  if(fieldEvent!=p.fieldEvent){fieldEvent=p.fieldEvent;if(stage==Stage.Fight)FieldFlash(p.fieldPoint);}
  if(eventId!=p.eventId){eventId=p.eventId;Effects(p.point,p.force,p.railHit,p.parryHit);}
  Time.timeScale=p.scale;
 }
 void ApplyFree(bool snap){
  for(int i=0;i<N;i++){
   var r=fighters[i];
   if(!ActiveSeat(i)){
    if(r.gameObject.activeSelf){seats[i].state.Apply(r,true);Eliminate(i,seats[i].outcome);}
    continue;
   }
   seats[i].state.Apply(r,snap);
  }
 }
 void DrawFree(){
  DrawVenue();FieldView(arena,fieldTime);
  arrow.gameObject.SetActive(stage==Stage.Aim);
  var me=Mine;
  if(stage==Stage.Aim){
   arrow.position=me.P;
   arrow.rotation=Quaternion.Euler(0,bearings[localSeat]+(locked?user.aim:draggingShot?dragPreview.Angle:pull.Angle),0);
  }
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   var r=fighters[i];r.Pose();
   if(stage>=Stage.Result&&i==roundWinner-1)Coast(r,lastStanding,Time.unscaledTime-scoreFlash);
   if(stage!=Stage.Fight)continue;
   r.Blur(cam);r.trail.time=r.Casting?.32f:r.Boosted?.21f:r.spin*.00057f;
   r.trail.startWidth=r.Striking?.92f:r.Boosted?.64f:.13f;
   SignatureFX(r,ref cues[i]);BoostFx(r,tags[i],ref boosts[i],ref boostStamp[i],ref origins[i]);
  }
  var nearest=Nearest(me);b=nearest;
  for(int i=0;i<N;i++)if(ActiveSeat(i)){
   var audio=seatAudio[i];
   if(audio)SpinSound(audio,i==localSeat||fighters[i]==nearest?fighters[i]:null,.012f*i);
  }
  Shader.SetGlobalVector("_FluxContact",WatchingOut?Vector4.zero:new Vector4(me.P.x,me.P.z,0,1));
  Shader.SetGlobalVector("_FluxRival",nearest?new Vector4(nearest.P.x,nearest.P.z,0,1):Vector4.zero);
  shake=Mathf.MoveTowards(shake,0,Time.unscaledDeltaTime*.95f);
  BattleCamera();
 }
 void RosterPanel(){
  Text(65,125,350,link.host?"방 코드  ·  방장":"방 코드",16,muted);
  if(link.code==null){Text(65,171,350,"Relay 연결 중…");return;}
  Text(65,151,220,link.code,30,lemon);
  if(Button(282,152,133,"코드 복사",false,40))GUIUtility.systemCopyBuffer=link.code;
  Text(65,208,350,$"{Joined} / 6     {courts[arena]}     {(launchOnly?"조작 불가":"조작 가능")}",17,lemon);
  for(int i=0;i<N;i++){
   float y=249+i*42;var s=seats[i];
   if(s.joined)Soft(65,y-2,350,36,10,surface);
   Soft(68,y+6,5,20,3,s.joined?tags[i]:rule);
   Text(79,y,255,s.joined?$"P{i+1}   {rules.blades[s.kit.b].name}"+(i==localSeat?"  (나)":""):"빈자리",17,s.joined?paper:muted);
   if(s.joined){
    bool ready=i==localSeat?user.ready:s.ready;
    Text(317,y,100,ready?"준비 완료":"대기",16,ready?lemon:muted,true);
   }
  }
  if(link.Live&&Joined>=2&&seats[localSeat].joined){
   string label=link.host?"경기 시작":"준비";
   if(Button(65,514,350,user.ready?"준비 취소":label,true))user.ready=!user.ready;
   if(link.host)Text(65,566,350,"모두 준비하면 시작합니다",15,muted);
  }else Text(65,518,350,"다른 참가자를 기다리는 중",17,muted);
 }
 void FreeHud(float scale){
  if(stage>=Stage.Result){
   Results();
  }else{
   ArenaNotice();
   int col=0;
   for(int i=0;i<N;i++)if(seats[i].joined){
    float x=640-Joined*56+col++*112;
    Soft(x,12,108,38,13,panel);
    Text(x,14,108,$"P{i+1}  "+(ActiveSeat(i)?seats[i].points+"점":"탈락"),17,ActiveSeat(i)?tags[i]:muted,true);
    if(i==localSeat)Box(x,49,108,3,tags[i]);
    if(!ActiveSeat(i))continue;
    var pt=UiPoint(cam.WorldToScreenPoint(fighters[i].model.position+Vector3.up*.65f));
    Soft(pt.x-21,pt.y-48,42,25,12,coal);
    Text(pt.x-21,pt.y-50,42,i==localSeat?"나":"P"+(i+1),15,tags[i],true);
    if(stage==Stage.Fight)DamageTag(fighters[i],cues[i]);
   }
   if(stage==Stage.Count||stage==Stage.Aim)DrawShot();
   else if(WatchingOut){
    Hint(432,604,416,seats[localSeat].outcome==3?"발사 실격  ·  관전 중":"탈락  ·  관전 중",20,paper,true);
   }else if(!launchOnly){
    DrawDestination(scale);DrawParry(scale);ArtHud(Mine);
    Text(982,601,270,Mine.cd>0?$"돌진   {Mine.cd:F1}초":"우클릭   돌진 · 패링",17,paper,true);
   }
  }
  
  if(Button(1107,665,137,"Esc   메뉴",false,38))Home();
 }
}
}

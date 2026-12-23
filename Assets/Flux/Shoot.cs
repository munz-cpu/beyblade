using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace Flux {
public partial class League {
 readonly Ripcord pull=new();
 bool tutorial,locked,rivalLocked;

 double opened;
 float shotFeedback;
 static double Now=>Time.realtimeSinceStartupAsDouble;
 float Remaining=>Mathf.Max(0,Ripcord.Window-(float)(Now-opened));
 void OnEnable()=>InputSystem.onEvent+=Listen;
 void OnDisable(){
  InputSystem.onEvent-=Listen;
  RawShotEvents(false);
 }

 // Read individual press timestamps so a fast pass between frames still counts.
 void Listen(InputEventPtr e,InputDevice device){
  if((!tutorial&&stage!=Stage.Aim)||locked)return;
  if(!e.IsA<StateEvent>()&&!e.IsA<DeltaStateEvent>())return;
  if(!tutorial&&(e.time<opened||e.time>opened+Ripcord.Window))return;
  if(device is Mouse mouse){ListenMouse(mouse,e);return;}
  if(!(device is Keyboard)||draggingShot)return;
  // Keyboard state reports can contain several new presses in hardware scan order.
  // Process the upper rows first even if the bottom key appears first in the report.
  ulong pressed=0;
  foreach(var control in e.EnumerateChangedControls(device)){
   if(!(control is KeyControl key)||key.ReadValueFromEvent(e)<.5f)continue;
   int index=Ripcord.Index(key.keyCode);
   if(index>=0)pressed|=1UL<<index;
  }
  for(int i=0;pressed!=0;pressed>>=1,i++){
   if((pressed&1)==0)continue;
   if(tutorial)keyLesson=true;
   bool done=pull.Press(Ripcord.Grid[i],e.time);
   if(tutorial&&watching&&pull.Path.Length>0)StopLesson();
   if(!done)continue;
   CommitShot();
   if(locked)break;
  }
 }
 void CommitShot(){
  Play(Sfx.Launch,.32f+.45f*pull.Power);
  if(tutorial)return;
  pull.Apply(ref user,Guest&&!free);locked=true;

 }
 void ResetShot(){
  draggingShot=locked=rivalLocked=false;
  pull.Reset();dragPreview.Reset();shotFeedback=0;
 }
 void OpenShot(){
  RawShotEvents(true);ResetShot();opened=Now;
  user.aim=0;user.power=0;user.tilt=0;
  timer=Ripcord.Window;
 }
 void ResolveShot(){
  timer=Remaining;
  if(locked&&(link==null||rivalLocked)){
   Change(Stage.Fight);shotFeedback=Time.unscaledTime+1.1f;
   a.Launch(user,1);if(b)b.Launch(remote,-1);
   return;
  }
  if(timer>0)return;
  // Allow a bounded transit time for an already completed guest stroke.
  if(link!=null&&!rivalLocked&&Now-opened<Ripcord.Window+.24)return;
  bool both=link!=null&&!locked&&!rivalLocked;
  if(!practice&&!both){if(locked)left++;else right++;}
  result=both?"양측 실격   /   DRAW":practice?"시간 초과   /   실격":
    (locked?"GOLD":"BLUE")+"   실격   /   상대 +1";
  roundWinner=both?2:locked?1:-1;
  scoreFlash=Time.unscaledTime;
  Change(practice||Mathf.Max(left,right)>=rules.target?Stage.Final:Stage.Result);
  Won(locked);
 }
 string Readout(){
  string direction=pull.Angle==0?"직진":pull.Angle>0?"오른쪽":"왼쪽";
  if(pull.MouseShot)return (pull.Reverse?"반시계   ":"시계   ")+$"{direction}   {Mathf.Abs(pull.Angle):0}°      파워 {pull.Power:P0}";
  return $"{direction}   {Mathf.Abs(pull.Angle):0}°   {pull.CountedKeys}키   {pull.Seconds:0.00}초   파워 {pull.Power:P0}";
 }
 void DrawShot()=>ShotOverlay();
 bool watching,stepping;
 double nextStep;
 // Some editor backends prepare frame zero but leave silent video paused.
 void TickLesson(){
  if(!watching||!demo||!demo.isPrepared||demo.frameCount==0)return;
  if(demo.isPlaying){
   stepping=false;nextStep=Now+.18;return;
  }
  if(Now<nextStep)return;
  double interval=1.0/demo.frameRate;
  if(!stepping){stepping=true;nextStep=Now;}
  if(demo.frame+1>=(long)demo.frameCount)demo.frame=0;
  else if(demo.canStep)demo.StepForward();
  else demo.frame++;
  nextStep=System.Math.Max(nextStep+interval,Now);
 }
 UnityEngine.Video.VideoPlayer demo;
 void WatchLesson(){
  RawShotEvents(true);tutorial=true;keyLesson=false;draggingShot=false;locked=false;pull.Reset();StopLesson();
 }
 void KeyboardLesson(){
  keyLesson=true;draggingShot=false;pull.Reset();watching=true;
  demo=GetComponent<UnityEngine.Video.VideoPlayer>();
  if(!demo||!demo.clip){watching=false;return;}
  demo.Stop();stepping=false;nextStep=Now+.25;demo.Play();
 }
 void StopLesson(){
  if(demo)demo.Stop();
  watching=false;
 }
 void Lesson(){
  Box(108,18,1064,684,coal);
  Text(140,40,414,"슛 연습",32,paper);
  if(Tab(738,46,200,"마우스",!keyLesson)&&keyLesson)WatchLesson();
  if(Tab(938,46,200,"키보드",keyLesson)&&!keyLesson)KeyboardLesson();
  if(!keyLesson)MouseLesson();
  else{
   Text(140,97,1000,"0.1초 기준    2키 50%     3키 75%     4키 이상 100%",17,muted);
   var screen=new Rect(140,143,1000,400);
   if(watching&&demo&&demo.texture)GUI.DrawTexture(screen,demo.texture,ScaleMode.ScaleToFit,false);
   else if(watching)Text(140,320,1000,"시범 준비 중",23,lemon,true);
   else LiveKeys();
  }
  Text(140,554,1000,keyLesson?"위에서 아래로 2키 이상 쓸어내리세요. 마지막 줄이 빠져도 발사됩니다.":"실전에서는 2초 안에 발사하세요. 화면 높이의 약 3분의 1을 0.16초 안에 당기면 최대 출력입니다.",17,muted,true);
  if(Button(140,615,190,"메인 메뉴")){Home();return;}
  if(keyLesson&&Button(348,615,208,"시범 다시 보기"))KeyboardLesson();
  if(Button(597,615,240,watching?"직접 따라 하기":"다시 연습")){
   StopLesson();pull.Reset();draggingShot=false;
  }
  if(Button(874,615,266,"실전 연습",true)){StopLesson();draggingShot=tutorial=false;Begin(true);}
 }
 void LiveKeys(){
  Box(140,143,1000,400,coal);
  Text(155,164,970,pull.Complete?Readout():pull.Path.Length>0?"한 키 더 입력하세요!":"강조된 구역에서 자유롭게 연습하세요.",21,muted,true);
  for(int i=0;i<Ripcord.Grid.Length;i++){
   char key=Ripcord.Grid[i];
   float x=200+(i%10+Ripcord.Offset(i/10))*77,y=224+(i/10)*72;
   bool lit=pull.Path.IndexOf(key)>=0;
   Box(x,y,68,60,lit?lemon:Ripcord.InZone(i)?rule:surface);
   Text(x,y+9,68,key.ToString(),24,lit?panel:Color.white,true);
  }
  Box(200,518,855*pull.Power,6,lemon);
 }
}
}

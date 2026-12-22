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
 void OnDisable()=>InputSystem.onEvent-=Listen;

 // Read individual press timestamps so a fast pass between frames still counts.
 void Listen(InputEventPtr e,InputDevice device){
  if(!(device is Keyboard)||(!tutorial&&stage!=Stage.Aim)||locked)return;
  if(!e.IsA<StateEvent>()&&!e.IsA<DeltaStateEvent>())return;
  if(!tutorial&&(e.time<opened||e.time>opened+Ripcord.Window))return;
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
   bool done=pull.Press(Ripcord.Grid[i],e.time);
   if(tutorial&&watching&&pull.Path.Length>0)StopLesson();
   if(!done)continue;
   CommitShot();
   if(locked)break;
  }
 }
 void CommitShot(){
  if(tutorial){Tone(.38f,.85f+pull.Power);return;}
  pull.Apply(ref user,Guest);locked=true;
  Tone(.5f,1+pull.Power);
 }
 void OpenShot(){
  opened=Now;pull.Reset();locked=rivalLocked=false;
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
  scoreFlash=Time.unscaledTime;
  Change(practice||Mathf.Max(left,right)>=rules.target?Stage.Final:Stage.Result);
  Won(locked);
 }
 string Readout(){
  string direction=pull.Angle==0?"직진":pull.Angle>0?"오른쪽":"왼쪽";
  return $"{direction}   {Mathf.Abs(pull.Angle):0}°   {pull.CountedKeys}키   {pull.Seconds:0.00}초   파워 {pull.Power:P0}";
 }
 void DrawShot(){
  bool count=stage==Stage.Count;
  Box(404,226,472,218,panel);
  string title=count?Mathf.CeilToInt(timer).ToString():locked?"LOCKED":Remaining<=0?"TIME":"SHOOT";
  Text(404,238,472,title,49,cyan,true);
  Text(404,312,472,count?"편한 키에 손을 올려 두세요":locked?Readout():$"{Remaining:0.00}초    {pull.Path}",22,gold,true);
  Text(404,362,472,"2키부터 자동 발사 · 4키로 최대 출력",17,Color.white,true);
  Text(404,398,472,locked?"상대 발사 대기 중":"SHOOT 후 2초 안에 쓱 내리세요",16,cyan,true);
  Box(404,444,472*(count?1:Remaining/Ripcord.Window),6,gold);
 }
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
  tutorial=true;locked=false;pull.Reset();watching=true;
  demo=GetComponent<UnityEngine.Video.VideoPlayer>();
  if(!demo||!demo.clip){watching=false;return;}
  demo.Stop();stepping=false;nextStep=Now+.25;demo.Play();
 }
 void StopLesson(){
  if(demo)demo.Stop();
  watching=false;
 }
 void Lesson(){
  Box(108,18,1064,684,panel);Box(108,18,1064,4,cyan);
  Text(140,37,610,"RIPCORD   /   슛 튜토리얼",29,cyan);
  Text(805,44,335,watching?"자동 재생    /    키를 눌러 따라 하기":"직접 연습    /    시간 제한 없음",17,gold,true);
  Text(140,91,1000,"아래로 빠르게 쓱!  0.1초 기준 2키 50% · 3키 75% · 4키 이상 100%",18);
  var screen=new Rect(140,143,1000,400);
  if(watching&&demo&&demo.texture)GUI.DrawTexture(screen,demo.texture,ScaleMode.ScaleToFit,false);
  else if(watching)Text(140,320,1000,"시범 준비 중",23,cyan,true);
  else LiveKeys();
  Text(140,554,1000,"2초 안에 2키 이상 입력하세요. 맨 아래 줄에 닿지 않아도 손을 멈추면 발사됩니다.",18,Color.white,true);
  if(Button(140,615,224,"메인 메뉴")){Home();return;}
  if(Button(382,615,220,"시범 다시 보기"))WatchLesson();
  if(Button(620,615,236,watching?"직접 따라 하기":"입력 지우기")){
   StopLesson();pull.Reset();
  }
  if(Button(874,615,266,"실전 연습   /   2초",true)){StopLesson();tutorial=false;Begin(true);}
 }
 void LiveKeys(){
  Box(140,143,1000,400,new Color(.035f,.086f,.15f));
  Text(155,164,970,pull.Complete?Readout():pull.Path.Length>0?"한 키 더 입력하세요!":"강조된 구역에서 자유롭게 연습하세요.",21,gold,true);
  for(int i=0;i<Ripcord.Grid.Length;i++){
   char key=Ripcord.Grid[i];
   float x=200+(i%10+Ripcord.Offset(i/10))*77,y=224+(i/10)*72;
   bool lit=pull.Path.IndexOf(key)>=0;
   Box(x,y,68,60,lit?cyan:Ripcord.InZone(i)?new Color(.12f,.36f,.42f):new Color(.12f,.22f,.33f));
   Text(x,y+9,68,key.ToString(),24,lit?panel:Color.white,true);
  }
  Box(200,518,855*pull.Power,6,cyan);
 }
}
}

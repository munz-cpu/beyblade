using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Flux {
public partial class League {
 bool reverseDrag,draggingShot,keyLesson,restoreMerging;
 Mouse shotMouse;
 // The first down and move can otherwise be merged into one cursor position.
 void RawShotEvents(bool active){
  var settings=InputSystem.settings;
  if(active&&!settings.disableRedundantEventsMerging){
   restoreMerging=true;settings.disableRedundantEventsMerging=true;
  }else if(!active&&restoreMerging){
   settings.disableRedundantEventsMerging=false;restoreMerging=false;
  }
 }
 double dragStart;
 Vector2 originPixel,tipPixel;
 readonly Ripcord dragPreview=new();
 float UIScale=>Mathf.Min(Screen.width/1280f,Screen.height/720f);
 Vector2 UiPoint(Vector2 pixel)=>new Vector2(640+(pixel.x-Screen.width*.5f)/UIScale,360+(Screen.height*.5f-pixel.y)/UIScale);
 Vector2 PullVector=>new Vector2(tipPixel.x-originPixel.x,originPixel.y-tipPixel.y)/Mathf.Max(1,Screen.height);

 void ListenMouse(Mouse mouse,InputEventPtr e){
  if(tutorial&&keyLesson||draggingShot&&shotMouse!=mouse)return;
  if(!draggingShot){
   bool Pressed(UnityEngine.InputSystem.Controls.ButtonControl button)=>
    !button.isPressed&&button.ReadValueFromEvent(e,out float value)&&value>=.5f;
   if(Pressed(mouse.leftButton))reverseDrag=false;
   else if(Pressed(mouse.rightButton))reverseDrag=true;
   else return;
  }
  var button=reverseDrag?mouse.rightButton:mouse.leftButton;
  if(!button.ReadValueFromEvent(e,out float down))return;
  if(!mouse.position.ReadValueFromEvent(e,out Vector2 pixel))pixel=mouse.position.ReadValue();
  if(!draggingShot){

   var local=UiPoint(pixel);
   if(tutorial&&!new Rect(140,143,1000,400).Contains(local))return;
   if(!tutorial&&new Rect(1107,665,137,38).Contains(local))return;
   if(tutorial)StopLesson();
   shotMouse=mouse;draggingShot=true;dragStart=e.time;originPixel=pixel;dragPreview.Reset();
  }
  tipPixel=pixel;
  if(down<.5f)ReleaseMouse(e.time);
 }
 void ReleaseMouse(double time){
  draggingShot=false;
  if(pull.SetDrag(PullVector,Mathf.Min(Ripcord.Window,(float)(time-dragStart)),reverseDrag))CommitShot();
 }
 void DrawPull(Vector2 from,Vector2 to){
  var delta=to-from;
  if(delta.sqrMagnitude<9)return;
  Vector2 along=delta.normalized;
  Vector2 side=new Vector2(along.y,-along.x);
  Line(from.x,from.y,to.x,to.y,8,coal);
  Line(from.x,from.y,to.x,to.y,4,lemon);
  Box(from.x-6,from.y-6,12,12,lemon);
  for(int s=-1;s<=1;s+=2){
   Vector2 wing=to-along*17+side*(s*12);
   Line(wing.x,wing.y,to.x,to.y,5,lemon);
  }
 }
 void DrawMouseShot(){
  if(!draggingShot)return;
  var origin=UiPoint(originPixel);
  var tip=UiPoint(tipPixel);
  Line(origin.x,origin.y,tip.x,tip.y,4,muted);
  Box(origin.x-5,origin.y-5,10,10,paper);
  Box(tip.x-6,tip.y-6,12,12,lemon);
  dragPreview.Reset();
  dragPreview.SetDrag(PullVector,Mathf.Clamp((float)(Now-dragStart),0,Ripcord.Window));
  if(dragPreview.Complete&&!tutorial){
   var top=Mine;
   float rad=dragPreview.Angle*Mathf.Deg2Rad;
   var start=UiPoint(cam.WorldToScreenPoint(top.transform.position+Vector3.up*.55f));
   if(free)rad+=bearings[localSeat]*Mathf.Deg2Rad;
   var dir=new Vector2(Mathf.Sin(rad),(Guest&&!free?1:-1)*Mathf.Cos(rad));
   DrawPull(start,start+dir*(46+142*dragPreview.Power));
  }
  float x=tutorial?730:440,y=tutorial?320:575;
  Box(x,y,400,78,panel);
  string angle=dragPreview.Angle==0?"직진":(dragPreview.Angle>0?"오른쪽 ":"왼쪽 ")+Mathf.Abs(dragPreview.Angle).ToString("0")+"°";
  Text(x+20,y+9,360,dragPreview.Complete?angle+"     "+dragPreview.Power.ToString("P0")+(reverseDrag?"    반시계":"    시계"):"아래로 더 당기세요",20,paper,true);
  Box(x+18,y+56,364,7,rule);
  Box(x+18,y+56,364*dragPreview.Power,7,lemon);
 }
 void ShotDial(float fill){
  if(Event.current.type!=EventType.Repaint)return;
  GUI.DrawTexture(new Rect(558,278,164,164),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,panel,0,82);
  var saved=GUI.matrix;
  var center=saved*Matrix4x4.Translate(new Vector3(640,360));
  for(int i=0;i<60;i++){
   GUI.matrix=center*Matrix4x4.Rotate(Quaternion.Euler(0,0,i*6));
   Box(-2,-79,4,i%5==0?10:6,i<fill*60?lemon:rule);
  }
  GUI.matrix=saved;
 }
 void ShotOverlay(){
  bool count=stage==Stage.Count;
  float fraction=count?timer-Mathf.Ceil(timer)+1:Remaining/Ripcord.Window;
  if(count||!draggingShot&&!locked){
   ShotDial(fraction);
   if(count)Text(563,306,154,Mathf.CeilToInt(timer).ToString(),79,paper,true);
   else if(pull.Path.Length>0)Text(566,336,148,pull.Path,21,paper,true);
   else{
    Text(563,304,154,"SHOOT",23,paper,true);
    DrawPull(new Vector2(640,353),new Vector2(640,380+26*Mathf.Repeat((float)(Now-opened)*2,1)));
   }
  }
  if(launchOnly&&stage==Stage.Count)Text(385,562,510,"조작 불가   ·   직접 슛한 뒤 경기를 지켜보세요",18,paper,true);
  if(draggingShot){DrawMouseShot();return;}
  if(!count){
   Box(522,16,236,51,panel);
   Text(522,22,236,locked?"상대 대기 중":Remaining.ToString("0.00")+"초",22,lemon,true);
  }
  string hint=locked?Readout():pull.Path.Length>0?"2키부터 발사 · 4키로 최대 출력":"아래로 당기기   ·   좌클릭 시계 / 우클릭 반시계";
  Box(393,615,494,60,panel);
  Text(393,627,494,hint,19,paper,true);
  if(count)Text(29,645,273,"키보드 슛도 가능해요",17,muted);
 }
 void MouseLesson(){
  Box(140,143,1000,400,coal);
  if(!draggingShot){
   float t=Mathf.Repeat(Time.unscaledTime*.51f,1);
   float f=Mathf.SmoothStep(0,1,(t-.18f)/.32f);
   Vector2 start=new Vector2(404,222),end=start+new Vector2(76,232)*f;
   Line(start.x,start.y,end.x,end.y,4,muted);
   DrawPull(start,start+(start-end)*.29f);
   Box(end.x-18,end.y-14,36,53,paper);
   bool reverse=Mathf.Repeat(Time.unscaledTime*.51f,2)>=1;
   Box(end.x-15,end.y-11,14,21,!reverse&&t<.55f?lemon:muted);
   Box(end.x+1,end.y-11,14,21,reverse&&t<.55f?lemon:muted);
   Text(670,224,408,"좌클릭 시계 방향  /  우클릭 반시계 방향",21,paper);
   Text(670,285,425,"길고 빠르게 내릴수록 강해집니다.",18,muted);
   Text(670,324,425,"오른쪽 아래로 당기면 왼쪽 위로 나갑니다.",18,muted);
   Text(670,396,440,pull.MouseShot?Readout():"여기서 직접 드래그해 보세요",20,lemon);
  }else DrawMouseShot();
 }
}
}

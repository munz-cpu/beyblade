using UnityEngine;
namespace Flux {
public partial class League {
 // Radix Colors dark: Sand 1/3/4/6/11/12, Yellow 9, Tomato 11.
 static readonly Color coal=new Color32(17,17,16,255), surface=new Color32(34,34,33,255),
  hoverFill=new Color32(42,42,40,255), rule=new Color32(59,58,55,255),
  muted=new Color32(181,179,173,255), paper=new Color32(238,238,236,255),
  lemon=new Color32(255,230,41,255), coral=new Color32(255,151,125,255);
 void Line(float x,float y,float endX,float endY,float width,Color color){
  var saved=GUI.matrix;
  var vector=new Vector2(endX-x,endY-y);
  GUI.matrix=saved*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,Mathf.Atan2(vector.y,vector.x)*Mathf.Rad2Deg),Vector3.one);
  Box(0,-width*.5f,vector.magnitude,width,color);
  GUI.matrix=saved;
 }
 void Wordmark(){
  if(Event.current.type!=EventType.Repaint)return;
  var saved=GUI.matrix;
  var m=Matrix4x4.Translate(new Vector3(87,75));
  m.m01=-.24f;
  GUI.matrix=saved*m;
  Box(0,0,22,82,paper);Box(0,0,72,18,paper);Box(0,33,59,16,paper);
  Box(80,0,22,82,paper);Box(80,64,60,18,paper);
  Box(148,0,22,82,paper);Box(199,0,22,82,paper);Box(148,64,73,18,paper);
  // Two opposed diagonals with flat terminals.
  m.m01=.48f;GUI.matrix=saved*m;Box(232,0,26,82,lemon);
  m.m01=-.96f;GUI.matrix=saved*m;Box(291,0,26,82,lemon);
  GUI.matrix=saved;
 }
 bool Tap(Rect rect){
  if(!GUI.Button(rect,GUIContent.none,GUIStyle.none))return false;
  Play(Sfx.Menu,.19f);return true;
 }
 bool Tab(float x,float y,float w,string name,bool selected,float height=40){
  var rect=new Rect(x,y,w,height);
  bool hover=rect.Contains(Event.current.mousePosition);
  if(hover)Box(x,y,w,height,hoverFill);
  Text(x,y+(height-33)/2,w,name,18,selected?lemon:hover?paper:muted,true);
  Box(x,y+height-2,w,2,selected?lemon:rule);
  return Tap(rect);
 }
 bool Route(float y,string name,bool main=false){
  var rect=new Rect(65,y,352,59);
  bool hover=rect.Contains(Event.current.mousePosition);
  var color=main?coal:hover?lemon:paper;
  if(main)Box(65,y,352,59,hover?paper:lemon);
  else Box(65,y+58,352,1,rule);
  Text(main?85:66,y+10,282,name,23,color);
  float x=hover?390:385;
  if(main)Line(x-23,y+30,x+7,y+30,3,color);
  Line(x,y+22,x+8,y+30,2.6f,color);Line(x+8,y+30,x,y+38,2.6f,color);
  return Tap(rect);
 }
 void MainNavigation(){
  Wordmark();
  Text(65,201,126,"AI 난이도",17,muted);
  for(int i=0;i<3;i++)if(Tab(182+i*79,195,79,difficulties[i],level==i))level=i;
  if(Route(255,"AI 대전 시작",true))Begin(false);
  if(Route(324,"온라인 대전")){stage=Stage.Room;message="";}
  if(Route(383,"연습 경기"))Begin(true);
  if(Route(442,"기어 · 도색 · 스킬"))Workshop();
  Box(65,513,352,43,surface);
  Box(65,513,5,43,colors[arena]);
  Text(84,517,240,"경기장     "+courts[arena],18,paper);
  Text(345,517,66,"변경",17,lemon,true);
  if(Tap(new Rect(65,513,352,43)))SelectCourt(true);
  Box(65,560,352,1,rule);
  Text(65,568,445,string.IsNullOrEmpty(message)?ruleText:message,16,string.IsNullOrEmpty(message)?muted:coral);

  if(Button(59,622,137,"슛 튜토리얼"))WatchLesson();
  if(Button(209,622,85,"설정"))stage=Stage.Options;
 }
 static readonly string[] difficulties={"쉬움","보통","어려움"};
 string ruleText=>rules.target+"점 선취     회전 정지 1점     버스트 2점";
 void Caption(){
  var visible=user.kit;
  if(stage==Stage.Garage)visible.Select(slot,selected);
  float center=640+(cam.WorldToScreenPoint(Vector3.right*(.53f*viewZoom)+Vector3.up*.49f).x-Screen.width*.5f)/Mathf.Min(Screen.width/1280f,Screen.height/720f);
  center=Mathf.Min(center,926);
  Text(center-237,557,474,rules.blades[visible.b].name.ToUpperInvariant(),31,paper,true);
  Text(center-237,605,474,rules.locks[visible.r].name+"   +   "+rules.tips[visible.t].name,19,muted,true);
  Text(center-237,651,474,"드래그로 회전     휠로 확대·축소",15,muted,true);
  InspectPart();
 }
}
}

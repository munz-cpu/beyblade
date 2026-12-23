using UnityEngine;
namespace Flux {
public partial class League {
 static readonly Color coal=new Color32(10,15,26,255),surface=new Color32(29,39,58,255),
  hoverFill=new Color32(44,59,84,255),rule=new Color32(52,66,87,255),
  muted=new Color32(163,179,202,255),paper=new Color32(242,247,255,255),
  lemon=new Color32(106,251,214,255),coral=new Color32(255,137,114,255);
 Mesh studioQuad;
 Material studio;
 void Showroom(){
  if(!studio)studio=Resources.Load<Material>("Showroom");
  if(!studioQuad)studioQuad=Resources.GetBuiltinResource<Mesh>("Quad.fbx");
  if(studio&&studioQuad)Graphics.DrawMesh(studioQuad,Matrix4x4.identity,studio,0,cam,0,null,UnityEngine.Rendering.ShadowCastingMode.Off,false);
 }
 void Soft(float x,float y,float w,float h,float radius,Color color){
  if(w<=0||h<=0||Event.current.type!=EventType.Repaint)return;
  // Rounded textures use the explicit tint instead of GUI.color.
  if(stage<=Stage.Room)color.a*=GUI.color.a;
  GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,Mathf.Min(radius,Mathf.Min(w,h)/2));
 }
 readonly System.Collections.Generic.Dictionary<Rect,float> highlightsUI=new();
 float Highlight(Rect rect){
  highlightsUI.TryGetValue(rect,out float amount);
  if(Event.current.type==EventType.Repaint){
   float goal=rect.Contains(Event.current.mousePosition)?1:0;
   amount=Mathf.MoveTowards(amount,goal,Time.unscaledDeltaTime*8);
   highlightsUI[rect]=amount;
  }
  return Mathf.SmoothStep(0,1,amount);
 }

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
  var m=Matrix4x4.Translate(new Vector3(89,59));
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
  Play(Sfx.Press,.38f);return true;
 }
 bool Tab(float x,float y,float w,string name,bool selected,float height=40){
  var rect=new Rect(x,y,w,height);
  float t=Highlight(rect);
  Soft(x+1,y,w-3,height,11,selected?new Color32(31,66,72,255):Color.Lerp(new Color(0,0,0,0),hoverFill,t));
  Text(x,y+(height-32)/2,w-2,name,17,selected?lemon:Color.Lerp(muted,paper,t),true);
  return Tap(rect);
 }
 void Chevron(float x,float y,Color c){
  Line(x,y-6,x+6,y,2.3f,c);Line(x+6,y,x,y+6,2.3f,c);
 }
 bool Route(float y,string name,int kind){
  var rect=new Rect(65,y,352,58);
  float t=Highlight(rect);
  bool main=kind==0;
  float lift=t*2;
  if(main)Soft(69,y+6,344,57,19,new Color(.12f,.87f,.74f,.12f));
  Soft(65,y-lift,352,58,17,main?Color.Lerp(lemon,paper,t):Color.Lerp(surface,hoverFill,t));
  Color ink=main?coal:paper,accent=main?coal:lemon;
  float cx=96,cy=y+29-lift;
  if(main){
   Line(cx-6,cy-10,cx+9,cy,3,ink);
   Line(cx+9,cy,cx-6,cy+10,3,ink);
   Line(cx-6,cy+10,cx-6,cy-10,3,ink);
  }else if(kind==1){
   Soft(cx-9,cy-10,12,12,6,accent);
   Soft(cx-13,cy+4,20,8,4,accent);
   Soft(cx+5,cy-8,8,8,4,muted);
   Soft(cx+9,cy+4,7,7,3,muted);
   Text(271,cy-15,90,"2–6인",15,muted,true);
  }else{
   for(int j=0;j<3;j++){
    float yy=cy-9+j*9;
    Soft(cx-12,yy-1,24,2,1,muted);
    Soft(cx+(j==1?3:-8),yy-3,6,6,3,accent);
   }
  }
  Text(123,cy-19,199,name,22,ink);
  Chevron(382+t*5,cy,ink);
  return Tap(rect);
 }
 void ControlMode(float y){
  Text(66,y,111,"대전 방식",17,muted);
  if(Tab(178,y,113,"조작 가능",!preferLaunchOnly,38))preferLaunchOnly=false;
  if(Tab(291,y,127,"조작 불가",preferLaunchOnly,38))preferLaunchOnly=true;
 }
 int menuPage=-1;
 float menuStart;
 Matrix4x4 menuBase;
 Color menuTint;
 bool menuEnabled;
 void BeginMenu(){
  int page=picking?10:stage==Stage.Room&&link!=null?11:(int)stage;
  if(menuPage!=page){
   menuPage=page;menuStart=Time.unscaledTime;
   highlightsUI.Clear();
  }
  menuBase=GUI.matrix;menuTint=GUI.color;menuEnabled=GUI.enabled;
 }
 // Translate the IMGUI group for every event so hit tests travel with the artwork.
 void MenuPart(float delay,float x=-32,float y=0){
  float t=Mathf.Clamp01((Time.unscaledTime-menuStart-delay)/.32f);
  float offset=1-Rise(t);
  GUI.matrix=menuBase*Matrix4x4.Translate(new Vector3(x*offset,y*offset));
  var tint=menuTint;
  tint.a*=Mathf.SmoothStep(0,1,t*1.55f);
  GUI.color=tint;
  GUI.enabled=menuEnabled&&t>.12f;
 }
 void EndMenu(){
  GUI.matrix=menuBase;GUI.color=menuTint;GUI.enabled=menuEnabled;
 }
 void MainNavigation(){
  MenuPart(0,-48,0);
  Wordmark();
  MenuPart(.035f);
  Text(66,179,116,"AI 난이도",17,muted);
  for(int i=0;i<3;i++)if(Tab(178+i*80,176,80,difficulties[i],level==i,38))level=i;
  ControlMode(220);
  MenuPart(.065f,-44,6);
  if(Route(267,"AI 대전 시작",0)){launchOnly=preferLaunchOnly;Begin(false);}
  MenuPart(.095f,-44,6);
  if(Route(332,"온라인 대전",1)){stage=Stage.Room;message="";}
  MenuPart(.125f,-44,6);
  if(Button(65,397,352,"연습 경기",false,44))Begin(true);
  MenuPart(.155f,-44,6);
  if(Route(449,"기어와 도색",2))Workshop();
  MenuPart(.185f);
  var map=new Rect(65,514,352,49);
  float t=Highlight(map);
  Soft(65,514,352,49,14,Color.Lerp(coal,surface,t));
  Soft(77,530,15,15,8,colors[arena]);
  Text(104,522,96,"경기장",17,muted);
  Text(185,521,121,courts[arena],18,paper);
  Text(329,522,72,"변경",17,lemon,true);
  if(Tap(map))SelectCourt(true);
  Text(66,570,408,string.IsNullOrEmpty(message)?preferLaunchOnly?"슛만 가능해요. 반대 회전 충돌 시 느린 쪽이 흡수해요.":ruleText:message,15,string.IsNullOrEmpty(message)?muted:coral);
  MenuPart(.21f,0,18);
  if(Button(65,619,170,"슛 튜토리얼",false,44))WatchLesson();
  if(Button(247,619,170,"설정",false,44))stage=Stage.Options;
 }

 static readonly string[] difficulties={"쉬움","보통","어려움"};
 string ruleText=>rules.target+"점 선취     회전 정지 1점     버스트 2점";
 void Caption(){
  var visible=user.kit;
  if(stage==Stage.Garage)visible.Select(slot,selected);
  float center=640+(cam.WorldToScreenPoint(Vector3.right*(.53f*viewZoom)+Vector3.up*.49f).x-Screen.width*.5f)/Mathf.Min(Screen.width/1280f,Screen.height/720f);
  center=Mathf.Min(center,926);
  if(stage==Stage.Garage&&!painting)Specs(center,selected);
  else{
   Text(center-240,545,480,rules.blades[visible.b].name.ToUpperInvariant(),36,paper,true);
   Text(center-240,594,480,FluxRules.Tip.TypeLabel(rules.blades[visible.b].type)+" 블레이드",16,lemon,true);
   Text(center-237,625,474,rules.locks[visible.r].name+" · "+FluxRules.Tip.TypeLabel(rules.locks[visible.r].type)+"   +   "+rules.tips[visible.t].name+"  ·  "+rules.tips[visible.t].TypeName,17,paper,true);
  }
  Text(center-237,664,474,"드래그로 회전     휠로 확대·축소",16,muted,true);
 }
}
}

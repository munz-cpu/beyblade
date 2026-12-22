using UnityEngine;
namespace Flux {
public partial class League {
 readonly Color cyan=new(.25f,.96f,.91f),gold=new(1,.61f,.28f),panel=new(.036f,.081f,.14f,.96f);
 GUIStyle label;
 Font font;
 void Box(float x,float y,float w,float h,Color c){
  GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Text(float x,float y,float w,string text,int size=19,Color? color=null,bool center=false){
  label.fontSize=size;label.normal.textColor=color??Color.white;
  label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
  GUI.Label(new Rect(x,y,w,size+15),text,label);
 }
 bool Button(float x,float y,float w,string title,bool hot=false,float h=46){
  var rect=new Rect(x,y,w,h);
  bool hover=rect.Contains(Event.current.mousePosition);
  Box(x,y,w,h,hover?Color.white:hot?cyan:new(.095f,.18f,.27f));
  Text(x,y+(h-34)/2,w,title,19,hover||hot?panel:Color.white,true);
  if(!GUI.Button(rect,GUIContent.none,GUIStyle.none))return false;
  Tone(.21f,1.4f);return true;
 }
 float Slider(string title,float y,float value,float min,float max,string units=""){
  Text(65,y,335,title+"     "+Mathf.RoundToInt(value)+units);
  return GUI.HorizontalSlider(new Rect(68,y+39,326,22),value,min,max);
 }
 string Field(float y,string s){
  var style=new GUIStyle(GUI.skin.textField){fontSize=18,alignment=TextAnchor.MiddleLeft};
  return GUI.TextField(new Rect(65,y,350,40),s,64,style);
 }
 void OnGUI(){
  if(!rules)return;
  if(label==null){
   font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Arial"},26);
   label=new GUIStyle(GUI.skin.label){font=font,fontStyle=FontStyle.Bold};
  }
  float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
  if(tutorial){Lesson();return;}
  if(stage<=Stage.Room){
   Box(32,26,421,665,panel);Box(32,26,421,5,cyan);
   Text(61,47,360,"F L U X    /    0"+(int)stage,21,cyan);
   Text(60,81,390,new[]{"SPIN  LEAGUE","WORKSHOP","SETTINGS","ONLINE"}[(int)stage],40);
   CareerBar();
   if(stage==Stage.Menu){
    Text(65,151,335,"AI 난이도",16,cyan);
    for(int i=0;i<3;i++)if(Button(65+i*119,189,111,new[]{"쉬움","보통","어려움"}[i],level==i))level=i;
    if(Button(65,251,349,"VS AI     /     경기 시작",true))Begin(false);
    if(Button(65,309,349,"연습 경기"))Begin(true);
    if(Button(65,367,349,"온라인 대전")){stage=Stage.Room;message="";}
    if(Button(65,425,349,"기어 · 도색"))Workshop();
    if(Button(65,483,224,"슛 튜토리얼",true))WatchLesson();
    if(Button(299,483,115,"설정"))stage=Stage.Options;
    Text(65,549,370,"선취 "+rules.target+"점    /    SPIN 1    BURST 2",16);
    Text(65,581,370,"외곽 좌클릭 유지   ·   레일 주행",16,gold);
    Text(65,632,359,message,13,gold);
   }else if(stage==Stage.Garage)Garage();
   else if(stage==Stage.Options){
    volume=Slider("효과음",173,volume*100,0,100,"%")/100;
    motion=Slider("카메라 흔들림",261,motion*100,0,100,"%")/100;
    Text(65,376,345,"좌클릭 유지   커서 추적   /   떼면 관성 이동");
    Text(65,428,345,"우클릭   돌진   /   외곽 좌클릭   레일");
    Text(65,480,345,"SPACE   필살기   /   왼쪽 SHIFT   패링",17);
    Text(65,522,345,"레일 주행과 충돌로 필살기 충전",16,gold);
    Text(65,550,350,"상대의 원이 흰 테두리에 닿기 직전 패링",15,cyan);
    Text(65,580,345,"ESC    경기 종료 · 메뉴");
   }else Room();
   if(stage!=Stage.Menu&&stage<=Stage.Room&&Button(65,619,350,"메인 메뉴")){
    PlayerPrefs.SetFloat("flux.sound",volume);PlayerPrefs.SetFloat("flux.shake",motion);Home();
   }
   if(preview){
    var visible=user.kit;
    if(stage==Stage.Garage)visible.Select(slot,selected);
    Text(644,610,525,rules.blades[visible.b].name.ToUpper()+"   /   "+rules.locks[visible.r].name+"   /   "+rules.tips[visible.t].name,25,cyan,true);
    Text(644,657,525,"상하좌우 드래그로 회전   ·   휠로 확대 / 축소",16,Color.white,true);
    InspectPart();
   }
  }else Battle(scale);
 }
 void Room(){
  if(link==null){
   Text(65,158,370,"UNITY RELAY    /    1 VS 1",19,cyan);
   Text(65,205,370,"방을 만든 뒤 친구에게 코드를 보내세요.",16);
   if(Button(65,260,350,"방 만들기",true))Connect(true);
   Text(65,355,350,"참가 코드",17);roomCode=Field(402,roomCode);
   if(Button(65,456,350,"코드로 참가"))Connect(false);
   Text(65,536,350,"Unity Relay   ·   DTLS",16,gold);
  }else{
   Text(65,174,350,link.host?"HOST":"GUEST",19,gold);
   if(link.code==null){Text(65,222,350,link.host?"방 생성 중…":"참가 중…",19);return;}
   Text(65,222,350,link.code,31,cyan);
   if(Button(65,277,350,"코드 복사"))GUIUtility.systemCopyBuffer=link.code;
   Text(65,363,350,!link.Live?"연결 대기 중":rules.blades[remote.kit.b].name+(remote.ready?"   /   준비 완료":"   /   준비 중"));
   if(link.Live)Text(65,403,350,rules.locks[remote.kit.r].name+"   /   "+rules.tips[remote.kit.t].name,16,cyan);
   if(link.Live&&Button(65,454,350,user.ready?"준비 취소":"준비",true))user.ready=!user.ready;
  }
 }
 void Meter(Rotor r,float x,int score,Color c,bool mine){
  Box(x,25,398,127,panel);Box(x,25,5,127,c);
  Text(x+18,31,365,(mine?"YOU":"RIVAL")+"    /    "+r.blade.name+"     "+score+" PT",21,c);
  Text(x+18,70,370,$"{r.spin*9.55f:0} RPM    안정 {r.Stability:P0}    "+(r.burst?"분리":$"잠금 {Mathf.Clamp01(1-r.stress/r.ratchet.resistance):P0}"),15);
  Box(x+19,112,353,8,Color.black);Box(x+19,112,353*Mathf.Clamp01(r.spin/165),8,c);
  Box(x+19,129,353*r.Stability,4,Color.white);
 }
 void PlayerTag(float scale){
  var mine=Guest?b:a;
  var p=cam.WorldToScreenPoint(mine.model.position+Vector3.up*.84f);
  if(p.z<=0)return;
  float x=(p.x-Screen.width*.5f)/scale+640;
  float y=(Screen.height*.5f-p.y)/scale+360;
  Color color=mine.Boosted?Color.white:Guest?gold:cyan;
  float offset=Mathf.Clamp(700/p.z,26,63);
  float top=y-offset-36;
  bool below=top<152&&(x<465||x>815);
  if(below)top=y+offset+10;
  Box(x-33,top-2,66,29,panel);
  Box(x-31,top,62,25,color);
  Text(x-32,top-3,64,"YOU",16,panel,true);
  for(int i=0;i<6;i++)Box(x-9+i*1.5f,top+(below?-2-i*1.5f:25+i*1.5f),18-i*3,2,color);
 }
 void Battle(float scale){
  Meter(a,27,left,cyan,!Guest);if(b)Meter(b,855,right,gold,Guest);
  if(stage==Stage.Fight||stage==Stage.Count||stage==Stage.Aim)PlayerTag(scale);
  Text(470,30,340,practice?"TRAINING":"ROUND   "+round,24,Color.white,true);
  if(stage==Stage.Count||stage==Stage.Aim)DrawShot();
  else if(stage==Stage.Fight){
   DrawDestination(scale);DrawParry(scale);ArtHud(Guest?b:a);
   var mine=Guest?b:a;
   if(mine.Boosted||mine.riding){
    Box(435,591,410,42,panel);
    Text(435,594,410,mine.Boosted?"RAIL DASH":mine.RailReady?"우클릭   /   레일 강습":"레일 주행",20,gold,true);
   }
   if(Time.unscaledTime<shotFeedback)Text(390,96,500,Readout(),20,cyan,true);
   var cd=(Guest?b:a).cd;
   Box(374,646,532,53,panel);Text(374,653,532,"좌클릭 유지   커서 추적     /     우클릭 돌진   "+(cd>0?cd.ToString("0.0")+"s":"READY"),19,cyan,true);
  }else{
   if(SinceHit<.55f)return;
   Box(355,209,570,299,panel);
   string title=practice?"연습 종료":stage==Stage.Result?"ROUND   "+round:(Guest?right>left:left>right)?"VICTORY":"DEFEAT";
   float reveal=Mathf.Clamp01((Time.unscaledTime-scoreFlash)*3);
   Box(640-240*reveal,219,480*reveal,4,title=="DEFEAT"?gold:cyan);
   Text(355,237,570,title,40,title=="DEFEAT"?gold:cyan,true);Text(355,319,570,result,28,gold,true);
   RewardLine();
   if(Button(405,413,470,user.ready?"상대 대기 중":stage==Stage.Final?"재경기":"다음 라운드",true))user.ready=true;
  }
  if(Button(1116,661,137,"ESC  메뉴",false,38))Home();
 }
}
}

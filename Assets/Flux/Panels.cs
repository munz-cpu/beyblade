using UnityEngine;
namespace Flux {
public partial class League {
 readonly Color cyan=new(.25f,.96f,.91f),gold=new(1,.61f,.28f),panel=new Color32(17,17,16,242);
 GUIStyle label;
 Font font;
 void Box(float x,float y,float w,float h,Color c){
  GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Text(float x,float y,float w,string text,int size=19,Color? color=null,bool center=false){
  label.fontSize=size;label.fontStyle=size>=21?FontStyle.Bold:FontStyle.Normal;label.normal.textColor=color??paper;
  label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
  GUI.Label(new Rect(x,y,w,size+15),text,label);
 }
 bool Button(float x,float y,float w,string title,bool hot=false,float h=46){
  var rect=new Rect(x,y,w,h);
  bool hover=rect.Contains(Event.current.mousePosition);
  if(hot||hover)Box(x,y,w,h,hot?(hover?paper:lemon):hoverFill);
  Text(x,y+(h-34)/2,w,title,19,hot?coal:hover?paper:muted,true);
  return Tap(rect);
 }
 float Slider(string title,float y,float value,float min,float max,string units=""){
  Text(65,y,335,title+"     "+Mathf.RoundToInt(value)+units);
  var area=new Rect(65,y+36,350,28);
  value=GUI.HorizontalSlider(area,value,min,max,GUIStyle.none,GUI.skin.horizontalSliderThumb);
  float fraction=Mathf.InverseLerp(min,max,value);
  Box(65,y+38,350,20,coal);
  Box(65,y+47,350,5,rule);
  Box(65,y+47,350*fraction,5,lemon);
  Box(65+340*fraction,y+39,10,21,paper);
  return value;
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
  if(picking){CourtMenu();return;}
  if(stage<=Stage.Room){
   CareerBar();
   if(stage!=Stage.Menu){
    Text(63,51,389,stage==Stage.Garage?"기어 · 도색 · 스킬":stage==Stage.Options?"설정":"온라인 대전",36);
   }
   if(stage==Stage.Menu)MainNavigation();
   else if(stage==Stage.Garage)Garage();
   else if(stage==Stage.Options){
    volume=Slider("효과음",173,volume*100,0,100,"%")/100;
    motion=Slider("카메라 흔들림",261,motion*100,0,100,"%")/100;
    Text(65,335,370,"조작",21);
    Text(65,366,395,"아래로 드래그    발사 · 키보드도 가능",17,muted);
    Text(65,403,380,"좌클릭 유지     이동 · 외곽 레일 주행",17,muted);
    Text(65,445,380,"우클릭             돌진 · 맞돌진 패링",17,muted);
    Text(65,487,380,"스페이스          필살기",17,muted);
    Text(65,529,380,"Esc                  메뉴로 돌아가기",17,muted);
   }else Room();
   if(stage!=Stage.Menu&&stage<=Stage.Room&&Button(65,619,350,"메뉴로 돌아가기")){
    PlayerPrefs.SetFloat("flux.sound",volume);PlayerPrefs.SetFloat("flux.shake",motion);Home();
   }
   if(preview&&!picking)Caption();
  }else Battle(scale);
 }
 void Room(){
  if(link==null){
   Text(65,158,370,"친구 초대",22,paper);
   Text(65,205,370,"방을 만든 뒤 친구에게 코드를 보내세요.",16);
   if(Button(65,260,350,"방 만들기",true))Connect(true);
   Text(65,355,350,"참가 코드",17);roomCode=Field(402,roomCode);
   if(Button(65,456,350,"코드로 참가",roomCode.Trim().Length>0))Connect(false);
   Text(65,536,350,"친구가 보낸 방 코드를 입력하세요.",16,muted);
  }else{
   Text(65,523,350,"경기장    "+courts[arena],19,colors[arena]);
   Text(65,174,350,link.host?"내 방 코드":"참가한 방",19,muted);
   if(link.code==null){Text(65,222,350,link.host?"방 생성 중…":"참가 중…",19);return;}
   Text(65,222,350,link.code,31,lemon);
   if(Button(65,277,350,"코드 복사"))GUIUtility.systemCopyBuffer=link.code;
   Text(65,363,350,!link.Live?"연결 대기 중":rules.blades[remote.kit.b].name+(remote.ready?"   /   준비 완료":"   /   준비 중"));
   if(link.Live)Text(65,403,350,rules.locks[remote.kit.r].name+"   /   "+rules.tips[remote.kit.t].name+"   /   "+arts[remote.kit.skill],16,cyan);
   if(link.Live&&Button(65,454,350,user.ready?"준비 취소":"준비",true))user.ready=!user.ready;
  }
 }
 void Meter(Rotor r,float x,int score,Color c,bool mine){
  var pose=r==a?current.blue:current.orange;
  float spin=showReplay?pose.spin:r.spin;
  int locks=showReplay?pose.locks:r.Locks;
  bool ended=stage>=Stage.Result&&!practice;
  bool lost=ended&&roundWinner==(r==a?-1:1);
  string state=roundWinner==2?"무승부":lost?(result.Contains("실격")?"실격":r.burst?"버스트 패배":"회전 정지 패배"):"승리";
  Box(x,24,353,112,panel);
  Text(x+16,31,260,(mine?"나":"상대")+"    "+r.blade.name,21,paper);
  Text(x+283,27,61,score.ToString(),30,c,true);
  Box(x+17,76,318,7,rule);
  float width=318*Mathf.Clamp01((spin-Rotor.StopSpin)/(165-Rotor.StopSpin));
  if(width>0)Box(x+17,76,width,7,c);
  Text(x+15,91,236,$"{spin*9.55f:0} RPM    "+(ended?state:$"안정 {r.Stability:P0}"),16,lost?coral:muted);
  Text(x+224,91,62,"내구도",14,muted);
  for(int i=0;i<2;i++)Box(x+280+i*30,102,25,10,i<locks?c:rule);
 }
 void PlayerTag(float scale){
  var mine=Guest?b:a;
  var p=cam.WorldToScreenPoint(mine.model.position+Vector3.up*.84f);
  if(p.z<=0)return;
  float x=(p.x-Screen.width*.5f)/scale+640;
  float y=(Screen.height*.5f-p.y)/scale+360;
  Color color=mine.Boosted?Color.white:Guest?coral:lemon;
  float offset=Mathf.Clamp(700/p.z,26,63);
  float top=y-offset-36;
  bool below=top<152&&(x<465||x>815);
  if(below)top=y+offset+10;
  Box(x-33,top-2,66,29,panel);
  Box(x-31,top,62,25,color);
  Text(x-32,top-4,64,"나",17,coal,true);
  for(int i=0;i<6;i++)Box(x-9+i*1.5f,top+(below?-2-i*1.5f:25+i*1.5f),18-i*3,2,color);
 }
 string FinishName()=>result.Replace("BURST FINISH","버스트").Replace("SPIN FINISH","회전 정지").Replace("BLUE",Guest?"상대":"나").Replace("GOLD",Guest?"나":"상대").Replace("DRAW","무승부");
 void Battle(float scale){
  if(stage==Stage.Fight)PerfectBurst(scale);
  if(stage<=Stage.Fight)ArenaNotice();
  Meter(a,28,left,lemon,!Guest);if(b)Meter(b,899,right,coral,Guest);
  if(stage==Stage.Fight||stage==Stage.Count||stage==Stage.Aim)PlayerTag(scale);
  if(stage!=Stage.Aim||draggingShot)Text(470,30,340,practice?"연습":"라운드 "+round,20,paper,true);
  if(stage==Stage.Count||stage==Stage.Aim)DrawShot();
  else if(stage==Stage.Fight){
   DrawDestination(scale);DrawParry(scale);ArtHud(Guest?b:a);
   var mine=Guest?b:a;
   if(mine.Boosted||mine.riding){
    Box(435,591,410,42,panel);
    Text(435,594,410,mine.Boosted?"레일 강습":mine.RailReady?"우클릭으로 레일 강습":"레일 주행",20,lemon,true);
   }
   if(Time.unscaledTime<shotFeedback&&Time.unscaledTime-bannerAt>.83f){
    Box(437,92,406,43,panel);Text(437,96,406,Readout(),18,lemon,true);
   }
   var cd=(Guest?b:a).cd;
   Box(1015,606,236,46,panel);
   Text(1029,611,210,cd>0?"돌진    "+cd.ToString("0.0")+"초":"우클릭    돌진 · 패링",17,cd>0?muted:paper,true);
  }else{
   bool win=roundWinner==(Guest?-1:1);
   string verdict=practice?"연습 종료":roundWinner==2?"무승부":win?"내 승리 · 상대 패배":"내 패배 · 상대 승리";
   Color verdictColor=practice||win?lemon:roundWinner==2?paper:coral;
   if(showReplay){
    float elapsed=Time.unscaledTime-reelStart;
    Box(458,86,364,48,panel);
    Text(458,91,364,elapsed<Lead?"FINISH":"리플레이     0.72×",21,Color.white,true);
    Box(458,134,364*Mathf.Clamp01(elapsed/ReelDuration),4,verdictColor);
    Box(354,600,572,92,panel);
    Text(354,605,572,verdict,26,verdictColor,true);
    Text(354,648,572,FinishName(),19,paper,true);
    Box(1000,647,248,43,panel);
    if(Button(1000,647,248,"스페이스   건너뛰기",false,43))SkipReplay();
    return;
   }
   Box(-1280,-720,3840,2160,new Color(0,0,0,.59f));
   Box(366,169,548,357,panel);
   Text(394,199,490,practice?"연습":stage==Stage.Final?"최종 결과":"라운드 "+round,18,muted,true);
   Text(381,246,518,verdict,36,verdictColor,true);
   string reason=FinishName();
   Text(391,312,498,reason,21,paper,true);
   RewardLine();
   if(Button(430,437,420,user.ready?"상대 대기 중":stage==Stage.Final?"재경기":"다음 라운드",true,56))user.ready=true;
  }
  Box(1107,665,137,38,panel);
  if(Button(1107,665,137,"Esc   메뉴",false,38))Home();
 }
}
}

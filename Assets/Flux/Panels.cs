using UnityEngine;
namespace Flux {
public partial class League {
 readonly Color cyan=new(.25f,.96f,.91f),gold=new(1,.61f,.28f),panel=new Color32(12,19,33,236);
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
  float t=Highlight(rect);
  Soft(x,y-t*1.5f,w,h,Mathf.Min(14,h*.31f),hot?Color.Lerp(lemon,paper,t):Color.Lerp(surface,hoverFill,t));
  Text(x,y+(h-33)/2-t*1.5f,w,title,18,hot?coal:Color.Lerp(paper,lemon,t),true);
  return Tap(rect);
 }
 float Slider(string title,float y,float value,float min,float max,string units=""){
  Text(65,y,335,title+"     "+Mathf.RoundToInt(value)+units);
  var area=new Rect(65,y+36,350,28);
  value=GUI.HorizontalSlider(area,value,min,max,GUIStyle.none,GUIStyle.none);
  float fraction=Mathf.InverseLerp(min,max,value);
  Soft(65,y+38,350,20,10,coal);
  Box(65,y+47,350,5,rule);
  Box(65,y+47,350*fraction,5,lemon);
  Soft(65+334*fraction,y+40,16,16,8,paper);
  return value;
 }
 string Field(float y,string s){
  GUI.SetNextControlName("JoinCode");
  bool focused=GUI.GetNameOfFocusedControl()=="JoinCode";
  Soft(65,y,350,48,13,focused?lemon:rule);
  Soft(67,y+2,346,44,11,coal);
  var style=new GUIStyle(GUIStyle.none){font=font,fontSize=21,alignment=TextAnchor.MiddleLeft};
  style.normal.textColor=style.focused.textColor=paper;
  if(!focused&&string.IsNullOrEmpty(s))Text(81,y+7,309,"방 코드 입력",17,muted);
  return GUI.TextField(new Rect(80,y,320,48),s,64,style);
 }
 void ControlRow(float y,string control,string action){
  Soft(65,y,136,34,9,surface);
  Text(65,y+1,136,control,16,paper,true);
  Text(221,y+1,218,action,17,muted);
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
    Text(63,51,389,stage==Stage.Garage?"기어와 도색":stage==Stage.Options?"설정":"온라인 대전",36);
   }
   if(stage==Stage.Menu)MainNavigation();
   else if(stage==Stage.Garage)Garage();
   else if(stage==Stage.Options){
    volume=Slider("효과음",173,volume*100,0,100,"%")/100;
    motion=Slider("카메라 흔들림",261,motion*100,0,100,"%")/100;
    Text(65,335,370,"조작",21);
    ControlRow(378,"아래로 드래그","발사  ·  키보드 지원");
    ControlRow(420,"좌클릭 유지","이동과 레일 주행");
    ControlRow(462,"우클릭","돌진과 패링");
    ControlRow(504,"스페이스","벽 반동 후 돌진");
    ControlRow(546,"Esc","메뉴로 돌아가기");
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
   Text(65,205,370,"방 코드를 공유해 최대 6명이 함께 플레이하세요.",16);
   if(Button(65,260,350,"방 만들기",true))Connect(true);
   Text(65,351,350,"코드로 참가",22);roomCode=Field(400,roomCode);
   if(Button(65,462,350,"참가하기",roomCode.Trim().Length>0)&&roomCode.Trim().Length>0)Connect(false);
   Text(65,536,350,"2명은 맞대결, 3명부터는 개인전으로 진행됩니다.",16,muted);
  }else{
   RosterPanel();
  }
 }
 void MatchScore(){
  if(stage==Stage.Aim)return;
  if(practice){Text(565,18,150,"연습",17,paper,true);return;}
  Soft(513,14,254,47,23,panel);
  Text(521,15,52,left.ToString(),24,lemon,true);
  Text(571,21,138,(spectating?"관전  ·  ":"")+"라운드 "+round,16,paper,true);
  Text(707,15,52,right.ToString(),24,coral,true);
 }
 void DamageTag(Rotor r,Cue cue){
  if(!cue.cracked||(reviewing?(r==a?current.blue:current.orange).locks:r.Locks)!=1)return;
  float t=Time.unscaledTime-cue.crackedAt;
  if(t<0||t>=1.12f)return;
  float enter=Mathf.SmoothStep(0,1,t/.14f);
  float leave=Mathf.SmoothStep(0,1,(t-.78f)/.34f);
  float drain=Mathf.SmoothStep(0,1,(t-.24f)/.35f);
  float alpha=enter*(1-leave);
  Vector2 p=UiPoint(cam.WorldToScreenPoint(r.model.position+Vector3.up*.54f));
  float y=p.y+(cue.below?1:-1)*(60+enter*12+leave*9);
  float x=Mathf.Clamp(p.x,88,1192);
  y=Mathf.Clamp(y,93,626);
  var tint=free?tags[r.seat]:r==a?lemon:coral;
  tint.a=alpha;
  Color back=new Color(.035f,.04f,.05f,alpha*.92f);
  Color lit=Color.Lerp(Color.white,tint,Mathf.Clamp01(t*4));
  Box(x-69,y-10,138,20,back);
  Box(x-65,y-6,62,12,tint);
  Box(x+3,y-6,62,12,new Color(.26f,.26f,.27f,alpha));
  float width=62*(1-drain);
  lit.a=alpha;
  if(width>0)Box(x+3,y-6,width,12,lit);
  if(drain>0&&drain<1){
   float flash=Mathf.Sin(drain*Mathf.PI);
   Color spark=new Color(1,1,1,flash);
   Box(x+2+width,y-9,3,18,spark);
   for(int j=0;j<5;j++){
    float dx=x+5+width+drain*(12+5*j);
    float dy=y+drain*(j-2)*16;
    Line(dx,dy,dx+5*flash,dy-2,2,spark);
   }
  }
 }
 void PlayerTag(){
  var mine=Guest?b:a;
  var cue=Guest?second:first;
  if(cue.cracked&&Time.unscaledTime-cue.crackedAt<1.12f)return;
  var p=UiPoint(cam.WorldToScreenPoint(mine.model.position+Vector3.up*.7f));
  float y=p.y-39;
  for(int i=0;i<2;i++){
   var color=i==0?coal:Guest?coral:lemon;
   float width=i==0?7:4;
   Line(p.x-9,y,p.x,y+7,width,color);
   Line(p.x+9,y,p.x,y+7,width,color);
  }
 }

 bool IsDraw=>free?roundWinner==0:roundWinner==2;
 bool IsWinner=>free?roundWinner==localSeat+1:roundWinner==(Guest?-1:1);
 string Verdict=>practice?"PRACTICE":IsDraw?"DRAW":spectating?"AI "+(IsWinner?1:2)+" WINS":IsWinner?"VICTORY":"DEFEAT";
 Color OutcomeColor=>practice||IsDraw?paper:spectating?(IsWinner?lemon:coral):IsWinner?lemon:coral;
 void FloatingText(float x,float y,float w,string text,int size,Color color){
  // Keep the stadium visible. Outline the letters themselves for bright decks.
  float d=size>=60?3:1.6f;
  for(int i=0;i<8;i++){
   float a=i*Mathf.PI/4;
   Text(x+Mathf.Cos(a)*d,y+Mathf.Sin(a)*d,w,text,size,coal,true);
  }
  Text(x,y,w,text,size,color,true);
 }
 void Results(){
  float t=Mathf.Max(0,Time.unscaledTime-scoreFlash);
  float enter=Mathf.SmoothStep(0,1,t/.31f);
  var saved=GUI.matrix;
  var title=Matrix4x4.TRS(new Vector3(640,270+(1-enter)*15),Quaternion.identity,Vector3.one*(.86f+.14f*enter));
  title.m01=-.15f;
  GUI.matrix=saved*title;
  Text(-498,-55,1000,Verdict,116,coal,true);
  FloatingText(-500,-64,1000,Verdict,116,OutcomeColor);
  GUI.matrix=saved;
  bool dq=result!=null&&result.Contains("실격");
  int points=IsWinner&&!practice?(free?1:result!=null&&result.Contains("BURST")?2:1):0;
  string kind=free?(IsDraw?"동시 탈락":$"P{roundWinner} 최후 생존"):dq?"발사 실격":IsDraw?"동시 종료":result!=null&&result.Contains("BURST")?"버스트":"회전 정지";
  string phase=practice?"연습 종료":stage==Stage.Final?"최종 경기":"라운드 "+round;
  FloatingText(256,151,768,phase+"     /     "+kind,22,paper);
  if(!practice){
   string tally=free?"누적 "+seats[localSeat].points+"점":spectating?$"AI 1    {left}    :    {right}    AI 2":$"누적   {(Guest?right:left)}    :    {(Guest?left:right)}";
   if(!spectating)tally=$"+{points}점      +{gained} XP        "+tally;
   FloatingText(180,364,920,tally,26,paper);
   if(gained>0&&Rank>priorRank)FloatingText(170,414,940,$"LV {Rank}     {Unlocks(Rank)} 해제",19,lemon);
  }
  if(free){
   int col=0;
   for(int i=0;i<N;i++)if(seats[i].joined){
    float x=640-Joined*58+col++*116;
    FloatingText(x,451,116,$"P{i+1}  {seats[i].points}점"+(seats[i].ready?" ✓":""),17,tags[i]);
   }
  }
  string action=practice?"다시 연습":stage==Stage.Final?"다시 대결":"다음 경기";
  if(Button(477,514,326,user.ready?"준비 취소":action,true,60))user.ready=!user.ready;
  if(spectating&&stage==Stage.Result)FloatingText(340,585,600,"잠시 후 자동으로 시작합니다",17,paper);
  else if(link!=null&&user.ready)FloatingText(340,585,600,"다른 참가자를 기다리는 중",17,paper);
 }

 void Battle(float scale){
  if(free){FreeHud(scale);return;}
  if(stage==Stage.Fight)PerfectBurst(scale);
  if(stage<=Stage.Fight)ArenaNotice();
  if(stage<=Stage.Fight)MatchScore();
  if(!spectating&&(stage==Stage.Fight||stage==Stage.Count||stage==Stage.Aim))PlayerTag();
  if(stage==Stage.Count||stage==Stage.Aim)DrawShot();
  else if(stage==Stage.Fight){
   DamageTag(a,first);if(b)DamageTag(b,second);
   if(spectating){
    
    if(Button(1107,665,137,"Esc   메뉴",false,38))Home();
    return;
   }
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
   Soft(1015,606,236,46,15,panel);
   Text(1029,611,210,cd>0?"돌진    "+cd.ToString("0.0")+"초":"우클릭    돌진 · 패링",17,cd>0?muted:paper,true);
  }else{
   if(showReplay){
    if(reviewing){DamageTag(a,replayBlue);if(b)DamageTag(b,replayGold);}
    float elapsed=Time.unscaledTime-reelStart;
    if(elapsed<Lead)FloatingText(160,530,960,Verdict,68,OutcomeColor);
    else{
     FloatingText(455,35,370,"REPLAY    0.72×",22,paper);
     Soft(529,79,222*Mathf.Clamp01((elapsed-Lead)/(ReelDuration-Lead)),3,2,OutcomeColor);
    }
    if(Button(1000,647,248,"스페이스   건너뛰기",false,43))SkipReplay();
    return;
   }
   Results();
  }
  if(Button(1107,665,137,"Esc   메뉴",false,38))Home();
 }
}
}

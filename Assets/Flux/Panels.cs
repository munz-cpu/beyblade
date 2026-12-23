using UnityEngine;
namespace Flux {
public partial class League {
 readonly Color cyan=new(.25f,.96f,.91f),gold=new(1,.61f,.28f),panel=new Color32(12,19,33,236);
 GUIStyle label;
 Font font;
 void Box(float x,float y,float w,float h,Color c){
  var old=GUI.color;GUI.color=old*c;
  GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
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
 void Hint(float x,float y,float w,string text,int size,Color color,bool center=false){
  if(Event.current.type!=EventType.Repaint)return;
  var shadow=new Color(coal.r,coal.g,coal.b,color.a*.92f);
  Text(x,y+1.8f,w,text,size,shadow,center);
  Text(x-.9f,y+.7f,w,text,size,shadow,center);
  Text(x+.9f,y+.7f,w,text,size,shadow,center);
  Text(x,y,w,text,size,color,center);
 }
 void ControlRow(float y,string control,string action){
  Text(65,y+1,136,control,16,paper,true);
  Text(221,y+1,218,action,17,muted);
 }

 void OnGUI(){
  if(!rules)return;
  PerfectShade();
  if(label==null){
   font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Arial"},26);
   label=new GUIStyle(GUI.skin.label){font=font,fontStyle=FontStyle.Bold};
  }
  float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
  if(tutorial){menuPage=-1;Lesson();return;}
  if(stage<=Stage.Room){
   BeginMenu();
   if(picking){MenuPart(0,-26);CourtMenu();EndMenu();return;}
   MenuPart(.04f,0,-18);
   CareerBar();
   MenuPart(0,-36);
   if(stage!=Stage.Menu){
    Text(63,51,389,stage==Stage.Garage?"기어와 도색":stage==Stage.Options?"설정":"온라인 대전",36);
   }
   MenuPart(.055f);
   if(stage==Stage.Menu)MainNavigation();
   else if(stage==Stage.Garage)Garage();
   else if(stage==Stage.Options){
    volume=Slider("효과음",173,volume*100,0,100,"%")/100;
    motion=Slider("카메라 흔들림",261,motion*100,0,100,"%")/100;
    Text(65,335,370,"조작",21);
    ControlRow(378,"아래로 드래그","좌클릭 시계 / 우클릭 반시계");
    ControlRow(420,"좌클릭 유지","이동과 레일 주행");
    ControlRow(462,"우클릭","돌진과 패링");
    ControlRow(504,"스페이스","벽 반동 후 돌진");
    ControlRow(546,"Esc","메뉴로 돌아가기");
   }else Room();
   MenuPart(.13f,0,16);
   if(stage!=Stage.Menu&&stage<=Stage.Room&&Button(65,619,350,"메뉴로 돌아가기")){
    PlayerPrefs.SetFloat("flux.sound",volume);PlayerPrefs.SetFloat("flux.shake",motion);Home();
   }
   MenuPart(.12f,0,20);
   if(preview&&!picking)Caption();
   EndMenu();
   if(preview&&!picking)InspectPart();
  }else{menuPage=-1;Battle(scale);}
 }
 void Room(){
  if(link==null){
   Text(65,158,370,"친구 초대",22,paper);
   ControlMode(193);
   Text(65,232,370,preferLaunchOnly?"모두 직접 슛하고 이후에는 조작할 수 없어요.":"발사 후 이동과 돌진, 패링을 사용할 수 있어요.",15,muted);
   if(Button(65,273,350,"방 만들기",true))Connect(true);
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
  Text(571,21,138,(launchOnly?"조작 불가  ·  ":"")+"라운드 "+round,16,paper,true);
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
 Color OutcomeColor=>practice||IsDraw?paper:IsWinner?lemon:coral;
 void FloatingText(float x,float y,float w,string text,int size,Color color){
  // Keep the stadium visible. Outline the letters themselves for bright decks.
  float d=size>=60?3:1.6f;
  for(int i=0;i<8;i++){
   float a=i*Mathf.PI/4;
   Text(x+Mathf.Cos(a)*d,y+Mathf.Sin(a)*d,w,text,size,coal,true);
  }
  Text(x,y,w,text,size,color,true);
 }
 [System.NonSerialized] GUIStyle displayType,rewardType;
 int earnedPoints=>IsWinner&&!practice?(free?1:result!=null&&result.Contains("BURST")?2:1):0;
 float tallyStart=-1,lastTick,tallyAge;
 int shownXP,shownPoints,tallySounds;
 static float Rise(float u){
  float r=1-Mathf.Clamp01(u);
  return 1-r*r*r;
 }
 void TickResults(){
  if(stage<Stage.Result||showReplay)return;
  if(tallyStart!=scoreFlash){
   tallyStart=scoreFlash;tallyAge=0;
   shownXP=shownPoints=tallySounds=0;
   lastTick=-1;
  }
  tallyAge+=Mathf.Min(.065f,Time.unscaledDeltaTime);
  if(practice)return;
  float now=Time.unscaledTime,t=tallyAge;
  int p=Mathf.RoundToInt(earnedPoints*Mathf.SmoothStep(0,1,(t-.44f)/.32f));
  int xpCount=Mathf.FloorToInt(gained*Rise((t-.75f)/.85f));
  if(p==shownPoints&&xpCount==shownXP)return;
  bool finish=xpCount==gained&&shownXP!=gained;
  if(finish||now-lastTick>.079f){
   Play(finish?Sfx.Fit:Sfx.Menu,finish?.28f:.18f);
   lastTick=now;tallySounds++;
  }
  shownXP=xpCount;shownPoints=p;
 }
 void DisplayWord(string word,float x,float y,int size,Color tint,float age,bool right=false){
  if(displayType==null||rewardType==null){
   displayType=new GUIStyle(GUIStyle.none){font=Resources.Load<Font>("RussoOne-Regular"),alignment=TextAnchor.MiddleCenter};
   rewardType=new GUIStyle(GUIStyle.none){font=Resources.Load<Font>("BlackHanSans-Regular"),fontSize=25,alignment=TextAnchor.MiddleLeft};
   rewardType.normal.textColor=paper;
  }
  displayType.fontSize=size;
  var style=displayType;
  var matrix=GUI.matrix;
  if(!right){
   var slant=Matrix4x4.identity;
   slant.m01=-.15f;slant.m03=.15f*y;
   GUI.matrix=matrix*slant;
  }
  float Width(char c)=>style.CalcSize(new GUIContent(c.ToString())).x;
  float gap=-size*.018f,total=-gap;
  foreach(char c in word)total+=Width(c)+gap;
  x-=right?total:total*.5f;
  var old=GUI.color;
  for(int i=0;i<word.Length;i++){
   float width=Width(word[i]);
   float u=Mathf.Clamp01((age-i*.026f)/.36f);
   float lift=(1-Rise(u))*42-4*Mathf.Sin(u*Mathf.PI);
   var rect=new Rect(x-12,y-size*.60f+lift+size*.055f,width+24,size*1.2f);
   GUI.color=new Color(1,1,1,old.a*Mathf.SmoothStep(0,1,u*2));
   style.normal.textColor=coal;
   GUI.Label(rect,word[i].ToString(),style);
   rect.y-=size*.055f;
   style.normal.textColor=tint;
   GUI.Label(rect,word[i].ToString(),style);
   x+=width+gap;
  }
  GUI.matrix=matrix;
  GUI.color=old;
 }
 string Heading=>practice?"Practice":IsDraw?"Draw":IsWinner?"Victory":"Defeat";
 void RewardRow(float age,float y,string name,string value,Color tint){
  if(age<=0)return;
  float f=Rise(age/.32f);
  var old=GUI.color;
  GUI.color=new Color(1,1,1,f);
  y+=22*(1-f);
  Soft(439,y-25,402,50,9,new Color(.028f,.065f,.115f,.92f*f));
  GUI.color=new Color(1,1,1,f);
  GUI.Label(new Rect(462,y-22,171,48),name,rewardType);
  DisplayWord(value,817,y,33,tint,1,true);
  GUI.color=old;
 }
 void Results(){
  float t=tallyStart==scoreFlash?tallyAge:0;
  DisplayWord(Heading,640,190,115,paper,t);
  float line=Rise((t-.15f)/.44f)*64;
  Soft(640-line,267,line*2,6,3,OutcomeColor);
  bool dq=result!=null&&result.Contains("실격");

  string kind=free?(IsDraw?"동시 탈락":$"P{roundWinner} 최후 생존"):dq?"발사 실격":IsDraw?"동시 종료":result!=null&&result.Contains("BURST")?"버스트":"회전 정지";
  string phase=practice?"연습 종료":stage==Stage.Final?"최종 경기":"라운드 "+round;
  if(t>.22f){
   GUI.color=new Color(1,1,1,Rise((t-.22f)/.35f));
   FloatingText(256,64,768,phase+"     /     "+kind,21,paper);
   GUI.color=Color.white;
  }
  if(!practice){
   string tally=free?seats[localSeat].points.ToString():$"{(Guest?right:left)} : {(Guest?left:right)}";
   {
    RewardRow(t-.32f,319,"획득 점수","+"+shownPoints,paper);
    RewardRow(t-.52f,375,"경험치","+"+shownXP+" XP",lemon);
    RewardRow(t-.74f,431,"누적 점수",tally,paper);
    if(t>=1.6f&&gained>0){
     string reward=(Rank>priorRank?$"LV {Rank}  {Unlocks(Rank)} 해제     ":"")+gearReward;
     FloatingText(105,459,1070,reward,18,lemon);
    }
   }
  }
  if(free){
   int col=0;
   for(int i=0;i<N;i++)if(seats[i].joined){
    float x=640-Joined*58+col++*116;
    FloatingText(x,495,116,$"P{i+1}  {seats[i].points}점"+(seats[i].ready?" ✓":""),17,tags[i]);
   }
  }
  string action=practice?"다시 연습":stage==Stage.Final?"다시 대결":"다음 경기";
  float reveal=Rise((t-(practice?.34f:1.05f))/.35f);
  if(reveal<=0)return;
  if(Button(477,548+36*(1-reveal),326,user.ready?"준비 취소":action,true,60))user.ready=!user.ready;
  if(link!=null&&user.ready)FloatingText(340,615,600,"다른 참가자를 기다리는 중",17,paper);
 }

 void Battle(float scale){
  MasterBanner();
  if(free){FreeHud(scale);return;}
  if(stage==Stage.Fight)PerfectBurst(scale);
  if(stage<=Stage.Fight)ArenaNotice();
  if(stage<=Stage.Fight)MatchScore();
  if(stage==Stage.Fight||stage==Stage.Count||stage==Stage.Aim)PlayerTag();
  if(stage==Stage.Count||stage==Stage.Aim)DrawShot();
  else if(stage==Stage.Fight){
   DamageTag(a,first);if(b)DamageTag(b,second);
   if(launchOnly){
    if(Button(1107,665,137,"Esc   메뉴",false,38))Home();
    return;
   }
   DrawDestination(scale);DrawParry(scale);ArtHud(Guest?b:a);
   var mine=Guest?b:a;
   if(mine.Boosted||mine.riding){
    Hint(435,594,410,mine.Boosted?"레일 강습":mine.RailReady?"우클릭으로 레일 강습":"레일 주행",20,lemon,true);
   }
   if(Time.unscaledTime<shotFeedback&&Time.unscaledTime-bannerAt>.83f){
    Hint(437,96,406,Readout(),18,lemon,true);
   }
   var cd=(Guest?b:a).cd;
   Hint(1029,611,210,cd>0?"돌진    "+cd.ToString("0.0")+"초":"우클릭    돌진 · 패링",17,cd>0?muted:paper,true);
  }else{
   if(showReplay){
    if(reviewing){DamageTag(a,replayBlue);if(b)DamageTag(b,replayGold);}
    float elapsed=Time.unscaledTime-reelStart;
    if(elapsed<Lead)DisplayWord(Heading,640,565,70,OutcomeColor,elapsed*1.65f);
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

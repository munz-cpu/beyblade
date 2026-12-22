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
  if(stage<=Stage.Room){
   Box(32,26,421,665,panel);Box(32,26,421,5,cyan);
   Text(61,47,360,"F L U X    /    0"+(int)stage,21,cyan);
   Text(60,81,390,new[]{"SPIN  LEAGUE","WORKSHOP","SETTINGS","ONLINE"}[(int)stage],40);
   if(stage==Stage.Menu){
    Text(65,151,335,"AI 난이도",16,cyan);
    for(int i=0;i<3;i++)if(Button(65+i*119,189,111,new[]{"쉬움","보통","어려움"}[i],level==i))level=i;
    if(Button(65,251,349,"VS AI     /     경기 시작",true))Begin(false);
    if(Button(65,309,349,"연습 경기"))Begin(true);
    if(Button(65,367,349,"온라인 대전")){stage=Stage.Room;message="";}
    if(Button(65,425,349,"부품 커스터마이징"))stage=Stage.Garage;
    if(Button(65,483,349,"설정"))stage=Stage.Options;
    Text(65,549,370,"선취 "+rules.target+"점    /    SPIN 1    OVER 2",16);
    Text(65,581,370,"BURST 2    /    XTREME 3  ·  주황 출구",16,gold);
    Text(65,632,359,message,13,gold);
   }else if(stage==Stage.Garage)Garage();
   else if(stage==Stage.Options){
    volume=Slider("효과음",173,volume*100,0,100,"%")/100;
    motion=Slider("카메라 흔들림",261,motion*100,0,100,"%")/100;
    Text(65,376,345,"WASD    방향 조절 · 회전력 소모");
    Text(65,428,345,"SPACE    발사 확정 / 돌진 / 다음");
    Text(65,480,345,"ESC    경기 종료 · 메뉴");
   }else Room();
   if(stage!=Stage.Menu&&stage<=Stage.Room&&Button(65,619,350,"메인 메뉴")){
    PlayerPrefs.SetFloat("flux.sound",volume);PlayerPrefs.SetFloat("flux.shake",motion);Home();
   }
   if(preview){
    Text(644,610,525,rules.blades[user.kit.b].name.ToUpper()+"   /   "+rules.locks[user.kit.r].name+"   /   "+rules.tips[user.kit.t].name,25,cyan,true);
    Text(644,657,525,"드래그하여 360° 회전",16,Color.white,true);
    if(Event.current.type==EventType.MouseDrag&&Event.current.mousePosition.x>470)angle-=Event.current.delta.x*.56f;
   }
  }else Battle();
 }
 void Garage(){
  var k=user.kit;
  for(int i=0;i<3;i++){
   float y=150+148*i;
   int n=i==0?k.b:i==1?k.r:k.t;
   int count=i==0?4:3;
   var b0=rules.blades[k.b];var r0=rules.locks[k.r];var t0=rules.tips[k.t];
   Text(65,y,350,new[]{"BLADE   /   "+b0.name,"RATCHET   /   "+r0.name,"BIT   /   "+t0.name}[i],18,cyan);
   for(int j=0;j<count;j++){
    float width=350f/count;
    var b1=rules.blades[j];var r1=rules.locks[j%3];var t1=rules.tips[j%3];
    var rect=new Rect(65+j*width,y+39,width-4,41);
    if(rect.Contains(Event.current.mousePosition)){b0=b1;r0=r1;t0=t1;}
    if(Button(rect.x,rect.y,rect.width,i==0?b1.name:i==1?r1.name:t1.name,n==j,41)&&j!=n&&swap<=0){
     pending=k;if(i==0)pending.b=j;else if(i==1)pending.r=j;else pending.t=j;
     swap=1;replaced=false;
    }
   }
   Text(65,y+87,382,i==0?$"공격 {b0.attack}   반경 {b0.radius}   질량 {b0.mass}":i==1?$"높이 {r0.height}   중심 {r0.center}   저항 {r0.resistance}":$"속도 {t0.speed}   마찰 {t0.grip}   감속 {t0.loss}   선회 {t0.curve}",15);
  }
  Text(65,577,360,"부품 위에 마우스를 올려 수치 비교",15,gold);
 }
 void Room(){
  if(link==null){
   Text(65,158,370,"호스트 IPv4    /    비우면 자동 감지",16);
   address=Field(205,address);
   if(Button(65,260,350,"방 만들기",true))Connect(true);
   Text(65,355,350,"참가 코드",17);roomCode=Field(402,roomCode);
   if(Button(65,456,350,"코드로 참가"))Connect(false);
   Text(65,536,350,"직접 연결  ·  TCP "+rules.port,16,gold);
  }else{
   Text(65,174,350,link.host?"HOST":"GUEST",19,gold);
   Text(65,222,350,link.code,17);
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
 void Battle(){
  Meter(a,27,left,cyan,!Guest);if(b)Meter(b,855,right,gold,Guest);
  Text(470,30,340,practice?"TRAINING":"ROUND   "+round,24,Color.white,true);
  if(stage==Stage.Aim){
   Box(35,204,397,328,panel);
   user.aim=Slider("방향",220,user.aim,-65,65,"°");
   user.tilt=Slider("기울기",296,user.tilt,0,30,"°");
   user.power=Slider("강도",371,user.power*100,30,100,"%")/100;
   if(Button(65,458,330,user.ready?"상대 대기 중":"발사 준비   /   SPACE",true))user.ready=true;
  }else if(stage==Stage.Count)Text(465,281,350,Mathf.CeilToInt(timer).ToString(),105,cyan,true);
  else if(stage==Stage.Fight){
   var cd=(Guest?b:a).cd;
   Box(374,646,532,53,panel);Text(374,653,532,"WASD   이동     /     SPACE   돌진   "+(cd>0?cd.ToString("0.0")+"s":"READY"),19,cyan,true);
  }else{
   Box(355,209,570,299,panel);
   string title=practice?"연습 종료":stage==Stage.Result?"ROUND   "+round:(Guest?right>left:left>right)?"VICTORY":"DEFEAT";
   float reveal=Mathf.Clamp01((Time.unscaledTime-scoreFlash)*3);
   Box(640-240*reveal,219,480*reveal,4,title=="DEFEAT"?gold:cyan);
   Text(355,237,570,title,40,title=="DEFEAT"?gold:cyan,true);Text(355,319,570,result,28,gold,true);
   if(Button(405,413,470,user.ready?"상대 대기 중":stage==Stage.Final?"재경기":"다음 라운드",true))user.ready=true;
  }
  if(Button(1116,661,137,"ESC  메뉴",false,38))Home();
 }
}
}

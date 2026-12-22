using UnityEngine;
namespace Flux {
public partial class League {
 int slot,selected;
 bool painting,choosingSkill;
 static readonly string[] labels={"블레이드","래칫","비트"};
 static readonly string[] patterns={"기본","줄무늬","체커","불꽃","링"};
 static readonly string[] finishes={"합금","무광","크롬","컬러 메탈"};
 void Workshop(){
  stage=Stage.Garage;slot=0;selected=user.kit.b;choosingSkill=painting=false;
 }
 void Garage(){
  for(int j=0;j<3;j++){
   if(Tab(64+118*j,129,118,labels[j],j==slot,40)&&swap<=0){
    choosingSkill=false;slot=j;selected=user.kit.Id(j);library.Fit(display,user.kit,rules);
   }
  }
  if(Tab(64,184,118,"부품",!painting&&!choosingSkill,36)&&swap<=0)choosingSkill=painting=false;
  if(Tab(182,184,118,"도색 · 데칼",painting,36)&&swap<=0){
   choosingSkill=false;painting=true;selected=user.kit.Id(slot);library.Fit(display,user.kit,rules);
  }
  if(Tab(300,184,118,"스킬",choosingSkill,36)&&swap<=0){
   choosingSkill=true;painting=false;selected=user.kit.Id(slot);library.Fit(display,user.kit,rules);
  }
  Text(502,102,646,"장착 스킬    "+arts[user.kit.skill],17,muted,true);
  if(choosingSkill){
   Text(65,244,354,"모든 블레이드에 장착 가능",17,muted);
   for(int i=0;i<arts.Length;i++){
    float y=292+108*i;
    bool active=user.kit.skill==i;
    if(Button(64,y,354,(i==0?"돌진  ·  ":"방어  ·  ")+arts[i]+(active?"     장착 중":""),active)&&!active){
     user.kit.skill=i;ShowKit();Play(Sfx.Fit,.32f);
    }
    Text(65,y+49,354,i==0?"0.46초 준비 후 상대를 향해 고속 돌진":"1.2초간 충격을 줄이고 상대에게 반격",16,muted);
   }
   Text(65,529,354,"게이지가 차면 스페이스로 발동",17,paper);
   return;
  }
  if(painting)PaintPanel();else BrowseParts();
 }
 void BrowseParts(){
  int equipped=user.kit.Id(slot);
  for(int i=0;i<Count(slot);i++){
   float x=64+(i%3)*119,y=245+(i/3)*57;
   int need=Requirement(slot,i);
   bool lockedPart=Rank<need;
   Box(x,y,113,51,i==selected?lemon:new Rect(x,y,113,51).Contains(Event.current.mousePosition)?hoverFill:surface);
   Text(x,y+1,113,PartName(slot,i),16,i==selected?coal:lockedPart?muted:paper,true);
   Text(x,y+24,113,lockedPart?"LV "+need+" 잠금":i==equipped?"장착 중":"LV "+need,12,i==selected?coal:lockedPart?muted:paper,true);
   if(GUI.Button(new Rect(x,y,113,51),GUIContent.none,GUIStyle.none)&&swap<=0){
    selected=i;
    var kit=user.kit;kit.Select(slot,i);RestorePaint(ref kit,slot);
    if(lockedPart||i==equipped){library.Fit(display,kit,rules);Play(Sfx.Menu,.2f);}
    else{pending=kit;swap=1;replaced=false;Play(Sfx.Fit,.32f);}
   }
  }
  Text(65,476,365,PartName(slot,selected)+"    "+(Rank<Requirement(slot,selected)?"미리보기":"장착 중"),19,paper);
  Text(65,515,365,Details(selected),15);
  if(selected!=equipped)Text(65,553,370,"현재   "+Details(equipped),14,muted);
  else Text(65,553,365,"선택하면 장착됩니다. 잠긴 부품은 미리보기만 가능해요.",14,muted);
 }
 string Details(int id){
  if(slot==0){var p=rules.blades[id];return $"공격 {p.attack}   반경 {p.radius}   질량 {p.mass}";}
  if(slot==1){var p=rules.locks[id];return $"높이 {p.height}   중심 {p.center}   저항 {p.resistance}";}
  var t=rules.tips[id];return $"속도 {t.speed}   마찰 {t.grip}   감속 {t.loss}   선회 {t.curve}";
 }
 int Swatches(float y,int current){
  for(int i=0;i<PaintJob.Palette.Length;i++){
   float x=64+29.6f*i;
   if(current==i)Box(x-2,y-2,29,33,lemon);
   Box(x,y,25,29,i==0?panel:PaintJob.Palette[i]);
   if(i==0)Text(x,y,25,"원",13,Color.white,true);
   if(GUI.Button(new Rect(x,y,25,29),GUIContent.none,GUIStyle.none))return i;
  }
  return current;
 }
 int Options(float y,int current,string[] names){
  float w=355f/names.Length;
  for(int i=0;i<names.Length;i++){
   var rect=new Rect(64+i*w,y,w-4,34);
   Box(rect.x,y,rect.width,34,i==current?lemon:surface);
   Text(rect.x,y+1,rect.width,names[i],15,i==current?coal:paper,true);
   if(GUI.Button(rect,GUIContent.none,GUIStyle.none))return i;
  }
  return current;
 }
 void PaintPanel(){
  var job=user.kit.Style(slot);var old=job;
  Text(65,237,360,"바디 색상    /    "+PartName(slot,user.kit.Id(slot)),16);
  job.dye=Swatches(271,job.dye);
  Text(65,308,350,"포인트 색상",16);
  job.trim=Swatches(342,job.trim);
  Text(65,381,350,"데칼",16);
  job.pattern=Options(411,job.pattern,patterns);
  Text(65,451,350,"표면 마감",16);
  job.finish=Options(482,job.finish,finishes);
  if(Button(65,535,350,"이 부품 도색 초기화",false,38))job=default;
  Text(65,578,365,"부품별 자동 저장   ·   첫 칸은 원래 색상",14,muted);
  if(job.Equals(old))return;
  user.kit.Paint(slot,job);
  PlayerPrefs.SetString(PaintKey(user.kit,slot),JsonUtility.ToJson(job));
  ShowKit();
 }
}
}

using UnityEngine;
namespace Flux {
public partial class League {
 int slot,selected;
 bool painting;
 static readonly string[] labels={"블레이드","래칫","비트"};
 static readonly string[] patterns={"기본","줄무늬","체커","불꽃","링"};
 static readonly string[] finishes={"합금","무광","크롬","컬러 메탈"};
 void Workshop(){
  stage=Stage.Garage;slot=0;selected=user.kit.b;painting=false;
 }
 void Garage(){
  for(int j=0;j<3;j++){
   if(Button(64+119*j,142,113,labels[j],j==slot,40)&&swap<=0){
    slot=j;selected=user.kit.Id(j);library.Fit(display,user.kit,rules);
   }
  }
  if(Button(64,193,170,"부품",!painting,36)&&swap<=0)painting=false;
  if(Button(243,193,172,"도색 · 데칼",painting,36)&&swap<=0){
   painting=true;selected=user.kit.Id(slot);library.Fit(display,user.kit,rules);
  }
  int family=(slot==0&&!painting?selected:user.kit.b)%4;
  Box(554,77,493,38,panel);
  Text(554,80,493,"SPACE    "+arts[family]+"    /    "+tipsArt[family],17,inks[family],true);
  if(painting)PaintPanel();else BrowseParts();
 }
 void BrowseParts(){
  int equipped=user.kit.Id(slot);
  for(int i=0;i<Count(slot);i++){
   float x=64+(i%3)*119,y=245+(i/3)*57;
   int need=Requirement(slot,i);
   bool lockedPart=Rank<need;
   Box(x,y,113,51,i==selected?cyan:lockedPart?new Color(.064f,.101f,.154f):new Color(.098f,.2f,.31f));
   Text(x,y+1,113,PartName(slot,i),16,i==selected?panel:Color.white,true);
   Text(x,y+24,113,lockedPart?"LV "+need+" 잠금":i==equipped?"장착 중":"LV "+need,12,i==selected?panel:lockedPart?gold:cyan,true);
   if(GUI.Button(new Rect(x,y,113,51),GUIContent.none,GUIStyle.none)&&swap<=0){
    selected=i;
    var kit=user.kit;kit.Select(slot,i);RestorePaint(ref kit,slot);
    if(lockedPart||i==equipped){library.Fit(display,kit,rules);Tone(.25f,1.2f);}
    else{pending=kit;swap=1;replaced=false;Tone(.23f,1.5f);}
   }
  }
  Text(65,476,365,PartName(slot,selected)+"   /   "+(Rank<Requirement(slot,selected)?"미리보기":"장착"),19,gold);
  Text(65,515,365,Details(selected),15);
  if(selected!=equipped)Text(65,553,370,"현재   "+Details(equipped),14,cyan);
  else Text(65,553,365,"부품 선택 시 자동 장착  ·  잠금 부품은 미리보기",14,cyan);
 }
 string Details(int id){
  if(slot==0){var p=rules.blades[id];return $"공격 {p.attack}   반경 {p.radius}   질량 {p.mass}";}
  if(slot==1){var p=rules.locks[id];return $"높이 {p.height}   중심 {p.center}   저항 {p.resistance}";}
  var t=rules.tips[id];return $"속도 {t.speed}   마찰 {t.grip}   감속 {t.loss}   선회 {t.curve}";
 }
 int Swatches(float y,int current){
  for(int i=0;i<PaintJob.Palette.Length;i++){
   float x=64+29.6f*i;
   if(current==i)Box(x-2,y-2,29,33,cyan);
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
   Box(rect.x,y,rect.width,34,i==current?cyan:new Color(.1f,.18f,.27f));
   Text(rect.x,y+1,rect.width,names[i],15,i==current?panel:Color.white,true);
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
  Text(65,578,365,"부품별 자동 저장   ·   첫 칸은 원래 색상",14,cyan);
  if(job.Equals(old))return;
  user.kit.Paint(slot,job);
  PlayerPrefs.SetString(PaintKey(user.kit,slot),JsonUtility.ToJson(job));
  ShowKit();
 }
}
}

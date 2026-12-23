using UnityEngine;
namespace Flux {
public partial class League {
 int slot,selected;
 bool painting;
 static readonly string[] labels={"블레이드","래칫","드라이버"};
 static readonly string[] patterns={"기본","줄무늬","체커","불꽃","링"};
 static readonly string[] finishes={"합금","무광","크롬","컬러 메탈"};
 void Workshop(){
  stage=Stage.Garage;slot=0;selected=user.kit.b;painting=details=false;
 }
 void Garage(){
  for(int j=0;j<3;j++){
   if(Tab(64+118*j,129,118,labels[j],j==slot,40)&&swap<=0){
    slot=j;selected=user.kit.Id(j);library.Fit(display,user.kit,rules);
   }
  }
  if(Tab(64,184,118,"부품",!painting&&!details,36)&&swap<=0)painting=details=false;
  if(Tab(182,184,118,"숙련도",details,36)&&swap<=0){details=true;painting=false;}
  if(Tab(300,184,118,"도색 · 데칼",painting,36)&&swap<=0){
   details=false;
   painting=true;selected=user.kit.Id(slot);library.Fit(display,user.kit,rules);
  }
  if(details)MasterPanel();else if(painting)PaintPanel();else BrowseParts();
 }
 string PartTypeName(int id)=>FluxRules.Tip.TypeLabel(slot==0?rules.blades[id].type:slot==1?rules.locks[id].type:rules.tips[id].driver);
 void BrowseParts(){
  int equipped=user.kit.Id(slot);
  for(int i=0;i<Count(slot);i++){
   float x=64+(i%3)*119,y=245+(i/3)*57;
   int need=Requirement(slot,i);
   bool lockedPart=Rank<need;
   float hover=Highlight(new Rect(x,y,113,51));
   Soft(x,y,112,51,11,i==selected?lemon:Color.Lerp(surface,hoverFill,hover));
   if(i==equipped&&i!=selected)Soft(x+7,y+7,6,6,3,lemon);
   Text(x,y+1,113,PartName(slot,i),17,i==selected?coal:lockedPart?muted:paper,true);
   Text(x,y+24,113,lockedPart?"LV "+need+" 잠금":PartTypeName(i),14,i==selected?coal:lockedPart?muted:paper,true);
   if(swap<=0&&Tap(new Rect(x,y,113,51))){
    selected=i;
    var kit=user.kit;kit.Select(slot,i);RestorePaint(ref kit,slot);
    if(lockedPart||i==equipped){library.Fit(display,kit,rules);}
    else{pending=kit;swap=1;replaced=false;Play(Sfx.Unclip,.4f);}
   }
  }
  Text(78,487,246,PartName(slot,selected)+"   ·   "+PartTypeName(selected),18,paper);
  Text(310,489,98,Rank<Requirement(slot,selected)?"미리보기":"장착 중",15,lemon,true);
  string trait=slot==0?rules.blades[selected].Trait:slot==1?rules.locks[selected].Trait:rules.tips[selected].Trait;
  Text(78,523,341,trait,16,paper);
  int tier=Tier(slot,selected);
  Text(78,557,161,ProgressText(slot,selected),16,lemon);
  string skill=rules.masteryMoves[GearBook.Index(slot,selected)+tier-1].Title;
  if(Button(241,554,164,skill+"   ›",false,38))details=true;
 }
 void Specs(float center,int id){
  int currentId=user.kit.Id(slot);
  int n=slot==2?4:3;
  float w=slot==2?134:156;
  void Stat(int j,string title,float value,float baseline){
   float x=center-w*n*.5f+j*w;
   if(j>0)Box(x,584,1,55,rule);
   Text(x,568,w,title,16,muted,true);
   Text(x,597,w,value.ToString("0.###"),25,paper,true);
   if(id!=currentId&&value!=baseline)
    Text(x,635,w,(value-baseline).ToString("+0.###;-0.###"),15,lemon,true);
  }
  if(slot==0){
   var p=rules.blades[id];var c=rules.blades[currentId];
   Stat(0,"공격력",p.attack,c.attack);Stat(1,"반경",p.radius,c.radius);Stat(2,"질량",p.mass,c.mass);
  }else if(slot==1){
   var p=rules.locks[id];var c=rules.locks[currentId];
   Stat(0,"높이",p.height,c.height);Stat(1,"무게중심",p.center,c.center);Stat(2,"버스트 저항",p.resistance,c.resistance);
  }else{
   var p=rules.tips[id];var c=rules.tips[currentId];
   Stat(0,"속도",p.speed,c.speed);Stat(1,"마찰",p.grip,c.grip);Stat(2,"회전 소모",p.loss,c.loss);Stat(3,"선회",p.curve,c.curve);
  }
 }

 int Swatches(float y,int current){
  for(int i=0;i<PaintJob.Palette.Length;i++){
   float x=64+29.6f*i;
   if(current==i)Soft(x-2,y,29,29,15,lemon);
   Soft(x,y+2,25,25,13,i==0?panel:PaintJob.Palette[i]);
   if(i==0)Text(x,y,25,"원",13,Color.white,true);
   if(Tap(new Rect(x,y,25,29)))return i;
  }
  return current;
 }
 int Options(float y,int current,string[] names){
  float w=355f/names.Length;
  for(int i=0;i<names.Length;i++){
   var rect=new Rect(64+i*w,y,w-4,34);
   Soft(rect.x,y,rect.width,34,10,i==current?lemon:surface);
   Text(rect.x,y+1,rect.width,names[i],15,i==current?coal:paper,true);
   if(Tap(rect))return i;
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

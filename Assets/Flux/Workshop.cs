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
  if(Button(65,619,352,"메인 메뉴로",false,48))ReturnToMenu();
 }
 string PartTypeName(int id)=>FluxRules.Tip.TypeLabel(slot==0?rules.blades[id].type:slot==1?rules.locks[id].type:rules.tips[id].driver);
 Texture2D gearThumbnails;
 void BrowseParts(){
  if(!gearThumbnails)gearThumbnails=Resources.Load<Texture2D>("GearThumbnails");
  int equipped=user.kit.Id(slot),hovered=-1;
  for(int i=0;i<Count(slot);i++){
   float x=64+(i%4)*90,y=239+(i/4)*90;
   var rect=new Rect(x,y,82,82);
   bool focus=rect.Contains(Event.current.mousePosition);
   if(focus)hovered=i;
   int need=Requirement(slot,i);
   bool lockedPart=Rank<need;
   float hover=Highlight(rect);
   if(i==selected||focus)Soft(x-2,y-2,86,86,15,i==selected?lemon:paper);
   Soft(x,y,82,82,13,Color.Lerp(i==selected?new Color32(26,61,70,255):surface,hoverFill,hover));
   if(gearThumbnails){
    int tile=GearBook.Index(slot,i)/3;
    var tint=GUI.color;
    if(lockedPart&&!focus&&i!=selected)GUI.color=tint*new Color(.66f,.69f,.78f,.82f);
    float size=70+hover*8;
    GUI.DrawTextureWithTexCoords(new Rect(rect.center.x-size*.5f,rect.center.y-size*.5f,size,size),
      gearThumbnails,new Rect((tile%8)*.125f,(3-tile/8)*.25f,.125f,.25f));
    GUI.color=tint;
   }else Text(x,y+24,82,PartName(slot,i),15,paper,true);
   if(i==equipped&&i!=selected)Soft(x+5,y+5,8,8,4,lemon);
   if(lockedPart)Hint(x,y+52,82,"Lv."+need,14,paper,true);
   if(swap<=0&&Tap(rect,lockedPart||i==equipped)){
    selected=i;
    var kit=user.kit;kit.Select(slot,i);RestorePaint(ref kit,slot);
    if(lockedPart||i==equipped)library.Fit(display,kit,rules);
    else{pending=kit;swap=1;replaced=false;Play(Sfx.Unclip,.4f);}
   }
  }
  // Reserve a fixed caption so hovering never covers a neighbouring part.
  int shown=hovered>=0?hovered:selected;
  float bottom=239+((Count(slot)+3)/4)*90+6;
  Text(66,bottom,160,PartName(slot,shown),23,paper);
  Text(219,bottom+3,140,PartTypeName(shown),18,lemon);
  if(Rank<Requirement(slot,shown))Text(333,bottom+5,83,"미리보기",15,muted,true);
  string trait=slot==0?rules.blades[shown].Trait:slot==1?rules.locks[shown].Trait:rules.tips[shown].Trait;
  Text(66,bottom+37,360,trait,16,paper);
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
  if(Button(65,535,350,"도색 초기화",false,38))job=default;

  if(job.Equals(old))return;
  user.kit.Paint(slot,job);
  PlayerPrefs.SetString(PaintKey(user.kit,slot),JsonUtility.ToJson(job));
  ShowKit();
 }
}
}

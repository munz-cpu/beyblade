using UnityEngine;
namespace Flux {
public partial class League {
 const string MasterKey="flux.gear.mastery.v1";
 [System.Serializable] class MasterSave {public int[] points=new int[28];}
 MasterSave mastery=new();
 bool details;
 string gearReward="";
 int SecondTier=>Mathf.Max(1,rules.masterySecond);
 int ThirdTier=>Mathf.Max(SecondTier+1,rules.masteryThird);
 int Points(int part,int id)=>mastery.points[GearBook.Index(part,id)/3];
 int Tier(int part,int id)=>Points(part,id)>=ThirdTier?3:Points(part,id)>=SecondTier?2:1;
 void LoadMastery(){
  var saved=PlayerPrefs.GetString(MasterKey,"");
  mastery=new MasterSave();
  if(!string.IsNullOrEmpty(saved)){
   try{
    var data=JsonUtility.FromJson<MasterSave>(saved);
    if(data?.points?.Length==28)mastery=data;
   }catch(System.ArgumentException){Debug.LogWarning("숙련도 저장 데이터를 읽을 수 없습니다.");}
  }
  RefreshTiers();
 }
 void RefreshTiers(){
  user.kit.tiers=0;
  for(int s=0;s<3;s++)user.kit.tiers|=(Tier(s,user.kit.Id(s))-1)<<(2*s);
 }
 void EarnMastery(bool win){
  int delta=win?2:1,changed=0;
  string unlocked="";
  for(int s=0;s<3;s++){
   int id=user.kit.Id(s),index=GearBook.Index(s,id);
   int before=Tier(s,id);
   if(before==3)continue;
   changed++;
   mastery.points[index/3]=Mathf.Min(ThirdTier,Mathf.Max(0,Points(s,id))+delta);
   int after=Tier(s,id);
   if(after>before)unlocked+=(unlocked==""?"":"   ")+PartName(s,id)+"  "+rules.masteryMoves[index+after-1].Title;
  }
  RefreshTiers();
  gearReward=unlocked!=""?"해금   "+unlocked:changed>0?$"장착 부품 숙련도  +{delta}":"숙련도 MAX";
  PlayerPrefs.SetString(MasterKey,JsonUtility.ToJson(mastery));
 }
 string ProgressText(int part,int id){
  int tier=Tier(part,id);
  return tier==3?"숙련 3  MAX":$"숙련 {tier}    {Points(part,id)} / {(tier==1?SecondTier:ThirdTier)}";
 }
 void MasterPanel(){
  int tier=Tier(slot,selected),index=GearBook.Index(slot,selected);
  Text(66,235,190,PartName(slot,selected),26);
  Text(250,241,164,ProgressText(slot,selected),17,lemon,true);
  int next=tier==1?SecondTier:ThirdTier;
  int floor=tier==1?0:SecondTier;
  Soft(66,286,350,5,2,rule);
  float width=350*Mathf.Clamp01((float)(Points(slot,selected)-floor)/(next-floor));
  if(width>0)Soft(66,286,width,5,2,lemon);
  for(int i=0;i<3;i++){
   float y=305+i*76;
   bool active=i<tier;
   var parts=rules.masteryMoves[index+i].description.Split('·');
   Text(80,y+1,200,$"{i+1}    {parts[0]}",18,active?lemon:muted);
   Text(275,y+2,134,active?"활성":(i==1?SecondTier:ThirdTier)+"점 해금",15,active?lemon:muted,true);
   Text(80,y+30,330,parts.Length>1?parts[1]:"",16,paper);
  }
  Text(66,539,354,tier==3?"최고 숙련도  ·  라운드당 각 효과 1회":$"다음 해금까지 {next-Points(slot,selected)}점   ·   승리 2점 / 그 외 1점",16,muted);
  Text(66,571,354,"연습과 발사 실격은 숙련도에서 제외됩니다.",15,muted);
 }
 void GearPulse(Rotor r,ref Cue cue,Vector3 p){
  int added=r.procs&~cue.seen;
  if(added!=0){
   cue.seen=r.procs;cue.pulse=Time.unscaledTime;
   Flash(p,r.blade.tint,14,5);
   if(r==Mine){
    string text="";
    for(int i=0;i<9;i++)if((added&(1<<i))!=0){
     int part=i/3,id=user.kit.Id(part);
     text+=(text==""?"":"  ·  ")+PartName(part,id)+" "+rules.masteryMoves[GearBook.Index(part,id)+i%3].Title;
    }
    cue.move=text;
   }
  }
  if(cue.seen!=0&&Time.unscaledTime-cue.pulse<.4f)Ring(p,r.blade.tint,Time.unscaledTime-cue.pulse,.4f,1.8f);
 }
 void MasterBanner(){
  if(stage!=Stage.Fight||WatchingOut)return;
  var cue=free?cues[localSeat]:Guest?second:first;
  if(string.IsNullOrEmpty(cue.move)||Time.unscaledTime-cue.pulse>1.12f)return;
  Hint(389,537,502,cue.move,17,lemon,true);
 }
}
}

using UnityEngine;
namespace Flux {
public partial class League {
 const string ExperienceKey="flux.career.xp";
 int xp,gained,priorRank,roundWinner;
 int Rank=>Mathf.Clamp(1+xp/rules.xpPerRank,1,9);
 int Requirement(int slot,int index)=>slot==0?rules.bladeLevels[index]:slot==1?rules.lockLevels[index]:rules.bitLevels[index];
 string PartName(int slot,int id)=>slot==0?rules.blades[id].name:slot==1?rules.locks[id].name:rules.tips[id].name;
 int Count(int slot)=>slot==0?rules.blades.Length:slot==1?rules.locks.Length:rules.tips.Length;
 string Unlocks(int rank){
  string names="";
  for(int slot=0;slot<3;slot++)
   for(int i=0;i<Count(slot);i++)if(Requirement(slot,i)==rank)
    names+=(names.Length>0?"  ·  ":"")+PartName(slot,i);
  return names;
 }
 void LoadCareer(){
  LoadMastery();
  xp=Mathf.Max(0,PlayerPrefs.GetInt(ExperienceKey));
  for(int slot=0;slot<3;slot++){
   if(Requirement(slot,user.kit.Id(slot))>Rank)user.kit.Select(slot,0);
   RestorePaint(ref user.kit,slot);
  }
 }
 static string PaintKey(Kit kit,int slot)=>"flux.paint."+slot+"."+kit.Id(slot);
 static void RestorePaint(ref Kit kit,int slot){
  var job=JsonUtility.FromJson<PaintJob>(PlayerPrefs.GetString(PaintKey(kit,slot),"{}"));
  kit.Paint(slot,job.Valid?job:default);
 }
 void AwardRound(){
  gained=0;
#if UNITY_EDITOR
  if(debugRound)return;
#endif
  if(practice||roundWinner==0)return;
  priorRank=Rank;
  bool win=free?roundWinner==localSeat+1:roundWinner==(Guest?-1:1);
  gained=rules.roundXP+(win?rules.winXP:0)+(win&&stage==Stage.Final?rules.matchXP:0);
  EarnMastery(win);
  xp+=gained;
  PlayerPrefs.SetInt(ExperienceKey,xp);
  PlayerPrefs.Save();
 }
 void CareerBar(){
  float value=Rank==9?1:(xp%rules.xpPerRank)/(float)rules.xpPerRank;
  Soft(791,23,442,66,19,panel);
  Text(811,30,105,"LV. "+Rank,21,lemon);
  Text(903,34,92,xp+" XP",16,paper);
  Text(1000,34,248,Rank==9?"최고 레벨":(rules.xpPerRank-xp%rules.xpPerRank)+" XP 후  "+Unlocks(Rank+1),16,muted);
  Soft(811,71,401,5,3,rule);Soft(811,71,value*401,5,3,lemon);
 }
 void RewardLine(){
  if(gained<=0)return;
  string info=Rank>priorRank?$"LV {Rank}   해제   {Unlocks(Rank)}":$"LV {Rank}    {xp} XP";
  Text(355,367,570,$"+{gained} XP    /    "+info,17,muted,true);
 }
}
}

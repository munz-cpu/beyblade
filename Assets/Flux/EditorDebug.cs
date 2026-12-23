#if UNITY_EDITOR
using UnityEngine;
namespace Flux {
public partial class League {
 [System.NonSerialized] bool debugRound;
 public bool DebugLocal=>Application.isPlaying&&source&&link==null&&stage!=Stage.Room;
 public bool DebugCanStart=>DebugLocal&&stage==Stage.Menu&&!tutorial&&!picking;
 public Stage DebugStage=>stage;
 public string DebugSummary=>$"{stage}    ·    {courts[arena]}    ·    R{round}    {left} : {right}";
 public bool DebugNoRewards=>debugRound;
 public Rotor DebugRotor(bool rival)=>rival?b:a;
 public bool DebugCanEdit=>DebugCanStart||(DebugLocal&&stage==Stage.Garage&&swap<=0);
 public int DebugRank=>Rank;
 public int DebugXP=>xp;
 public int DebugMasteryMax=>ThirdTier;
 public int DebugMasteryMid=>SecondTier;
 public int DebugPartCount(int part)=>Count(part);
 public string DebugPartName(int part,int id)=>PartName(part,id);
 public int DebugPoints(int part,int id)=>Points(part,id);
 public int DebugTier(int part,int id)=>Tier(part,id);
 public void DebugSetRank(int rank){
  if(!DebugCanEdit)return;
  rank=Mathf.Clamp(rank,1,9);
  if(rank==Rank)return;
  xp=(rank-1)*rules.xpPerRank+xp%rules.xpPerRank;
  PlayerPrefs.SetInt(ExperienceKey,xp);
  for(int s=0;s<3;s++){
   if(Requirement(s,user.kit.Id(s))<=Rank)continue;
   user.kit.Select(s,0);
   RestorePaint(ref user.kit,s);
  }
  ShowKit();
  if(stage==Stage.Garage)selected=user.kit.Id(slot);
  PlayerPrefs.Save();
 }
 public void DebugSetPoints(int part,int id,int points){
  if(!DebugCanEdit||part<0||part>=3||id<0||id>=Count(part))return;
  mastery.points[GearBook.Index(part,id)/3]=Mathf.Clamp(points,0,ThirdTier);
  RefreshTiers();
  PlayerPrefs.SetString(MasterKey,JsonUtility.ToJson(mastery));
  PlayerPrefs.Save();
 }
 public void DebugMenuIntro(){
  if(DebugLocal&&stage<=Stage.Room)menuPage=-1;
 }
 public void DebugBegin(bool passive,int tier,bool opposite){
  if(!DebugCanStart||tier<0||tier>3)return;
  launchOnly=passive;
  Begin(false);
  debugRound=true;
  if(tier>0){
   var test=user.kit;
   test.tiers=(tier-1)*21;
   a.Setup(rules,test,a.P,library);
   a.allowSpinTransfer=passive;
  }
  var shot=user;
  shot.aim=0;shot.tilt=4;shot.power=.92f;shot.mouseShot=true;shot.reverseSpin=false;
  var rival=shot;rival.kit=remote.kit;rival.reverseSpin=opposite;
  Change(Stage.Fight);
  a.Launch(shot,1);b.Launch(rival,-1);
  Play(Sfx.Launch,.55f);
 }
 public void DebugHome(){if(DebugLocal)Home();}
 public enum DebugAction { Spin, Charge, Lock, Burst, Stop, Perfect, Partial }
 public void DebugApply(bool rival,DebugAction action,float speed=0){
  var top=DebugRotor(rival);
  if(!DebugLocal||stage!=Stage.Fight||!top)return;
  debugRound=true;
  switch(action){
   case DebugAction.Spin:
    top.spin=Mathf.Clamp(speed,0,top.body.maxAngularVelocity);
    top.body.angularVelocity=Vector3.up*(top.spin*top.SpinSign);break;
   case DebugAction.Charge:top.charge=1;top.cd=0;break;
   case DebugAction.Lock:top.DamageLocks(10000);break;
   case DebugAction.Burst:top.DamageLocks(10000);top.DamageLocks(10000);break;
   case DebugAction.Stop:top.spin=0;break;
   case DebugAction.Perfect:ParryImpact(top.P,ParryGrade.Perfect);break;
   case DebugAction.Partial:ParryImpact(top.P,ParryGrade.Partial);break;
  }
 }
}
}
#endif

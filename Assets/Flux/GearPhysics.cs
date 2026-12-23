using UnityEngine;
namespace Flux {
public partial class Rotor {
 Kit battleKit;
 int contacts;
 internal int procs;
 float age,shield,steady,economy,curve,brake,rush,sapTime,sapRate;
 Vector3 queuedImpulse;
 float queuedTurn,queuedKick;
 bool halt;
 void ResetMastery(Kit kit){
  battleKit=kit;contacts=procs=0;
  sapTime=sapRate=0;
  age=shield=steady=economy=curve=brake=rush=queuedTurn=queuedKick=0;
  queuedImpulse=Vector3.zero;halt=false;
 }
 void MasteryContact(Rotor foe,float speed){
  contacts++;
  if(contacts<=3)Activate((When)((int)When.First+contacts-1),foe);
  if(speed>=rules.masteryImpact)Activate(When.Hard,foe);
 }
 // A nine-bit mask also lets guests detect every simultaneous activation.
 void Activate(When trigger,Rotor foe=null){
  for(int slot=0;slot<3;slot++){
   int start=GearBook.Index(slot,battleKit.Id(slot));
   int level=battleKit.Tier(slot);
   for(int i=0;i<level;i++){
    int mask=1<<(3*slot+i);
    if((procs&mask)!=0)continue;
    var move=rules.masteryMoves[start+i];
    if(move.trigger!=trigger)continue;
    procs|=mask;
    ApplyMove(move,foe);
   }
  }
 }
 void ApplyMove(MasterMove move,Rotor foe){
  float n=move.amount;
  switch(move.effect){
   case Effect.Push:case Effect.Side:
    if(foe&&!foe.Blocking){
     var dir=(foe.P-P).normalized;
     if(move.effect==Effect.Side)dir=Vector3.Cross(Vector3.up,dir)*SpinSign;
     foe.queuedImpulse+=dir*n;
    }
    break;
   case Effect.Sap:
    if(foe&&!foe.Blocking){foe.sapTime=3;foe.sapRate=n/3;}
    break;
   case Effect.Shear:if(foe&&!foe.Blocking)foe.spin=Mathf.Max(0,foe.spin-n);break;
   case Effect.Tilt:if(foe&&!foe.Blocking)foe.lean=Mathf.Min(48,foe.lean+n);break;
   case Effect.Turn:queuedTurn+=n*SpinSign;break;
   case Effect.Kick:queuedKick+=n;break;
   case Effect.Stop:halt=true;break;
   case Effect.Rush:rush+=n;break;
   case Effect.Curve:curve+=n;break;
   case Effect.Brake:brake+=n;break;
   case Effect.Shield:shield+=n;break;
   case Effect.Balance:steady+=n;break;
   case Effect.Economy:economy+=n;break;
   case Effect.Recover:spin=Mathf.Min(body.maxAngularVelocity,spin+n);break;
  }
 }
 void MasteryStep(float dt){
  age+=dt;
  if(sapTime>0){
   spin=Mathf.Max(0,spin-sapRate*Mathf.Min(dt,sapTime));sapTime-=dt;
  }
  if(age>=.1f)Activate(When.Launch);
  if(age>=.55f&&P.magnitude>4)Activate(When.Edge);
  if(P.sqrMagnitude<=2.25f)Activate(When.Center);
  if(age>=5)Activate(When.Late);
  if(lean>=14)Activate(When.Tilt);
  if(Locks==1)Activate(When.Crack);
  if(spin<36)Activate(When.Low);
  if(queuedKick!=0||queuedTurn!=0||halt||queuedImpulse.sqrMagnitude>0){
   Vector3 v=Quaternion.Euler(0,queuedTurn,0)*V;
   if(halt)v*=.12f;
   var dir=v.sqrMagnitude>.01f?v.normalized:-P.normalized;
   body.linearVelocity=v+queuedImpulse+dir*queuedKick;
   halt=false;queuedImpulse=Vector3.zero;queuedKick=queuedTurn=0;
  }
  if(steady>0)lean=Mathf.MoveTowards(lean,0,dt*65);
  steady-=dt;shield-=dt;economy-=dt;
  brake-=dt;curve-=dt;rush-=dt;
 }
 Vector3 MasteryForce(){
  Vector3 f=Vector3.zero;
  if(curve>0)f+=Vector3.Cross(Vector3.up,V)*SpinSign*2.65f;
  if(brake>0)f-=V*5;
  if(rush>0&&V.magnitude<17)f+=V.normalized*9;
  return f;
 }
}
}

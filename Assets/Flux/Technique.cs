using UnityEngine;
namespace Flux {
public partial class Rotor {
 public int style {get;private set;}
 public float charge,art,guard,recovery;
 public int counters;
 Vector3 line;
 public bool Casting=>art>0;
 public bool Blocking=>guard>0||(Casting&&style==1);
 public bool Striking=>Casting&&((style==0&&art<=.74f)||(style==3&&(art>.78f||art<.48f)));
 public bool Ready=>charge>=1&&spin>8&&!Casting&&guard<=0;
 void ResetArt(int index){
  style=index%4;
  charge=rules.initialCharge;
  lastParry=ParryGrade.None;consumed=false;remoteVelocity=Vector3.zero;
  counters=0;art=guard=recovery=0;
 }
 void Technique(Command u,Rotor foe,float dt){
  float before=art;
  art=Mathf.Max(0,art-dt);
  recovery=Mathf.Max(0,recovery-dt);
  guard=consumed?0:Mathf.Max(0,guard-dt);consumed=false;
  if(guard<.0001f)guard=0;
  if(!Casting)charge=Mathf.Min(1,charge+dt*(riding?2.4f:1)/rules.chargeSeconds);
  if(u.special&&Ready){
   charge=0;art=1.2f;spin-=4;
   riding=assisted=false;grace=boostTime=0;
   rail=1.2f;
   line=foe?(foe.P+foe.V*.1f-P).normalized:u.Move.normalized;
   if(line.sqrMagnitude<.01f)line=V.sqrMagnitude>.01f?V.normalized:Vector3.forward;
   if(style==3)body.linearVelocity=Quaternion.Euler(0,55,0)*line*19;
  }else if(u.parry&&recovery<=0&&!Casting&&spin>5){
   guard=rules.parryWindow;recovery=rules.parryCooldown;
   spin-=2;
  }
  if(!Casting)return;
  switch(style){
   case 0:
    if(art>.74f)body.linearVelocity=Vector3.MoveTowards(V,-line*3,dt*92);
    else if(before>.74f)body.linearVelocity=line*rules.railDash*1.16f;
    break;
   case 1:
    body.AddForce(-V*9,ForceMode.Acceleration);
    lean=Mathf.MoveTowards(lean,0,dt*38);
    break;
   case 2:
    if(foe&&!(foe.Casting&&foe.style==1)){
     var delta=P-foe.P;
     if(delta.magnitude<rules.vortexRadius)
      foe.body.AddForce((delta.normalized*37+Vector3.Cross(Vector3.up,delta.normalized)*12),ForceMode.Acceleration);
    }
    body.AddForce(-V*3,ForceMode.Acceleration);
    break;
   case 3:
    if(art<=.78f&&art>.48f)body.AddForce(-V*14,ForceMode.Acceleration);
    if(before>.48f&&art<=.48f){
     if(foe)line=(foe.P+foe.V*.08f-P).normalized;
     body.linearVelocity=line*rules.railDash;
    }
    break;
  }
 }
 float Clash(Rotor foe,float shock){
  if(!Casting)charge=Mathf.Clamp01(charge+Mathf.Min(.19f,shock*.012f));
  if(Blocking){
   lastParry=Timing;
   if(guard>0)charge=Mathf.Min(1,charge+(lastParry==ParryGrade.Perfect?.32f:.12f));
   counters++;
   return shock*(lastParry==ParryGrade.Partial?.55f:.13f);
  }
  if(foe.Blocking)return shock*(foe.Casting?2.15f:foe.Timing==ParryGrade.Perfect?1.56f:1);
  if(foe.Striking)return shock*(foe.style==0?1.85f:1.46f);
  if(Striking||Casting&&style==2)return shock*.4f;
  return shock;
 }
}
}

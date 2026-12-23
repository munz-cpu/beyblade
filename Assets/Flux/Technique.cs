using UnityEngine;
namespace Flux {
public partial class Rotor {
 public float charge,art,guard;
 public int counters;
 public const float StrikeDuration=.74f;
 Vector3 bankDirection,bankNormal;
 public const float BankStart=StrikeDuration+1;
 public bool WindingUp=>art>BankStart;
 public bool Casting=>art>0;
 public bool Blocking=>guard>0;
 public bool Striking=>Casting&&art<=StrikeDuration;
 public bool Ready=>spin>8&&guard<=0&&charge>=1&&!Casting;
 void ResetArt(){
  charge=rules.initialCharge;
  lastParry=ParryGrade.None;consumed=false;remoteVelocity=Vector3.zero;
  counters=0;art=guard=0;bankNormal=Vector3.zero;
 }
 bool CatchWall(Collision c){
  if(WindingUp||art<=StrikeDuration||body.isKinematic||!(c.collider is MeshCollider))return false;
  bankNormal=Vector3.ProjectOnPlane(c.GetContact(0).normal,Vector3.up).normalized;
  return true;
 }
 void OnCollisionStay(Collision c){CatchWall(c);}
 void Technique(Command u,Rotor foe,float dt){
  guard=consumed?0:Mathf.Max(0,guard-dt);consumed=false;
  if(guard<.0001f)guard=0;
  if(!Casting)charge=Mathf.Min(1,charge+dt*(riding?2.4f:1)/rules.chargeSeconds);
  if(u.special&&Ready){
   charge=0;art=BankStart+rules.strikeWindup;spin-=4;
   riding=assisted=false;grace=boostTime=0;rail=art;
   bankNormal=Vector3.zero;
   body.linearVelocity=V*.35f;
   return;
  }
  // Encode preparation in the replicated art timer. Ignore walls until propulsion begins.
  if(WindingUp){
   art-=dt;
   if(art>BankStart+.0001f){
    body.linearVelocity=V*Mathf.Exp(-dt*5);
    return;
   }
   art=BankStart;
   bankDirection=P.sqrMagnitude>.16f?P.normalized:foe?(P-foe.P).normalized:-u.Move.normalized;
   if(bankDirection.sqrMagnitude<.01f)bankDirection=Vector3.back;
  }
  if(!Casting)return;
  if(Striking){art=Mathf.Max(0,art-dt);return;}
  if(bankNormal.sqrMagnitude<.5f){
   art-=dt;
   if(art<=StrikeDuration){art=0;return;}
   body.linearVelocity=bankDirection*rules.bankSpeed;
   return;
  }
  // Use the actual wall normal and keep the redirected shot inside the arena.
  var reflected=Vector3.Reflect(bankDirection,bankNormal);
  float speed=rules.railDash*1.16f;
  var aim=reflected;
  if(foe){
   float lead=Mathf.Min(.18f,(foe.P-P).magnitude/speed);
   aim=(foe.P+foe.V*lead-P).normalized;
  }else if(u.Move.sqrMagnitude>.01f)aim=u.Move.normalized;
  if(Vector3.Dot(aim,bankNormal)<.06f)aim=reflected;
  body.linearVelocity=aim*speed;
  art=StrikeDuration;rail=art;bankNormal=Vector3.zero;
 }
 float Clash(Rotor foe,float shock){
  if(!Casting)charge=Mathf.Clamp01(charge+Mathf.Min(.19f,shock*.012f));
  if(Blocking){
   lastParry=Timing;
   charge=Mathf.Min(1,charge+(lastParry==ParryGrade.Perfect?.32f:.12f));
   counters++;
   return shock*(lastParry==ParryGrade.Partial?.55f:.13f);
  }
  if(foe.Blocking)return shock*(foe.Timing==ParryGrade.Perfect?1.56f:1);
  if(foe.Striking)return shock*1.85f;
  if(Striking)return shock*.4f;
  return shock;
 }
}
}

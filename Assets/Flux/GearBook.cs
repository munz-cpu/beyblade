using UnityEngine;
namespace Flux {
public enum When { Launch,Center,Edge,First,Second,Third,Hard,Tilt,Late,Crack,Low }
public enum Effect { Push,Shear,Side,Tilt,Turn,Rush,Kick,Curve,Stop,Brake,Shield,Balance,Economy,Recover,Sap }
[System.Serializable] public struct MasterMove {
 public When trigger;
 public Effect effect;
 public float amount;
 public string description;
 public MasterMove(When trigger,Effect effect,float amount,string description){
  this.trigger=trigger;this.effect=effect;this.amount=amount;this.description=description;
 }
 public string Title=>description.Split('·')[0];
}
public static class GearBook {
 public static int Index(int slot,int id)=>(slot==0?id:slot==1?12+id:20+id)*3;
 public static MasterMove[] Create()=>new MasterMove[]{
  // Raptor
  new(When.First,Effect.Push,5f,"갈퀴·첫 충돌에 상대를 밀어냄"),
  new(When.Second,Effect.Shear,4f,"절단·두 번째 충돌에 상대 회전 감소"),
  new(When.Crack,Effect.Rush,1.6f,"역습·잠금 파손 후 재가속"),
  // Bastion
  new(When.First,Effect.Shield,2f,"성벽·첫 충돌부터 충격 완화"),
  new(When.Crack,Effect.Stop,0f,"고정·잠금 파손 시 급정지"),
  new(When.Third,Effect.Push,7f,"철벽·세 번째 충돌에 상대를 밀어냄"),
  // Halo
  new(When.Center,Effect.Economy,3f,"후광·중앙 진입 시 회전 절약"),
  new(When.Second,Effect.Balance,2f,"평형·두 번째 충돌부터 자세 안정"),
  new(When.Low,Effect.Recover,9f,"잔광·저회전 시 회전 회복"),
  // Vector
  new(When.First,Effect.Turn,55f,"굴절·첫 충돌 후 방향 전환"),
  new(When.Center,Effect.Rush,1.4f,"직선·중앙 진입 시 가속"),
  new(When.Third,Effect.Shield,2f,"반전·세 번째 충돌부터 충격 완화"),
  // Fang
  new(When.First,Effect.Shear,4f,"송곳니·첫 충돌에 상대 회전 감소"),
  new(When.Hard,Effect.Push,4f,"파열·강한 충돌에 상대를 밀어냄"),
  new(When.Third,Effect.Recover,8f,"포식·세 번째 충돌에 회전 회복"),
  // Aegis
  new(When.Hard,Effect.Shield,2f,"방패·강한 충돌부터 충격 완화"),
  new(When.First,Effect.Brake,1.3f,"제동·첫 충돌 후 감속"),
  new(When.Crack,Effect.Balance,4f,"복원·잠금 파손 후 자세 안정"),
  // Orbit
  new(When.Launch,Effect.Curve,1.25f,"공전·발사 직후 넓은 곡선 주행"),
  new(When.Edge,Effect.Economy,4f,"활공·외곽 진입 시 회전 절약"),
  new(When.Center,Effect.Recover,7f,"귀환·중앙 진입 시 회전 회복"),
  // Prism
  new(When.First,Effect.Side,4f,"굴절광·첫 충돌에 상대를 옆으로 튕김"),
  new(When.Second,Effect.Turn,-65f,"반사·두 번째 충돌 후 역방향 선회"),
  new(When.Crack,Effect.Economy,4f,"분광·잠금 파손 후 회전 절약"),
  // Bolt
  new(When.Launch,Effect.Rush,1.05f,"번개·발사 직후 직선 가속"),
  new(When.First,Effect.Push,3f,"낙뢰·첫 충돌에 상대를 밀어냄"),
  new(When.Second,Effect.Rush,1.5f,"재점화·두 번째 충돌 후 재가속"),
  // Titan
  new(When.First,Effect.Brake,1.6f,"중량·첫 충돌 후 반동 제동"),
  new(When.Second,Effect.Shield,3f,"갑주·두 번째 충돌부터 충격 완화"),
  new(When.Hard,Effect.Side,6f,"격돌·강한 충돌에 상대를 옆으로 튕김"),
  // Quill
  new(When.First,Effect.Shear,6f,"가시·첫 충돌에 상대 회전 감소"),
  new(When.Second,Effect.Side,5f,"쐐기·두 번째 충돌에 상대를 옆으로 튕김"),
  new(When.Third,Effect.Sap,9f,"독침·세 번째 충돌 후 3초간 상대 회전 감소"),
  // Nova
  new(When.Center,Effect.Curve,1.2f,"성운·중앙 통과 시 곡선 주행"),
  new(When.Hard,Effect.Recover,5f,"점화·강한 충돌에 회전 회복"),
  new(When.Crack,Effect.Kick,6f,"초신성·파손 시 속도 추가"),
  // Lift
  new(When.First,Effect.Tilt,8f,"들기·첫 충돌에 상대 기울이기"),
  new(When.Hard,Effect.Side,4f,"비틀기·강한 충돌에 측면 반동"),
  new(When.Third,Effect.Push,5f,"띄우기·세 번째 충돌에 밀어냄"),
  // Vault
  new(When.First,Effect.Balance,2f,"잠금·첫 충돌 후 자세 안정"),
  new(When.Second,Effect.Shield,2f,"방벽·두 번째 충돌부터 충격 완화"),
  new(When.Low,Effect.Stop,0f,"고착·저회전 시 급정지"),
  // Axis
  new(When.Tilt,Effect.Balance,2f,"축정렬·기울면 자세 안정"),
  new(When.Center,Effect.Brake,1.4f,"정착·중앙 진입 시 감속"),
  new(When.Crack,Effect.Turn,90f,"전환·파손 시 직각 선회"),
  // Flux
  new(When.Second,Effect.Economy,3f,"순환·두 번째 충돌 후 회전 절약"),
  new(When.Edge,Effect.Turn,-40f,"회귀·외곽 진입 시 방향 전환"),
  new(When.Low,Effect.Balance,3f,"안정·저회전 시 자세 회복"),
  // Crown
  new(When.Hard,Effect.Tilt,10f,"왕관·강한 충돌에 상대 기울이기"),
  new(When.First,Effect.Turn,35f,"회전날·첫 충돌 후 선회"),
  new(When.Crack,Effect.Rush,1.7f,"반격·잠금 파손 후 재가속"),
  // Core
  new(When.Late,Effect.Recover,4f,"비축·발사 5초 후 회전 회복"),
  new(When.Tilt,Effect.Economy,3f,"보존·기울면 회전 절약"),
  new(When.Crack,Effect.Balance,3f,"중심·파손 후 자세 안정"),
  // Helix
  new(When.Second,Effect.Turn,80f,"나선·두 번째 충돌 후 급선회"),
  new(When.Edge,Effect.Curve,1.3f,"선회·외곽 진입 시 곡선 주행"),
  new(When.Third,Effect.Side,6f,"꼬임·세 번째 충돌에 측면 반동"),
  // Atlas
  new(When.Crack,Effect.Shield,3f,"지탱·잠금 파손 후 충격 완화"),
  new(When.Hard,Effect.Brake,1.2f,"버팀·강한 충돌 후 감속"),
  new(When.Third,Effect.Balance,3f,"균형·세 번째 충돌 후 자세 안정"),
  // Drift
  new(When.First,Effect.Turn,-45f,"표류·첫 충돌 후 역방향 선회"),
  new(When.Edge,Effect.Rush,1.1f,"가속·외곽 진입 시 가속"),
  new(When.Low,Effect.Curve,1.4f,"미끄럼·저회전 시 곡선 주행"),
  // Anchor
  new(When.Center,Effect.Brake,1.8f,"정박·중앙 진입 시 감속"),
  new(When.Hard,Effect.Stop,0f,"닻·강한 충돌 후 급정지"),
  new(When.Crack,Effect.Shield,2f,"고정·파손 후 충격 완화"),
  // Needle
  new(When.Center,Effect.Balance,2.5f,"직립·중앙 진입 시 자세 안정"),
  new(When.Late,Effect.Economy,4f,"침착·발사 5초 후 회전 절약"),
  new(When.Low,Effect.Recover,6f,"끈기·저회전 시 회전 회복"),
  // Sprint
  new(When.Launch,Effect.Kick,3f,"출발·발사 속도 추가"),
  new(When.First,Effect.Rush,1.2f,"추격·첫 충돌 후 가속"),
  new(When.Edge,Effect.Turn,65f,"코너·외곽 진입 시 급선회"),
  // Glide
  new(When.Launch,Effect.Economy,3f,"부유·발사 직후 회전 절약"),
  new(When.Late,Effect.Curve,1f,"활주·발사 5초 후 곡선 주행"),
  new(When.Edge,Effect.Recover,5f,"순풍·외곽 진입 시 회전 회복"),
  // Brake
  new(When.Edge,Effect.Brake,2f,"감속·외곽 진입 시 속도 억제"),
  new(When.First,Effect.Stop,0f,"제동·첫 충돌 후 급정지"),
  new(When.Low,Effect.Shield,3f,"안전판·저회전 시 충격 완화"),
  // Gyro
  new(When.Launch,Effect.Balance,2f,"자이로·발사 직후 자세 안정"),
  new(When.Second,Effect.Curve,1.5f,"회피·두 번째 충돌 후 곡선 주행"),
  new(When.Tilt,Effect.Recover,6f,"보정·기울면 회전 회복"),
  // Surge
  new(When.Second,Effect.Kick,5f,"도약·두 번째 충돌 후 속도 추가"),
  new(When.Hard,Effect.Turn,-55f,"반전·강한 충돌 후 방향 전환"),
  new(When.Low,Effect.Rush,1.8f,"폭주·저회전 시 재가속"),
 };
}
}

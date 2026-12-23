using UnityEngine;
namespace Flux {
public class Pilot {
 float next;
 Command order;
 public Command Think(int level,Rotor me,Rotor foe,int type,int arena=0,float time=0,FluxRules rules=null){
  var role=me.blade.type;
  if(Time.time<next){order.special=order.dash=false;return order;}
  next=Time.time+(.53f-.19f*level);
  Vector3 lead=foe.P+foe.V*(.13f+.06f*level);
  float range=(me.P-foe.P).magnitude;
  bool threatened=Vector3.Dot(foe.V,(me.P-foe.P).normalized)>5;
  bool conserve=me.spin<foe.spin*.62f||me.spin<30;
  Vector3 goal=lead;
  if(conserve||role==FluxRules.PartType.Stamina)goal=-foe.P.normalized*2;
  if(role==FluxRules.PartType.Defense&&range>3)goal=Vector3.zero;
  if(role==FluxRules.PartType.Attack&&range>5&&me.rail<=0&&me.P.magnitude>3)
    goal=Quaternion.Euler(0,38,0)*me.P.normalized*(6*Track.Scale);
  if(threatened&&range<3&&role!=FluxRules.PartType.Defense)goal=me.P+Vector3.Cross(Vector3.up,foe.V);
  bool flee=false;
  if(level>0&&rules!=null){
   if(arena==1){
    var ahead=me.P+me.V*.14f;
    var post=new Vector3(Mathf.Sign(ahead.x)*League.Post,0,Mathf.Sign(ahead.z)*League.Post);
    if((ahead-post).magnitude<League.PostRadius+me.blade.radius+.38f)
     goal=me.P+(me.P-post).normalized*3;
   }else if(arena==2&&me.P.magnitude<Track.Entry(me.P,rules.railEntry)){
    float flow=Mathf.Cos(Mathf.PI*time/rules.flowPeriod)*(me.P.magnitude<rules.flowSplit?1:-1);
    goal-=Vector3.Cross(Vector3.up,me.P.normalized)*flow*.6f*level;
   }else if(arena==3&&Mathf.Repeat(time,rules.wavePeriod)>rules.wavePeriod*.75f-.65f){
    flee=true;
    goal=(me.P.sqrMagnitude>.01f?me.P.normalized:Vector3.forward)*(League.Safe+.65f);
   }
  }
  var dir=Quaternion.Euler(0,Random.Range(-1f,1f)*(41-level*18),0)*(goal-me.P-me.V*.27f).normalized;
  dir*=flee?1:conserve?.16f:role==FluxRules.PartType.Stamina?.32f:.79f;
  order.x=dir.x;order.z=dir.z;
  order.dash=!flee&&!conserve&&range<4&&range>1.6f&&(threatened||Vector3.Dot(dir.normalized,(lead-me.P).normalized)>.85f);
  order.special=me.Ready&&range<10;
  order.dashX=order.dashZ=0;
  if(level>0&&threatened&&range<4&&me.cd<=0&&!order.special){
   var toward=(foe.P-me.P).normalized;
   order.dash=true;order.dashX=toward.x;order.dashZ=toward.z;
  }
  return order;
 }
}
}

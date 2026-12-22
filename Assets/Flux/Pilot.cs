using UnityEngine;
namespace Flux {
public class Pilot {
 float next;
 Command order;
 public Command Think(int level,Rotor me,Rotor foe,int type){
  type%=4;
  if(Time.time<next){order.special=order.dash=false;return order;}
  next=Time.time+(.53f-.19f*level);
  Vector3 lead=foe.P+foe.V*(.13f+.06f*level);
  float range=(me.P-foe.P).magnitude;
  bool threatened=Vector3.Dot(foe.V,(me.P-foe.P).normalized)>5;
  bool conserve=me.spin<foe.spin*.62f||me.spin<30;
  Vector3 goal=lead;
  if(conserve||type==2)goal=-foe.P.normalized*2;
  if(type==1&&range>3)goal=Vector3.zero;
  if(type==0&&range>5&&me.rail<=0&&me.P.magnitude>3)
    goal=Quaternion.Euler(0,38,0)*me.P.normalized*(6*Track.Scale);
  if(threatened&&range<3&&type!=1)goal=me.P+Vector3.Cross(Vector3.up,foe.V);
  var dir=Quaternion.Euler(0,Random.Range(-1f,1f)*(41-level*18),0)*(goal-me.P-me.V*.27f).normalized;
  dir*=conserve?.16f:type==2?.32f:.79f;
  order.x=dir.x;order.z=dir.z;
  order.dash=!conserve&&range<4&&range>1.6f&&(threatened||Vector3.Dot(dir.normalized,(lead-me.P).normalized)>.85f);
  order.special=me.Ready&&(type==1?threatened&&range<5:range<(type==2?7:10));
  order.dashX=order.dashZ=0;
  if(level>0&&threatened&&range<4&&me.cd<=0&&!order.special){
   var toward=(foe.P-me.P).normalized;
   order.dash=true;order.dashX=toward.x;order.dashZ=toward.z;
  }
  return order;
 }
}
}

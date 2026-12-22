using UnityEngine;
namespace Flux {
public static class Track {
 public const float Scale=1.2f,Radius=6.22f*Scale;
 const float Arc=11.5f*Scale;
 public static int Shape {get;internal set;}
 // Matches the authored wall profiles. OBJ import mirrors the horizontal axis.
 public static float Edge(Vector3 p){
  if(Shape==0||p.sqrMagnitude<.000001f)return Radius;
  float a=Mathf.Atan2(p.z,-p.x);
  if(Shape==1){
   float x=Mathf.Cos(a)/9.2f,z=Mathf.Sin(a)/7;
   return 1/Mathf.Sqrt(Mathf.Sqrt(x*x*x*x+z*z*z*z));
  }
  if(Shape==2)return 8.1f+1.02f*Mathf.Cos(3*a);
  return 7.55f/Mathf.Max(Mathf.Abs(Mathf.Sin(a)),Mathf.Max(Mathf.Abs(Mathf.Sin(a+Mathf.PI/3)),Mathf.Abs(Mathf.Sin(a-Mathf.PI/3))));
 }
 public static float Rail(Vector3 p,float standard)=>Shape==0?standard:Edge(p)-1.19f;
 public static float Entry(Vector3 p,float standard)=>Shape==0?standard:Edge(p)-1.87f;
 public static float Height(Vector3 p){
  float r=Mathf.Sqrt(p.x*p.x+p.z*p.z);
  if(Shape==0)return Arc-Mathf.Sqrt(Arc*Arc-Mathf.Min(r*r,56.25f));
  float u=Mathf.Clamp01(r/Edge(p)),s=Mathf.Sin(Mathf.PI*u);
  if(Shape==1)return 1.55f*u*u*u+.39f*(1-Mathf.Cos(p.x*1.25f))*s*s+.46f*p.z*p.z/49;
  if(Shape==2)return 2.06f*Mathf.Pow(u,1.7f)+.53f*(1+Mathf.Cos(3*Mathf.Atan2(p.z,-p.x)+r*1.38f))*s*s;
  return 1.02f*Mathf.SmoothStep(1,0,(r-.7f)/1.66f)+.65f*Mathf.SmoothStep(0,1,(r-3.35f)/1.18f)+1.26f*Mathf.SmoothStep(0,1,(u-.71f)/.29f);
 }
 public static Vector3 Downhill(Vector3 p,float slope){
  if(Shape==0)return -p*(slope*Arc/(Arc-Height(p)));
  Vector3 x=Vector3.right*.04f,z=Vector3.forward*.04f;
  return new Vector3(Height(p-x)-Height(p+x),0,Height(p-z)-Height(p+z))*(slope*10/.08f);
 }
 public static bool Pick(Ray ray,out Vector3 point,float margin=0){
  point=default;
  if(ray.direction.y>=-.001f)return false;
  // Find the nearest intersection with the rendered terrain, including the raised core.
  float lo=(ray.origin.y-3)/-ray.direction.y,hi=ray.origin.y/-ray.direction.y;
  for(int i=0;i<14;i++){
   float mid=(lo+hi)*.5f;
   var q=ray.GetPoint(mid);
   if(q.y>Height(q))lo=mid;else hi=mid;
  }
  point=ray.GetPoint(hi);point.y=0;
  if(point.magnitude>Edge(point)+margin)return false;
  point=Vector3.ClampMagnitude(point,Rail(point,5.42f*Scale)+.26f);
  return true;
 }
}
}

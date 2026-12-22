using UnityEngine;
namespace Flux {
public static class Track {
 public const float Scale=1.2f,Radius=6.22f*Scale;
 const float Arc=11.5f*Scale;
 public static float Height(Vector3 p)=>Arc-Mathf.Sqrt(Arc*Arc-Mathf.Min(p.x*p.x+p.z*p.z,6.25f*6.25f*Scale*Scale));
 public static Vector3 Downhill(Vector3 p,float slope){
  return -p*(slope*Arc/(Arc-Height(p)));
 }
 public static bool Pick(Ray ray,out Vector3 point,float margin=0){
  // Use the lower half of the same sphere as the floor.
  var offset=ray.origin-Vector3.up*Arc;
  float dot=Vector3.Dot(offset,ray.direction);
  float disc=dot*dot-offset.sqrMagnitude+Arc*Arc;
  float t=-dot+Mathf.Sqrt(Mathf.Max(0,disc));
  point=ray.GetPoint(t);
  if(disc<0||t<0||point.y>Arc)return false;
  point.y=0;
  if(point.sqrMagnitude>(Radius+margin)*(Radius+margin))return false;
  point=Vector3.ClampMagnitude(point,5.42f*Scale);
  return true;
 }
}
}

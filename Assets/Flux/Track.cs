using UnityEngine;
namespace Flux {
public static class Track {
 public static float Height(Vector3 p)=>.017f*p.sqrMagnitude;
 public static bool Gate(Vector3 p)=>Mathf.Abs(p.x)<1.73f||Mathf.Abs(p.z)<1.73f;
}
}

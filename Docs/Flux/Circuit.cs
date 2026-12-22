using UnityEngine;
var barrier=GameObject.Find("Wall collision").GetComponent<MeshCollider>();
Physics.SyncTransforms();
int hits=0,keys=0;
var cam=Camera.main;
for(int i=0;i<360;i++){
 var dir=Quaternion.Euler(0,i,0)*Vector3.forward;
 if(barrier.Raycast(new Ray(Vector3.zero,dir),out var h,9)&&Mathf.Abs(h.distance-Flux.Track.Radius)<.02f)hits++;
 var position=dir*5;
 var pixel=cam.WorldToScreenPoint(position+Vector3.up*Flux.Track.Height(position));
 if(Flux.Track.Pick(cam.ScreenPointToRay(pixel),out var target)&&Vector3.Distance(target,position)<.005f)keys++;
}
return new {hits,keys,height=Flux.Track.Height(Vector3.right*Flux.Track.Radius),drain=Resources.Load<Flux.FluxRules>("League").spinDrain};

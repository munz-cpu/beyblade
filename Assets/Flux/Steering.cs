using UnityEngine;
using UnityEngine.InputSystem;

namespace Flux {
public partial class League {
 Vector3 destination;
 bool steering;

 void ReadDestination(){
  var mouse=Mouse.current;
  bool wasRim=user.rim;
  steering=stage==Stage.Fight && mouse!=null && mouse.leftButton.isPressed
   && !HomeArea.Contains(UiPoint(mouse.position.ReadValue()))
   && Track.Pick(cam.ScreenPointToRay(mouse.position.ReadValue()),out destination,1.05f);
  user.rim=steering&&destination.magnitude>=Track.Entry(destination,rules.railEntry)-(wasRim?.38f:0);
  // Release removes the steering force without changing Rigidbody velocity.
  user.x=user.z=0;
  if(stage!=Stage.Fight||mouse==null)return;
  var me=Mine;
  if(mouse.rightButton.wasPressedThisFrame&&!user.dash){
   var ray=cam.ScreenPointToRay(mouse.position.ReadValue());
   Vector3 target;
   if(!Track.Pick(ray,out target)){
    // Continue aiming beyond the rim, using the height of the current contact point.
    var plane=new Plane(Vector3.up,-Track.Height(me.P));
    if(!plane.Raycast(ray,out float distance))return;
    target=ray.GetPoint(distance);
    target.y=0;
   }
   var heading=target-me.P;
   if(heading.sqrMagnitude>.001f){
    heading.Normalize();
    user.dashX=heading.x;user.dashZ=heading.z;user.dash=true;
   }
  }
  if(!steering)return;
  if(user.rim)destination=destination.normalized*Track.Rail(destination,rules.railRadius);
  var delta=destination-me.P;
  if(delta.sqrMagnitude<.32f*.32f)return;
  var direction=Vector3.ClampMagnitude(delta*1.6f,1);
  user.x=direction.x;user.z=direction.z;
 }
 void DrawDestination(float scale){
  if(!steering)return;
  var screen=cam.WorldToScreenPoint(destination+Vector3.up*Track.Height(destination));
  if(screen.z<=0)return;
  float x=(screen.x-Screen.width*.5f)/scale+640;
  float y=(Screen.height*.5f-screen.y)/scale+360;
  float d=10+Mathf.Sin(Time.unscaledTime*7)*2;
  Color paint=user.rim?gold:Guest?gold:cyan;
  Box(x-2,y-2,4,4,paint);
  for(int j=0;j<4;j++){
   float u=(j%2==0?1:-1),v=j<2?1:-1;
   Box(x+u*d-(u>0?7:0),y+v*d-1,7,2,paint);
   Box(x+u*d-1,y+v*d-(v>0?7:0),2,7,paint);
  }
 }
}
}

float3 scenery(float3 p,float3 n,int id){
 float t=_Time.y;
 float3 col=float3(.012,.018,.034);
 float3 sky=float3(.35,.65,1);
 float3 lamp=float3(.58,.83,1);
 float3 floorTint=float3(.012,.02,.047);
 if(_Court.x>2.5){
  sky=float3(.66,.24,.38);lamp=float3(1,.06,.19);
  float cells=sin(p.x*2.5+t)*cos(p.z*2-t*.6);
  floorTint=float3(.83,.025,.08)*(.71+.25*cells);
 }else if(_Court.x>1.5){
  sky=float3(.18,.62,.74);lamp=float3(.18,1,.76);
  float w=sin(p.z*1.7+p.x*.4+t)+sin(p.x*.91-p.z*2.4-t*.6)+cos(p.z*5+t);
  floorTint=lerp(float3(.004,.04,.088),float3(.015,.39,.39),.45+.15*w);
  floorTint+=lamp*.42*smoothstep(2.25,2.7,w);
 }else if(_Court.x>.5){
  sky=float3(.68,.32,.71);lamp=float3(1,.38,.04);
  float2 grid=abs(frac(p.xz*.42)-.5);
  floorTint=float3(.044,.012,.064)+float3(.16,.02,.09)*step(.48,max(grid.x,grid.y));
 }
 float shading=.45+.42*abs(n.y)+.13*n.x;
 float3 lit=sky*shading;
 if(id==0)col=floorTint;
 else if(id==1)col=lit*.059;
 else if(id==2)col=lit*.16;
 else if(id==3)col=lit*.32;
 else if(id==4)col=lamp*(.84+.23*sin(p.z*3+p.x*1.5+t*3));
 else if(id==5)col=_Court.x<1.5?float3(.84,.06,.31):float3(1,.42,.1);
 else col=float3(.018,.009,.036);
 float vignette=1-smoothstep(10,25,length(p.xz))*.8;
 return col*vignette*(_VenuePreview>.5?.27:.64);
}

// World-space markings use the same radii and simulation clock as Arenas.cs.
float4 _Court, _Zones;
float3 courtColor(){
 if(_Court.x<1.5)return float3(1,.36,.035);
 if(_Court.x<2.5)return float3(.055,1,.61);
 return float3(1,.06,.27);
}
float marker(float distanceToLine,float thickness){
 return 1-smoothstep(thickness,thickness+.034,abs(distanceToLine));
}
float3 arenaDeck(float2 p,float3 baseColor){
 float r=length(p);
 float a=atan2(p.y,p.x+.00001);
 float3 ink=courtColor();
 float3 deck=baseColor*.14;
 float tick=step(.42,cos(48*a));
 if(_Court.x<1.5){
  // Burnished diagonal lanes and four illuminated bumper faces.
  float2 q=abs(p)-_Zones.x;
  float d=length(q)/_Zones.y;
  float lane=abs(abs(p.x)-abs(p.y))*.7071;
  deck+=float3(.091,.024,.007)+ink*(.08*step(lane,.77)+.46*marker(lane-.77,.017));
  deck+=ink*.26*marker(r-5.15,.035);
  deck+=ink*.39*step(.54,sin((length(p)*11-_Court.y*4)-lane*10))*step(lane,.46);
  float rib=step(.2,cos(atan2(q.y,q.x+.0001)*16));
  float3 cap=float3(.019,.018,.021)+ink*(marker(d-.88,.08)+.6*marker(d-.53,.028)+.48*rib*marker(d-.68,.069));
  cap+=ink*(1-smoothstep(.29,.38,d))*(.82+.17*cos(_Court.y*6));
  deck=lerp(deck,cap,1-smoothstep(1.05,1.13,d));
  deck+=ink*.4*marker(d-1.19,.02);
 }else if(_Court.x<2.5){
  float split=_Zones.w;
  float side=r<split?1:-1;
  float3 current=side>0?ink:float3(.04,.54,1);
  float phase=a+side*1.7*sin(3.141593*_Court.z);
  float wrap=frac((phase+.14*side*r)*1.90986);
  float radial=abs(r-(side>0?(split+.9)*.5:(split+5.5)*.5));
  float arrow=frac(phase*1.27324-abs(radial)*.39*side*sign(cos(3.141593*_Court.z)));
  deck+=current*(.05+.13*wrap+.06*step(.84,wrap));
  deck+=current*(.78*marker(arrow-.5,.065)*(1-smoothstep(.34,.42,radial))*abs(cos(3.141593*_Court.z)));
  deck+=current*.65*marker(r-split,.04);
  deck+=current*.26*marker(radial-.78,.024);
 }else{
  float f=_Court.w;
  float front=(f-.75)*4*_Zones.z;
  float charge=saturate(f/.75);
  float ring=marker(frac(r*.7)-.5,.019);
  float divisions=marker(sin(6*a)*r,.025);
  deck+=ink*(.035+.066*ring+.16*divisions+.1*charge*charge);
  deck+=ink*marker(r-1.66,.126)*step(frac(a*.159155+.5),charge);
  deck+=ink*marker(r-2.06,.045)*tick;
  deck+=ink*marker(r-_Zones.z,.053);
  if(r>_Zones.z)deck=deck*.42+float3(.01,.24,.28)*(.51+.45*tick);
  else if(f>.75)deck+=ink*(1.5*marker(r-front,.115)+.53*exp(-abs(r-front)*3.1));
  else if(f>.53)deck+=ink*.27*(.5+.5*sin(f*90))*marker(r-_Zones.z+.25,.13);
 }
 return deck+ink*.48*tick*marker(r-5.77,.075);
}

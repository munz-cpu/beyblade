const fs=require('fs'),hz=48000,root='Assets/Flux/Resources/Audio/';
function raw(name){
 const b=fs.readFileSync(process.env.TEMP+'/'+name+'.raw');
 return new Float32Array(b.buffer,b.byteOffset,b.length/4);
}
function write(path,d){
 const b=Buffer.alloc(44+d.length*2);
 b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8);
 [16,65537,hz,hz*2,1048578].forEach((v,i)=>b.writeUInt32LE(v,16+i*4));
 b.write('data',36);b.writeUInt32LE(b.length-44,40);
 d.forEach((v,i)=>b.writeInt16LE(Math.round(32767*v),44+2*i));fs.writeFileSync(path,b);
}
function layer(d,s,at,rate,gain){
 const offset=Math.round(at*hz);
 for(let i=0;i+offset<d.length&&i*rate<s.length-1;i++){
  const p=i*rate,j=Math.floor(p);
  d[i+offset]+=gain*(s[j]+(s[j+1]-s[j])*(p-j))*Math.min(1,i/14,(s.length-p)/100);
 }
}
// Kenney CC0 Sci-Fi and Impact Sounds. Turbine intake and short pressure release.
function bend(source,start,rate,envelope){
 const d=new Float32Array(28080);
 let pos=start*hz;
 for(let i=0;i<d.length;i++){
  const t=i/hz,j=Math.floor(pos);
  if(j+1>=source.length)break;
  d[i]=(source[j]+(source[j+1]-source[j])*(pos-j))*envelope(t);
  pos+=rate(t);
 }
 return d;
}
const jet=raw('thrusterFire_000');
const intake=t=>Math.min(1,t/.045)*(.16+2.7*t*t);
const motor=bend(raw('engineCircular_000'),.42,t=>.83+.72*t,intake);
const air=bend(jet,.3,t=>1.4+t,intake);
// Sweep a broad band of air upward without a pitched whistle.
let lp=0,bp=0;
for(let i=0;i<air.length;i++){
 const t=i/hz,f=2*Math.sin(Math.PI*(500+4800*t*t)/hz);
 lp+=f*bp;
 bp+=f*(air[i]-lp-.75*bp);
 air[i]=bp;
}
const blast=bend(jet,1.7,t=>1.12+1.65*Math.exp(-t*21),t=>Math.exp(-t*9));
const crack=bend(raw('explosionCrunch_000'),0,t=>1.57,t=>Math.exp(-t*16));
const sample=new Float32Array(hz*1.6);
function part(name,time,gain,duration,...layers){
 const d=new Float32Array(hz*duration);
 for(const l of layers)layer(d,...l);
 let low=0,body=0,peak=0;
 for(let i=0;i<d.length;i++){
  low+=.009*(d[i]-low);
  body+=.52*(d[i]-low-body);
  d[i]=body*Math.min(1,(d.length-i)/((name==="Unclip"?.042:.13)*hz));
  peak=Math.max(peak,Math.abs(d[i]));
 }
 if(!(peak>.01))throw Error(name);
 d.forEach((v,i)=>d[i]=.87*v/peak);
 write(root+name+'.wav',d);
 layer(sample,d,time,1,gain);
 console.log(name,d.length,Math.max(...d),Math.min(...d));
}
part('Unclip',0,.4,.585,
 [motor,0,1,.32],[air,0,1,2.4],[raw('forceField_002'),0,1.14,.055]);
part('Latch',.606,.53,.41,
 [crack,0,1,.79],[blast,0,1,1.5],
 [raw('impactPunch_heavy_001'),.008,1.12,.88],
 [blast,.038,.76,.32]);
write('Docs/Flux/GearPreview.wav',sample);

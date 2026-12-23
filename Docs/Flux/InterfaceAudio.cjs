// Run DecodeUI.cs in Unity, then node Docs/Flux/InterfaceAudio.cjs.
// CC0 Kenney Interface Sounds and Impact Sounds, plus Sadiquecat battle cuts.
const fs=require('fs'),hz=48000,root='Assets/Flux/Resources/Audio/';
function raw(name){
 const b=fs.readFileSync(process.env.TEMP+'/'+name+'.raw');
 return new Float32Array(b.buffer,b.byteOffset,b.length/4);
}
function battle(name){
 const b=fs.readFileSync(root+name+'.wav');
 return Float32Array.from(new Int16Array(b.buffer,b.byteOffset+44,(b.length-44)/2),v=>v/32768);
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
const preview=new Float32Array(hz*5.4);
function render(name,at,duration,vol,...layers){
 const d=new Float32Array(hz*duration);
 for(const l of layers)layer(d,...l);
 let peak=0;
 d.forEach((v,i)=>{d[i]*=Math.min(1,(d.length-i)/(hz*duration*.23));peak=Math.max(peak,Math.abs(d[i]))});
 if(!(peak>0))throw Error(name);
 d.forEach((v,i)=>d[i]=.88*v/peak);
 write(root+name+'.wav',d);layer(preview,d,at,1,vol);
}
const bell=raw('impactBell_heavy_002'),snap=raw('toggle_002'),tick=raw('tick_001'),metal=raw('impactMetal_medium_002');
render('Press',.1,.088,.38,[raw('click_001'),0,1.24,.85],[tick,.013,.82,.44]);
render('Unclip',.56,.19,.4,[snap,0,1.15,.72],[metal,.055,1.38,.44]);
render('Latch',1.1,.23,.53,[battle('Hit0'),0,.85,.92],[snap,.042,1.29,.78],[raw('impactMetal_light_001'),.047,.91,.44]);
for(let i=0;i<3;i++){
 const pitch=[.8,.95,1.2][i];
 render(['Three','Two','One'][i],1.65+i,.31,.52,[bell,0,pitch,.73],[battle('Heavy1'),0,.86+i*.08,.78],[tick,.062,pitch,.23]);
}
render('ShootBell',4.65,.68,.64,[bell,0,1.6,.95],[bell,.079,1.2,.6],[battle('Heavy0'),0,.8,.8],[metal,.067,1.15,.35]);
write('Docs/Flux/InterfacePreview.wav',preview);

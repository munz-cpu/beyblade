// Sadiquecat, CC0. https://freesound.org/people/Sadiquecat/sounds/794834/
// Decode the left channel with Docs/Flux/DecodeBattle.cs before running this file.
const fs=require('fs'),b=fs.readFileSync(process.env.TEMP+'/battle.raw'),a=new Float32Array(b.buffer,b.byteOffset,b.length/4),hz=48000;

const clips={}
function write(path,data){
 const b=Buffer.alloc(44+2*data.length)
 b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8)
 ;[16,65537,hz,2*hz,1048578].forEach((v,i)=>b.writeUInt32LE(v,16+i*4))
 b.write('data',36);b.writeUInt32LE(b.length-44,40)
 data.forEach((v,i)=>b.writeInt16LE(Math.round(32767*v),44+2*i))
 fs.writeFileSync(path,b)
}

function cut(id,start,len,peak,fade=.03,loop=0){
 const mix=a.slice(Math.round(start*hz),Math.round((start+len)*hz))
 let max=0
 for(let i=0;i<mix.length;i++){
  if(loop&&i<loop*hz){
   const u=i/(loop*hz)
   mix[i]=mix[i]*Math.sin(u*Math.PI/2)+a[Math.round((start+len)*hz)+i]*Math.cos(u*Math.PI/2)
  }else if(!loop)mix[i]*=Math.min(1,i/40,(mix.length-i)/(fade*hz))
  max=Math.max(max,Math.abs(mix[i]))
 }
 if(!max||!Number.isFinite(max))throw Error(id)
 for(let i=0;i<mix.length;i++)mix[i]*=peak/max
 clips[id]=mix;write('Assets/Flux/Resources/Audio/'+id+'.wav',mix)
}
cut('Spin',19.59,2.82,.58,0,.31)
cut('Launch',.195,.655,.71,.155)
cut('Light0',16.348,.106,.68)
cut('Light1',17.960,.12,.65)
cut('Hit0',13.733,.153,.85,.07)
cut('Hit1',27.749,.142,.84,.06)
cut('Heavy0',12.872,.24,.94,.1)
cut('Heavy1',7.113,.22,.91,.09)
cut('Rail',5.70,.378,.65,.095)
cut('Special',4.88,.31,.59,.095)
cut('Dash',6.708,.177,.56,.07)
cut('Perfect',26.18,.35,.94,.12)
cut('Deflect',28.567,.195,.75,.075)
cut('Burst',35.638,.98,.83,.16)
cut('Crack',24.653,.243,.93,.08)
cut('Menu',17.961,.058,.42)
cut('Fit',23.747,.19,.62,.067)
cut('Count',37.658,.095,.63)
cut('Go',29.681,.17,.75,.065)
cut('Win',14.183,.56,.60,.14)
cut('Lose',39.45,.96,.58,.2)
const preview=new Float64Array(hz*9)
function put(id,time,vol){
 clips[id].forEach((v,j)=>{const k=Math.round(time*hz)+j;if(k<preview.length)preview[k]+=v*vol})
}
for(let i=0;i<hz*6;i++)preview[hz+i]=clips.Spin[i%(clips.Spin.length)]*.21*Math.min(1,i/5000,(hz*6-i)/7000)
;[['Fit',0,.5],['Count',.35,.4],['Go',.68,.47],['Launch',.88,.83],['Light0',1.78,.46],['Dash',2.24,.51],['Hit0',2.46,.76],['Rail',3.04,.65],['Heavy1',3.4,.88],['Crack',4.21,.76],['Special',4.84,.6],['Rail',5.1,.56],['Perfect',5.64,.94],['Burst',6.73,.95],['Win',7.81,.52]].forEach(v=>put(...v))
write('Docs/Flux/SoundPreview.wav',preview)


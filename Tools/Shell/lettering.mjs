// Original 100-unit race lettering. Slant, cut terminals and an offset waist.
import {deflateSync} from "node:zlib";
import {writeFileSync} from "node:fs";
const alphabet={
 S:[88,"88 0 14 0 0 14 0 49 10 59 59 59 59 76 0 76 0 100 74 100 88 86 88 52 76 40 29 40 29 24 76 24 88 12"],
 I:[29,"0 0 29 0 29 100 0 100"],
 D:[90,"0 0 73 0 90 17 90 83 73 100 0 100","29 24 29 76 55 76 61 70 61 30 55 24"],
 E:[79,"0 0 79 0 79 12 67 24 29 24 29 40 70 40 70 59 29 59 29 76 79 76 79 100 0 100"],
 W:[122,"0 0 28 0 33 65 51 9 73 9 89 65 94 0 122 0 109 100 76 100 61 56 46 100 13 100"],
 A:[97,"0 100 31 0 68 0 97 100 67 100 63 83 33 83 28 100","38 62 58 62 48 26"],
 Y:[91,"0 0 31 0 46 38 62 0 91 0 60 65 60 100 31 100 31 65"]
};
const paths=[];let x=2;
for(const c of 'SIDEWAYS'){
 if(c==='Y')x-=21;
 if(c==='A')x-=10;
 const [w,...shape]=alphabet[c];
 for(const path of shape){const coords=path.split(' ').map(Number),p=[];for(let i=0;i<coords.length;i+=2)p.push([x+coords[i],coords[i+1]]);paths.push(p)}
 x+=w+6;
}
const scale=4,width=(x+26)*scale,height=100*scale;
const img=Buffer.alloc(height*(width*4+1));
for(let j=0;j<height;j++){
 const y=(j+.5)/scale,cuts=[];
 for(const p of paths)for(let k=0;k<p.length;k++){
  const [a,b]=p[k],[c,d]=p[(k+1)%p.length];
  if((b>y)!=(d>y))cuts.push(a+(c-a)*(y-b)/(d-b)+.246*(100-y)+(y<49?4:0));
 }
 cuts.sort((a,b)=>a-b);
 for(let i=0;i<cuts.length;i+=2)for(let u=Math.round(scale*cuts[i]);u<Math.round(scale*cuts[i+1]);u++)
  img.writeUInt32BE(0xffffffff,j*(width*4+1)+1+4*u);
}
function word(n){const b=Buffer.alloc(4);b.writeUInt32BE(n>>>0);return b}
function chunk(tag,bytes){
 const data=Buffer.concat([Buffer.from(tag),bytes]);let crc=-1;
 for(const b of data){crc^=b;for(let i=0;i<8;i++)crc=(crc>>>1)^((crc&1)?0xedb88320:0)}
 return Buffer.concat([word(bytes.length),data,word(~crc)])
}
writeFileSync("Assets/Resources/Type/Sideways.png",Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([word(width),word(height),Buffer.from([8,6,0,0,0])])),chunk('IDAT',deflateSync(img)),chunk('IEND',Buffer.alloc(0))]));

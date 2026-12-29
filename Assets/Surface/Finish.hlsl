// Svit Works. All frequencies and construction dimensions are in metres.
// The material families share a ground contact atlas and a verge field.
TEXTURE2D(_RoadMargin);

float vergeDistance(float2 p){
    // Each half has padding beyond the last accessible centreline.
    bool north=p.y>=44 && abs(p.x)<125;
    if(!north && (p.y>66 || p.y< -183 || p.x< -341 || p.x>677))return 5.;
    float2 uv=north ?
        float2(p.y,p.x+128.) : float2(p.x+344.,p.y+442.);
    float2 st=uv*float2(1./1024.,1./512.);
    return 5.*(1.-SAMPLE_TEXTURE2D_LOD(_RoadMargin,sampler_RidgeShade,st,0).r);
}
float filteredChip(float2 p,float pixel){
    float stone=noise(p*9.3);
    float tooth=hash(floor(p*32.));
    return (stone-.5)*(1.-smoothstep(.055,.108,pixel))
         + (tooth-.5)*.8*(1.-smoothstep(.017,.048,pixel));
}
float joint(float2 uv,float width,float pixel){
    float2 d=abs(frac(uv+.5)-.5);
    float edge=min(d.x,d.y);
    return (1.-smoothstep(max(0.,width-pixel*.53),width+pixel*.53,edge))
        *saturate(width/max(.0001,pixel*.45));
}
float sawcut(float2 p,float2 centre,float2 halfSize,float angle){
    float2 u=p-centre;
    float2 v=abs(float2(u.x-angle*u.y,u.y+angle*u.x))-halfSize;
    return max(v.x,v.y);
}
void bitumen(float2 p,float id,float pixel,float chip,float grit,float edge,
             inout half3 colour,inout float rough,inout float3 normal,out float track,out float repair){
    // The light surface used on the bypass blends across the older entrance.
    float newMix=id==18 ? (p.y>300?smoothstep(426.,464.,p.y):smoothstep(81.,111.,p.x)):0.;
    float roadAge=id==11?.35:id==18?lerp(.42,.14,newMix):.66;
    if(id==18)colour*=lerp(half3(.753,.766,.772),half3(.88,.9,.919),newMix);
    float key=noise(p*1.63)-.5;
    float distribution=noise(p*.086+float2(87,41))-.5;
    float shoulder=1.-smoothstep(.08,1.08,edge+.12*key);
    float dust=1.-smoothstep(.18,.68,edge+.14*key+.18*chip);
    float nearWheel=abs(abs(edge-2.52)-.79);
    track=(1.-smoothstep(.08,.51,nearWheel+.06*key))*smoothstep(.05,.46,edge);
    float quarry=smoothstep(453.,505.,p.y)*(1.-smoothstep(676.,750.,p.y))*step(p.x,0.);
    float rich=1.+(.144+.061*roadAge)*chip+.051*key+.042*distribution;
    colour*=rich*(1.-(.064+.096*roadAge)*track-.11*shoulder);
    half3 fines=lerp(half3(.198,.175,.132),half3(.35,.274,.18),quarry);
    colour=lerp(colour,fines*(.91+.28*chip+.16*grit),dust*(.32+.34*quarry));
    // Local reinstatements, aligned with the surveyed road, never tiled.
    float cut=50.;
    if(p.y<28.){
        cut=min(sawcut(p,float2(4.5,10.6),float2(1.05,2.1),-.12),
                sawcut(p,float2(-37.,-34.6),float2(.42,4.81),0.));
        if(p.x>80.)cut=sawcut(p,float2(154.,-12.),float2(2.84,1.21),.23);
        if(p.x< -80.)cut=sawcut(p,float2(-160.,-13.),float2(3.2,1.41),.3);
    }else if(p.y<398.){
        cut=min(sawcut(p,float2(18.,170.),float2(2.32,1.17),-.07),
                sawcut(p,float2(-1.5,258.),float2(4.7,.45),.09));
    }else if(p.x<0.)cut=sawcut(p,float2(-68.1,489.),float2(1.22,2.38),-.02);
    // A narrow filled kerf and chipped corners, contained within the utility works.
    float rag=cut+.083*(grit-.5)+.047*chip;
    if(cut<.24){
        float chipout=smoothstep(.57,.84,noise(p*6.2));
        rag+=chipout*.091;
    }
    repair=1.-smoothstep(-pixel,pixel,rag);
    float tar=1.-smoothstep(.022,.048+pixel,abs(rag));
    colour=lerp(colour,half3(.087,.102,.127)*(1.+.178*chip+.077*key),repair);
    colour*=1.-.42*tar;
    // The thin longitudinal roller lap is visible only on the resurfaced
    // carriageways. It dissolves before the service lane constriction.
    float lap=1.-smoothstep(.012,.058+pixel,abs(edge-4.25+.036*key));
    colour*=1.-lap*.064*newMix;
    if(id==11){
        float inlet=1.-smoothstep(.12,1.08,abs(frac((p.y-1.42)/12.+.5)-.5)*12.);
        colour*=1.-inlet*.24*shoulder;
    }
    rough=clamp(.79+.045*chip-.24*track+.055*shoulder-.19*repair-.24*tar,.32,.94);
    normal=normalize(normal+float3(chip,0,key)*(.071+.034*shoulder));
}
half3 meadow(float2 p,float3 n,float id,half3 colour,float2 flow,float edge,float chip,float ao){
    float strip=noise(p*float2(.062,.081)+float2(13,2));
    float tuft=noise(p*float2(.69,1.47));
    float moisture=saturate(.37*ao+.4*strip+.28*tuft);
    float town=smoothstep(227.,271.,p.y)*(1.-smoothstep(392.,448.,p.y));
    float riverside=smoothstep(110.,176.,p.x)*(1.-smoothstep(20.,50.,p.y));
    float managed=max(town,riverside);
    // Mower swaths run parallel to the river walk, across the terrace.
    // Grouped tufts break the edges of the cut strips.
    float row=lerp(p.x+.21*p.y,p.y-.075*p.x,riverside);
    float swath=smoothstep(-.75,.75,sin(1.62*row+.17*tuft))-.5;
    float blades=noise(float2(p.x*7.1+p.y*2.7,p.y*3.35));
    float fallow=smoothstep(.52,.81,tuft*.65+strip*.27+blades*.19);
    moisture+=.14*fallow-.09*managed*swath;
    half3 clover=half3(.082,.154,.033);
    half3 hay=half3(.297,.323,.082);
    half3 grass=lerp(hay,clover,smoothstep(.15,.79,moisture));
    float curb=1.-smoothstep(.58,2.32,edge+.21*tuft);
    float canopy=0;
    if(id==74){
        canopy=1.-smoothstep(211.,244.,p.y);
        float stone=smoothstep(.10,.43,1.-saturate(n.y)+.076*(tuft-.5));
        float rill=saturate(.86*flow.x+.6*(1.-flow.y));
        grass=lerp(grass,half3(.162,.127,.072),rill*canopy);
        grass=lerp(grass,half3(.291,.265,.204),stone*canopy);
    }else if(id==20){
        float summit=smoothstep(440.,473.,p.y+4.*(strip-.5));
        float bank=smoothstep(140.,178.,p.x+3.*(tuft-.5));
        // Retain the authored quarry ballast and alluvial vertex blends.
        float sand=smoothstep(.106,.214,colour.b);
        half3 valley=lerp(colour*half3(.95,.88,.95),grass,.55-.43*sand);
        grass=lerp(grass,valley,max(summit,bank));
    }else if(id==66)grass*=half3(.82,.92,.82);
    grass=lerp(grass,half3(.28,.225,.113),curb*(.28+.3*canopy));
    float cut=managed*(1.-curb)*(1.-fallow)*(1.-ao);
    grass*=1.+.121*chip+.142*(blades-.5)+.053*(tuft-.5)+.094*swath*cut;
    grass=lerp(grass,half3(.313,.287,.096),.34*smoothstep(.69,.87,blades)*fallow*(1.-cut));
    return grass*(1.-.73*ao);
}
half3 clayBond(half3 c,float2 uv,float footprint,float chip){
    // 290 x 140 x 65 mm fired units with a 10 mm bed joint.
    float2 tile=uv/float2(.3,.075);
    float row=floor(tile.y);
    tile.x+=frac(.5*row);
    float2 gap=abs(frac(tile+.5)-.5)*float2(.3,.075);
    float detail=1.-smoothstep(.024,.088,footprint);
    float mortar=(1.-smoothstep(.002,.007+.48*footprint,min(gap.x,gap.y)))*detail;
    half3 body=c*(1.+.05*chip+detail*.21*(hash(floor(tile))-.5));
    return lerp(body,half3(.48,.376,.26),.59*mortar);
}

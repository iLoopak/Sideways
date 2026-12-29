using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Drive
{
    // One world-space emitter. Tag only the player's dust and rubber so
    // impulses, rival smoke and water droplets keep their ballistic motion.
    const int VapourLimit=448;
    const uint WakeTag=0x5E710000;
    readonly ParticleSystem.Particle[] eddies=new ParticleSystem.Particle[VapourLimit];
    readonly float[] sprayCarry=new float[2];
    float motorWarmth,exhaustCarry;
    uint rollSeed;
    float Scatter(){
        rollSeed=unchecked(rollSeed*1664525u+1013904223u);
        return (rollSeed>>8)*(1f/16777216);
    }

    void ResetWake(){
        sprayCarry[0]=sprayCarry[1]=0;
        exhaustCarry=motorWarmth=0;
        rollSeed=439;
    }

    void LiftWake(float dt){
        if(mist.particleCount==0)return;
        int n=mist.GetParticles(eddies);
        bool changed=false;
        for(int j=0;j<n;j++){
            ref var puff=ref eddies[j];
            uint tag=puff.randomSeed;
            if((tag&0xffff0000u)!=WakeTag)continue;
            float age=Clamp01(1-puff.remainingLifetime/puff.startLifetime);
            float side=(tag&1)==0?-1:1;
            bool dust=(tag&2)!=0;
            // Each pair sweeps outwards then lifts and folds back. Turbulence
            // follows the wake in world space even as the vehicle rotates.
            float heading=(tag>>2&16383)*(.0003834952f);
            V across=new(Cos(heading),0,-Sin(heading));
            V at=puff.position;
            float wave=Sin(at.x*.88f+at.z*.62f+age*5);
            V breeze=new(.73f+.23f*wave,0,-.29f+.39f*wave);
            float arc=age*5.7f-.35f;
            V curl=across*(side*Cos(arc)*1.48f)+V.up*(.84f+.65f*Sin(arc));
            V target=breeze+curl*(dust?.66f:1);
            puff.velocity=V.Lerp(puff.velocity,target,dt*(dust?4.1f:3.5f));
            changed=true;
        }
        if(changed)mist.SetParticles(eddies,n);
    }

    void WheelWake(int i,V p,float side,float dt,float distance,float energy,bool dirt){
        if(distance>=2||distance<=.001f)return;
        float speed=car.speed;
        float wet=liveSky?sky.wet:0;
        float flow=InverseLerp(4,22,speed);
        if(!dirt && wet>.12f && flow>0){
            sprayCarry[i]+=wet*(distance*2.65f+dt*17*flow);
            int drops=FloorToInt(sprayCarry[i]);sprayCarry[i]-=drops;
            for(int j=0;j<drops;j++){
                float fan=Scatter();
                var spray=new ParticleSystem.EmitParams {
                    position=V.Lerp(prev[i],p,(j+.5f)/drops)+V.up*.065f,
                    velocity=car.vel*.12f-car.forward*(1.07f+flow*1.56f)
                        +car.right*side*(.68f+fan*1.61f)+V.up*(.62f+flow*1.22f+fan*.32f),
                    startSize=.83f+.93f*flow+.58f*fan,startLifetime=.34f+.24f*flow,
                    rotation=Scatter()*360,angularVelocity=side*98,
                    startColor=new Color(.61f,.79f,.97f,(.46f+.34f*flow)*wet)
                };
                mist.Emit(spray,1);
                if(fan>.43f){
                    spray.velocity+=car.right*side*1.34f+V.up*.69f;
                    spray.startSize=.16f+fan*.23f;spray.startLifetime=.21f;
                    mist.Emit(spray,1);
                }
            }
        }
        // A damp tire throws water first. A dry tire must build real slip.
        float strength=dirt?energy*(1-.82f*wet):
            energy*InverseLerp(.125f,.34f,car.slip)*(.72f+.42f*heat)*(1-.91f*wet);
        if(strength<.026f)return;
        float power=Clamp01(strength);
        emissionCarry[i]+=dt*(12+26*power)+distance*1.16f;
        int count=FloorToInt(emissionCarry[i]); emissionCarry[i]-=count;
        uint axis=(uint)(Repeat(car.heading,2*PI)*(16384/(2*PI)))&16383;
        for(int j=0;j<count;j++){
            float variation=Scatter();
            float pressure=.69f+.44f*variation;
            float core=Scatter();
            V wake=car.vel*.115f+car.right*side*(.62f+.7f*power)
                +V.up*(.44f+.69f*power)-car.forward*(.7f*core);
            Color tint=dirt?Color.Lerp(new(.61f,.352f,.113f),new(.98f,.697f,.35f),variation)
                           :Color.Lerp(new(.65f,.73f,.81f),Color.white,variation);
            tint.a=Min(.83f,power*(dirt?.94f:.76f));
            mist.Emit(new ParticleSystem.EmitParams {
                randomSeed=WakeTag|(axis<<2)|(dirt?2u:0u)|(uint)i,
                position=V.Lerp(prev[i],p,(j+.5f)/count)+V.up*.095f,
                velocity=wake+car.right*(variation-.5f),
                startSize=(.82f+(dirt?3.12f:3.86f)*power)*pressure,
                startLifetime=(.45f+(dirt?.71f:1.19f)*power)*(.81f+.38f*core),
                rotation=Scatter()*360,angularVelocity=side*(39+variation*68),startColor=tint
            },1);
        }
    }

    // Local tailpipe mouths in the authored body meshes (x, height, rear).
    static V Tailpipe(string id)=>id switch{
        "pico"=>new(.67f,.214f,-1.898f), "regent"=>new(.67f,.214f,-2.578f),
        "strix"=>new(.67f,.214f,-2.39f), "nami"=>new(.61f,.283f,-2.237f),
        "runa"=>new(.39f,.37f,-1.891f), "flint"=>new(.63f,.398f,-2.356f),
        "dvor"=>new(.54f,.401f,-2.248f), "vesper"=>new(.27f,.318f,-2.05f),
        _=>new(.67f,.214f,-2.348f)
    };
    void Exhaust(float dt){
        motorWarmth=MoveTowards(motorWarmth,car.gas*InverseLerp(40,135,rpm),dt*(car.gas>.5f?.7f:.24f));
        if(motorWarmth<.34f||car.speed<3||car.gas<.68f)return;
        exhaustCarry+=dt*14*motorWarmth;
        if(exhaustCarry<1)return;
        exhaustCarry-=1;
        V muzzle=Tailpipe(car.spec.id);
        int pipes=car.spec==Vehicle.Standard||car.spec==Vehicle.Pico?1:2;
        for(int k=0;k<pipes;k++){
            V local=new(k==0?-muzzle.x:muzzle.x,muzzle.y,muzzle.z);
            mist.Emit(new ParticleSystem.EmitParams{
                position=root.TransformPoint(local),velocity=car.vel*.59f-3*car.forward+V.up*.64f,
                startSize=.31f,startLifetime=.17f,rotation=Scatter()*360,
                startColor=new Color(1,.86f,.69f,.31f*motorWarmth)
            },1);
        }
    }
}

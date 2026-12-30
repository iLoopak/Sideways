using UnityEngine;
using static UnityEngine.Mathf;

public partial class Drive
{
    volatile float chime, timbre, scrape;
    volatile float rpm = 25, tyre, thud, pedal;
    float phase, tone = 25, band, last, low;
    float axle, diesel, prop, rumble, water, gravelTone, grit, lowStone;
    volatile float hoist,ringOut;
    float ratchet,spinTone;
    // The hoist follows the leaves, the resonant tails decay in listener time.
    // Two strokes of the latch and a quieter trailing rattle at the far shoe.
    float CrossingSound(float noise,float band,float low){
        float v=hoist;
        if(v>0){
            ratchet=Repeat(ratchet+(8+v*15)/rate,1);
            spinTone=Repeat(spinTone+(178-v*105)/rate,1);
            float tooth=Max(0,1-ratchet*6);
            return (.036f+.047f*v)*(Sin(2*PI*spinTone)+.42f*Sin(6*PI*spinTone))
                +tooth*(.19f*band+.045f*noise)+.31f*v*low;
        }
        float t=(1-ringOut)*1.65f;
        ringOut=Max(0,ringOut-1/(1.65f*rate));
        float bass=.30f*Exp(-5.1f*t)*Sin(2*PI*(51*t+.67f*(1-Exp(-42*t))));
        float steel=Exp(-2.6f*t)*(.094f*Sin(2*PI*197*t)+.072f*Sin(2*PI*433*t)+.033f*Sin(2*PI*927*t));
        float kick=Exp(-19*t)+.73f*Exp(-27*Abs(t-.114f))+.38f*Exp(-21*Abs(t-.39f));
        float chain=Max(0,Sin(95*t-30*t*t))*.15f*Exp(-2.8f*t);
        float echo=Max(0,t-.192f);
        float latch=Exp(-9.4f*echo)*(.123f*Sin(2*PI*123*echo)+.05f*Sin(2*PI*657*echo));
        return bass+steel+latch+kick*(.57f*low+.24f*band+.065f*noise)+chain*(noise+low);
    }
    int seed = 345, rate;
    void OnAudioFilterRead(float[] samples, int channels)
    {
        if (rate == 0)
            return;
        for (int i = 0; i < samples.Length; i += channels)
        {
            tone += (rpm - tone) * .0015f;
            phase += tone / rate;
            if (phase > 1)
                phase -= 1;
            float a = phase * PI * 2;
            seed = unchecked(seed * 1664525 + 1013904223);
            float noise = seed / 2147483648f;
            low += (noise - low) * .042f;
            band += .16f * (noise - last - .19f * band);
            last += .16f * band;
            float engine = (Sin(a) + .45f * Sin(2 * a + .4f) + .28f * Sin(3 * a) + .14f * Sin(5 * a) + low * .75f) * (.054f + .062f * pedal);
            if(timbre!=0)engine+=timbre*(Sin(4*a)-.65f*Sin(a))*(.012f+.017f*pedal);
            float s = engine + (last * .22f + noise * .034f) * tyre + (low * 2 + .24f * Sin(a)) * thud;
            s += rainVolume*(noise*.022f+low*.038f+band*.012f);
            rumble+=(railMix-rumble)*.002f;
            water+=(waterMix-water)*.002f;
            if(rumble>.0001f){
                float shift=(1+.028f*railPitch)/rate;
                axle=Repeat(axle+shift*.78f,1);
                diesel=Repeat(diesel+shift*59,1);
                float joint=Exp(-36*axle)+Exp(-36*Repeat(axle+.31f,1));
                s+=rumble*(.031f*Sin(2*PI*diesel)+.017f*Sin(6*PI*diesel)+(.029f+.18f*joint)*band+.12f*low);
            }
            if(water>.0001f){
                prop=Repeat(prop+82f/rate,1);
                s+=water*(.019f*Sin(2*PI*prop)+.078f*low+.021f*band);
            }
            if (chime > .001f)
            {
                float life = chime;
                s += .055f * life * Sin((1-life) * 2 * PI * 132);
                chime = Max(0,life-5f/rate);
            }
            if(scrape>.001f){s+=scrape*(band*.083f+noise*.047f);scrape*=.9992f;}
            thud *= .9994f;
            float cue=0;
            if(bell>.001f){
                float t=1-bell;
                cue=bell*.084f*(Sin(t*2*PI*215)+.42f*Sin(t*2*PI*322));
                bell=Max(0,bell-2.1f/rate);
            }
            if(rumbleFx>0||settleFx>.001f){
                gravelTone=Repeat(gravelTone+(49+rumbleFx*81)/rate,1);
                lowStone+=(noise-lowStone)*.022f;
                grit+=(lowStone-grit)*.14f;
                float rattle=.44f+.56f*Abs(Sin(67*settleFx)*Cos(181*settleFx));
                cue+=rumbleFx*(grit*.44f+.046f*Sin(PI*2*gravelTone));
                cue+=settleFx*rattle*(.28f*low+.3f*grit+.038f*noise);
                settleFx=Max(0,settleFx-.58f/rate);
                s*=1-.31f*Max(rumbleFx,settleFx);
            }
            if(clack>.001f){
                cue+=clack*(low*.46f+band*.21f+.16f*Sin(2*PI*(1-clack)*(18+7*clack)));
                clack=Max(0,clack-4.1f/rate);
            }
            if(hoist>0||ringOut>0){
                float amount=Max(hoist,ringOut);
                s*=1-.61f*amount;
                cue+=CrossingSound(noise,band,low);
                cue=cue/(1+1.14f*Abs(cue));
            }
            for (int j = 0; j < channels; j++)
                samples[i + j] = cue==0?s:s+cue*(1+(j==0?-panFx:panFx));
        }
    }
}

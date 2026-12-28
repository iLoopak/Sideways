using UnityEngine;
using static UnityEngine.Mathf;

public partial class Drive
{
    volatile float chime, timbre, scrape;
    volatile float rpm = 25, tyre, thud, pedal;
    float phase, tone = 25, band, last, low;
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
            if (chime > .001f)
            {
                float life = chime;
                s += .055f * life * Sin((1-life) * 2 * PI * 132);
                chime = Max(0,life-5f/rate);
            }
            if(scrape>.001f){s+=scrape*(band*.083f+noise*.047f);scrape*=.9992f;}
            thud *= .9994f;
            for (int j = 0; j < channels; j++)
                samples[i + j] = s;
        }
    }
}

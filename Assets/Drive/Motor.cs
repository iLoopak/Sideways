using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public class Motor
{
    public V pos, vel, forward, right;
    public float heading, yaw, steer, gas, speed, angle, slip, load, lateral, lockAngle, assist = .8f;
    public bool sport, gravel;
    public float near;
    public void Reset(V p, float direction)
    {
        pos = p;
        heading = direction * Deg2Rad;
        vel = V.zero;
        gas = yaw = steer = speed = angle = slip = load = lateral = lockAngle = 0;
        Axes();
    }
    void Axes()
    {
        forward = new V(Sin(heading), 0, Cos(heading));
        right = new V(forward.z, 0, -forward.x);
    }
    // Front and rear contact velocities include the yaw contribution at each axle.
    public float Step(float dt, float turn, float power, float brake, bool hand, Valley world)
    {
        speed = vel.magnitude;
        gravel = !Valley.Paved(pos);
        float u = V.Dot(vel, forward), v = V.Dot(vel, right);
        gas = MoveTowards(gas, power, dt * (power > gas ? 4 : 7));
        steer = MoveTowards(steer, turn, dt * (turn * steer <= 0 ? 6 : 3.1f));
        float beta = Atan2(v, Max(3, Abs(u)));
        float gain = InverseLerp(2, 10, speed);
        lockAngle = steer * Lerp(.62f, .205f, InverseLerp(3, 24, speed)) + Clamp(beta * .84f * assist, -.52f, .52f) * gain;
        float frontSlip = Atan2(v + 1.24f * yaw, Max(2.4f, Abs(u))) - lockAngle * Clamp(u / 2, -1, 1);
        float rearSlip = Atan2(v - 1.44f * yaw, Max(2.4f, Abs(u)));
        float grip = gravel ? .63f : 1;
        float spin = gas * gain * Clamp01(Abs(rearSlip) * 3 + Abs(steer) * .72f);
        float front = -Clamp(frontSlip * 6.4f, -1, 1) * (6.6f - load) * grip;
        float rear = -Clamp(rearSlip * 7, -1, 1) * (6 + load) * grip *
         (hand ? .13f : 1 - spin * (sport ? .78f : .715f) - .23f * brake);
        float drive = gas * (sport ? 10 : 8.6f) * Clamp01(1 - Max(0, u) / 39) * grip;
        if (u < .55f && gas < .08f)
            drive -= brake * 5 * Clamp01(1 + u / 7);
        else
            drive -= Min(Max(0, u) / dt, brake * 12);
        if (hand)
            drive -= Clamp(u / dt, -5, 5);
        load = Lerp(load, Clamp(drive * .133f, -1.45f, 1.1f), dt * 8);
        lateral = front * Cos(lockAngle) + rear;
        V acc = forward * (drive - front * Sin(lockAngle)) + right * lateral - vel * (.017f + .0033f * speed + (gravel ? .43f : 0));
        acc.z -= 9.81f * Valley.Slope(pos.z);
        vel = V.MoveTowards(vel + dt * acc, V.zero, dt * (gas < .03f ? .72f : .23f));
        // Viscous yaw resistance plus a progressively stronger caster return at large slides.
        float damping = Lerp(4.5f, .8f, gain) + Abs(beta) * 1.12f;
        yaw += dt * ((1.24f * front * Cos(lockAngle) - 1.44f * rear) / 1.62f - yaw * damping +
         beta * gain * (.65f + assist * 1.55f + Max(0, Abs(beta) - .75f) * 9));
        heading += yaw * dt;
        Axes();
        pos += vel * dt;
        float hit = world.Resolve(this);
        angle = Atan2(V.Dot(vel, right), V.Dot(vel, forward)) * Rad2Deg;
        slip = gain * Clamp01((Abs(rearSlip) - .1f) * 2.1f + (hand ? .65f : 0) + spin * .19f);
        return hit;
    }
}

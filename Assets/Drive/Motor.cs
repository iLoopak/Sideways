using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public class Motor
{
    public V pos, vel, forward, right;
    public float heading, yaw, steer, gas, speed, angle, slip, load, lateral, lockAngle, assist = .8f;
    public Vehicle spec = Vehicle.Standard;
    // Compatibility adapter for the original handling and replay tools.
    public bool sport { get => spec==Vehicle.RS; set => spec=value?Vehicle.RS:Vehicle.Standard; }
    public bool gravel;
    float handPressure, brakePressure, slideLoad;
    public float near, powerLoss;
    public void Reset(V p, float direction)
    {
        powerLoss=0;
        pos = p;
        heading = direction * Deg2Rad;
        vel = V.zero;
        slideLoad = handPressure = brakePressure = 0;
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
        handPressure = MoveTowards(handPressure, hand ? 1 : 0, dt * (hand ? 11 : 5));
        brakePressure = MoveTowards(brakePressure, brake, dt * 8);
        brake = brakePressure;
        float rate = turn * steer < 0 ? 7.5f : Abs(turn) < Abs(steer) ? 5.6f : Lerp(4.1f, 2.8f, InverseLerp(6, 24, speed));
        // Take up the rack faster on a deliberate catch. The tyres still have
        // to generate the correcting torque, including with assists disabled.
        float catchDemand = InverseLerp(.08f, .5f, turn * v / Max(3, Abs(u)));
        rate += 1.65f * catchDemand * InverseLerp(5, 10, speed);
        steer = MoveTowards(steer, turn, dt * rate * spec.rack);
        float beta = Atan2(v, Max(3, Abs(u)));
        float gain = InverseLerp(2, 10, speed);
        lockAngle = steer * spec.steering * Lerp(.62f, .205f, InverseLerp(3, 24, speed)) + Clamp(beta * .84f * assist, -.52f, .52f) * gain;
        lockAngle = Clamp(lockAngle, -.76f, .76f);
        // As the driver points the front wheels down the slide, the rear contact patch can hook up.
        float catchInput = InverseLerp(.025f, .26f, steer * beta) * gain;
        float frontSlip = Atan2(v + spec.front * yaw, Max(2.4f, Abs(u))) - lockAngle * Clamp(u / 2, -1, 1);
        float rearSlip = Atan2(v - spec.rear * yaw, Max(2.4f, Abs(u)));
        float grip = gravel ? .63f : 1;
        // Rear slip builds under power. Unwinding the wheel restores lateral capacity.
        float demand = Clamp01(Min(.42f, Abs(rearSlip) * 1.8f) + Abs(steer) * .88f);
        float spin = gas * gain * demand * Lerp(.41f, 1, InverseLerp(.03f, .89f, Abs(steer)));
        spin *= 1 - .58f * catchInput;
        slideLoad = MoveTowards(slideLoad, spin, dt * (spin > slideLoad ? 7 : 2.6f + 2.5f * catchInput));
        float front = -Clamp(frontSlip * 6.4f, -1, 1) * (spec.gripF - load) * grip;
        float rear = -Clamp(rearSlip * 7, -1, 1) * (spec.gripR + load) * grip *
         Lerp(Max(.14f, 1 - slideLoad * spec.spin - .31f * brake), .075f, handPressure);
        float drive = gas * spec.Pull(u) * Clamp01(1 - Max(0, u) / spec.top) * grip;
        if(powerLoss>0)drive*=1-powerLoss;
        if (u < .55f && gas < .08f)
            drive -= brake * 5 * Clamp01(1 + u / 7);
        else
            drive -= Min(Max(0, u) / dt, brake * spec.brake);
        drive -= handPressure * Clamp(u / dt, -spec.hand, spec.hand);
        load = Lerp(load, Clamp(drive * .133f - handPressure * 1.12f, -1.45f, 1.1f), dt * spec.spring);
        lateral = front * Cos(lockAngle) + rear;
        V acc = forward * (drive - front * Sin(lockAngle)) + right * lateral - vel * (.017f + .0033f * speed + (gravel ? .43f : 0));
        acc.z -= 9.81f * Valley.Slope(pos.z);
        vel = V.MoveTowards(vel + dt * acc, V.zero, dt * (gas < .03f ? .72f : .23f));
        // Viscous yaw resistance plus a progressively stronger caster return at large slides.
        float damping = Lerp(4.5f, .8f, gain) + Abs(beta) * 1.12f;
        // Bleed off rotational momentum when the driver asks for opposite
        // lock. Fade before the car straightens so feints stay responsive.
        damping += assist * InverseLerp(.09f, .38f, Abs(beta)) *
            (2.4f * catchDemand + 1.6f * catchInput);
        yaw += dt * ((spec.front * front * Cos(lockAngle) - spec.rear * rear) / spec.inertia - yaw * damping +
         beta * gain * (.65f + assist * (1.55f + 1.75f * (1 - Abs(steer)) + 1.65f * catchInput) + Max(0, Abs(beta) - .75f) * 9));
        heading += yaw * dt;
        Axes();
        pos += vel * dt;
        float hit = world.Resolve(this);
        angle = Atan2(V.Dot(vel, right), V.Dot(vel, forward)) * Rad2Deg;
        slip = gain * Clamp01((Abs(rearSlip) - .1f) * 2.1f + (hand ? .65f : 0) + spin * .19f);
        return hit;
    }
}

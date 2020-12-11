using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainTrapBase : MonoBehaviour
{
    public IEnumerator RotateTheChain(float runningTime, float runningDuration, AnimationCurve curve)
    {
        var hinge = GetComponent<HingeJoint2D>();
        var motor = hinge.motor;
        motor.motorSpeed = 1000;
        hinge.useMotor = true;
        float currentSpeed = 0f;

        while (runningTime < runningDuration)
        {
            currentSpeed = curve.Evaluate(runningTime);
            runningTime += 0.2f;
            yield return new WaitForSeconds(0.2f);
        }

        hinge.useMotor = false;
    }
}

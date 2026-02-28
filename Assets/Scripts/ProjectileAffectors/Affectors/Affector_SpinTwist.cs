using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Affector_SpinTwist : AffectorBase
{
	// Cumulative time of flight, needed for the empirical spin drift formula
	float totalTOF = 0.0f;

	public override void Tick_PrePhysics(float deltaTime)
	{
		float stability = GetMillerStability(
			proj.projectileData.bulletMass,
			proj.projectileData.bulletDiameter,
			proj.projectileData.bulletLength,
			proj.physicsTransform.SpinVelocity
		);

		float twist = proj.physicsTransform.SpinVelocity;
		float lateralAccel = GetSpinDriftAcceleration(stability, totalTOF, deltaTime, twist);

		// Apply spin drift as a lateral acceleration perpendicular to velocity
		Vector3 driftDirection =
			Quaternion.FromToRotation(Vector3.forward, proj.physicsTransform.Velocity.normalized) *
			Vector3.right;

		proj.physicsTransform.AddForce(
			driftDirection * lateralAccel,
			ForceMode.Acceleration
		);

		totalTOF += deltaTime;
	}

	#region Related Methods

	/// <summary>
	/// Computes the lateral acceleration due to spin drift by differentiating
	/// the empirical drift formula: D(t) = 0.03175 * (SG + 1.2) * t^1.83
	/// Derivative: a(t) = 0.03175 * (SG + 1.2) * 1.83 * t^0.83
	/// </summary>
	public float GetSpinDriftAcceleration(float millerStability, float tof, float deltaTime, float twist)
	{
		if (tof < 0.0001f)
			return 0.0f;

		// Analytical derivative of the empirical drift displacement formula
		// (multiplied by 0.0254 to convert from inches to metres, then divided out by the
		// empirical constant which was already adjusted — the 0.03175 already includes this)
		return 0.03175f * (millerStability + 1.2f) * 1.83f * Mathf.Pow(tof, 0.83f) * Mathf.Sign(twist);
	}

	/// <summary>
	/// Computes gyroscopic stability using the Miller twist rule.
	/// </summary>
	/// <param name="bulletMass">Bullet mass (kg).</param>
	/// <param name="bulletDiameter">Bullet diameter (meters).</param>
	/// <param name="bulletLength">Bullet length (meters).</param>
	/// <param name="twist">Twist (meters per turn).</param>
	public float GetMillerStability(float bulletMass, float bulletDiameter, float bulletLength, float twist)
	{
		// Equation data taken from:
		// https://en.wikipedia.org/wiki/Miller_twist_rule#References

		// Convert SI values into their imperial counterparts (for the equation)
		bulletMass *= 15432.4f; //kg to grains
		bulletDiameter *= 39.3701f; //metres to inches
		bulletLength *= 39.3701f; //metres to inches
		twist *= 39.3701f; //metres to inches

		float l = bulletLength / bulletDiameter;
		float t = twist / bulletDiameter;

		return
			(30 * bulletMass) /
			(
				t * t *
				bulletDiameter * bulletDiameter * bulletDiameter *
				l *
				(1 + (l * l))
			);
	}

	#endregion

}

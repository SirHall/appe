using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Affector_WindDragCubed : AffectorBase {

	#region Settings

	/// <summary>
	/// Whether or not to use the variables from the global 'ProjectileEnvironment' component.
	/// It's recommended that this be left on
	/// </summary>
	public bool useEnvironmentSettings = true;

	#region If Not Using Environment Settings

	/// <summary>
	/// The air density in kg/m3.
	/// </summary>
	public float airDensity;

	/// <summary>
	/// The velocity of the wind in m/s
	/// </summary>
	public Vector3 windVelocity = Vector3.zero;

	public Vector3 GetwindVelocity() {
		return useEnvironmentSettings ?
			(Application.isPlaying ? ProjectileEnvironment.instance.environment.windVelocity : Vector3.positiveInfinity)
			:
			this.windVelocity;
	}

	#endregion

	#endregion

	public DirectionalDragCube directionDragCube = new DirectionalDragCube();

	public override void Tick_PrePhysics(float deltaTime) {
		ProjectileData projData = proj.projectileData;
		VirtualPhysicsTransform pt = proj.physicsTransform;

		float altitude = pt.Position.y;

		// Use Mach-dependent drag coefficient when advanced drag model is available
		float cd;
		if (projData.useAdvancedDragModel && projData.isGraphGenerated) {
			float speedOfSound = GetSpeedOfSound(altitude);
			float mach = pt.Velocity.magnitude / speedOfSound;
			cd = projData.GetDragCoefficient(mach);
		} else {
			cd = projData.dragCoefficient;
		}

		pt.AddForce(
			GetDragAndWindAcceleration(
					pt.Velocity, altitude,
					cd,
					projData.CrossSectionalArea,
					projData.bulletMass),
			ForceMode.Acceleration
			);
	}

	#region Related Functions

	public Vector3 GetDragAndWindAcceleration(
		Vector3 velocity, float altitude,
		float dragCoefficient, float crossSectionalArea, float projectileMass) {
		Vector3 velRelative = GetwindVelocity() - velocity;

		// Drag acts along the relative velocity vector using its magnitude squared
		float speed = velRelative.magnitude;
		if (speed < 0.0001f)
			return Vector3.zero;

		// F_drag = 0.5 * rho * Cd * A * |v_rel|^2 * direction(v_rel)
		// Since velRelative already has the direction and one factor of speed,
		// we multiply by speed (not speed^2) and by velRelative (not normalized)
		// a_drag = F_drag / m
		return
			(GetAirDensity(altitude) * dragCoefficient * crossSectionalArea * speed)
			/ (2 * projectileMass)
			* velRelative;
	}

	float GetAirDensity(float altitude) {
		return
			useEnvironmentSettings ?
			ProjectileEnvironment.instance.environment.GetAirDensity(altitude) :
			airDensity;
	}

	float GetSpeedOfSound(float altitude) {
		return
			useEnvironmentSettings ?
			ProjectileEnvironment.instance.environment.GetSpeedOfSound(altitude) :
			343.0f;
	}

	#endregion
}

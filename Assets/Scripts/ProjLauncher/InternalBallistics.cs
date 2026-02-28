using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternalBallistics {

    public float
        twistRate,
        vel,
        recoilImpulse;


    /// <summary>
    /// Gets the recoil velocity using conservation of momentum.
    /// Propellant gas velocity is approximated as half of muzzle velocity.
    /// </summary>
    /// <returns>The recoil velocity.</returns>
    /// <param name="projectileMass">Projectile mass in kg.</param>
    /// <param name="propellantMass">Propellant mass.</param>
    /// <param name="launcherMass">Launcher(gun) mass in kg.</param>
    /// <param name="muzzleVelocity">Muzzle velocity in m/s.</param>
    public static float GetRecoilVelocity(
        float projectileMass,
        float propellantMass,
        float launcherMass,
        float muzzleVelocity
    ) {
        // Conservation of momentum: launcher_mass * recoil_vel = proj_mass * muzzle_vel + prop_mass * gas_vel
        // Gas velocity is typically approximated as ~0.5 * muzzle velocity
        return
            (projectileMass * muzzleVelocity + 0.5f * propellantMass * muzzleVelocity)
            / launcherMass;
    }


    public static float CalculateMuzzleVelocity(
        ProjectileData projectile,
        float propellantMass,
        ExplosiveReaction propellantReaction,
        float barrelLength,
        float staticFrictionalCoefficient,
        float dynamicFrictionalCoefficient,
        float simulationTickDelta = 0.00001f,
        int maxSimulationSamples = 1000
    ) {
        float
            projectileVelocity = 0.0f,
            projectileDistance = 0.0f,
            pressure = 0.0f,
            elapsedTime = 0.0f,
            barrelVolume = Mathf.PI * projectile.CrossSectionalArea;
        //V=M/D
        int numberOfGranules = (int)(
            (propellantMass * propellantReaction.density)//Propellant volume
            / propellantReaction.boundingBoxVolume); //Volume per granule
                                                     //How many granules of propellant do we have?


        for (int i = 0; i < maxSimulationSamples; i++) {
            //Build up pressure from the propellant
            pressure +=
                (propellantReaction.GetReleasedGasTimeSegment
                (elapsedTime, simulationTickDelta)
                * numberOfGranules)//Volume of released gas
                ;


            if (projectileVelocity == 0.0f) {//Use static friction

            }
            else {//Use dynamic friction

            }

            projectileDistance += projectileVelocity * simulationTickDelta;
            elapsedTime += simulationTickDelta;
        }

        //{TODO} Continue!


        return 0.0f;
    }
}
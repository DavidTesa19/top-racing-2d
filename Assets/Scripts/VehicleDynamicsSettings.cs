using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Vehicle/Dynamics Settings", fileName = "VehicleDynamicsSettings")]
public class VehicleDynamicsSettings : ScriptableObject
{
	public enum Drivetrain
	{
		FWD,
		RWD,
		AWD
	}

	[Serializable]
	public struct TireModel
	{
		[Tooltip("Cornering stiffness (N/rad) controlling lateral response"), Min(1f)]
		public float corneringStiffness;

		[Tooltip("Longitudinal stiffness (N per unit slip ratio)"), Min(1f)]
		public float longitudinalStiffness;

		[Tooltip("Peak slip angle (deg) at which lateral force reaches maximum"), Range(1f, 25f)]
		public float peakSlipAngleDeg;

		[Tooltip("Peak slip ratio (unitless) at which longitudinal force reaches maximum"), Range(0.01f, 1f)]
		public float peakSlipRatio;

		[Tooltip("Friction coefficient used as overall force cap"), Range(0.2f, 2.5f)]
		public float frictionCoefficient;

		[Tooltip("Camber stiffness (N/deg) used for minor load bias"), Min(0f)]
		public float camberStiffness;

		public static TireModel CreateDefaultPassengerFront()
		{
			return new TireModel
			{
				corneringStiffness = 80000f,
				longitudinalStiffness = 90000f,
				peakSlipAngleDeg = 8f,
				peakSlipRatio = 0.12f,
				frictionCoefficient = 1.1f,
				camberStiffness = 1500f
			};
		}

		public static TireModel CreateDefaultPassengerRear()
		{
			return new TireModel
			{
				corneringStiffness = 82000f,
				longitudinalStiffness = 92000f,
				peakSlipAngleDeg = 7.5f,
				peakSlipRatio = 0.11f,
				frictionCoefficient = 1.05f,
				camberStiffness = 1300f
			};
		}
	}

	[Header("Vehicle Layout")]
	public Drivetrain drivetrain = Drivetrain.RWD;

	[Tooltip("Front axle share of static weight (0 = all rear, 1 = all front)"), Range(0.2f, 0.8f)]
	public float frontStaticWeightBalance = 0.52f;

	[Tooltip("Wheelbase length in metres"), Min(0.5f)]
	public float wheelbase = 2.45f;

	[Tooltip("Front axle track width in metres"), Min(0.3f)]
	public float frontTrack = 1.48f;

	[Tooltip("Rear axle track width in metres"), Min(0.3f)]
	public float rearTrack = 1.46f;

	[Tooltip("Centre of gravity height above ground in metres"), Min(0.1f)]
	public float centreOfGravityHeight = 0.55f;

	[Tooltip("Proportion of lateral roll resisted by front axle"), Range(0f, 1f)]
	public float frontRollDistribution = 0.55f;

	[Tooltip("Additional chassis yaw inertia multiplier"), Range(0.1f, 5f)]
	public float yawInertiaMultiplier = 1.2f;

	[Header("Downforce & Aero")]
	[Tooltip("Downforce coefficient (Cl). Positive values push the car down")]
	public float downforceCoefficient = 0.8f;

	[Tooltip("Speed (m/s) at which aero balance shifts rearward"), Min(1f)]
	public float aeroBalanceSpeed = 30f;

	[Tooltip("Portion of downforce acting on the front axle at low speed"), Range(0f, 1f)]
	public float lowSpeedAeroFrontShare = 0.52f;

	[Tooltip("Portion of downforce acting on the front axle at high speed"), Range(0f, 1f)]
	public float highSpeedAeroFrontShare = 0.45f;

	[Header("Input Filtering")]
	[Tooltip("How fast steering input reaches target value (units per second)")]
	public float steeringResponse = 14f;

	[Tooltip("How fast throttle input reaches target value (units per second)")]
	public float throttleResponse = 10f;

	[Tooltip("How fast brake input reaches target value (units per second)")]
	public float brakeResponse = 12f;

	[Tooltip("Maximum steering angle (deg) referenced by input"), Range(5f, 50f)]
	public float maxSteerAngle = 32f;

	[Tooltip("Ackermann blend (0 = pure parallel steer, 1 = full Ackermann)")]
	[Range(0f, 1f)]
	public float ackermannFactor = 1f;

	[Tooltip("Extra grip multiplier applied when speed is below the threshold")]
	public float lowSpeedGripBoost = 1.25f;

	[Tooltip("Speed in m/s where low speed grip boost fades out"), Min(0.1f)]
	public float lowSpeedGripThreshold = 6f;

	[Header("Drivetrain Bias")]
	[Tooltip("Front torque share for AWD (0 = all rear, 1 = all front)")]
	[Range(0f, 1f)]
	public float awdFrontTorqueBias = 0.5f;

	[Tooltip("Engine braking torque applied when throttle released (Nm)")]
	public float engineBrakingTorque = 160f;

	[Header("Tire Models")]
	public TireModel frontTires = TireModel.CreateDefaultPassengerFront();
	public TireModel rearTires = TireModel.CreateDefaultPassengerRear();
}

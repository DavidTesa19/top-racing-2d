using UnityEngine;

[ExecuteAlways]
public class VehicleModelSwitcher : MonoBehaviour
{
	[Tooltip("Car physics component handling default arcade model")]
	public CarPhysics2D carPhysics;

	[Tooltip("Semi-realistic physics component applied per wheel")]
	public CarPhysicsSemiRealistic2D semiRealisticPhysics;

	[Tooltip("Active handling model for this vehicle")]
	public CarPhysics2D.HandlingMode handlingMode = CarPhysics2D.HandlingMode.Arcade;

	void Reset()
	{
		CacheReferences();
		ApplyMode();
	}

	void Awake()
	{
		CacheReferences();
		ApplyMode();
	}

	void OnEnable()
	{
		CacheReferences();
		ApplyMode();
	}

	void OnValidate()
	{
		CacheReferences();
		ApplyMode();
	}

	void CacheReferences()
	{
		if (carPhysics == null)
		{
			carPhysics = GetComponent<CarPhysics2D>();
		}
		if (semiRealisticPhysics == null)
		{
			semiRealisticPhysics = GetComponent<CarPhysicsSemiRealistic2D>();
		}
	}

	public void ApplyMode()
	{
		if (carPhysics != null)
		{
			carPhysics.handlingMode = handlingMode;
			carPhysics.semiRealisticPhysics = semiRealisticPhysics;
		}

		if (semiRealisticPhysics != null)
		{
			semiRealisticPhysics.enabled = handlingMode == CarPhysics2D.HandlingMode.SemiRealistic;
		}
	}
}

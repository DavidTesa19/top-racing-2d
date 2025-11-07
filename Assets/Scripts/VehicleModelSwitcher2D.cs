using UnityEngine;

/// <summary>
/// Simple helper that keeps the arcade and semi-realistic controllers in sync with the inspector toggle.
/// </summary>
[ExecuteAlways]
public class VehicleModelSwitcher2D : MonoBehaviour
{
	[Tooltip("When enabled the semi-realistic per-wheel model drives the car; otherwise the legacy arcade model runs.")]
	public bool useSemiRealistic = false;

	[Tooltip("Reference to the standard arcade CarPhysics2D component on this vehicle")]
	public CarPhysics2D arcadeModel2D;

	[Tooltip("Reference to the semi-realistic CarPhysicsSemiRealistic2D component on this vehicle")]
	public CarPhysicsSemiRealistic2D semiRealisticModel2D;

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

	public void SetUseSemiRealistic(bool value)
	{
		useSemiRealistic = value;
		ApplyMode();
	}

	void CacheReferences()
	{
		if (arcadeModel2D == null)
		{
			arcadeModel2D = GetComponent<CarPhysics2D>();
		}

		if (semiRealisticModel2D == null)
		{
			semiRealisticModel2D = GetComponent<CarPhysicsSemiRealistic2D>();
		}

		if (semiRealisticModel2D != null && arcadeModel2D != null)
		{
			semiRealisticModel2D.car = arcadeModel2D;
		}
	}

	void ApplyMode()
	{
		if (arcadeModel2D != null)
		{
			arcadeModel2D.handlingMode = useSemiRealistic ? CarPhysics2D.HandlingMode.SemiRealistic : CarPhysics2D.HandlingMode.Arcade;
			arcadeModel2D.semiRealisticPhysics = semiRealisticModel2D;
		}

		if (semiRealisticModel2D != null)
		{
			semiRealisticModel2D.enabled = useSemiRealistic;
		}
	}
}

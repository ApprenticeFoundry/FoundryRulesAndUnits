using System;

namespace FoundryRulesAndUnits.Units;

/// <summary>
/// Energy per mass, m²/s² (which is J/kg): what a speed times a speed is. It keeps 0.5 * m * (v * v) in joules, where the bare signature would
/// leave energy and torque both possible. Only that operator makes one. The parser gives the family to nothing else (UnitSystemSpecificationBase),
/// because an acceleration times a length has the same signature, and a mass times that can be a torque.
/// </summary>
[System.Serializable]
[UnitType(UnitFamilyName.SpecificEnergy, Description = "Energy per mass (Speed × Speed)")]
public class SpecificEnergy : MeasuredValue
{
	public SpecificEnergy(UnitGroup unitGroup) : base(unitGroup)
	{
		if (unitGroup.Family != UnitFamilyName.SpecificEnergy)
			throw new ArgumentException($"UnitGroup must be for SpecificEnergy family, got {unitGroup.Family}");
	}

	/// <summary>Mass × speed² → Energy.</summary>
	public static Energy operator *(Mass mass, SpecificEnergy perMass)
	{
		var unitSystem = UnitSystem.Shared(mass.UnitGroup.SystemType);
		return (Energy)unitSystem.CreateTypedMeasuredValue(UnitFamilyName.Energy, mass.MksValue() * perMass.MksValue(), "J");
	}

	public static Energy operator *(SpecificEnergy perMass, Mass mass) => mass * perMass;
}

using System;

namespace FoundryRulesAndUnits.Units;

/// <summary>Light arriving on a surface, in lux. Lux over an area are lumens (<see cref="LuminousFlux"/> goes the other way).</summary>
[System.Serializable]
[UnitType(UnitFamilyName.Illuminance, Description = "Illuminance in lux")]
public class Illuminance : MeasuredValue
{
	public Illuminance(UnitGroup unitGroup) : base(unitGroup)
	{
		if (unitGroup.Family != UnitFamilyName.Illuminance)
			throw new ArgumentException($"UnitGroup must be for Illuminance family, got {unitGroup.Family}");
	}

	public static MeasuredValue operator *(Illuminance light, Area area) =>
		UnitSystem.Shared(light.UnitGroup.SystemType).CreateTypedMeasuredValue(UnitFamilyName.LuminousFlux, light.MksValue() * area.MksValue(), "lm");

	public static MeasuredValue operator *(Area area, Illuminance light) => light * area;
}

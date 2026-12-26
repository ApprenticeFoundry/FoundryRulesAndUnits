using System;

namespace FoundryRulesAndUnits.Units;

/// <summary>Light given out, in lumens. Light has no axis in the signatures, so what it makes with an area is said here: lumens on an area are lux.</summary>
[System.Serializable]
[UnitType(UnitFamilyName.LuminousFlux, Description = "Luminous flux in lumens")]
public class LuminousFlux : MeasuredValue
{
	public LuminousFlux(UnitGroup unitGroup) : base(unitGroup)
	{
		if (unitGroup.Family != UnitFamilyName.LuminousFlux)
			throw new ArgumentException($"UnitGroup must be for LuminousFlux family, got {unitGroup.Family}");
	}

	public static MeasuredValue operator /(LuminousFlux flux, Area area) =>
		UnitSystem.Shared(flux.UnitGroup.SystemType).CreateTypedMeasuredValue(UnitFamilyName.Illuminance, flux.MksValue() / area.MksValue(), "lx");
}

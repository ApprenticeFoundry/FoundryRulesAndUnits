using System;

namespace FoundryRulesAndUnits.Units;

/// <summary>A sound level in decibels. It is a logarithm: a difference and a comparison mean something, a sum does not.</summary>
[System.Serializable]
[UnitType(UnitFamilyName.SoundLevel, Description = "Sound level in decibels")]
public class SoundLevel : MeasuredValue
{
	public SoundLevel(UnitGroup unitGroup) : base(unitGroup)
	{
		if (unitGroup.Family != UnitFamilyName.SoundLevel)
			throw new ArgumentException($"UnitGroup must be for SoundLevel family, got {unitGroup.Family}");
	}

	public override string? WhyNotAdded =>
		"two sound levels can't be added, for a decibel is a logarithm: two sources of 60 dB make about 63 dB, not 120 dB. " +
		"Add them as 10 * log(pow(10, a / 10) + pow(10, b / 10)), with a and b as plain numbers.";
}

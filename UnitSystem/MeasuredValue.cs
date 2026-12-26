using FoundryRulesAndUnits.Extensions;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoundryRulesAndUnits.Units;


public interface IMeasuredValue
{
	void SetDisplayUnits(string units);
	string Debug();
	string AsString(string units);
	string Format(string format);
	string ToString();

	// Unit inspection methods
	double BaseValue();
	string BaseUnits();
	string DisplayUnits();
	string InternalRepresentation();
	string BaseUnitInfo();
	string DisplayInfo();
	string ConversionInfo();
	string DetailedDebug();
}


[JsonDerivedType(typeof(Angle))]
[JsonDerivedType(typeof(Area))]
[JsonDerivedType(typeof(Capacitance))]
[JsonDerivedType(typeof(CostPerQuantity))]
[JsonDerivedType(typeof(CostPerTime))]
[JsonDerivedType(typeof(Currency))]
[JsonDerivedType(typeof(Current))]
[JsonDerivedType(typeof(DataFlow))]
[JsonDerivedType(typeof(DataStorage))]
[JsonDerivedType(typeof(Dimensionless))]
[JsonDerivedType(typeof(Distance))]
[JsonDerivedType(typeof(Duration))]
[JsonDerivedType(typeof(Force))]
[JsonDerivedType(typeof(Frequency))]
[JsonDerivedType(typeof(Bearing))]
[JsonDerivedType(typeof(Length))]
[JsonDerivedType(typeof(Mass))]
[JsonDerivedType(typeof(Percent))]
[JsonDerivedType(typeof(Verdict))]
[JsonDerivedType(typeof(Power))]
[JsonDerivedType(typeof(Quantity))]
[JsonDerivedType(typeof(QuantityFlow))]
[JsonDerivedType(typeof(Resistance))]
[JsonDerivedType(typeof(Speed))]
[JsonDerivedType(typeof(Temperature))]
[JsonDerivedType(typeof(Time))]
[JsonDerivedType(typeof(Momentum))]
[JsonDerivedType(typeof(Energy))]
[JsonDerivedType(typeof(Voltage))]
[JsonDerivedType(typeof(Volume))]
[JsonDerivedType(typeof(Torque))]
[JsonDerivedType(typeof(Inertia))]
[JsonDerivedType(typeof(AngularVelocity))]
[JsonDerivedType(typeof(AngularAcceleration))]
[JsonDerivedType(typeof(Inductance))]
[System.Serializable]
public class MeasuredValue : IMeasuredValue
{
	[JsonPropertyName("V")]
	public double V = 0.0;
	[JsonPropertyName("I")]
	public string I = "";      //internal storage units
	[JsonIgnore]
	public string U = "";  //reporting  input and output units
	protected UnitFamilyName F = UnitFamilyName.None;

	// UnitGroup injection - contains all unit conversion logic for this family
	protected UnitGroup _unitGroup;

	/// <summary>
	/// Gets the UnitFamily for this measurement type from UnitTypeAttribute
	/// Uses reflection to read the attribute - single source of truth
	/// </summary>
	public virtual UnitFamilyName UnitFamily
	{
		get
		{
			var attribute = UnitTypeRegistry.GetAttributeForType(this.GetType());
			// Families without a dedicated subclass (e.g. Stiffness, Damping — bug 031)
			// are base MeasuredValue instances: their family lives in the injected
			// UnitGroup (captured in F), not in a type attribute.
			return attribute?.Family ?? F;
		}
	}

	/// <summary>
	/// Constructor with UnitGroup injection - preferred for new code
	/// Use UnitSystem to create instances with proper UnitGroup injection
	/// </summary>
	public MeasuredValue(UnitGroup unitGroup)
	{
		_unitGroup = unitGroup ?? throw new ArgumentNullException(nameof(unitGroup));
		F = unitGroup.Family;
		V = default!;
		// Set internal units to base unit from injected UnitGroup
		I = unitGroup.BaseUnit.Symbol;
		U = I; // Default display units to base units
	}

	/// <summary>
	/// Parameterless constructor for JSON deserialization only
	/// WARNING: UnitGroup will be null - conversion methods will have limited functionality
	/// </summary>
	protected MeasuredValue()
	{
		_unitGroup = null!; // Will be null for JSON deserialization
		F = UnitFamilyName.None;
		V = default!;
		I = "";
		U = "";
	}
	/// <summary>
	/// Initialize with value and units using injected UnitGroup
	/// </summary>
	public double Init(double value, string? units = null)
	{
		// Use injected UnitGroup - all family conversions handled here
		units = units ?? _unitGroup.BaseUnit.Symbol;

		// Validate unit belongs to this family
		if (!_unitGroup.IsValidUnit(units))
			throw new ArgumentException($"{units} is not a valid unit for {F}");

		U = units;
		I = _unitGroup.BaseUnit.Symbol;

		// Convert to base units for internal storage using UnitGroup
		if (I != U)
		{
			V = _unitGroup.Convert(value, U, I);
		}
		else
		{
			V = value;
		}
		return V;
	}

	/// <summary>
	/// Convert current value to specified units using injected UnitGroup
	/// </summary>
	public virtual double As(string units)
	{
		if (_unitGroup != null)
		{
			// Use injected UnitGroup - all family conversions handled here
			return _unitGroup.Convert(V, I, units);
		}
		else
		{
			// Enhanced fallback for common conversions when UnitGroup not available
			if (units == I) return V;

			// Try to create a temporary unit system for conversion
			try
			{
				var unitSystem = UnitSystem.Shared();
				return unitSystem.Convert(V, I, units);
			}
			catch
			{
				// If all else fails, throw the original error
				throw new InvalidOperationException($"Unit conversion requires UnitGroup injection. Cannot convert from {I} to {units}");
			}
		}
	}

	/// <summary>
	/// The value in the given units, or false when this quantity's family has no such unit — an unknown symbol, or a unit of
	/// another family (kW asked of an energy). <see cref="As"/> throws in those cases; this is the form for a caller that must
	/// REFUSE rather than guess, such as a page asking a model for a value in a unit, so no application needs its own guard.
	/// </summary>
	public bool TryAs(string units, out double value)
	{
		value = 0;
		if (string.IsNullOrWhiteSpace(units)) return false;
		try { value = As(units); return true; }
		catch (ArgumentException) { return false; }          // unknown unit, or a unit outside this family
		catch (InvalidOperationException) { return false; }  // no unit group to convert with
	}

	public int ValueAsInt() { return (int)V; }
	public double Value() { return V; }
	public string Units() { return U; }
	public string Internal() { return I; }

	/// <summary>
	/// Get the base unit value (V field) - the numeric value stored in base units
	/// </summary>
	/// <returns>The numeric value in base units for mental math calculations</returns>
	public double BaseValue() { return V; }

	/// <summary>
	/// The value in this family's MKS base unit, whatever system it is stored in. The cross-family operators multiply base values, which is only
	/// right in a coherent system: ft x lb is not lbf. So they work in MKS numbers and let the result convert into its own system.
	/// </summary>
	public double MksValue()
	{
		if (_unitGroup is null || _unitGroup.SystemType == UnitSystemType.MKS) return V;
		var mksBase = UnitSystem.Shared().GetBaseUnitForFamily(F);
		return mksBase.Length == 0 || mksBase == I ? V : _unitGroup.Convert(V, I, mksBase);
	}

	/// <summary>
	/// An operator stamps its result with an MKS symbol. In another system that is the right value, but the host chose this system, so show its base unit.
	/// </summary>
	public void ShowBaseUnitsAfterMks()
	{
		if (_unitGroup is null || _unitGroup.SystemType == UnitSystemType.MKS) return;
		if (U == UnitSystem.Shared().GetBaseUnitForFamily(F)) U = I;
	}

	/// <summary>
	/// Get the base unit symbol (I field) - the unit symbol for internal storage
	/// </summary>
	/// <returns>The base unit symbol (e.g., 'm', 'km', 'ft', 'in')</returns>
	public string BaseUnits() { return I; }

	/// <summary>
	/// Get the display unit symbol (U field) - the unit symbol for user display
	/// </summary>
	/// <returns>The display unit symbol as originally entered</returns>
	public string DisplayUnits() { return U; }

	/// <summary>
	/// Get a detailed internal representation showing all V/I/U values
	/// </summary>
	/// <returns>Formatted string showing Value, Internal units, and User units</returns>
	public string InternalRepresentation()
	{
		return $"V={V:G}, I='{I}', U='{U}'";
	}

	/// <summary>
	/// Get base unit information for mental math - shows value and base unit clearly
	/// </summary>
	/// <returns>Human-readable string for doing mental calculations</returns>
	public string BaseUnitInfo()
	{
		return $"{V:G} {I}";
	}

	/// <summary>
	/// Get display information - shows value and display unit clearly
	/// </summary>
	/// <returns>Human-readable string as entered by user</returns>
	public string DisplayInfo()
	{
		return $"{As(U):G} {U}";
	}

	/// <summary>
	/// Get conversion information showing the relationship between display and base units
	/// </summary>
	/// <returns>Conversion details for understanding unit transformations</returns>
	public string ConversionInfo()
	{
		if (U == I)
			return $"{As(U):G} {U} (no conversion needed)";

		return $"{As(U):G} {U} = {V:G} {I} (base units)";
	}

	/// <summary>
	/// Get comprehensive debug information including unit family
	/// </summary>
	/// <returns>Complete internal state for debugging</returns>
	public string DetailedDebug()
	{
		return $"Display: {As(U):G} {U} | Base: {V:G} {I} | Family: {GetUnitFamily()} | V/I/U: {V:G}/'{I}'/'{U}'";
	}

	/// <summary>Why two values of this family cannot be added, or null when they can. Whoever adds them asks first.</summary>
	public virtual string? WhyNotAdded => null;

	public void SetInternal(string units)
	{
		I = units;
	}

	public void SetValue(double value)
	{
		V = value;
	}


	public void SetDisplayUnits(string units)
	{
		U = units;
	}

	// public virtual double As(string units)
	// {
	// 	return default!;
	// }

	/// <summary>
	/// Public property to access the injected UnitGroup
	/// </summary>
	public UnitGroup UnitGroup
	{
		get
		{
			return _unitGroup ?? throw new InvalidOperationException("MeasuredValue must have an injected UnitGroup. Use UnitSystem to create instances.");
		}
	}

	/// <summary>
	/// Checks if this MeasuredValue is compatible with another for mathematical operations
	/// Uses UnitFamilyCompatibility to allow mixing related families (Length + Distance, etc.)
	/// </summary>
	/// <param name="other">The other MeasuredValue to check compatibility with</param>
	/// <returns>True if the units are compatible (same family or compatible families)</returns>
	public bool IsCompatibleWith(MeasuredValue other)
	{
		if (other == null) return false;
		
		// Use the UnitGroup's built-in compatibility check
		return this.UnitGroup.IsCompatibleWith(other.UnitFamily);
	}

	/// <summary>
	/// Add two compatible MeasuredValues together
	/// Automatically handles unit conversion and family resolution
	/// </summary>
	/// <param name="other">The other MeasuredValue to add</param>
	/// <param name="unitSystem">Unit system to use for result creation</param>
	/// <returns>A new MeasuredValue with the result</returns>
	/// <exception cref="InvalidOperationException">Thrown when units are incompatible</exception>
	public MeasuredValue AddCompatible(MeasuredValue other, UnitSystem unitSystem)
	{
		if (!IsCompatibleWith(other))
		{
			throw new InvalidOperationException(
				$"Cannot add incompatible unit families: {this.UnitFamily} and {other.UnitFamily}");
		}

		// Convert both to their base values for math
		var thisBaseValue = this.V;
		var otherBaseValue = other.V;
		
		// For compatible families, prefer the parser-accessible family as the result
		// This ensures Length + Distance = Length (parser-accessible)
		var resultFamily = this.UnitGroup.IsParserAccessible ? this.UnitFamily : other.UnitFamily;
		
		// Create result using unit system to ensure proper type and initialization
		var result = unitSystem.CreateMeasuredValue(resultFamily, thisBaseValue + otherBaseValue, this.I);
		
		return result;
	}

	/// <summary>
	/// Subtract two compatible MeasuredValues
	/// Automatically handles unit conversion and family resolution
	/// </summary>
	/// <param name="other">The other MeasuredValue to subtract</param>
	/// <param name="unitSystem">Unit system to use for result creation</param>
	/// <returns>A new MeasuredValue with the result</returns>
	/// <exception cref="InvalidOperationException">Thrown when units are incompatible</exception>
	public MeasuredValue SubtractCompatible(MeasuredValue other, UnitSystem unitSystem)
	{
		if (!IsCompatibleWith(other))
		{
			throw new InvalidOperationException(
				$"Cannot subtract incompatible unit families: {this.UnitFamily} and {other.UnitFamily}");
		}

		// Convert both to their base values for math
		var thisBaseValue = this.V;
		var otherBaseValue = other.V;
		
		// For compatible families, prefer the parser-accessible family as the result
		// This ensures Length - Distance = Length (parser-accessible)
		var resultFamily = this.UnitGroup.IsParserAccessible ? this.UnitFamily : other.UnitFamily;
		
		// Create result using unit system to ensure proper type and initialization
		var result = unitSystem.CreateMeasuredValue(resultFamily, thisBaseValue - otherBaseValue, this.I);
		
		return result;
	}

	/// <summary>
	/// Gets the unit family name for this measured value
	/// </summary>
	/// <returns>The unit family (Angle, Length, Mass, etc.)</returns>
	public string GetUnitFamily()
	{
		return this.GetType().Name;
	}


	public override string ToString()
	{
		return AsString(Units());
	}

	public string Format(string format)
	{
		var value = As(Units());
		return $"{value.ToString(format, CultureInfo.CurrentCulture)} {Units()}";
	}

	public string AsString(string units)
	{
		return $"{As(units)} {units}";
	}

	public string Debug()
	{
		return $"{Value()}({Internal()}) {Units()}";
	}

	// ============================================================================
	// PHASE 4A: ADVANCED UNIT OPERATIONS
	// ============================================================================
	// Note: Operator overloads moved to individual unit classes (Length.cs, Force.cs, etc.)
	// This provides better encapsulation and IntelliSense discoverability.

	/// <summary>
	/// Unary negation, on the base because it is family-preserving for every family:
	/// -x never changes the dimensional signature, only the sign. The result is created
	/// through the type registry so a negated Force stays a Force and downstream
	/// cross-family operators (F ÷ Mass → Acceleration, …) keep working.
	/// Bug 047: `F2|N: -F1` had no operator to find, errored silently, and poisoned
	/// MotionLab's whole integration chain with NaN.
	/// </summary>
	public static MeasuredValue operator -(MeasuredValue operand)
	{
		var unitSystem = UnitSystem.Shared(operand.UnitGroup.SystemType);
		var negated = unitSystem.CreateTypedMeasuredValue(operand.UnitFamily, -operand.V, operand.I);
		negated.SetDisplayUnits(operand.U);
		return negated;
	}

}



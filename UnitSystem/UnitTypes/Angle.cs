using FoundryRulesAndUnits.Extensions;
using System;
using System.Collections.Generic;

namespace FoundryRulesAndUnits.Units
{
	[System.Serializable]
	[UnitType(UnitFamilyName.Angle, Description = "Angular measurement")]
	public class Angle : MeasuredValue
	{
		// UnitFamily comes from UnitTypeAttribute - no need for redundant property override
		// NO backward compatibility constructors - use UnitSystem.CreateUnit<Angle() instead

		/// <summary>
		/// Constructor with UnitGroup injection - use UnitSystem to create instances
		/// </summary>
		public Angle(UnitGroup unitGroup) : base(unitGroup)
		{
			if (unitGroup.Family != UnitFamilyName.Angle)
				throw new ArgumentException($"UnitGroup must be for Angle family, got {unitGroup.Family}");
		}

		public Angle Assign(double value, string? units)
		{
			Init(value, units); // Base class handles everything!
			return this;
		}

		public Angle Assign(Angle source)
		{
			Init(source.Value(), source.U); // Base class handles everything!
			return this;
		}

		public Angle Copy()
		{
			var copy = new Angle(_unitGroup);
			copy.Init(Value(), Internal());
			return copy;
		}

		// Static factory methods removed - use UnitSystem.CreateUnit<Angle() instead
		// Example: factory.CreateAngle(90, "deg") or factory.CreateAngle(Math.PI/2, "rad")

		// As() method inherited from MeasuredValue - no override needed!

		public Angle Degrees(double value)
		{
			Init(value, "deg"); // Base class handles validation and conversion!
			return this;
		}

		public static bool operator <(Angle left, Angle right) => left.Value() < right.Value();
		public static bool operator >(Angle left, Angle right) => left.Value() > right.Value();
		public static bool operator ==(Angle left, Angle right) => Math.Abs(left.Value() - right.Value()) < 1e-10;
		public static bool operator !=(Angle left, Angle right) => !(left == right);
		
		// Override Equals and GetHashCode to be consistent with == operator
		public override bool Equals(object? obj) => obj is Angle other && this == other;
		public override int GetHashCode() => Value().GetHashCode();

		// What is worked out from an angle keeps the unit it was written in. Without that, half of `104 deg` was an angle in radians, and
		// `270 - Bond / 2` read the 270 as radians instead of refusing it (Decisions/0094 in the Lab, 2026-12-28).
		private Angle Keep(double radians, string units)
		{
			var result = new Angle(_unitGroup);
			result.Init(radians, Internal());
			result.U = units;
			return result;
		}

		// Two angles written in different units have no unit in common to keep, so they give radians.
		private string UnitsWith(Angle other) => Units() == other.Units() ? Units() : Internal();

		public static Angle operator +(Angle left, Angle right) => left.Keep(left.Value() + right.Value(), left.UnitsWith(right));
		public static Angle operator -(Angle left, Angle right) => left.Keep(left.Value() - right.Value(), left.UnitsWith(right));

		// A bare number meeting an angle is radians, because pi and tau are bare: atan2(y, x) + pi. An angle shown in any
		// other unit refuses, because `30 deg + 1` could mean a degree or a radian and the writer must say (spec §3.6).
		// Nought is nought in both, as it is in a comparison.
		private Angle PlusRadians(double radians)
		{
			if (Units() != "rad" && radians != 0)
				throw new InvalidOperationException($"a bare number cannot meet an angle in {Units()}: say which, as 1 {Units()} or 1 rad");
			return Keep(Value() + radians, Units());
		}

		public static Angle operator +(Angle left, double right) => left.PlusRadians(right);
		public static Angle operator +(double left, Angle right) => right.PlusRadians(left);
		public static Angle operator -(Angle left, double right) => left.PlusRadians(-right);
		public static Angle operator -(double left, Angle right) => (-1.0 * right).PlusRadians(left);

		// Scalar multiplication operators - both directions needed
		public static Angle operator *(double left, Angle right) => right.Keep(left * right.Value(), right.Units());
		public static Angle operator *(Angle left, double right) => left.Keep(left.Value() * right, left.Units());

	}



}

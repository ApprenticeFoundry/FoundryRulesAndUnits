using System;
using System.Collections.Generic;

namespace FoundryRulesAndUnits.Units
{
	[System.Serializable]
	[UnitType(UnitFamilyName.Quantity, Description = "Quantity measurement")]
	public class Quantity : MeasuredValue
	{
		// UnitFamily comes from UnitTypeAttribute - no need for redundant property override
		#region Constructors and Factory Methods

		// UnitGroup injection constructor (preferred for new code)
		public Quantity(UnitGroup unitGroup) : base(unitGroup)
		{
			if (unitGroup.Family != UnitFamilyName.Quantity)
				throw new ArgumentException($"Expected UnitGroup for Quantity, got {unitGroup.Family}");
		}


		#endregion



		// Arithmetic operators with integers
		public static Quantity operator +(Quantity left, int right)
		{
			var result = new Quantity(left.UnitGroup);
			result.Init(left.Value() + right, left.Internal());
			return result;
		}

		public static Quantity operator -(Quantity left, int right)
		{
			var result = new Quantity(left.UnitGroup);
			result.Init(left.Value() - right, left.Internal());
			return result;
		}

		// Arithmetic operators with other quantities
		public static Quantity operator +(Quantity left, Quantity right)
		{
			var result = new Quantity(left.UnitGroup);
			result.Init(left.Value() + right.Value(), left.Internal());
			return result;
		}

		public static Quantity operator -(Quantity left, Quantity right)
		{
			var result = new Quantity(left.UnitGroup);
			result.Init(left.Value() - right.Value(), left.Internal());
			return result;
		}

		public static Quantity operator *(Quantity quantity, double scalar)
		{
			var result = new Quantity(quantity.UnitGroup);
			result.Init(quantity.Value() * scalar, quantity.Internal());
			return result;
		}

		public static Quantity operator *(double scalar, Quantity quantity)
		{
			var result = new Quantity(quantity.UnitGroup);
			result.Init(scalar * quantity.Value(), quantity.Internal());
			return result;
		}

		public static Quantity operator /(Quantity quantity, double scalar)
		{
			var result = new Quantity(quantity.UnitGroup);
			result.Init(quantity.Value() / scalar, quantity.Internal());
			return result;
		}

		public static double operator /(Quantity left, Quantity right) => left.Value() / right.Value();

		// `ea` is a SOFT axis, like angle (Steve, 2026-11-20; lab Designs/PROPOSAL-ea-soft-axis.md): a count meets a bare number as angle
		// does (Angle ± double), so `Bolts - 2` is a count, and `Risers == 16`, `Riders <= Rating` compare. Without these the dynamic binder
		// refused "Operator '-' cannot be applied to operands of type 'Quantity' and 'double'".
		public static Quantity operator +(Quantity left, double right) { var r = new Quantity(left.UnitGroup); r.Init(left.Value() + right, left.Internal()); return r; }
		public static Quantity operator +(double left, Quantity right) => right + left;
		public static Quantity operator -(Quantity left, double right) { var r = new Quantity(left.UnitGroup); r.Init(left.Value() - right, left.Internal()); return r; }
		public static Quantity operator -(double left, Quantity right) { var r = new Quantity(right.UnitGroup); r.Init(left - right.Value(), right.Internal()); return r; }

		private const double Tolerance = 1e-9;
		public static bool operator ==(Quantity? left, Quantity? right) =>
			left is null || right is null ? ReferenceEquals(left, right) : Math.Abs(left.Value() - right.Value()) < Tolerance;
		public static bool operator !=(Quantity? left, Quantity? right) => !(left == right);
		public static bool operator ==(Quantity? left, double right) => left is not null && Math.Abs(left.Value() - right) < Tolerance;
		public static bool operator !=(Quantity? left, double right) => !(left == right);
		public static bool operator ==(double left, Quantity? right) => right == left;
		public static bool operator !=(double left, Quantity? right) => !(right == left);
		public static bool operator <(Quantity left, Quantity right) => left.Value() < right.Value();
		public static bool operator >(Quantity left, Quantity right) => left.Value() > right.Value();
		public static bool operator <=(Quantity left, Quantity right) => left.Value() <= right.Value() + Tolerance;
		public static bool operator >=(Quantity left, Quantity right) => left.Value() >= right.Value() - Tolerance;
		public static bool operator <(Quantity left, double right) => left.Value() < right;
		public static bool operator >(Quantity left, double right) => left.Value() > right;
		public static bool operator <=(Quantity left, double right) => left.Value() <= right + Tolerance;
		public static bool operator >=(Quantity left, double right) => left.Value() >= right - Tolerance;
		public static bool operator <(double left, Quantity right) => left < right.Value();
		public static bool operator >(double left, Quantity right) => left > right.Value();
		public static bool operator <=(double left, Quantity right) => left <= right.Value() + Tolerance;
		public static bool operator >=(double left, Quantity right) => left >= right.Value() - Tolerance;

		public override bool Equals(object? obj) => obj is Quantity q ? this == q : obj is double d && this == d;
		public override int GetHashCode() => Value().GetHashCode();

		// Special operator for creating flow rates - will need proper QuantityFlow UnitGroup
		public static QuantityFlow operator /(Quantity left, Time right)
		{
			// This needs a proper QuantityFlow UnitGroup - placeholder for now
			var flowGroup = left.UnitGroup; // Will need to fix this properly
			var result = new QuantityFlow(flowGroup);
			result.Init(left.Value() / right.Value(), "ea/s");
			return result;
		}
	}


}

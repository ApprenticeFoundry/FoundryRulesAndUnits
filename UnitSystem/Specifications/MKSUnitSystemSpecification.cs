using System;
using System.Collections.Generic;
using FoundryRulesAndUnits.Units;
using FoundryRulesAndUnits.Units.Specifications;

namespace FoundryRulesAndUnits.Units;

    /// <summary>
    /// MKS (Meter-Kilogram-Second) Unit System Specification
    /// Base units: meters, kilograms, seconds, Celsius, radians, newtons
    /// Uses base unit hub architecture - all conversions go through the base unit
    /// </summary>
public class MKSUnitSystemSpecification : UnitSystemSpecificationBase
{
    public override string SystemName => "MKS";

    public override string SystemDescription => "MKS (Meter-Kilogram-Second) Unit System with base units: meters, kilograms, seconds, Celsius, radians, newtons";

    public override UnitSystemType SystemType => UnitSystemType.MKS;

    protected override IReadOnlyList<UnitDefinition> OwnDefinitions { get; } = new List<UnitDefinition>
    {
        // Length units (meters as base) - All-scale measurements
        UnitDefinition.BaseUnit("m", "meters", UnitFamilyName.Length),
        UnitDefinition.LinearUnit("km", "kilometers", UnitFamilyName.Length, 1000.0),        // 1 km = 1000 m
        UnitDefinition.LinearUnit("dm", "decimeters", UnitFamilyName.Length, 0.1),           // 1 dm = 0.1 m  
        UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Length, 0.01),         // 1 cm = 0.01 m
        UnitDefinition.LinearUnit("mm", "millimeters", UnitFamilyName.Length, 0.001),        // 1 mm = 0.001 m
        UnitDefinition.LinearUnit("um", "micrometers", UnitFamilyName.Length, 0.000001, "μm"),     // ASCII: um, Unicode: μm
        UnitDefinition.LinearUnit("nm", "nanometers", UnitFamilyName.Length, 0.000000001),   // 1 nm = 1e-9 m
        UnitDefinition.LinearUnit("pm", "picometers", UnitFamilyName.Length, 0.000000000001), // 1 pm = 1e-12 m — added 2026-10-02 (chemistry: bond lengths); SI already had it, MKS had drifted
        UnitDefinition.LinearUnit("angstrom", "angstroms", UnitFamilyName.Length, 0.0000000001, "Å"),    // ASCII: angstrom, Unicode: Å
        UnitDefinition.LinearUnit("in", "inches", UnitFamilyName.Length, 0.0254),            // 1 in = 0.0254 m
        UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Length, 0.3048),              // 1 ft = 0.3048 m
        UnitDefinition.LinearUnit("RU", "rack-units", UnitFamilyName.Length, 0.04445),         // 1 RU = 0.04445 m (1.75 in)
        UnitDefinition.LinearUnit("U", "rack-units", UnitFamilyName.Length, 0.04445),          // 1 U = 0.04445 m (data-center rack unit; alias of RU)
        UnitDefinition.LinearUnit("yd", "yards", UnitFamilyName.Length, 0.9144),             // 1 yd = 0.9144 m
        UnitDefinition.LinearUnit("px", "pixels", UnitFamilyName.Length, 1.0 / 96.0 * 0.0254), // 96 DPI

        // Mass units (kilograms as base) - All-scale measurements
        UnitDefinition.BaseUnit("kg", "kilograms", UnitFamilyName.Mass),
        UnitDefinition.LinearUnit("t", "metric tons", UnitFamilyName.Mass, 1000.0),          // 1 t = 1000 kg
        UnitDefinition.LinearUnit("tonne", "tonnes", UnitFamilyName.Mass, 1000.0),           // word alias for t (1000 kg)
        UnitDefinition.LinearUnit("ton", "tons", UnitFamilyName.Mass, 1000.0),               // metric ton in MKS = 1000 kg (NB: imperial IPS/FPS "ton" = 2000 lb ≈ 907 kg)
        UnitDefinition.LinearUnit("g", "grams", UnitFamilyName.Mass, 0.001),                  // 1 g = 0.001 kg
        UnitDefinition.LinearUnit("mg", "milligrams", UnitFamilyName.Mass, 0.000001),        // 1 mg = 0.000001 kg
        // Unified atomic mass unit (1/12 the mass of a carbon-12 atom), CODATA 2022: 1.66053906892(52)e-27 kg
        // (https://physics.nist.gov/cgi-bin/cuu/Value?ukg) — added 2026-10-02 (chemistry: an atom's or molecule's own mass;
        // water is 18.015 u). CGS already had `u`, MKS and SI had drifted. `Da` is the dalton, same quantity.
        UnitDefinition.LinearUnit("u", "atomic mass units", UnitFamilyName.Mass, 1.66053906892e-27),
        UnitDefinition.LinearUnit("Da", "daltons", UnitFamilyName.Mass, 1.66053906892e-27),
        UnitDefinition.LinearUnit("lb", "pounds", UnitFamilyName.Mass, 0.453592),            // 1 lb = 0.453592 kg
        UnitDefinition.LinearUnit("oz", "ounces", UnitFamilyName.Mass, 0.0283495),           // 1 oz = 0.0283495 kg

        // Force units (newtons as base) - All-scale measurements
        UnitDefinition.BaseUnit("N", "newtons", UnitFamilyName.Force),
        UnitDefinition.LinearUnit("kN", "kilonewtons", UnitFamilyName.Force, 1000.0),        // 1 kN = 1000 N
        UnitDefinition.LinearUnit("MN", "meganewtons", UnitFamilyName.Force, 1000000.0),     // 1 MN = 1,000,000 N
        UnitDefinition.LinearUnit("mN", "millinewtons", UnitFamilyName.Force, 0.001),        // 1 mN = 0.001 N
        UnitDefinition.LinearUnit("uN", "micronewtons", UnitFamilyName.Force, 0.000001, "μN"),     // ASCII: uN, Unicode: μN
        UnitDefinition.LinearUnit("dyne", "dynes", UnitFamilyName.Force, 0.00001),           // 1 dyne = 0.00001 N
        UnitDefinition.LinearUnit("lbf", "pounds-force", UnitFamilyName.Force, 4.44822),     // 1 lbf = 4.44822 N
        UnitDefinition.LinearUnit("lbs", "pounds-force", UnitFamilyName.Force, 4.44822),     // 1 lbs = 1 lbf
        UnitDefinition.LinearUnit("ozf", "ounces-force", UnitFamilyName.Force, 0.278014),    // 1 ozf = 0.278014 N
        UnitDefinition.LinearUnit("kgf", "kilograms-force", UnitFamilyName.Force, 9.80665),  // 1 kgf = 9.80665 N

        // Temperature units (Kelvin as base for absolute temperature scale) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("K", "Kelvin", UnitFamilyName.Temperature),
        UnitDefinition.DerivedUnit("C", "Celsius", UnitFamilyName.Temperature,
            c => c + 273.15,          // C to K: add 273.15
            k => k - 273.15),         // K to C: subtract 273.15
        UnitDefinition.DerivedUnit("F", "Fahrenheit", UnitFamilyName.Temperature,
            f => (f - 32.0) * 5.0 / 9.0 + 273.15,    // F to K: (F-32)*5/9 + 273.15
            k => (k - 273.15) * 9.0 / 5.0 + 32.0),   // K to F: (K-273.15)*9/5 + 32
        // Explicit aliases. "C"/"F" are also registered by ElectricCharge/Capacitance;
        // UnitSymbolOwnership assigns both symbols to Temperature, so a bare `|C`/`|F`
        // is Celsius/Fahrenheit. degC/degF stay for authors who want to say so outright.
        UnitDefinition.DerivedUnit("degC", "Celsius (unambiguous)", UnitFamilyName.Temperature,
            c => c + 273.15,
            k => k - 273.15),
        UnitDefinition.DerivedUnit("degF", "Fahrenheit (unambiguous)", UnitFamilyName.Temperature,
            f => (f - 32.0) * 5.0 / 9.0 + 273.15,
            k => (k - 273.15) * 9.0 / 5.0 + 32.0),

        // Angle units (radians as base) - All-scale measurements
        UnitDefinition.BaseUnit("rad", "radians", UnitFamilyName.Angle),
        UnitDefinition.LinearUnit("deg", "degrees", UnitFamilyName.Angle, Math.PI / 180.0, "°"),  // ASCII: deg, Unicode: °
        UnitDefinition.LinearUnit("mrad", "milliradians", UnitFamilyName.Angle, 0.001),     // 1 mrad = 0.001 rad
        UnitDefinition.LinearUnit("grad", "gradians", UnitFamilyName.Angle, Math.PI / 200.0), // 1 grad = π/200 rad
        UnitDefinition.LinearUnit("turn", "turns", UnitFamilyName.Angle, 2.0 * Math.PI),    // 1 turn = 2π rad

        // Time units (seconds as base) - All-scale measurements
        UnitDefinition.BaseUnit("s", "seconds", UnitFamilyName.Time),
        UnitDefinition.LinearUnit("ms", "milliseconds", UnitFamilyName.Time, 0.001),          // 1 ms = 0.001 s
        UnitDefinition.LinearUnit("us", "microseconds", UnitFamilyName.Time, 0.000001, "μs"),       // ASCII: us, Unicode: μs
        UnitDefinition.LinearUnit("min", "minutes", UnitFamilyName.Time, 60.0),              // 1 min = 60 s
        UnitDefinition.LinearUnit("hr", "hours", UnitFamilyName.Time, 3600.0),                // 1 hr = 3600 s
        UnitDefinition.LinearUnit("day", "days", UnitFamilyName.Time, 86400.0),              // 1 day = 86400 s

        // Area units (square meters as base) - All-scale measurements
        UnitDefinition.BaseUnit("m2", "square meters", UnitFamilyName.Area, "m²"),
        UnitDefinition.LinearUnit("cm2", "square centimeters", UnitFamilyName.Area, 0.0001, "cm²"),
        UnitDefinition.LinearUnit("mm2", "square millimeters", UnitFamilyName.Area, 0.000001, "mm²"),
        UnitDefinition.LinearUnit("km2", "square kilometers", UnitFamilyName.Area, 1000000.0, "km²"),
        UnitDefinition.LinearUnit("ft2", "square feet", UnitFamilyName.Area, 0.092903, "ft²"),
        UnitDefinition.LinearUnit("in2", "square inches", UnitFamilyName.Area, 0.00064516, "in²"),
        UnitDefinition.LinearUnit("yd2", "square yards", UnitFamilyName.Area, 0.836127, "yd²"),
        UnitDefinition.LinearUnit("acre", "acres", UnitFamilyName.Area, 4046.8564224),        // 1 acre = 4046.8564224 m² exactly (43,560 ft²; was 4046.86, which disagreed with FPS and with acre/MW — corrected 2026-10-21)
        UnitDefinition.LinearUnit("ha", "hectares", UnitFamilyName.Area, 10000.0),            // 1 ha = 10,000 m²
        UnitDefinition.LinearUnit("sqft", "square feet", UnitFamilyName.Area, 0.092903),      // 1 sqft = 1 ft²

        // Volume units (cubic meters as base) - All-scale measurements
        UnitDefinition.BaseUnit("m3", "cubic meters", UnitFamilyName.Volume, "m³"),
        UnitDefinition.LinearUnit("cm3", "cubic centimeters", UnitFamilyName.Volume, 0.000001, "cm³"),
        UnitDefinition.LinearUnit("mm3", "cubic millimeters", UnitFamilyName.Volume, 0.000000001, "mm³"),
        UnitDefinition.LinearUnit("km3", "cubic kilometers", UnitFamilyName.Volume, 1000000000.0, "km³"),
        UnitDefinition.LinearUnit("L", "liters", UnitFamilyName.Volume, 0.001),                 // 1 L = 0.001 m³
        UnitDefinition.LinearUnit("mL", "milliliters", UnitFamilyName.Volume, 0.000001),        // 1 mL = 1e-6 m³
        UnitDefinition.LinearUnit("cc", "cubic centimeters", UnitFamilyName.Volume, 0.000001, "cm³"),  // cc = cm³
        UnitDefinition.LinearUnit("ft3", "cubic feet", UnitFamilyName.Volume, 0.0283168, "ft³"),
        UnitDefinition.LinearUnit("in3", "cubic inches", UnitFamilyName.Volume, 0.000016387, "in³"),
        UnitDefinition.LinearUnit("gal", "gallons", UnitFamilyName.Volume, 0.00378541),         // 1 gal (US) = 0.00378541 m³
        UnitDefinition.LinearUnit("qt", "quarts", UnitFamilyName.Volume, 0.000946353),          // 1 qt = 0.000946353 m³
        UnitDefinition.LinearUnit("pt", "pints", UnitFamilyName.Volume, 0.000473176),           // 1 pt = 0.000473176 m³
        UnitDefinition.LinearUnit("cup", "cups", UnitFamilyName.Volume, 0.000236588),           // 1 cup = 0.000236588 m³
        UnitDefinition.LinearUnit("tbsp", "tablespoons", UnitFamilyName.Volume, 0.0000147868),   // 1 tbsp = 1.47868e-5 m³
        UnitDefinition.LinearUnit("tsp", "teaspoons", UnitFamilyName.Volume, 0.00000492892),     // 1 tsp = 4.92892e-6 m³
        UnitDefinition.LinearUnit("fl oz", "fluid ounces", UnitFamilyName.Volume, 0.0000295735), // 1 fl oz = 2.95735e-5 m³

        // Speed units (meters per second as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("m/s", "meters per second", UnitFamilyName.Speed),
        UnitDefinition.LinearUnit("km/h", "kilometers per hour", UnitFamilyName.Speed, 1000.0 / 3600.0), // 1 km/h = 1000/3600 m/s
        UnitDefinition.LinearUnit("kph", "kilometers per hour", UnitFamilyName.Speed, 1000.0 / 3600.0), // 1 kph = 1000/3600 m/s (ASCII alternative)
        UnitDefinition.LinearUnit("mph", "miles per hour", UnitFamilyName.Speed, 0.44704),              // 1 mph = 0.44704 m/s
        UnitDefinition.LinearUnit("ft/s", "feet per second", UnitFamilyName.Speed, 0.3048),           // 1 ft/s = 0.3048 m/s
        UnitDefinition.LinearUnit("knot", "knots", UnitFamilyName.Speed, 0.514444),                    // 1 knot = 0.514444 m/s

        // Acceleration units (meters per second squared as base) - ASCII canonical with Unicode display
        UnitDefinition.BaseUnit("m/s2", "meters per second squared", UnitFamilyName.Acceleration, "m/s²"),
        UnitDefinition.LinearUnit("cm/s2", "centimeters per second squared", UnitFamilyName.Acceleration, 0.01, "cm/s²"),   // 1 cm/s² = 0.01 m/s²
        UnitDefinition.LinearUnit("mm/s2", "millimeters per second squared", UnitFamilyName.Acceleration, 0.001, "mm/s²"), // 1 mm/s² = 0.001 m/s²
        UnitDefinition.LinearUnit("ft/s2", "feet per second squared", UnitFamilyName.Acceleration, 0.3048, "ft/s²"),       // 1 ft/s² = 0.3048 m/s²
        UnitDefinition.LinearUnit("in/s2", "inches per second squared", UnitFamilyName.Acceleration, 0.0254, "in/s²"),     // 1 in/s² = 0.0254 m/s²
        UnitDefinition.LinearUnit("gee", "standard gravity", UnitFamilyName.Acceleration, 9.80665),                        // 1 gee = 9.80665 m/s² ("g" collides with grams)

        // Distance units (kilometers as base) - Large-scale measurements with dual family support
        UnitDefinition.BaseUnit("km", "kilometers", UnitFamilyName.Distance),
        // Dual family support: Accept all Length units but convert to km base
        UnitDefinition.LinearUnit("m", "meters", UnitFamilyName.Distance, 0.001),               // 1 m = 0.001 km
        UnitDefinition.LinearUnit("dm", "decimeters", UnitFamilyName.Distance, 0.0001),         // 1 dm = 0.0001 km
        UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Distance, 0.00001),       // 1 cm = 0.00001 km
        UnitDefinition.LinearUnit("mm", "millimeters", UnitFamilyName.Distance, 0.000001),      // 1 mm = 0.000001 km
        UnitDefinition.LinearUnit("μm", "micrometers", UnitFamilyName.Distance, 0.000000001),   // 1 μm = 1e-9 km
        UnitDefinition.LinearUnit("um", "micrometers", UnitFamilyName.Distance, 0.000000001),   // 1 um = 1e-9 km (ASCII alternative)
        UnitDefinition.LinearUnit("nm", "nanometers", UnitFamilyName.Distance, 0.000000000001), // 1 nm = 1e-12 km
        UnitDefinition.LinearUnit("Å", "angstroms", UnitFamilyName.Distance, 0.0000000000001),  // 1 Å = 1e-13 km
        UnitDefinition.LinearUnit("in", "inches", UnitFamilyName.Distance, 0.0000254),          // 1 in = 0.0000254 km
        UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Distance, 0.0003048),            // 1 ft = 0.0003048 km
        UnitDefinition.LinearUnit("yd", "yards", UnitFamilyName.Distance, 0.0009144),           // 1 yd = 0.0009144 km
        UnitDefinition.LinearUnit("px", "pixels", UnitFamilyName.Distance, 1.0 / 96.0 * 0.0254 / 1000.0), // pixels to km
        // Traditional distance units
        UnitDefinition.LinearUnit("mi", "miles", UnitFamilyName.Distance, 1.609344),             // 1 mi = 1.609344 km
        UnitDefinition.LinearUnit("nmi", "nautical miles", UnitFamilyName.Distance, 1.852),      // 1 nmi = 1.852 km
        UnitDefinition.LinearUnit("ly", "light years", UnitFamilyName.Distance, 9.461e12),       // 1 ly = 9.461e12 km
        UnitDefinition.LinearUnit("au", "astronomical units", UnitFamilyName.Distance, 149597870.7), // 1 au = 149,597,870.7 km
        UnitDefinition.LinearUnit("pc", "parsecs", UnitFamilyName.Distance, 3.086e13),           // 1 pc = 3.086e13 km

        // Duration units (seconds as base) - Dual family support with Time
        UnitDefinition.BaseUnit("s", "seconds", UnitFamilyName.Duration),
        // Dual family support: Accept all Time units plus extended duration units
        UnitDefinition.LinearUnit("ms", "milliseconds", UnitFamilyName.Duration, 0.001),        // 1 ms = 0.001 s
        UnitDefinition.LinearUnit("μs", "microseconds", UnitFamilyName.Duration, 0.000001),     // 1 μs = 1e-6 s
        UnitDefinition.LinearUnit("us", "microseconds", UnitFamilyName.Duration, 0.000001),     // 1 us = 1e-6 s (ASCII alternative)
        UnitDefinition.LinearUnit("min", "minutes", UnitFamilyName.Duration, 60.0),            // 1 min = 60 s
        UnitDefinition.LinearUnit("hr", "hours", UnitFamilyName.Duration, 3600.0),             // 1 hr = 3600 s
        UnitDefinition.LinearUnit("day", "days", UnitFamilyName.Duration, 86400.0),            // 1 day = 86400 s
        UnitDefinition.LinearUnit("week", "weeks", UnitFamilyName.Duration, 604800.0),         // 1 week = 604800 s
        UnitDefinition.LinearUnit("month", "months", UnitFamilyName.Duration, 2629746.0),      // 1 month ≈ 30.44 days
        UnitDefinition.LinearUnit("year", "years", UnitFamilyName.Duration, 31556952.0),       // 1 year = 365.2425 days

        // Bearing units (degrees as base) - Dual family support with Angle
        UnitDefinition.BaseUnit("deg", "degrees", UnitFamilyName.Bearing),
        // Dual family support: Accept all Angle units but convert to deg base
        UnitDefinition.LinearUnit("rad", "radians", UnitFamilyName.Bearing, 180.0 / Math.PI),  // 1 rad = 180/π deg
        UnitDefinition.LinearUnit("mrad", "milliradians", UnitFamilyName.Bearing, 180.0 / Math.PI * 0.001), // 1 mrad to deg
        UnitDefinition.LinearUnit("grad", "gradians", UnitFamilyName.Bearing, 0.9),            // 1 grad = 0.9 deg
        UnitDefinition.LinearUnit("turn", "turns", UnitFamilyName.Bearing, 360.0),             // 1 turn = 360 deg
        UnitDefinition.LinearUnit("°", "degrees", UnitFamilyName.Bearing, 1.0),                // 1° = 1 deg
        UnitDefinition.LinearUnit("mil", "mils", UnitFamilyName.Bearing, 0.05625),             // 1 mil = 0.05625 deg

        // Quantity units (each as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("ea", "each", UnitFamilyName.Quantity),
        UnitDefinition.LinearUnit("dz", "dozen", UnitFamilyName.Quantity, 12.0),               // 1 dz = 12 ea
        UnitDefinition.LinearUnit("gr", "gross", UnitFamilyName.Quantity, 144.0),              // 1 gr = 144 ea
        UnitDefinition.LinearUnit("pair", "pairs", UnitFamilyName.Quantity, 2.0),              // 1 pair = 2 ea
        UnitDefinition.LinearUnit("score", "scores", UnitFamilyName.Quantity, 20.0),           // 1 score = 20 ea

        // QuantityFlow units (each per second as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("ea/s", "each per second", UnitFamilyName.QuantityFlow),
        UnitDefinition.LinearUnit("ea/min", "each per minute", UnitFamilyName.QuantityFlow, 1.0 / 60.0),     // 1 ea/min = 1/60 ea/s
        UnitDefinition.LinearUnit("ea/hr", "each per hour", UnitFamilyName.QuantityFlow, 1.0 / 3600.0),      // 1 ea/hr = 1/3600 ea/s
        UnitDefinition.LinearUnit("ea/day", "each per day", UnitFamilyName.QuantityFlow, 1.0 / 86400.0),     // 1 ea/day = 1/86400 ea/s

        // Stiffness units (newtons per meter as base) — spring constants, Force ÷ Length (bug 30/31)
        UnitDefinition.BaseUnit("N/m", "newtons per meter", UnitFamilyName.Stiffness),
        UnitDefinition.LinearUnit("kN/m", "kilonewtons per meter", UnitFamilyName.Stiffness, 1000.0),  // 1 kN/m = 1000 N/m
        UnitDefinition.LinearUnit("N/mm", "newtons per millimeter", UnitFamilyName.Stiffness, 1000.0), // 1 N/mm = 1000 N/m
        UnitDefinition.LinearUnit("lbf/ft", "pounds-force per foot", UnitFamilyName.Stiffness, 4.44822 / 0.3048), // 1 lbf/ft = 14.5939 N/m
        UnitDefinition.LinearUnit("plf", "pounds per linear foot", UnitFamilyName.Stiffness, 4.44822 / 0.3048), // the same, as American building codes write it

        // Apparent power (volt-amperes as base) — nominal-only: kVA is not kW (see UnitFamilyName.ApparentPower).
        UnitDefinition.BaseUnit("VA", "volt-amperes", UnitFamilyName.ApparentPower),
        UnitDefinition.LinearUnit("kVA", "kilovolt-amperes", UnitFamilyName.ApparentPower, 1000.0),        // 1 kVA = 1000 VA
        UnitDefinition.LinearUnit("MVA", "megavolt-amperes", UnitFamilyName.ApparentPower, 1000000.0),     // 1 MVA = 1,000,000 VA

        // Irradiation (joules per square metre as base) — solar energy per area over a period; nominal-only.
        UnitDefinition.BaseUnit("J/m2", "joules per square metre", UnitFamilyName.Irradiation),
        UnitDefinition.LinearUnit("Wh/m2", "watt-hours per square metre", UnitFamilyName.Irradiation, 3600.0),          // 1 Wh/m2 = 3600 J/m2
        UnitDefinition.LinearUnit("kWh/m2", "kilowatt-hours per square metre", UnitFamilyName.Irradiation, 3600000.0),  // 1 kWh/m2 = 3.6e6 J/m2
        UnitDefinition.LinearUnit("MJ/m2", "megajoules per square metre", UnitFamilyName.Irradiation, 1000000.0),       // 1 MJ/m2 = 1e6 J/m2

        // Irradiance (watts per square metre as base) — solar power per area; has a dimensional signature (see FamilySignatures).
        UnitDefinition.BaseUnit("W/m2", "watts per square metre", UnitFamilyName.Irradiance),
        UnitDefinition.LinearUnit("kW/m2", "kilowatts per square metre", UnitFamilyName.Irradiance, 1000.0),            // 1 kW/m2 = 1000 W/m2

        // Damping units (newton-seconds per meter as base) — damping coefficients, Force ÷ Speed (bug 30/31)
        UnitDefinition.BaseUnit("Ns/m", "newton-seconds per meter", UnitFamilyName.Damping),
        UnitDefinition.LinearUnit("kNs/m", "kilonewton-seconds per meter", UnitFamilyName.Damping, 1000.0), // 1 kNs/m = 1000 Ns/m

        // Pressure units (pascals as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("Pa", "pascals", UnitFamilyName.Pressure),
        UnitDefinition.LinearUnit("kPa", "kilopascals", UnitFamilyName.Pressure, 1000.0),     // 1 kPa = 1000 Pa
        UnitDefinition.LinearUnit("MPa", "megapascals", UnitFamilyName.Pressure, 1000000.0),  // 1 MPa = 1,000,000 Pa
        UnitDefinition.LinearUnit("bar", "bars", UnitFamilyName.Pressure, 100000.0),          // 1 bar = 100,000 Pa
        UnitDefinition.LinearUnit("atm", "atmospheres", UnitFamilyName.Pressure, 101325.0),   // 1 atm = 101,325 Pa
        UnitDefinition.LinearUnit("psi", "pounds per square inch", UnitFamilyName.Pressure, 6894.76), // 1 psi = 6894.76 Pa
        UnitDefinition.LinearUnit("psf", "pounds per square foot", UnitFamilyName.Pressure, 6894.76 / 144.0), // 1 psf = 47.8803 Pa
        UnitDefinition.LinearUnit("torr", "torr", UnitFamilyName.Pressure, 133.322),          // 1 torr = 133.322 Pa
        UnitDefinition.LinearUnit("mmHg", "millimeters of mercury", UnitFamilyName.Pressure, 133.322), // 1 mmHg = 133.322 Pa

        // Density units (kilograms per cubic meter as base) — added 2026-08-30 for
        // FoundryFrameworkLab's unit-honest HydraulicCylinderConfigurator (steel 7.85 g/cm³;
        // part volume × density → mass through the dimensional pedigree). Coherent with m³ and kg.
        UnitDefinition.BaseUnit("kg/m3", "kilograms per cubic meter", UnitFamilyName.Density, "kg/m³"),
        UnitDefinition.LinearUnit("g/cm3", "grams per cubic centimeter", UnitFamilyName.Density, 1000.0, "g/cm³"),  // 1 g/cm³ = 1000 kg/m³
        UnitDefinition.LinearUnit("g/mL", "grams per milliliter", UnitFamilyName.Density, 1000.0),                   // 1 g/mL = 1000 kg/m³
        UnitDefinition.LinearUnit("kg/L", "kilograms per liter", UnitFamilyName.Density, 1000.0),                    // 1 kg/L = 1000 kg/m³
        UnitDefinition.LinearUnit("lb/ft3", "pounds per cubic foot", UnitFamilyName.Density, 16.0185, "lb/ft³"),     // 1 lb/ft³ = 16.0185 kg/m³
        UnitDefinition.LinearUnit("lb/in3", "pounds per cubic inch", UnitFamilyName.Density, 27679.9, "lb/in³"),     // 1 lb/in³ = 27679.9 kg/m³

        // DataStorage units (bytes as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("B", "bytes", UnitFamilyName.DataStorage),
        UnitDefinition.LinearUnit("KB", "kilobytes", UnitFamilyName.DataStorage, 1024.0),     // 1 KB = 1024 B
        UnitDefinition.LinearUnit("MB", "megabytes", UnitFamilyName.DataStorage, 1048576.0),  // 1 MB = 1024² B
        UnitDefinition.LinearUnit("GB", "gigabytes", UnitFamilyName.DataStorage, 1073741824.0), // 1 GB = 1024³ B
        UnitDefinition.LinearUnit("TB", "terabytes", UnitFamilyName.DataStorage, 1099511627776.0), // 1 TB = 1024⁴ B
        UnitDefinition.LinearUnit("bit", "bits", UnitFamilyName.DataStorage, 0.125),           // 1 bit = 0.125 B

        // DataFlow units (bytes per second as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("B/s", "bytes per second", UnitFamilyName.DataFlow),
        UnitDefinition.LinearUnit("KB/s", "kilobytes per second", UnitFamilyName.DataFlow, 1024.0),    // 1 KB/s = 1024 B/s
        UnitDefinition.LinearUnit("MB/s", "megabytes per second", UnitFamilyName.DataFlow, 1048576.0), // 1 MB/s = 1024² B/s
        UnitDefinition.LinearUnit("GB/s", "gigabytes per second", UnitFamilyName.DataFlow, 1073741824.0), // 1 GB/s = 1024³ B/s
        UnitDefinition.LinearUnit("bit/s", "bits per second", UnitFamilyName.DataFlow, 0.125),         // 1 bit/s = 0.125 B/s
        UnitDefinition.LinearUnit("Mbps", "megabits per second", UnitFamilyName.DataFlow, 125000.0),   // 1 Mbps = 125,000 B/s
        UnitDefinition.LinearUnit("Gbps", "gigabits per second", UnitFamilyName.DataFlow, 125000000.0), // 1 Gbps = 125,000,000 B/s

        // WorkTime units (hours as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("hr", "hours", UnitFamilyName.WorkTime),
        UnitDefinition.LinearUnit("min", "minutes", UnitFamilyName.WorkTime, 1.0 / 60.0),       // 1 min = 1/60 hr
        UnitDefinition.LinearUnit("day", "work days", UnitFamilyName.WorkTime, 8.0),          // 1 work day = 8 hr
        UnitDefinition.LinearUnit("week", "work weeks", UnitFamilyName.WorkTime, 40.0),       // 1 work week = 40 hr
        UnitDefinition.LinearUnit("month", "work months", UnitFamilyName.WorkTime, 173.33),   // 1 work month ≈ 173.33 hr
        UnitDefinition.LinearUnit("year", "work years", UnitFamilyName.WorkTime, 2080.0),     // 1 work year = 2080 hr

        // Voltage units (volts as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("V", "volts", UnitFamilyName.Voltage),
        UnitDefinition.LinearUnit("mV", "millivolts", UnitFamilyName.Voltage, 0.001),         // 1 mV = 0.001 V
        UnitDefinition.LinearUnit("kV", "kilovolts", UnitFamilyName.Voltage, 1000.0),         // 1 kV = 1000 V
        UnitDefinition.LinearUnit("MV", "megavolts", UnitFamilyName.Voltage, 1000000.0),      // 1 MV = 1,000,000 V

        // Current units (amperes as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("A", "amperes", UnitFamilyName.Current),
        UnitDefinition.LinearUnit("mA", "milliamperes", UnitFamilyName.Current, 0.001),       // 1 mA = 0.001 A
        UnitDefinition.LinearUnit("uA", "microamperes", UnitFamilyName.Current, 0.000001, "μA"),    // ASCII: uA, Unicode: μA
        UnitDefinition.LinearUnit("kA", "kiloamperes", UnitFamilyName.Current, 1000.0),       // 1 kA = 1000 A

        // Electric charge — base "Coul" (not "C", which is Celsius here; Ah/mAh are what get used)
        UnitDefinition.BaseUnit("Coul", "coulombs", UnitFamilyName.ElectricCharge),
        UnitDefinition.LinearUnit("Ah", "amp-hours", UnitFamilyName.ElectricCharge, 3600.0),  // 1 Ah = 3600 C (battery capacity)
        UnitDefinition.LinearUnit("mAh", "milliamp-hours", UnitFamilyName.ElectricCharge, 3.6), // 1 mAh = 3.6 C

        // Currency units (USD as base) - System-independent, identical in all unit systems
        // Exchange rates as of January 2026 (approximate, should be updated periodically)
        UnitDefinition.BaseUnit("USD", "US Dollars", UnitFamilyName.Currency, "$"),
        UnitDefinition.LinearUnit("kUSD", "thousand US Dollars", UnitFamilyName.Currency, 1000.0),       // 1 kUSD = 1000 USD
        UnitDefinition.LinearUnit("MUSD", "million US Dollars", UnitFamilyName.Currency, 1000000.0),     // 1 MUSD = 1,000,000 USD
        // Installed cost: money per unit of power (added 2026-10-21; USD/W is the base).
        UnitDefinition.BaseUnit("USD/W", "US Dollars per watt", UnitFamilyName.CostPerPower),
        UnitDefinition.LinearUnit("USD/kW", "US Dollars per kilowatt", UnitFamilyName.CostPerPower, 0.001),      // 1 USD/kW = 0.001 USD/W
        UnitDefinition.LinearUnit("USD/MW", "US Dollars per megawatt", UnitFamilyName.CostPerPower, 0.000001),   // 1 USD/MW = 1e-6 USD/W
        // Land, row length and a count per unit of power (added 2026-10-21; the W form is the base of each family).
        UnitDefinition.BaseUnit("m2/W", "square meters per watt", UnitFamilyName.AreaPerPower),
        UnitDefinition.LinearUnit("m2/kW", "square meters per kilowatt", UnitFamilyName.AreaPerPower, 0.001),          // 1 m2/kW = 0.001 m2/W
        UnitDefinition.LinearUnit("m2/MW", "square meters per megawatt", UnitFamilyName.AreaPerPower, 0.000001),       // 1 m2/MW = 1e-6 m2/W
        UnitDefinition.LinearUnit("acre/MW", "acres per megawatt", UnitFamilyName.AreaPerPower, 4046.8564224e-6),      // 1 acre = 4046.8564224 m2
        UnitDefinition.LinearUnit("ha/MW", "hectares per megawatt", UnitFamilyName.AreaPerPower, 0.01),                // 1 ha = 10,000 m2
        UnitDefinition.BaseUnit("m/W", "meters per watt", UnitFamilyName.LengthPerPower),
        UnitDefinition.LinearUnit("m/kW", "meters per kilowatt", UnitFamilyName.LengthPerPower, 0.001),                // 1 m/kW = 0.001 m/W
        UnitDefinition.LinearUnit("m/MW", "meters per megawatt", UnitFamilyName.LengthPerPower, 0.000001),             // 1 m/MW = 1e-6 m/W
        UnitDefinition.LinearUnit("km/MW", "kilometers per megawatt", UnitFamilyName.LengthPerPower, 0.001),           // 1 km/MW = 1000 m / 1e6 W
        UnitDefinition.BaseUnit("ea/W", "each per watt", UnitFamilyName.QuantityPerPower),
        UnitDefinition.LinearUnit("ea/kW", "each per kilowatt", UnitFamilyName.QuantityPerPower, 0.001),               // 1 ea/kW = 0.001 ea/W
        UnitDefinition.LinearUnit("ea/MW", "each per megawatt", UnitFamilyName.QuantityPerPower, 0.000001),            // 1 ea/MW = 1e-6 ea/W
        UnitDefinition.LinearUnit("usd", "US Dollars (LLM alias)", UnitFamilyName.Currency, 1.0), // lowercase LLM alias
        // A rate is quoted as how many make one dollar (0.92 EUR, 145 JPY), so one of them is 1 over that in dollars.
        UnitDefinition.LinearUnit("eur", "Euros (LLM alias)",       UnitFamilyName.Currency, 1 / 0.92),
        UnitDefinition.LinearUnit("gbp", "British Pounds (LLM alias)", UnitFamilyName.Currency, 1 / 0.79),
        UnitDefinition.LinearUnit("EUR", "Euros", UnitFamilyName.Currency, 1 / 0.92, "€"),
        UnitDefinition.LinearUnit("GBP", "British Pounds", UnitFamilyName.Currency, 1 / 0.79, "£"),
        UnitDefinition.LinearUnit("JPY", "Japanese Yen", UnitFamilyName.Currency, 1 / 145.0, "¥"),
        UnitDefinition.LinearUnit("CNY", "Chinese Yuan", UnitFamilyName.Currency, 1 / 7.2, "¥"),
        UnitDefinition.LinearUnit("CAD", "Canadian Dollars", UnitFamilyName.Currency, 1 / 1.36, "C$"),
        UnitDefinition.LinearUnit("AUD", "Australian Dollars", UnitFamilyName.Currency, 1 / 1.55, "A$"),
        UnitDefinition.LinearUnit("CHF", "Swiss Francs", UnitFamilyName.Currency, 1 / 0.88, "₣"),
        UnitDefinition.LinearUnit("INR", "Indian Rupees", UnitFamilyName.Currency, 1 / 83.0, "₹"),
        UnitDefinition.LinearUnit("MXN", "Mexican Pesos", UnitFamilyName.Currency, 1 / 17.0, "$"),
        UnitDefinition.LinearUnit("BRL", "Brazilian Reais", UnitFamilyName.Currency, 1 / 5.0, "R$"),
        UnitDefinition.LinearUnit("KRW", "South Korean Won", UnitFamilyName.Currency, 1 / 1320.0, "₩"),
        UnitDefinition.LinearUnit("SGD", "Singapore Dollars", UnitFamilyName.Currency, 1 / 1.34, "S$"),
        UnitDefinition.LinearUnit("HKD", "Hong Kong Dollars", UnitFamilyName.Currency, 1 / 7.8, "HK$"),
        UnitDefinition.LinearUnit("cent", "cents", UnitFamilyName.Currency, 0.01, "¢"),          // 1 cent = 0.01 USD

        // Power units (watts as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("W", "watts", UnitFamilyName.Power),
        UnitDefinition.LinearUnit("mW", "milliwatts", UnitFamilyName.Power, 0.001),           // 1 mW = 0.001 W
        UnitDefinition.LinearUnit("kW", "kilowatts", UnitFamilyName.Power, 1000.0),           // 1 kW = 1000 W
        UnitDefinition.LinearUnit("MW", "megawatts", UnitFamilyName.Power, 1000000.0),        // 1 MW = 1,000,000 W
        UnitDefinition.LinearUnit("hp", "horsepower", UnitFamilyName.Power, 745.7),           // 1 hp = 745.7 W

        // Energy units (joules as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("J", "joules", UnitFamilyName.Energy),
        UnitDefinition.LinearUnit("kJ", "kilojoules", UnitFamilyName.Energy, 1000.0),         // 1 kJ = 1000 J
        UnitDefinition.LinearUnit("MJ", "megajoules", UnitFamilyName.Energy, 1000000.0),      // 1 MJ = 1,000,000 J
        UnitDefinition.LinearUnit("Wh",  "watt-hours",      UnitFamilyName.Energy, 3600.0),    // 1 Wh  = 3,600 J
        UnitDefinition.LinearUnit("kWh", "kilowatt-hours", UnitFamilyName.Energy, 3600000.0), // 1 kWh = 3,600,000 J
        UnitDefinition.LinearUnit("MWh", "megawatt-hours", UnitFamilyName.Energy, 3600000000.0), // 1 MWh = 3.6e9 J (utility-scale plant energy)
        UnitDefinition.LinearUnit("cal", "calories", UnitFamilyName.Energy, 4.184),           // 1 cal = 4.184 J
        UnitDefinition.LinearUnit("kcal", "kilocalories", UnitFamilyName.Energy, 4184.0),     // 1 kcal = 4184 J
        UnitDefinition.LinearUnit("BTU", "British thermal units", UnitFamilyName.Energy, 1055.06), // 1 BTU = 1055.06 J

        // Resistance units (ohms as base) - ASCII canonical with Unicode display
        UnitDefinition.BaseUnit("ohm", "ohms", UnitFamilyName.Resistance, "Ω"),              // ASCII: ohm, Unicode: Ω
        UnitDefinition.LinearUnit("mohm", "milliohms", UnitFamilyName.Resistance, 0.001, "mΩ"),       // ASCII: mohm, Unicode: mΩ
        UnitDefinition.LinearUnit("kohm", "kilohms", UnitFamilyName.Resistance, 1000.0, "kΩ"),        // ASCII: kohm, Unicode: kΩ
        UnitDefinition.LinearUnit("Mohm", "megohms", UnitFamilyName.Resistance, 1000000.0, "MΩ"),     // ASCII: Mohm, Unicode: MΩ

        // Capacitance units (farads as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("F", "farads", UnitFamilyName.Capacitance),
        UnitDefinition.LinearUnit("uF", "microfarads", UnitFamilyName.Capacitance, 0.000001, "μF"), // ASCII: uF, Unicode: μF
        UnitDefinition.LinearUnit("nF", "nanofarads", UnitFamilyName.Capacitance, 0.000000001), // 1 nF = 0.000000001 F
        UnitDefinition.LinearUnit("pF", "picofarads", UnitFamilyName.Capacitance, 0.000000000001), // 1 pF = 0.000000000001 F
        UnitDefinition.LinearUnit("mF", "millifarads", UnitFamilyName.Capacitance, 0.001),    // 1 mF = 0.001 F

        // Percent units (percent as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("%", "percent", UnitFamilyName.Percent),
        UnitDefinition.LinearUnit("ratio", "ratio", UnitFamilyName.Percent, 100.0),           // 1 ratio = 100 % (was 0.01, which made 0.25 ratio read 0.0025 % — corrected 2026-10-21)
        UnitDefinition.LinearUnit("ppm", "parts per million", UnitFamilyName.Percent, 0.0001), // 1 ppm = 0.0001 %
        UnitDefinition.LinearUnit("ppb", "parts per billion", UnitFamilyName.Percent, 0.0000001), // 1 ppb = 0.0000001 %

        // Verdict units - three-valued logic scale: -1 (false), 0 (undecided), 1 (true)
        // System-independent: no unit conversion, the value IS the verdict
        UnitDefinition.BaseUnit("verdict", "verdict", UnitFamilyName.Verdict),

        // Frequency units (hertz as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("Hz", "hertz", UnitFamilyName.Frequency),
        // A temperature coefficient: one-token symbol, as perDay/perYear are. 1 perK = 1 per kelvin.
        UnitDefinition.BaseUnit("perK", "per kelvin", UnitFamilyName.InverseTemperature),
        // Slow rates (a fraction per year, a cycle per day): one-token symbols, because the engine has no composite "1/year" form. perYear uses the engine's own year (365.2425 days).
        UnitDefinition.LinearUnit("perDay", "per day", UnitFamilyName.Frequency, 1.0 / 86400.0),         // 1 perDay = 1/86400 Hz
        UnitDefinition.LinearUnit("perWeek", "per week", UnitFamilyName.Frequency, 1.0 / 604800.0),      // 1 perWeek = 1/604800 Hz
        UnitDefinition.LinearUnit("perYear", "per year", UnitFamilyName.Frequency, 1.0 / 31556952.0),    // 1 perYear = 1/31556952 Hz
        UnitDefinition.LinearUnit("kHz", "kilohertz", UnitFamilyName.Frequency, 1000.0),      // 1 kHz = 1000 Hz
        UnitDefinition.LinearUnit("MHz", "megahertz", UnitFamilyName.Frequency, 1000000.0),   // 1 MHz = 1,000,000 Hz
        UnitDefinition.LinearUnit("GHz", "gigahertz", UnitFamilyName.Frequency, 1000000000.0), // 1 GHz = 1,000,000,000 Hz
        UnitDefinition.LinearUnit("rpm", "revolutions per minute", UnitFamilyName.Frequency, 1.0 / 60.0), // 1 rpm = 1/60 Hz
        UnitDefinition.LinearUnit("rps", "revolutions per second", UnitFamilyName.Frequency, 1.0),  // 1 rps = 1 Hz

        UnitDefinition.BaseUnit("m2/s2", "square meters per second squared", UnitFamilyName.SpecificEnergy, "m²/s²"),

        // Rain and slow travel
        UnitDefinition.LinearUnit("mm/h", "millimeters per hour", UnitFamilyName.Speed, 0.001 / 3600.0),
        UnitDefinition.LinearUnit("mm/hr", "millimeters per hour", UnitFamilyName.Speed, 0.001 / 3600.0),
        UnitDefinition.LinearUnit("mm/s", "millimeters per second", UnitFamilyName.Speed, 0.001),
        UnitDefinition.LinearUnit("cm/s", "centimeters per second", UnitFamilyName.Speed, 0.01),
        UnitDefinition.LinearUnit("m/min", "meters per minute", UnitFamilyName.Speed, 1.0 / 60.0),

        // Volume flow
        UnitDefinition.BaseUnit("m3/s", "cubic meters per second", UnitFamilyName.VolumeFlow, "m³/s"),
        UnitDefinition.LinearUnit("m3/min", "cubic meters per minute", UnitFamilyName.VolumeFlow, 1.0 / 60.0, "m³/min"),
        UnitDefinition.LinearUnit("m3/h", "cubic meters per hour", UnitFamilyName.VolumeFlow, 1.0 / 3600.0, "m³/h"),
        UnitDefinition.LinearUnit("m3/hr", "cubic meters per hour", UnitFamilyName.VolumeFlow, 1.0 / 3600.0, "m³/hr"),
        UnitDefinition.LinearUnit("m3/day", "cubic meters per day", UnitFamilyName.VolumeFlow, 1.0 / 86400.0, "m³/day"),
        UnitDefinition.LinearUnit("L/s", "liters per second", UnitFamilyName.VolumeFlow, 0.001),
        UnitDefinition.LinearUnit("L/min", "liters per minute", UnitFamilyName.VolumeFlow, 0.001 / 60.0),
        UnitDefinition.LinearUnit("L/h", "liters per hour", UnitFamilyName.VolumeFlow, 0.001 / 3600.0),
        UnitDefinition.LinearUnit("L/hr", "liters per hour", UnitFamilyName.VolumeFlow, 0.001 / 3600.0),
        UnitDefinition.LinearUnit("L/day", "liters per day", UnitFamilyName.VolumeFlow, 0.001 / 86400.0),
        UnitDefinition.LinearUnit("gpm", "US gallons per minute", UnitFamilyName.VolumeFlow, 0.003785411784 / 60.0),
        UnitDefinition.LinearUnit("ft3/min", "cubic feet per minute", UnitFamilyName.VolumeFlow, 0.028316846592 / 60.0, "ft³/min"),
        UnitDefinition.LinearUnit("cfm", "cubic feet per minute", UnitFamilyName.VolumeFlow, 0.028316846592 / 60.0),

        // Mass flow
        UnitDefinition.BaseUnit("kg/s", "kilograms per second", UnitFamilyName.MassFlow),
        UnitDefinition.LinearUnit("kg/min", "kilograms per minute", UnitFamilyName.MassFlow, 1.0 / 60.0),
        UnitDefinition.LinearUnit("kg/h", "kilograms per hour", UnitFamilyName.MassFlow, 1.0 / 3600.0),
        UnitDefinition.LinearUnit("kg/hr", "kilograms per hour", UnitFamilyName.MassFlow, 1.0 / 3600.0),
        UnitDefinition.LinearUnit("g/s", "grams per second", UnitFamilyName.MassFlow, 0.001),

        // A count on an area
        UnitDefinition.BaseUnit("ea/m2", "each per square meter", UnitFamilyName.QuantityPerArea, "ea/m²"),
        UnitDefinition.LinearUnit("1/m2", "per square meter", UnitFamilyName.QuantityPerArea, 1.0, "1/m²"),
        UnitDefinition.LinearUnit("ea/ft2", "each per square foot", UnitFamilyName.QuantityPerArea, 1.0 / 0.09290304, "ea/ft²"),

        // Light
        UnitDefinition.BaseUnit("cd", "candela", UnitFamilyName.LuminousIntensity),
        UnitDefinition.LinearUnit("kcd", "kilocandela", UnitFamilyName.LuminousIntensity, 1000.0),
        UnitDefinition.BaseUnit("lm", "lumens", UnitFamilyName.LuminousFlux),
        UnitDefinition.LinearUnit("klm", "kilolumens", UnitFamilyName.LuminousFlux, 1000.0),
        UnitDefinition.BaseUnit("lx", "lux", UnitFamilyName.Illuminance),
        UnitDefinition.LinearUnit("klx", "kilolux", UnitFamilyName.Illuminance, 1000.0),
        UnitDefinition.LinearUnit("fc", "foot-candles", UnitFamilyName.Illuminance, 10.763910416709722),

        // Sound
        UnitDefinition.BaseUnit("dB", "decibels", UnitFamilyName.SoundLevel),

        // Momentum units (kg⋅m/s as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("kg⋅m/s", "kilogram-meters per second", UnitFamilyName.Momentum),
        UnitDefinition.LinearUnit("kg*m/s", "kilogram-meters per second", UnitFamilyName.Momentum, 1.0), // ASCII alternative
        UnitDefinition.LinearUnit("g⋅m/s", "gram-meters per second", UnitFamilyName.Momentum, 0.001),     // 1 g⋅m/s = 0.001 kg⋅m/s
        UnitDefinition.LinearUnit("g*m/s", "gram-meters per second", UnitFamilyName.Momentum, 0.001),     // ASCII alternative
        UnitDefinition.LinearUnit("lb⋅ft/s", "pound-feet per second", UnitFamilyName.Momentum, 0.138255), // 1 lb⋅ft/s ≈ 0.138255 kg⋅m/s
        UnitDefinition.LinearUnit("slug⋅ft/s", "slug-feet per second", UnitFamilyName.Momentum, 4.44822),  // 1 slug⋅ft/s ≈ 4.44822 kg⋅m/s

        // Cost per quantity units (USD/unit as base) - System-independent pricing
        UnitDefinition.BaseUnit("USD/unit", "US Dollars per unit", UnitFamilyName.CostPerQuantity),
        UnitDefinition.LinearUnit("USD/ea", "US Dollars per each", UnitFamilyName.CostPerQuantity, 1.0),      // Alias for USD/unit
        UnitDefinition.LinearUnit("USD/piece", "US Dollars per piece", UnitFamilyName.CostPerQuantity, 1.0),  // Alias for USD/unit
        UnitDefinition.LinearUnit("USD/item", "US Dollars per item", UnitFamilyName.CostPerQuantity, 1.0),    // Alias for USD/unit
        UnitDefinition.LinearUnit("USD/dozen", "US Dollars per dozen", UnitFamilyName.CostPerQuantity, 1.0/12.0), // 1 USD/dozen = USD/unit ÷ 12
        UnitDefinition.LinearUnit("USD/hundred", "US Dollars per hundred", UnitFamilyName.CostPerQuantity, 0.01), // 1 USD/hundred = USD/unit ÷ 100
        UnitDefinition.LinearUnit("USD/thousand", "US Dollars per thousand", UnitFamilyName.CostPerQuantity, 0.001), // 1 USD/thousand = USD/unit ÷ 1000
        UnitDefinition.LinearUnit("EUR/unit", "Euros per unit", UnitFamilyName.CostPerQuantity, 1 / 0.92),    // the rates of Currency
        UnitDefinition.LinearUnit("GBP/unit", "British Pounds per unit", UnitFamilyName.CostPerQuantity, 1 / 0.79),
        UnitDefinition.LinearUnit("JPY/unit", "Japanese Yen per unit", UnitFamilyName.CostPerQuantity, 1 / 145.0),
        UnitDefinition.LinearUnit("CAD/unit", "Canadian Dollars per unit", UnitFamilyName.CostPerQuantity, 1 / 1.36),
        UnitDefinition.LinearUnit("cent/unit", "cents per unit", UnitFamilyName.CostPerQuantity, 0.01),        // 1 cent/unit = 0.01 USD/unit

        // Cost per time units (USD/hr as base) - System-independent labor/service rates
        UnitDefinition.BaseUnit("USD/hr", "US Dollars per hour", UnitFamilyName.CostPerTime),
        UnitDefinition.LinearUnit("USD/h", "US Dollars per hour", UnitFamilyName.CostPerTime, 1.0),          // Alias for USD/hr
        UnitDefinition.LinearUnit("USD/s", "US Dollars per second", UnitFamilyName.CostPerTime, 3600.0),     // 1 USD/s = 3600 USD/hr
        UnitDefinition.LinearUnit("USD/min", "US Dollars per minute", UnitFamilyName.CostPerTime, 60.0),     // 1 USD/min = 60 USD/hr
        UnitDefinition.LinearUnit("USD/day", "US Dollars per day", UnitFamilyName.CostPerTime, 1.0/24.0),    // 1 USD/day = USD/hr ÷ 24
        UnitDefinition.LinearUnit("USD/wk", "US Dollars per week", UnitFamilyName.CostPerTime, 1.0/168.0),   // 1 USD/wk = USD/hr ÷ 168
        UnitDefinition.LinearUnit("USD/mo", "US Dollars per month", UnitFamilyName.CostPerTime, 1.0/730.0),  // 1 USD/mo ≈ USD/hr ÷ 730 (30.4 days avg)
        UnitDefinition.LinearUnit("USD/yr", "US Dollars per year", UnitFamilyName.CostPerTime, 1.0/8760.0),  // 1 USD/yr = USD/hr ÷ 8760
        UnitDefinition.LinearUnit("EUR/hr", "Euros per hour", UnitFamilyName.CostPerTime, 1 / 0.92),        // the rates of Currency
        UnitDefinition.LinearUnit("GBP/hr", "British Pounds per hour", UnitFamilyName.CostPerTime, 1 / 0.79),
        UnitDefinition.LinearUnit("JPY/hr", "Japanese Yen per hour", UnitFamilyName.CostPerTime, 1 / 145.0),
        UnitDefinition.LinearUnit("CAD/hr", "Canadian Dollars per hour", UnitFamilyName.CostPerTime, 1 / 1.36),
        UnitDefinition.LinearUnit("cent/hr", "cents per hour", UnitFamilyName.CostPerTime, 0.01),           // 1 cent/hr = 0.01 USD/hr

        // CostPerMass units (USD/kg as base) - USD only, convert currency at runtime
        UnitDefinition.BaseUnit("USD/kg", "US Dollars per kilogram", UnitFamilyName.CostPerMass),
        UnitDefinition.LinearUnit("USD/lb", "US Dollars per pound", UnitFamilyName.CostPerMass, 2.20462),      // 1 USD/lb = 2.20462 USD/kg (1 kg = 2.20462 lb)
        UnitDefinition.LinearUnit("USD/g", "US Dollars per gram", UnitFamilyName.CostPerMass, 1000.0),        // 1 USD/g = 1000 USD/kg
        UnitDefinition.LinearUnit("USD/oz", "US Dollars per ounce", UnitFamilyName.CostPerMass, 35.274),      // 1 USD/oz = 35.274 USD/kg (1 kg = 35.274 oz)
        UnitDefinition.LinearUnit("USD/ton", "US Dollars per ton", UnitFamilyName.CostPerMass, 0.001),        // the `ton` of this system: 1000 kg
        UnitDefinition.LinearUnit("USD/tonne", "US Dollars per tonne", UnitFamilyName.CostPerMass, 0.001),    // 1 tonne = 1000 kg
        // EUR/kg — the same rate the Currency and CostPerTime families already carry
        // (EUR/hr). Added 2026-08-30 for FoundryFrameworkLab's unit-honest HydraulicCylinderConfigurator
        // (material rates in EUR/kg); see Drafts/DESIGN-datatable-and-carrier-functions.md Q6.
        UnitDefinition.LinearUnit("EUR/kg", "Euros per kilogram", UnitFamilyName.CostPerMass, 1 / 0.92),

        // CostPerLength units (USD/m as base) - USD only, convert currency at runtime
        UnitDefinition.BaseUnit("USD/m", "US Dollars per meter", UnitFamilyName.CostPerLength),
        UnitDefinition.LinearUnit("USD/ft", "US Dollars per foot", UnitFamilyName.CostPerLength, 1 / 0.3048),      // 1 ft = 0.3048 m, so a metre costs 1/0.3048 as much
        UnitDefinition.LinearUnit("USD/in", "US Dollars per inch", UnitFamilyName.CostPerLength, 1 / 0.0254),      // 1 in = 0.0254 m
        UnitDefinition.LinearUnit("USD/cm", "US Dollars per centimeter", UnitFamilyName.CostPerLength, 100.0),
        UnitDefinition.LinearUnit("USD/mm", "US Dollars per millimeter", UnitFamilyName.CostPerLength, 1000.0),
        UnitDefinition.LinearUnit("USD/km", "US Dollars per kilometer", UnitFamilyName.CostPerLength, 0.001),
        UnitDefinition.LinearUnit("USD/mi", "US Dollars per mile", UnitFamilyName.CostPerLength, 1 / 1609.344),    // 1 mi = 1609.344 m
        UnitDefinition.LinearUnit("USD/yd", "US Dollars per yard", UnitFamilyName.CostPerLength, 1 / 0.9144),      // 1 yd = 0.9144 m

        // CostPerArea units (USD/m2 as base) - USD only, convert currency at runtime
        UnitDefinition.BaseUnit("USD/m2", "US Dollars per square meter", UnitFamilyName.CostPerArea, "USD/m²"),
        UnitDefinition.LinearUnit("USD/ft2", "US Dollars per square foot", UnitFamilyName.CostPerArea, 1 / 0.09290304, "USD/ft²"),  // 1 ft² = 0.09290304 m²
        UnitDefinition.LinearUnit("USD/in2", "US Dollars per square inch", UnitFamilyName.CostPerArea, 1 / 0.00064516, "USD/in²"), // 1 in² = 0.00064516 m²
        UnitDefinition.LinearUnit("USD/cm2", "US Dollars per square centimeter", UnitFamilyName.CostPerArea, 10000.0, "USD/cm²"),
        UnitDefinition.LinearUnit("USD/km2", "US Dollars per square kilometer", UnitFamilyName.CostPerArea, 0.000001, "USD/km²"),
        UnitDefinition.LinearUnit("USD/ha", "US Dollars per hectare", UnitFamilyName.CostPerArea, 0.0001),         // 1 ha = 10000 m²
        UnitDefinition.LinearUnit("USD/acre", "US Dollars per acre", UnitFamilyName.CostPerArea, 1 / 4046.8564224), // 1 acre = 4046.8564224 m²
        UnitDefinition.LinearUnit("USD/sqyd", "US Dollars per square yard", UnitFamilyName.CostPerArea, 1 / 0.83612736, "USD/yd²"), // 1 yd² = 0.83612736 m²

        // CostPerVolume units (USD/L as base) - USD only, convert currency at runtime
        UnitDefinition.BaseUnit("USD/L", "US Dollars per liter", UnitFamilyName.CostPerVolume),
        UnitDefinition.LinearUnit("USD/mL", "US Dollars per milliliter", UnitFamilyName.CostPerVolume, 1000.0),
        UnitDefinition.LinearUnit("USD/gal", "US Dollars per gallon", UnitFamilyName.CostPerVolume, 1 / 3.785411784),  // 1 gal = 3.785411784 L
        UnitDefinition.LinearUnit("USD/cup", "US Dollars per cup", UnitFamilyName.CostPerVolume, 1 / 0.2365882365),    // 1 cup = 0.2365882365 L
        UnitDefinition.LinearUnit("USD/qt", "US Dollars per quart", UnitFamilyName.CostPerVolume, 1 / 0.946352946),    // 1 qt = 0.946352946 L
        UnitDefinition.LinearUnit("USD/pt", "US Dollars per pint", UnitFamilyName.CostPerVolume, 1 / 0.473176473),     // 1 pt = 0.473176473 L
        UnitDefinition.LinearUnit("USD/m3", "US Dollars per cubic meter", UnitFamilyName.CostPerVolume, 0.001, "USD/m³"), // 1 m³ = 1000 L
        UnitDefinition.LinearUnit("USD/fl oz", "US Dollars per fluid ounce", UnitFamilyName.CostPerVolume, 1 / 0.0295735295625), // 1 fl oz = 0.0295735295625 L

        // CostPerEnergy units (USD/kWh as base) - USD only, convert currency at runtime
        UnitDefinition.BaseUnit("USD/kWh", "US Dollars per kilowatt-hour", UnitFamilyName.CostPerEnergy),
        UnitDefinition.LinearUnit("USD/J", "US Dollars per joule", UnitFamilyName.CostPerEnergy, 3600000.0),       // 1 kWh = 3600000 J
        UnitDefinition.LinearUnit("USD/MJ", "US Dollars per megajoule", UnitFamilyName.CostPerEnergy, 3.6),        // 1 kWh = 3.6 MJ
        UnitDefinition.LinearUnit("USD/BTU", "US Dollars per BTU", UnitFamilyName.CostPerEnergy, 3412.14),         // 1 kWh = 3412.14 BTU
        UnitDefinition.LinearUnit("USD/therm", "US Dollars per therm", UnitFamilyName.CostPerEnergy, 1 / 29.3001), // 1 therm = 29.3001 kWh

        // Torque units (N⋅m as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("N*m", "newton-meters", UnitFamilyName.Torque, "N⋅m"),               // ASCII: N*m, Unicode: N⋅m
        UnitDefinition.LinearUnit("Nm", "newton-meters", UnitFamilyName.Torque, 1.0),                // Alternative ASCII
        UnitDefinition.LinearUnit("N*mm", "newton-millimeters", UnitFamilyName.Torque, 0.001, "N⋅mm"),  // ASCII: N*mm, Unicode: N⋅mm  1 N*mm = 0.001 N*m
        UnitDefinition.LinearUnit("N_mm", "newton-millimeters", UnitFamilyName.Torque, 0.001),         // LLM alias for N*mm
        UnitDefinition.LinearUnit("mN*m", "millinewton-meters", UnitFamilyName.Torque, 0.001, "mN⋅m"), // ASCII: mN*m, Unicode: mN⋅m
        UnitDefinition.LinearUnit("kN*m", "kilonewton-meters", UnitFamilyName.Torque, 1000.0, "kN⋅m"), // ASCII: kN*m, Unicode: kN⋅m
        UnitDefinition.LinearUnit("lb*ft", "pound-feet", UnitFamilyName.Torque, 1.35582, "lb⋅ft"),   // ASCII: lb*ft, Unicode: lb⋅ft
        UnitDefinition.LinearUnit("lb*in", "pound-inches", UnitFamilyName.Torque, 0.112985, "lb⋅in"), // ASCII: lb*in, Unicode: lb⋅in

        // Inertia units (kg⋅m² as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("kg*m2", "kilogram-square meters", UnitFamilyName.Inertia, "kg⋅m²"), // ASCII: kg*m2, Unicode: kg⋅m²
        UnitDefinition.LinearUnit("g*cm2", "gram-square centimeters", UnitFamilyName.Inertia, 0.0000001, "g⋅cm²"), // ASCII: g*cm2, Unicode: g⋅cm²
        UnitDefinition.LinearUnit("kg*cm2", "kilogram-square centimeters", UnitFamilyName.Inertia, 0.0001, "kg⋅cm²"), // ASCII: kg*cm2, Unicode: kg⋅cm²
        UnitDefinition.LinearUnit("slug*ft2", "slug-square feet", UnitFamilyName.Inertia, 1.35582, "slug⋅ft²"), // ASCII: slug*ft2, Unicode: slug⋅ft²
        UnitDefinition.LinearUnit("lb*ft2", "pound-square feet", UnitFamilyName.Inertia, 0.0421401, "lb⋅ft²"), // ASCII: lb*ft2, Unicode: lb⋅ft²

        // AngularVelocity units (rad/s as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("rad/s", "radians per second", UnitFamilyName.AngularVelocity),
        UnitDefinition.LinearUnit("deg/s", "degrees per second", UnitFamilyName.AngularVelocity, Math.PI / 180.0, "°/s"), // ASCII: deg/s, Unicode: °/s
        UnitDefinition.LinearUnit("rpm", "revolutions per minute", UnitFamilyName.AngularVelocity, 2.0 * Math.PI / 60.0), // 1 rpm = 2π/60 rad/s
        UnitDefinition.LinearUnit("rps", "revolutions per second", UnitFamilyName.AngularVelocity, 2.0 * Math.PI),        // 1 rps = 2π rad/s
        UnitDefinition.LinearUnit("rev/min", "revolutions per minute", UnitFamilyName.AngularVelocity, 2.0 * Math.PI / 60.0), // Alias for rpm

        // AngularAcceleration units (rad/s² as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("rad/s2", "radians per second squared", UnitFamilyName.AngularAcceleration, "rad/s²"), // ASCII: rad/s2, Unicode: rad/s²
        UnitDefinition.LinearUnit("deg/s2", "degrees per second squared", UnitFamilyName.AngularAcceleration, Math.PI / 180.0, "°/s²"), // ASCII: deg/s2, Unicode: °/s²
        UnitDefinition.LinearUnit("rpm/s", "rpm per second", UnitFamilyName.AngularAcceleration, 2.0 * Math.PI / 60.0), // 1 rpm/s = 2π/60 rad/s²
        UnitDefinition.LinearUnit("rev/s2", "revolutions per second squared", UnitFamilyName.AngularAcceleration, 2.0 * Math.PI, "rev/s²"), // ASCII: rev/s2, Unicode: rev/s²

        // Rotational physics (2026-11-06, SPEC_DIMENSIONAL_PEDIGREE §3.6). Other systems inherit these.
        UnitDefinition.BaseUnit("kg*m2/s", "kilogram-square meters per second", UnitFamilyName.AngularMomentum, "kg⋅m²/s"),
        UnitDefinition.LinearUnit("N*m*s", "newton-meter-seconds", UnitFamilyName.AngularMomentum, 1.0, "N⋅m⋅s"),
        UnitDefinition.LinearUnit("g*cm2/s", "gram-square centimeters per second", UnitFamilyName.AngularMomentum, 0.0000001, "g⋅cm²/s"),
        UnitDefinition.LinearUnit("lb*ft2/s", "pound-square feet per second", UnitFamilyName.AngularMomentum, 0.0421401, "lb⋅ft²/s"),

        UnitDefinition.BaseUnit("N*m/rad", "newton-meters per radian", UnitFamilyName.TorsionalStiffness, "N⋅m/rad"),
        UnitDefinition.LinearUnit("N*m/deg", "newton-meters per degree", UnitFamilyName.TorsionalStiffness, 180.0 / Math.PI, "N⋅m/°"),
        UnitDefinition.LinearUnit("kN*m/rad", "kilonewton-meters per radian", UnitFamilyName.TorsionalStiffness, 1000.0, "kN⋅m/rad"),
        UnitDefinition.LinearUnit("lb*ft/rad", "pound-feet per radian", UnitFamilyName.TorsionalStiffness, 1.35582, "lb⋅ft/rad"),

        UnitDefinition.BaseUnit("N*m*s/rad", "newton-meter-seconds per radian", UnitFamilyName.TorsionalDamping, "N⋅m⋅s/rad"),
        UnitDefinition.LinearUnit("N*m*s/deg", "newton-meter-seconds per degree", UnitFamilyName.TorsionalDamping, 180.0 / Math.PI, "N⋅m⋅s/°"),

        UnitDefinition.BaseUnit("rad/m", "radians per meter", UnitFamilyName.TwistRate),
        UnitDefinition.LinearUnit("deg/m", "degrees per meter", UnitFamilyName.TwistRate, Math.PI / 180.0, "°/m"),
        UnitDefinition.LinearUnit("deg/mm", "degrees per millimeter", UnitFamilyName.TwistRate, 1000.0 * Math.PI / 180.0, "°/mm"),
        UnitDefinition.LinearUnit("rev/m", "revolutions per meter", UnitFamilyName.TwistRate, 2.0 * Math.PI),

        // Inductance units (henries as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("H", "henries", UnitFamilyName.Inductance),
        UnitDefinition.LinearUnit("mH", "millihenries", UnitFamilyName.Inductance, 0.001),           // 1 mH = 0.001 H
        UnitDefinition.LinearUnit("uH", "microhenries", UnitFamilyName.Inductance, 0.000001, "μH"),  // ASCII: uH, Unicode: μH
        UnitDefinition.LinearUnit("nH", "nanohenries", UnitFamilyName.Inductance, 0.000000001)       // 1 nH = 1e-9 H
    };

}
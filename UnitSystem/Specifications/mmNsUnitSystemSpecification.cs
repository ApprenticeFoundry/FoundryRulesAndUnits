using System;
using System.Collections.Generic;
using FoundryRulesAndUnits.Units;

namespace FoundryRulesAndUnits.Units.Specifications
{
    /// <summary>
    /// mmNs (Millimeter-Newton-Second) Unit System Specification
    /// Base units: millimeters, grams, seconds, Celsius, degrees, newtons
    /// Uses base unit hub architecture - all conversions go through the base unit
    /// Appropriate for precision engineering, CAD, and micro-manufacturing applications
    /// </summary>
    public class mmNsUnitSystemSpecification : UnitSystemSpecificationBase
    {
        public override string SystemName => "mmNs";

        public override string SystemDescription => "mmNs (Millimeter-Newton-Second) Unit System with base units: millimeters, grams, seconds, Celsius, degrees, newtons";

        public override UnitSystemType SystemType => UnitSystemType.mmNs;

        protected override IReadOnlyList<UnitDefinition> OwnDefinitions { get; } = new List<UnitDefinition>
        {
            // Length units (millimeters as base) - Small-scale measurements
            UnitDefinition.BaseUnit("mm", "millimeters", UnitFamilyName.Length),
            UnitDefinition.LinearUnit("μm", "micrometers", UnitFamilyName.Length, 0.001),       // 1 μm = 0.001 mm
            UnitDefinition.LinearUnit("nm", "nanometers", UnitFamilyName.Length, 0.000001),     // 1 nm = 0.000001 mm
            UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Length, 10.0),        // 1 cm = 10 mm
            UnitDefinition.LinearUnit("m", "meters", UnitFamilyName.Length, 1000.0),            // 1 m = 1000 mm
            UnitDefinition.LinearUnit("in", "inches", UnitFamilyName.Length, 25.4),             // 1 in = 25.4 mm
            UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Length, 304.8),              // 1 ft = 304.8 mm
            UnitDefinition.LinearUnit("RU", "rack-units", UnitFamilyName.Length, 44.45),         // 1 RU = 44.45 mm (1.75 in)
            UnitDefinition.LinearUnit("mil", "mils", UnitFamilyName.Length, 0.0254),            // 1 mil = 0.0254 mm

            // Mass units (grams as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("g", "grams", UnitFamilyName.Mass),
            UnitDefinition.LinearUnit("mg", "milligrams", UnitFamilyName.Mass, 0.001),          // 1 mg = 0.001 g
            UnitDefinition.LinearUnit("μg", "micrograms", UnitFamilyName.Mass, 0.000001),       // 1 μg = 0.000001 g
            UnitDefinition.LinearUnit("kg", "kilograms", UnitFamilyName.Mass, 1000.0),          // 1 kg = 1000 g
            UnitDefinition.LinearUnit("lb", "pounds", UnitFamilyName.Mass, 453.592),            // 1 lb = 453.592 g
            UnitDefinition.LinearUnit("oz", "ounces", UnitFamilyName.Mass, 28.3495),            // 1 oz = 28.3495 g

            // Force units (newtons as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("N", "newtons", UnitFamilyName.Force),
            UnitDefinition.LinearUnit("mN", "millinewtons", UnitFamilyName.Force, 0.001),       // 1 mN = 0.001 N
            UnitDefinition.LinearUnit("μN", "micronewtons", UnitFamilyName.Force, 0.000001),    // 1 μN = 0.000001 N
            UnitDefinition.LinearUnit("kN", "kilonewtons", UnitFamilyName.Force, 1000.0),       // 1 kN = 1000 N
            UnitDefinition.LinearUnit("dyne", "dynes", UnitFamilyName.Force, 0.00001),          // 1 dyne = 0.00001 N
            UnitDefinition.LinearUnit("lbf", "pounds-force", UnitFamilyName.Force, 4.44822),    // 1 lbf = 4.44822 N
            UnitDefinition.LinearUnit("gf", "grams-force", UnitFamilyName.Force, 0.00980665),   // 1 gf = 0.009807 N

            // Temperature units (Celsius as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("C", "Celsius", UnitFamilyName.Temperature),
            UnitDefinition.DerivedUnit("K", "Kelvin", UnitFamilyName.Temperature,
                k => k - 273.15,          // K to C: subtract 273.15
                c => c + 273.15),         // C to K: add 273.15
            UnitDefinition.DerivedUnit("F", "Fahrenheit", UnitFamilyName.Temperature,
                f => (f - 32.0) * 5.0/9.0,       // F to C: (F-32)*5/9
                c => c * 9.0/5.0 + 32.0),        // C to F: C*9/5 + 32
            // Explicit aliases. "C"/"F" are also registered by ElectricCharge/Capacitance;
            // UnitSymbolOwnership assigns both symbols to Temperature, so a bare `|C`/`|F`
            // is Celsius/Fahrenheit. degC/degF stay for authors who want to say so outright.
            // C is this system's base unit, so degC is a pure identity pass-through.
            UnitDefinition.DerivedUnit("degC", "Celsius (unambiguous)", UnitFamilyName.Temperature,
                c => c,
                c => c),
            UnitDefinition.DerivedUnit("degF", "Fahrenheit (unambiguous)", UnitFamilyName.Temperature,
                f => (f - 32.0) * 5.0/9.0,
                c => c * 9.0/5.0 + 32.0),

            // Angle units (radians as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("rad", "radians", UnitFamilyName.Angle),
        UnitDefinition.LinearUnit("deg", "degrees", UnitFamilyName.Angle, Math.PI / 180.0, "°"),  // ASCII: deg, Unicode: °
            UnitDefinition.LinearUnit("mrad", "milliradians", UnitFamilyName.Angle, 0.001),     // 1 mrad = 0.001 rad

            // Time units (seconds as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("s", "seconds", UnitFamilyName.Time),
            UnitDefinition.LinearUnit("ms", "milliseconds", UnitFamilyName.Time, 0.001),        // 1 ms = 0.001 s
            UnitDefinition.LinearUnit("μs", "microseconds", UnitFamilyName.Time, 0.000001),     // 1 μs = 0.000001 s
            UnitDefinition.LinearUnit("ns", "nanoseconds", UnitFamilyName.Time, 0.000000001),   // 1 ns = 0.000000001 s
            UnitDefinition.LinearUnit("min", "minutes", UnitFamilyName.Time, 60.0),             // 1 min = 60 s
            UnitDefinition.LinearUnit("hr", "hours", UnitFamilyName.Time, 3600.0),              // 1 hr = 3600 s

            // Area units (square millimeters as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("mm2", "square millimeters", UnitFamilyName.Area, "mm²"),
        UnitDefinition.LinearUnit("μm2", "square micrometers", UnitFamilyName.Area, 0.000001, "μm²"), // ASCII: μm2, Unicode: μm²
        UnitDefinition.LinearUnit("cm2", "square centimeters", UnitFamilyName.Area, 100.0, "cm²"), // ASCII: cm2, Unicode: cm²
        UnitDefinition.LinearUnit("m2", "square meters", UnitFamilyName.Area, 1000000.0, "m²"),   // ASCII: m2, Unicode: m²
        UnitDefinition.LinearUnit("in2", "square inches", UnitFamilyName.Area, 645.16, "in²"),     // ASCII: in2, Unicode: in²
            // Volume units (cubic millimeters as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("mm3", "cubic millimeters", UnitFamilyName.Volume, "mm³"),
        UnitDefinition.LinearUnit("μm3", "cubic micrometers", UnitFamilyName.Volume, 0.000000001, "μm³"), // ASCII: μm3, Unicode: μm³
        UnitDefinition.LinearUnit("cm3", "cubic centimeters", UnitFamilyName.Volume, 1000.0, "cm³"), // ASCII: cm3, Unicode: cm³
        UnitDefinition.LinearUnit("mL", "milliliters", UnitFamilyName.Volume, 1000.0),      // 1 mL = 1000 mm³
        UnitDefinition.LinearUnit("L", "liters", UnitFamilyName.Volume, 1000000.0),         // 1 L = 1,000,000 mm³
        UnitDefinition.LinearUnit("m3", "cubic meters", UnitFamilyName.Volume, 1000000000.0, "m³"), // ASCII: m3, Unicode: m³
        UnitDefinition.LinearUnit("in3", "cubic inches", UnitFamilyName.Volume, 16387.1, "in³"),   // ASCII: in3, Unicode: in³
            // Speed units (millimeters per second as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("mm/s", "millimeters per second", UnitFamilyName.Speed),
            UnitDefinition.LinearUnit("μm/s", "micrometers per second", UnitFamilyName.Speed, 0.001), // 1 μm/s = 0.001 mm/s
            UnitDefinition.LinearUnit("cm/s", "centimeters per second", UnitFamilyName.Speed, 10.0), // 1 cm/s = 10 mm/s
            UnitDefinition.LinearUnit("m/s", "meters per second", UnitFamilyName.Speed, 1000.0),    // 1 m/s = 1000 mm/s
            UnitDefinition.LinearUnit("mm/min", "millimeters per minute", UnitFamilyName.Speed, 1.0/60.0), // 1 mm/min = 1/60 mm/s
            UnitDefinition.LinearUnit("in/s", "inches per second", UnitFamilyName.Speed, 25.4),    // 1 in/s = 25.4 mm/s
            UnitDefinition.LinearUnit("ft/s", "feet per second", UnitFamilyName.Speed, 304.8),     // 1 ft/s = 304.8 mm/s

            // Acceleration units (millimeters per second squared as base) - ASCII canonical with Unicode display
            UnitDefinition.BaseUnit("mm/s2", "millimeters per second squared", UnitFamilyName.Acceleration, "mm/s²"),
            UnitDefinition.LinearUnit("m/s2", "meters per second squared", UnitFamilyName.Acceleration, 1000.0, "m/s²"),     // 1 m/s² = 1000 mm/s²
            UnitDefinition.LinearUnit("cm/s2", "centimeters per second squared", UnitFamilyName.Acceleration, 10.0, "cm/s²"), // 1 cm/s² = 10 mm/s²
            UnitDefinition.LinearUnit("in/s2", "inches per second squared", UnitFamilyName.Acceleration, 25.4, "in/s²"),     // 1 in/s² = 25.4 mm/s²
            UnitDefinition.LinearUnit("ft/s2", "feet per second squared", UnitFamilyName.Acceleration, 304.8, "ft/s²"),      // 1 ft/s² = 304.8 mm/s²
            UnitDefinition.LinearUnit("gee", "standard gravity", UnitFamilyName.Acceleration, 9806.65),                      // 1 gee = 9806.65 mm/s² ("g" collides with grams)

            // Distance units (kilometers as base) - Large-scale measurements with dual family support
            UnitDefinition.BaseUnit("km", "kilometers", UnitFamilyName.Distance),
            // Dual family support: Accept all Length units but convert to km base
            UnitDefinition.LinearUnit("mm", "millimeters", UnitFamilyName.Distance, 0.000001),  // 1 mm = 0.000001 km
            UnitDefinition.LinearUnit("μm", "micrometers", UnitFamilyName.Distance, 0.000000001), // 1 μm = 1e-9 km
            UnitDefinition.LinearUnit("nm", "nanometers", UnitFamilyName.Distance, 0.000000000001), // 1 nm = 1e-12 km
            UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Distance, 0.00001),   // 1 cm = 0.00001 km
            UnitDefinition.LinearUnit("m", "meters", UnitFamilyName.Distance, 0.001),           // 1 m = 0.001 km
            UnitDefinition.LinearUnit("in", "inches", UnitFamilyName.Distance, 0.0000254),      // 1 in = 0.0000254 km
            UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Distance, 0.0003048),        // 1 ft = 0.0003048 km
            UnitDefinition.LinearUnit("mil", "mils", UnitFamilyName.Distance, 0.0000000254),    // 1 mil = 2.54e-8 km
            // Traditional distance units
            UnitDefinition.LinearUnit("mi", "miles", UnitFamilyName.Distance, 1.609344),        // 1 mi = 1.609344 km
            UnitDefinition.LinearUnit("nmi", "nautical miles", UnitFamilyName.Distance, 1.852), // 1 nmi = 1.852 km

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

            // Pressure units (kilopascals as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("kPa", "kilopascals", UnitFamilyName.Pressure),
            UnitDefinition.LinearUnit("Pa", "pascals", UnitFamilyName.Pressure, 0.001),         // 1 Pa = 0.001 kPa
            UnitDefinition.LinearUnit("MPa", "megapascals", UnitFamilyName.Pressure, 1000.0),   // 1 MPa = 1000 kPa
            UnitDefinition.LinearUnit("bar", "bars", UnitFamilyName.Pressure, 100.0),           // 1 bar = 100 kPa
            UnitDefinition.LinearUnit("atm", "atmospheres", UnitFamilyName.Pressure, 101.325),  // 1 atm = 101.325 kPa
            UnitDefinition.LinearUnit("psi", "pounds per square inch", UnitFamilyName.Pressure, 6.89476), // 1 psi = 6.895 kPa
            UnitDefinition.LinearUnit("psf", "pounds per square foot", UnitFamilyName.Pressure, 6.89476 / 144.0), // 1 psf = 0.0478803 kPa
            UnitDefinition.LinearUnit("torr", "torr", UnitFamilyName.Pressure, 0.133322),       // 1 torr = 0.1333 kPa

            // Energy units (millijoules as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("mJ", "millijoules", UnitFamilyName.Energy),
            UnitDefinition.LinearUnit("μJ", "microjoules", UnitFamilyName.Energy, 0.001),       // 1 μJ = 0.001 mJ
            UnitDefinition.LinearUnit("nJ", "nanojoules", UnitFamilyName.Energy, 0.000001),     // 1 nJ = 0.000001 mJ
            UnitDefinition.LinearUnit("J", "joules", UnitFamilyName.Energy, 1000.0),            // 1 J = 1000 mJ
            UnitDefinition.LinearUnit("kJ", "kilojoules", UnitFamilyName.Energy, 1000000.0),    // 1 kJ = 1,000,000 mJ
            UnitDefinition.LinearUnit("cal", "calories", UnitFamilyName.Energy, 4184.0),        // 1 cal = 4184 mJ
            UnitDefinition.LinearUnit("eV", "electron volts", UnitFamilyName.Energy, 1.602176634e-16), // 1 eV in mJ

            // Power units (milliwatts as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("mW", "milliwatts", UnitFamilyName.Power),
            UnitDefinition.LinearUnit("μW", "microwatts", UnitFamilyName.Power, 0.001),         // 1 μW = 0.001 mW
            UnitDefinition.LinearUnit("nW", "nanowatts", UnitFamilyName.Power, 0.000001),       // 1 nW = 0.000001 mW
            UnitDefinition.LinearUnit("W", "watts", UnitFamilyName.Power, 1000.0),              // 1 W = 1000 mW
            UnitDefinition.LinearUnit("kW", "kilowatts", UnitFamilyName.Power, 1000000.0),      // 1 kW = 1,000,000 mW
            UnitDefinition.LinearUnit("hp", "horsepower", UnitFamilyName.Power, 745700.0),      // 1 hp = 745,700 mW

            // Frequency units (hertz as base) - same across all systems
            UnitDefinition.BaseUnit("Hz", "hertz", UnitFamilyName.Frequency),
            // A temperature coefficient: one-token symbol, as perDay/perYear are. 1 perK = 1 per kelvin.
            UnitDefinition.BaseUnit("perK", "per kelvin", UnitFamilyName.InverseTemperature),
            // Slow rates (a fraction per year, a cycle per day): one-token symbols, because the engine has no composite "1/year" form. perYear uses the engine's own year (365.2425 days).
            UnitDefinition.LinearUnit("perDay", "per day", UnitFamilyName.Frequency, 1.0 / 86400.0),         // 1 perDay = 1/86400 Hz
            UnitDefinition.LinearUnit("perWeek", "per week", UnitFamilyName.Frequency, 1.0 / 604800.0),      // 1 perWeek = 1/604800 Hz
            UnitDefinition.LinearUnit("perYear", "per year", UnitFamilyName.Frequency, 1.0 / 31556952.0),    // 1 perYear = 1/31556952 Hz
            UnitDefinition.LinearUnit("kHz", "kilohertz", UnitFamilyName.Frequency, 1000.0),    // 1 kHz = 1000 Hz
            UnitDefinition.LinearUnit("MHz", "megahertz", UnitFamilyName.Frequency, 1000000.0), // 1 MHz = 1,000,000 Hz
            UnitDefinition.LinearUnit("GHz", "gigahertz", UnitFamilyName.Frequency, 1000000000.0), // 1 GHz = 1,000,000,000 Hz
            UnitDefinition.LinearUnit("rpm", "revolutions per minute", UnitFamilyName.Frequency, 1.0/60.0), // 1 rpm = 1/60 Hz

            // Voltage units (volts as base) - same across all systems
            UnitDefinition.BaseUnit("V", "volts", UnitFamilyName.Voltage),
            UnitDefinition.LinearUnit("mV", "millivolts", UnitFamilyName.Voltage, 0.001),       // 1 mV = 0.001 V
            UnitDefinition.LinearUnit("μV", "microvolts", UnitFamilyName.Voltage, 0.000001),    // 1 μV = 0.000001 V
            UnitDefinition.LinearUnit("kV", "kilovolts", UnitFamilyName.Voltage, 1000.0),       // 1 kV = 1000 V

            // Current units (amperes as base) - same across all systems
            UnitDefinition.BaseUnit("A", "amperes", UnitFamilyName.Current),
            UnitDefinition.LinearUnit("mA", "milliamperes", UnitFamilyName.Current, 0.001),     // 1 mA = 0.001 A
            UnitDefinition.LinearUnit("μA", "microamperes", UnitFamilyName.Current, 0.000001),  // 1 μA = 0.000001 A
            UnitDefinition.LinearUnit("nA", "nanoamperes", UnitFamilyName.Current, 0.000000001), // 1 nA = 0.000000001 A
            UnitDefinition.LinearUnit("kA", "kiloamperes", UnitFamilyName.Current, 1000.0),     // 1 kA = 1000 A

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
            // A rate is quoted as how many make one dollar (0.92 EUR, 145 JPY), so one of them is 1 over that in dollars.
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
            UnitDefinition.LinearUnit("cent/hr", "cents per hour", UnitFamilyName.CostPerTime, 0.01)           // 1 cent/hr = 0.01 USD/hr
        };
    }
}
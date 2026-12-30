using System;
using System.Collections.Generic;
using FoundryRulesAndUnits.Units;

namespace FoundryRulesAndUnits.Units.Specifications
{
    /// <summary>
    /// IPS (Inch-Pound-Second) Unit System Specification
    /// Base units: inches, pounds (mass), seconds, Fahrenheit, degrees, pounds-force
    /// Uses base unit hub architecture - all conversions go through the base unit
    /// Appropriate for US engineering and manufacturing applications
    /// </summary>
    public class IPSUnitSystemSpecification : UnitSystemSpecificationBase
    {
        public override string SystemName => "IPS";

        public override string SystemDescription => "IPS (Inch-Pound-Second) Unit System with base units: inches, pounds, seconds, Fahrenheit, degrees, pounds-force";

        public override UnitSystemType SystemType => UnitSystemType.IPS;

        protected override IReadOnlyList<UnitDefinition> OwnDefinitions { get; } = new List<UnitDefinition>
        {
            // Length units (inches as base) - Small-scale measurements
            UnitDefinition.BaseUnit("in", "inches", UnitFamilyName.Length),
            UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Length, 12.0),               // 1 ft = 12 in
            UnitDefinition.LinearUnit("RU", "rack-units", UnitFamilyName.Length, 1.75),          // 1 RU = 1.75 in
            UnitDefinition.LinearUnit("yd", "yards", UnitFamilyName.Length, 36.0),              // 1 yd = 36 in
            UnitDefinition.LinearUnit("mil", "mils", UnitFamilyName.Length, 0.001),             // 1 mil = 0.001 in
            UnitDefinition.LinearUnit("m", "meters", UnitFamilyName.Length, 39.3700787402),     // 1 m = 39.3701 in
            UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Length, 0.393700787402), // 1 cm = 0.3937 in
            UnitDefinition.LinearUnit("mm", "millimeters", UnitFamilyName.Length, 0.0393700787402), // 1 mm = 0.03937 in
            UnitDefinition.LinearUnit("px", "pixels", UnitFamilyName.Length, 1.0/96.0),         // 96 DPI

            // Mass units (pounds as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("lb", "pounds", UnitFamilyName.Mass),
            UnitDefinition.LinearUnit("oz", "ounces", UnitFamilyName.Mass, 1.0/16.0),           // 1 oz = 1/16 lb
            UnitDefinition.LinearUnit("ton", "tons", UnitFamilyName.Mass, 2000.0),              // 1 ton = 2000 lb
            UnitDefinition.LinearUnit("slug", "slugs", UnitFamilyName.Mass, 32.174),            // 1 slug = 32.174 lb
            UnitDefinition.LinearUnit("kg", "kilograms", UnitFamilyName.Mass, 2.20462262185),   // 1 kg = 2.2046 lb
            UnitDefinition.LinearUnit("g", "grams", UnitFamilyName.Mass, 0.00220462262185),     // 1 g = 0.002205 lb

            // Force units (pounds-force as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("lbf", "pounds-force", UnitFamilyName.Force),
            UnitDefinition.LinearUnit("kip", "kips", UnitFamilyName.Force, 1000.0),             // 1 kip = 1000 lbf
            UnitDefinition.LinearUnit("ozf", "ounces-force", UnitFamilyName.Force, 1.0/16.0),   // 1 ozf = 1/16 lbf
            UnitDefinition.LinearUnit("N", "newtons", UnitFamilyName.Force, 0.224808943),       // 1 N = 0.2248 lbf
            UnitDefinition.LinearUnit("kN", "kilonewtons", UnitFamilyName.Force, 224.808943),   // 1 kN = 224.8 lbf
            UnitDefinition.LinearUnit("dyne", "dynes", UnitFamilyName.Force, 0.00000224808943), // 1 dyne = 2.248e-6 lbf

            // Temperature units (Fahrenheit as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("F", "Fahrenheit", UnitFamilyName.Temperature),
            UnitDefinition.DerivedUnit("C", "Celsius", UnitFamilyName.Temperature,
                c => c * 9.0/5.0 + 32.0,         // C to F: C*9/5 + 32
                f => (f - 32.0) * 5.0/9.0),       // F to C: (F-32)*5/9
            UnitDefinition.DerivedUnit("K", "Kelvin", UnitFamilyName.Temperature,
                k => (k - 273.15) * 9.0/5.0 + 32.0,    // K to F: (K-273.15)*9/5 + 32
                f => (f - 32.0) * 5.0/9.0 + 273.15),   // F to K: (F-32)*5/9 + 273.15
            // Explicit aliases. "C"/"F" are also registered by ElectricCharge/Capacitance;
            // UnitSymbolOwnership assigns both symbols to Temperature, so a bare `|C`/`|F`
            // is Celsius/Fahrenheit. degC/degF stay for authors who want to say so outright.
            // F is this system's base unit, so degF is a pure identity pass-through.
            UnitDefinition.DerivedUnit("degF", "Fahrenheit (unambiguous)", UnitFamilyName.Temperature,
                f => f,
                f => f),
            UnitDefinition.DerivedUnit("degC", "Celsius (unambiguous)", UnitFamilyName.Temperature,
                c => c * 9.0/5.0 + 32.0,
                f => (f - 32.0) * 5.0/9.0),

            // Angle units (radians as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("rad", "radians", UnitFamilyName.Angle),
        UnitDefinition.LinearUnit("deg", "degrees", UnitFamilyName.Angle, Math.PI / 180.0, "°"),  // ASCII: deg, Unicode: °
            UnitDefinition.LinearUnit("mrad", "milliradians", UnitFamilyName.Angle, 0.001),     // 1 mrad = 0.001 rad

            // Time units (seconds as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("s", "seconds", UnitFamilyName.Time),
            UnitDefinition.LinearUnit("ms", "milliseconds", UnitFamilyName.Time, 0.001),        // 1 ms = 0.001 s
            UnitDefinition.LinearUnit("min", "minutes", UnitFamilyName.Time, 60.0),             // 1 min = 60 s
            UnitDefinition.LinearUnit("hr", "hours", UnitFamilyName.Time, 3600.0),              // 1 hr = 3600 s
            UnitDefinition.LinearUnit("day", "days", UnitFamilyName.Time, 86400.0),             // 1 day = 86400 s

            // Area units (square inches as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("in2", "square inches", UnitFamilyName.Area, "in²"),
        UnitDefinition.LinearUnit("ft2", "square feet", UnitFamilyName.Area, 144.0, "ft²"),        // ASCII: ft2, Unicode: ft²
        UnitDefinition.LinearUnit("yd2", "square yards", UnitFamilyName.Area, 1296.0, "yd²"),      // ASCII: yd2, Unicode: yd²
        UnitDefinition.LinearUnit("acre", "acres", UnitFamilyName.Area, 6272640.0),         // 1 acre = 6,272,640 in²
        UnitDefinition.LinearUnit("m2", "square meters", UnitFamilyName.Area, 1550.0031, "m²"),   // ASCII: m2, Unicode: m²
            // Volume units (cubic inches as base) - using enhanced approach with UnitFamilyName enum!
        UnitDefinition.BaseUnit("in3", "cubic inches", UnitFamilyName.Volume, "in³"),
        UnitDefinition.LinearUnit("ft3", "cubic feet", UnitFamilyName.Volume, 1728.0, "ft³"),      // ASCII: ft3, Unicode: ft³
        UnitDefinition.LinearUnit("yd3", "cubic yards", UnitFamilyName.Volume, 46656.0, "yd³"),    // ASCII: yd3, Unicode: yd³
            UnitDefinition.LinearUnit("qt", "quarts", UnitFamilyName.Volume, 57.75),            // 1 qt = 57.75 in³
            UnitDefinition.LinearUnit("pt", "pints", UnitFamilyName.Volume, 28.875),            // 1 pt = 28.875 in³
            UnitDefinition.LinearUnit("fl oz", "fluid ounces", UnitFamilyName.Volume, 1.8046875), // 1 fl oz = 1.805 in³

            // Speed units (inches per second as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("in/s", "inches per second", UnitFamilyName.Speed),
            UnitDefinition.LinearUnit("ft/s", "feet per second", UnitFamilyName.Speed, 12.0),   // 1 ft/s = 12 in/s
            UnitDefinition.LinearUnit("ft/min", "feet per minute", UnitFamilyName.Speed, 0.2),  // 1 ft/min = 0.2 in/s
            UnitDefinition.LinearUnit("mph", "miles per hour", UnitFamilyName.Speed, 17.6),     // 1 mph = 17.6 in/s
            UnitDefinition.LinearUnit("m/s", "meters per second", UnitFamilyName.Speed, 1.0 / 0.0254), // 1 m/s = 39.37 in/s
            UnitDefinition.LinearUnit("km/h", "kilometers per hour", UnitFamilyName.Speed, 10.936), // 1 km/h = 10.936 in/s

            // Acceleration units (inches per second squared as base) - ASCII canonical with Unicode display
            UnitDefinition.BaseUnit("in/s2", "inches per second squared", UnitFamilyName.Acceleration, "in/s²"),
            UnitDefinition.LinearUnit("ft/s2", "feet per second squared", UnitFamilyName.Acceleration, 12.0, "ft/s²"),       // 1 ft/s² = 12 in/s²
            UnitDefinition.LinearUnit("m/s2", "meters per second squared", UnitFamilyName.Acceleration, 1.0/0.0254, "m/s²"), // 1 m/s² = 39.3701 in/s²
            UnitDefinition.LinearUnit("mm/s2", "millimeters per second squared", UnitFamilyName.Acceleration, 0.001/0.0254, "mm/s²"), // 1 mm/s² = 0.0393701 in/s²
            UnitDefinition.LinearUnit("gee", "standard gravity", UnitFamilyName.Acceleration, 9.80665/0.0254),               // 1 gee = 386.089 in/s² ("g" collides with grams)

            // Distance units (miles as base) - Large-scale measurements with dual family support
            UnitDefinition.BaseUnit("mi", "miles", UnitFamilyName.Distance),
            // Dual family support: Accept all Length units but convert to mi base
            UnitDefinition.LinearUnit("in", "inches", UnitFamilyName.Distance, 1.0/63360.0),     // 1 in = 1/63360 mi
            UnitDefinition.LinearUnit("ft", "feet", UnitFamilyName.Distance, 1.0/5280.0),        // 1 ft = 1/5280 mi
            UnitDefinition.LinearUnit("yd", "yards", UnitFamilyName.Distance, 1.0/1760.0),       // 1 yd = 1/1760 mi
            UnitDefinition.LinearUnit("mil", "mils", UnitFamilyName.Distance, 1.0/63360000.0),   // 1 mil in mi
            UnitDefinition.LinearUnit("m", "meters", UnitFamilyName.Distance, 0.000621371),      // 1 m = 0.000621 mi
            UnitDefinition.LinearUnit("cm", "centimeters", UnitFamilyName.Distance, 0.00000621371), // 1 cm = 6.214e-6 mi
            UnitDefinition.LinearUnit("mm", "millimeters", UnitFamilyName.Distance, 0.000000621371), // 1 mm = 6.214e-7 mi
            UnitDefinition.LinearUnit("px", "pixels", UnitFamilyName.Distance, 1.0/(96.0*63360.0)), // 1 px in mi
            // Traditional distance units
            UnitDefinition.LinearUnit("km", "kilometers", UnitFamilyName.Distance, 0.621371),    // 1 km = 0.6214 mi
            UnitDefinition.LinearUnit("nmi", "nautical miles", UnitFamilyName.Distance, 1.15078), // 1 nmi = 1.15078 mi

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

            // Pressure units (pounds per square inch as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("psi", "pounds per square inch", UnitFamilyName.Pressure),
            UnitDefinition.LinearUnit("psf", "pounds per square foot", UnitFamilyName.Pressure, 1.0/144.0), // 1 psf = 1/144 psi
            UnitDefinition.LinearUnit("ksi", "kilopounds per square inch", UnitFamilyName.Pressure, 1000.0), // 1 ksi = 1000 psi
            UnitDefinition.LinearUnit("atm", "atmospheres", UnitFamilyName.Pressure, 14.696),   // 1 atm = 14.696 psi
            UnitDefinition.LinearUnit("bar", "bars", UnitFamilyName.Pressure, 14.5038),         // 1 bar = 14.504 psi
            UnitDefinition.LinearUnit("Pa", "pascals", UnitFamilyName.Pressure, 0.000145038),   // 1 Pa = 0.000145 psi
            UnitDefinition.LinearUnit("kPa", "kilopascals", UnitFamilyName.Pressure, 0.145038), // 1 kPa = 0.145 psi

            // Energy units (foot-pounds as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("ft·lbf", "foot-pounds", UnitFamilyName.Energy),
            UnitDefinition.LinearUnit("in·lbf", "inch-pounds", UnitFamilyName.Energy, 1.0/12.0), // 1 in·lbf = 1/12 ft·lbf
            UnitDefinition.LinearUnit("BTU", "British thermal units", UnitFamilyName.Energy, 778.169), // 1 BTU = 778.169 ft·lbf
            UnitDefinition.LinearUnit("kWh", "kilowatt-hours", UnitFamilyName.Energy, 2655224.0), // 1 kWh = 2,655,224 ft·lbf
            UnitDefinition.LinearUnit("MWh", "megawatt-hours", UnitFamilyName.Energy, 2655224000.0), // 1 MWh = 1000 kWh
            UnitDefinition.LinearUnit("J", "joules", UnitFamilyName.Energy, 1.0 / (0.3048 * 4.44822)),           // 1 J = 0.7376 ft·lbf
            UnitDefinition.LinearUnit("cal", "calories", UnitFamilyName.Energy, 3.08596),        // 1 cal = 3.086 ft·lbf

            // Power units (horsepower as base) - using enhanced approach with UnitFamilyName enum!
            UnitDefinition.BaseUnit("hp", "horsepower", UnitFamilyName.Power),
            UnitDefinition.LinearUnit("ft·lbf/s", "foot-pounds per second", UnitFamilyName.Power, 1.0/550.0), // 1 ft·lbf/s = 1/550 hp
            UnitDefinition.LinearUnit("BTU/hr", "BTU per hour", UnitFamilyName.Power, 0.000393), // 1 BTU/hr = 0.000393 hp
            UnitDefinition.LinearUnit("W", "watts", UnitFamilyName.Power, 0.00134102),           // 1 W = 0.001341 hp
            UnitDefinition.LinearUnit("kW", "kilowatts", UnitFamilyName.Power, 1.34102),         // 1 kW = 1.341 hp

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
            UnitDefinition.LinearUnit("rpm", "revolutions per minute", UnitFamilyName.Frequency, 1.0/60.0), // 1 rpm = 1/60 Hz

            // Voltage units (volts as base) - same across all systems
            UnitDefinition.BaseUnit("V", "volts", UnitFamilyName.Voltage),
            UnitDefinition.LinearUnit("mV", "millivolts", UnitFamilyName.Voltage, 0.001),       // 1 mV = 0.001 V
            UnitDefinition.LinearUnit("kV", "kilovolts", UnitFamilyName.Voltage, 1000.0),       // 1 kV = 1000 V

            // Current units (amperes as base) - same across all systems
            UnitDefinition.BaseUnit("A", "amperes", UnitFamilyName.Current),
            UnitDefinition.LinearUnit("mA", "milliamperes", UnitFamilyName.Current, 0.001),     // 1 mA = 0.001 A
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
            UnitDefinition.LinearUnit("cent/hr", "cents per hour", UnitFamilyName.CostPerTime, 0.01),          // 1 cent/hr = 0.01 USD/hr

            // What a mass costs: the ton of this system is 2000 lb
            UnitDefinition.BaseUnit("USD/lb", "US Dollars per pound", UnitFamilyName.CostPerMass),
            UnitDefinition.LinearUnit("USD/ton", "US Dollars per ton", UnitFamilyName.CostPerMass, 1.0/2000.0)
        };
    }
}
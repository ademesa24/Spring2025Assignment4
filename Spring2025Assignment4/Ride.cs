using System;

namespace Spring2025Assignment4
{
    /// <summary>
    /// Represents a ride in the amusement park with validation and calculated properties.
    /// </summary>
    public class Ride
    {
        private string name;
        private int frightFactor;
        private double costToEnter;
        private int visitorsToday;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                name = value.Trim();
            }
        }

        public int FrightFactor
        {
            get => frightFactor;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException("FrightFactor must be between 0 and 100.");
                frightFactor = value;
            }
        }

        public double CostToEnter
        {
            get => costToEnter;
            set
            {
                if (value < 1.0)
                    throw new ArgumentOutOfRangeException("Cost must be at least 1.00.");
                costToEnter = value;
            }
        }

        public int VisitorsToday
        {
            get => visitorsToday;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Visitors must be 0 or more.");
                visitorsToday = value;
            }
        }

        public double PopularityScore => (FrightFactor / 10.0) * VisitorsToday;

        public string ThrillLevel
        {
            get
            {
                if (FrightFactor <= 20) return "Mild";
                if (FrightFactor <= 60) return "Exciting";
                if (FrightFactor <= 90) return "Thrilling";
                return "Extreme";
            }
        }

        public Ride() { }

        public Ride(string name, int frightFactor, double costToEnter, int visitorsToday)
        {
            Name = name;
            FrightFactor = frightFactor;
            CostToEnter = costToEnter;
            VisitorsToday = visitorsToday;
        }

        public string RideDetails()
        {
            return $"Name: {Name}\n" +
                   $"Fright Factor: {FrightFactor}\n" +
                   $"Cost to Enter: {CostToEnter:C}\n" +
                   $"Visitors Today: {VisitorsToday}\n" +
                   $"Thrill Level: {ThrillLevel}\n" +
                   $"Popularity: {PopularityScore:F1}";
        }

        public string ToCSVString()
        {
            return $"{Name},{FrightFactor},{CostToEnter},{VisitorsToday}";
        }

        public override string ToString()
        {
            return $"{Name,-20} {FrightFactor,-5} {CostToEnter,6:F2} {VisitorsToday,-5}";
        }
    }
}

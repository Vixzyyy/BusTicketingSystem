/*using System;
using System.Windows.Forms;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public static class SeatLayoutFactory
    {
        public static UserControl CreateSeatLayout(string busType)
        {
            if (busType == "Regular Mini Bus")
            {
                return new RegularMiniBus();
            }
            else if (busType == "Regular Coach")
            {
                return new RegularCoachBus();
            }
            else if (busType == "Deluxe Coach")
            {
                return new DeluxeCoachBus();
            }
            else if (busType == "Regular Tour Bus")
            {
                return new RegularTourBus();
            }
            else if (busType == "Deluxe Tour Bus")
            {
                return new DeluxeTourBus();
            }
            else
            {
                throw new ArgumentException("Unknown bus type: " + busType);
            }
        }
    }
} */

using System;
using System.Windows.Forms;
using UserInterfaceLayer.UserControls;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public abstract class SeatLayoutFactory
    {
        public abstract UserControl CreateSeatLayout();

        public static UserControl GetSeatLayout(string busType)
        {
            SeatLayoutFactory factory = busType switch
            {
                "Regular Mini Bus" => new RegularMiniBusFactory(),
                "Regular Coach" => new RegularCoachBusFactory(),
                "Deluxe Coach" => new DeluxeCoachBusFactory(),
                "Regular Tour Bus" => new RegularTourBusFactory(),
                "Deluxe Tour Bus" => new DeluxeTourBusFactory(),
                _ => throw new ArgumentException($"Unknown bus type: {busType}")
            };

            return factory.CreateSeatLayout();
        }
    }

    public class RegularMiniBusFactory : SeatLayoutFactory
    {
        public override UserControl CreateSeatLayout()
        {
            return new RegularMiniBus();
        }
    }

    public class RegularCoachBusFactory : SeatLayoutFactory
    {
        public override UserControl CreateSeatLayout()
        {
            return new RegularCoachBus();
        }
    }

    public class DeluxeCoachBusFactory : SeatLayoutFactory
    {
        public override UserControl CreateSeatLayout()
        {
            return new DeluxeCoachBus();
        }
    }

    public class RegularTourBusFactory : SeatLayoutFactory
    {
        public override UserControl CreateSeatLayout()
        {
            return new RegularTourBus();
        }
    }

    public class DeluxeTourBusFactory : SeatLayoutFactory
    {
        public override UserControl CreateSeatLayout()
        {
            return new DeluxeTourBus();
        }
    }
}



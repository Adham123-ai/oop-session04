using System;

namespace SmartDelivery
{
    #region 7 - DeliveryHelper

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            // The override that matches the object's real type runs automatically.
            shipment.PrintShipment();
            Console.WriteLine($"{shipment.ShipmentType} Printed Successfully.");
        }
    }

    #endregion
}

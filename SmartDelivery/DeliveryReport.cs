using System;

namespace SmartDelivery
{
    #region 6 - DeliveryReport

    // Works with ANY object that implements the interface (interface polymorphism).
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.ShipmentType : "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }

    #endregion
}

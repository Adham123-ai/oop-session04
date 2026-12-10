using System;

namespace SmartDelivery
{
    #region 5/6 - DeliveryCenter (Aggregation with Driver + array, indexers, dynamic binding)

    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        // Aggregation: the driver is created outside and only assigned here.
        public Driver Driver { get; set; }

        public int Count => count;

        public DeliveryCenter(int capacity = 10)
        {
            shipments = new Shipment[capacity];
            count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
                return false;

            shipments[count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        // Indexer 1: by position.
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                return shipments[index];
            }
        }

        // Indexer 2: by tracking code.
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                return null;
            }
        }

        // Dynamic binding: one call, the real object's override runs.
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
                shipments[i].PrintShipment();
            }
        }

        // 7 (A04) - Interface polymorphism: loops through shipments using ITrackable.
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }

    #endregion
}

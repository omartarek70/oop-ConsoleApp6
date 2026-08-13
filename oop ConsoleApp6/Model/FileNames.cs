using System;
using System.Collections.Generic;
using System.Text;

namespace oop_ConsoleApp6.Model
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;

      
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;
                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;
                shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (var shipment in shipments)
                {
                    if (shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false; 
        }
    }
}

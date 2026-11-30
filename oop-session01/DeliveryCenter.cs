using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    internal struct DeliveryCenter
    {
        
            // Private Shipment Array
            private Shipment[] shipments;

            // Constructor
            public DeliveryCenter()
            {
                shipments = new Shipment[10];
            }

            // 1. Integer Indexer
            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        return shipments[index];
                    }

                    return default;
                }

                set
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        shipments[index] = value;
                    }
                }
            }

            // 2. String Indexer
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }

                    return default;
                }
            }

            // 3. AddShipment Method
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



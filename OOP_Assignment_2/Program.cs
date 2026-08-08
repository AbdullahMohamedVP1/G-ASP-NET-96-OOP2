namespace OOP_Assignment_2
{
    //from assignment 1 with alittle changes
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buldingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buldingNumber;
        }
        public string GetFullAddress()
        {
            return $"city: {City}, street: {Street}, building: {BuildingNumber}";
        }
    }
    public class Customer
    {
        public string Name;
    }

    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        //readonly from outside struct
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        //read and write with validation  زي ما هو
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        //نفس الكلام زي ما هو
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        //public get and private set
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0) { deliveryFee = value; }
            }
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public virtual string ShipmentType => "Shipment";

        //اول كونستراكتور يستقبل trackingcode فقط
        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress("Cairo", "Unknown", 0);
        }

        //Constructor ثاني يستقبل كل القيم
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            Destination = destination;
        }

        // ميثود مطلوبه فالسؤال السادس
        //updates the fee only when newFee is greater than 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // ثاني ميثود مطلوبه تطبع كل البيانات 
        public virtual void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public Shipment() : this("Unknown")
        {
        }
    }

    public class StandardShipment : Shipment
    {
        public override string ShipmentType => "Standard Shipment";
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) // دي constructor chain
        {
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal extraFee; // متنساش محتاجينوا تحت
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
            
        }
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
            {
            ExtraFee = extraFee;
            }

        public override decimal EstimatedCost // override علشان نضيف اكسترا فيي
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }

        }
        public override string ShipmentType => "Express Shipment";

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set{
                if (!string.IsNullOrWhiteSpace(value)) // لازم نتاكد انو مش فاضي
                    destinationCountry = value;
            }
        }
        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set{
                if (value >= 0)
                    customsFee = value;
            }
        }
        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
            {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override string ShipmentType => "International Shipment";

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
    internal class DeliveryCenter
        {
        public string CenterName { get; set; }
        private Shipment[] shipments;

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
            }


            // اندكسر نوعوا int
            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length) // لو رقم المستخدم صحيح وداخل جدود الاراي
                        return shipments[index];

                    return default;
                }

                set
                {
                    if (index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }


            // String
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                            return shipments[i];
                        }
                    }

                    return default;
                }
            }


            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                if (shipments[i] == null)
                {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
        public bool RemoveShipment(string trackingCode) //تبحث عن Shipment باستخدام TrackingCode، ولو لقيته تمسحه وترجع true.
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine(new string('=', 50));

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine();
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine(new string('-', 50));
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What is the difference between a class and a struct?
            //class is a reference type while struct is a value type & class supports inheritance while struct doesn't

            //b) Why are classes more suitable than structs for large applications?
            //because they support inheritance polymorphism encapsulation and relationships between objects

            #endregion

            #region Question2
            //a) Which class is the parent class?
            //sol: Shipment is the parent class

            //b) Which class is the child class?
            //sol: ExpressShipment is the child class

            //c) What members are inherited by ExpressShipment?
            //sol: ExpressShipment inherits the TrackingNumber from Shipment

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //sol: Inheritance avoids code duplication and make it easy to maintain
            #endregion

            //Finally in Main

            DeliveryCenter center = new DeliveryCenter();
            Console.Write("Enter Delivery Center Name: ");
            center.CenterName = Console.ReadLine();

            Console.WriteLine();

            // Standard Shipment
            Console.WriteLine("Enter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(
                    standardCity,
                    standardStreet,
                    standardBuildingNumber);

            StandardShipment standardShipment =
                new StandardShipment(
                    standardTrackingCode,
                    standardDescription,
                    standardWeight,
                    standardDeliveryFee,
                    standardAddress);

            // Express Shipment

            Console.WriteLine("\nEnter Express Shipment Data:");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuildingNumber);

            ExpressShipment expressShipment =
                new ExpressShipment(
                    expressTrackingCode,
                    expressDescription,
                    expressWeight,
                    expressDeliveryFee,
                    expressAddress,
                    extraFee);

            // International Shipment

            Console.WriteLine("\nEnter International Shipment Data:");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuildingNumber);

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalDeliveryFee,
                    internationalAddress,
                    destinationCountry,
                    customsFee);

            // Add Shipments

            if (center.AddShipment(standardShipment))
                Console.WriteLine("\nShipment Added Successfully.");

            if (center.AddShipment(expressShipment))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(internationalShipment))
                Console.WriteLine("Shipment Added Successfully.");


            // Print All Shipments

            Console.WriteLine();
            center.PrintAllShipments();


            // Search

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment Not Found.");
            }


            // Remove

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("\nShipment Removed Successfully.");
            else
                Console.WriteLine("\nShipment Not Found.");


            // Remaining Shipments

            Console.WriteLine("\nRemaining Shipments");
            Console.WriteLine();

            center.PrintAllShipments();

        }
    }
}

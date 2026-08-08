namespace OOP_Assignment_2
{
    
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
        }
    }
}

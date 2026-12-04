namespace InventoryOOP
{
    public class GeneralProduct : Product
    {
        public GeneralProduct(string id, string name,
            decimal price, int quantity)
            : base(id, name, price, quantity)
        {
        }

        public override string Type
        {
            get { return "General"; }
        }
    }
}
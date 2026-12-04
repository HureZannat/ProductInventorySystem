using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

namespace InventoryOOP
{
    public class Inventory
    {
        public BindingList<Product> Items { get; set; }

        public Inventory()
        {
            Items = new BindingList<Product>();
            LoadProducts();
        }

        // Load products from database
        public void LoadProducts()
        {
            Items.Clear();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Products";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["Id"].ToString();
                        string name = reader["Name"].ToString();
                        decimal price = Convert.ToDecimal(reader["Price"]);
                        int quantity = Convert.ToInt32(reader["Quantity"]);
                        string type = reader["ProductType"].ToString();

                        Product product;

                        if (type == "Perishable")
                        {
                            DateTime expiryDate = Convert.ToDateTime(
                                reader["ExpiryDate"]
                            );

                            product = new PerishableProduct(
                                id, name, price, quantity, expiryDate
                            );
                        }
                        else
                        {
                            product = new GeneralProduct(
                                id, name, price, quantity
                            );
                        }

                        Items.Add(product);
                    }
                }
            }
        }

        // Add product
        public void Add(Product product)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                string checkQuery =
                    "SELECT COUNT(*) FROM Products WHERE Id = @Id";

                using (SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@Id", product.Id);

                    int count = Convert.ToInt32(
                        checkCmd.ExecuteScalar()
                    );

                    if (count > 0)
                    {
                        throw new Exception(
                            "This Product ID already exists. Please use another ID."
                        );
                    }
                }

                string query = @"
                    INSERT INTO Products
                    (Id, Name, Price, Quantity, ProductType, ExpiryDate)
                    VALUES
                    (@Id, @Name, @Price, @Quantity, @ProductType, @ExpiryDate)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SetParameters(cmd, product);
                    cmd.ExecuteNonQuery();
                }
            }

            Items.Add(product);
        }

        // Update product
        public void Update(Product product)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                string query = @"
                    UPDATE Products SET
                    Name = @Name,
                    Price = @Price,
                    Quantity = @Quantity,
                    ProductType = @ProductType,
                    ExpiryDate = @ExpiryDate
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SetParameters(cmd, product);

                    int result = cmd.ExecuteNonQuery();

                    if (result == 0)
                    {
                        throw new Exception("Product not found.");
                    }
                }
            }

            for (int i = 0; i < Items.Count; i++)
            {
                if (Items[i].Id == product.Id)
                {
                    Items[i] = product;
                    break;
                }
            }
        }

        // Delete product
        public void Remove(string id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                string query =
                    "DELETE FROM Products WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result == 0)
                    {
                        throw new Exception("Product not found.");
                    }
                }
            }

            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (Items[i].Id == id)
                {
                    Items.RemoveAt(i);
                    break;
                }
            }
        }

        // Calculate total inventory value
        public decimal TotalValue
        {
            get
            {
                decimal total = 0;

                foreach (Product product in Items)
                {
                    total += product.StockValue;
                }

                return total;
            }
        }

        // Set SQL parameters
        private void SetParameters(
            SqlCommand cmd, Product product)
        {
            cmd.Parameters.AddWithValue("@Id", product.Id);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

            string productType =
                product is PerishableProduct
                ? "Perishable"
                : "General";

            cmd.Parameters.AddWithValue(
                "@ProductType", productType
            );

            if (product is PerishableProduct)
            {
                PerishableProduct p =
                    (PerishableProduct)product;

                cmd.Parameters.Add(
                    "@ExpiryDate", SqlDbType.Date
                ).Value = p.ExpiryDate;
            }
            else
            {
                cmd.Parameters.Add(
                    "@ExpiryDate", SqlDbType.Date
                ).Value = DBNull.Value;
            }
        }
    }
}
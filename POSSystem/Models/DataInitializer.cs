using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Models
{
    public static class DataInitializer
    {
        // 1. العملاء
        public static List<Customer> GetCustomers()
        {
            return new List<Customer>
            {
                new Customer { CustomerId = 1, CustomerName = "عميل نقدي", PhoneNumber = "0000000000" },
                new Customer { CustomerId = 2, CustomerName = "أحمد محمد", PhoneNumber = "0512345678" },
                new Customer { CustomerId = 3, CustomerName = "شركة الأمل", PhoneNumber = "0576543210" },
                new Customer { CustomerId = 4, CustomerName = "سالم عبدالله", PhoneNumber = "0551234567" }
            };
        }

        // 2. الصناديق
        public static List<string> GetPaymentMethods()
        {
            return new List<string>
            {
                "الصندوق النقدي",
                "البنك الأهلي",
                "البنك الرياض",
                "دفع آجل"
            };
        }

        // 3. المواقع
        public static List<Location> GetLocations()
        {
            return new List<Location>
            {
                new Location { LocationId = 1, LocationName = "الرف الأمامي", ForeignName = "Front Shelf" },
                new Location { LocationId = 2, LocationName = "المستودع الرئيسي", ForeignName = "Main Warehouse" },
                new Location { LocationId = 3, LocationName = "الرف الخلفي", ForeignName = "Back Shelf" }
            };
        }

        // 4. الوحدات
        public static List<Unit> GetUnits()
        {
            return new List<Unit>
            {
                new Unit { UnitId = 1, UnitName = "كرتون", ForeignName = "Carton" },
                new Unit { UnitId = 2, UnitName = "علبة", ForeignName = "Box" },
                new Unit { UnitId = 3, UnitName = "حبة", ForeignName = "Piece" },
                new Unit { UnitId = 4, UnitName = "كيلو", ForeignName = "Kilo" }
            };
        }

        // 5. الأصناف مع وحداتها (النقطة المهمة)
        public static List<Product> GetProducts()
        {
            var products = new List<Product>();

            // صنف 1
            var product1 = new Product
            {
                ProductId = 1,
                ProductName = "أرز بسمتي",
                ForeignName = "Basmati Rice",
                ProductType = 1, // صنف
                LocationId = 1,
                ProductUnits = new List<ProductUnit>()
            };

            product1.ProductUnits.Add(new ProductUnit
            {
                ProductId = 1,
                UnitId = 1,
                UnitSequence = 1,
                UnitType = 1, // رئيسي
                Packing = 1,
                CostPrice = 20.0m,
                SalePrice = 25.0m,
                Barcode = "625100000001"
            });

            product1.ProductUnits.Add(new ProductUnit
            {
                ProductId = 1,
                UnitId = 4,
                UnitSequence = 2,
                UnitType = 0, // فرعي
                Packing = 0.5m,
                CostPrice = 10.0m,
                SalePrice = 12.5m,
                Barcode = "625100000002"
            });

            // صنف 2
            var product2 = new Product
            {
                ProductId = 2,
                ProductName = "سكر",
                ForeignName = "Sugar",
                ProductType = 1,
                LocationId = 2,
                ProductUnits = new List<ProductUnit>()
            };

            product2.ProductUnits.Add(new ProductUnit
            {
                ProductId = 2,
                UnitId = 4,
                UnitSequence = 1,
                UnitType = 1,
                Packing = 1,
                CostPrice = 3.0m,
                SalePrice = 4.0m,
                Barcode = "625100000003"
            });

            products.Add(product1);
            products.Add(product2);

            return products;
        }

        // 6. الفروع
        public static List<Branch> GetBranches()
        {
            return new List<Branch>
            {
                new Branch
                {
                    BranchId = 1,
                    BranchName = "الفرع الرئيسي",
                    ForeignName = "Main Branch",
                    Address = "الرياض - شارع الملك فهد",
                    PhoneNumber = "0112345678"
                }
            };
        }

        // 7. المستودعات
        public static List<Warehouse> GetWarehouses()
        {
            return new List<Warehouse>
            {
                new Warehouse
                {
                    WarehouseId = 1,
                    WarehouseName = "المستودع الرئيسي",
                    ForeignName = "Main Warehouse"
                }
            };
        }
    }
}

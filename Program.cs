using System;

namespace FoodDeliverySystem
{
    public delegate decimal PriceCalculationHandler(decimal price, decimal rate);

    public class Customer
    {
        public string Name { get; set; }
        public int TotalOrders { get; set; }
    }

    public class OrderEventArgs : EventArgs
    {
        public string OrderDetails { get; set; }
        public decimal FinalPrice { get; set; }
    }

    public class FoodDeliveryService
    {
        public event EventHandler<OrderEventArgs> OrderCompleted;
        public Action<string> NotificationChannel;

        protected virtual void OnOrderCompleted(string details, decimal price)
        {
            OrderCompleted?.Invoke(this, new OrderEventArgs { OrderDetails = details, FinalPrice = price });
        }

        public void ProcessOrder(Customer customer, string foodItem, decimal basePrice)
        {
            Console.WriteLine($"\n--- Processing Order for {customer.Name} ---");
            Predicate<Customer> isVip = c => c.TotalOrders > 20;
            Func<decimal, decimal, decimal> calculateTax = (price, taxRate) => price + (price * taxRate);
            Func<decimal, decimal, decimal> applyDiscount = (price, discountRate) => price - (price * discountRate);

            decimal finalPrice = calculateTax(basePrice, 0.14m);

            if (isVip(customer))
            {
                Console.WriteLine("VIP Customer Detected! Applying 10% discount.");
                finalPrice = applyDiscount(finalPrice, 0.10m); 
            }

            Console.WriteLine($"Base Price: {basePrice} EGP | Final Price (after Tax/Discount): {finalPrice} EGP");
            OnOrderCompleted($"{foodItem} Order", finalPrice);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            FoodDeliveryService deliveryService = new FoodDeliveryService();
            deliveryService.NotificationChannel += SendEmail;
            deliveryService.NotificationChannel += SendSMS;
            deliveryService.NotificationChannel += LogNotification;
            deliveryService.OrderCompleted += UpdateDashboard;
            deliveryService.OrderCompleted += (sender, e) => Console.WriteLine($"[Event Log] Order for {e.OrderDetails} completed with total: {e.FinalPrice} EGP");

            Customer vipCustomer = new Customer { Name = "Ahmed", TotalOrders = 25 };
            Customer regularCustomer = new Customer { Name = "Ali", TotalOrders = 5 };

            deliveryService.ProcessOrder(vipCustomer, "Super Pizza-Combo", 200);
            deliveryService.NotificationChannel?.Invoke("Your order has been prepared!");

            Console.WriteLine("\n--- Unsubscribing SMS Notifications ---");
            deliveryService.NotificationChannel -= SendSMS;

            deliveryService.ProcessOrder(regularCustomer, "Burger King Meal", 150);
            deliveryService.NotificationChannel?.Invoke("Your order is on the way!");

            // --- تشغيل نظام الشركة (Task 2) ---
            Console.WriteLine("\n====================================");
            Console.WriteLine("--- Company Management System ---");
            Console.WriteLine("====================================");

            CompanyManagementSystem.HRService hr = new CompanyManagementSystem.HRService();
            
            // الاشتراك في الحدث (Event Subscription)
            hr.VacationRequested += (empName, days) => 
                Console.WriteLine($"[Notification]: {empName} has successfully taken {days} days off.");

            CompanyManagementSystem.Employee emp1 = new CompanyManagementSystem.Employee { Id = 101, Name = "Osama", BaseSalary = 8000 };
            CompanyManagementSystem.Manager mgr1 = new CompanyManagementSystem.Manager { Id = 102, Name = "Sherif", BaseSalary = 15000, Bonus = 3000 };

            Console.WriteLine($"{emp1.Name}'s Net Salary: {emp1.CalculateNetSalary()} EGP");
            Console.WriteLine($"{mgr1.Name}'s Net Salary: {mgr1.CalculateNetSalary()} EGP");

            // طلب إجازة
            hr.RequestVacation(emp1, 5);
            hr.RequestVacation(emp1, 20); // هيجيب تحذير إن الرصيد مش كفاية
        }

        static void SendEmail(string msg) => Console.WriteLine($"[Email Sent]: {msg}");
        static void SendSMS(string msg) => Console.WriteLine($"[SMS Sent]: {msg}");
        static void LogNotification(string msg) => Console.WriteLine($"[System Log]: {msg}");
        static void UpdateDashboard(object sender, OrderEventArgs e) => Console.WriteLine($"[Dashboard Updated]: Live feed showing completed order ({e.OrderDetails}).");
    }
}

namespace CompanyManagementSystem
{
    // 1. كلاس الموظف الأساسي
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BaseSalary { get; set; }
        public int VacationDaysLeft { get; set; } = 21; // الرصيد الافتراضي

        public virtual decimal CalculateNetSalary()
        {
            return BaseSalary; // الرواتب الأساسية بدون إضافات
        }
    }

    // 2. كلاس مدير القسم (يرث من الموظف ولديه بونص)
    public class Manager : Employee
    {
        public decimal Bonus { get; set; }

        public override decimal CalculateNetSalary()
        {
            return BaseSalary + Bonus;
        }
    }

    // 3. خدمة إدارة الإجازات والرواتب (Decoupled Service)
    public class HRService
    {
        // حدث يشتغل لما موظف يطلب إجازة
        public event Action<string, int> VacationRequested;

        public void RequestVacation(Employee emp, int days)
        {
            if (emp.VacationDaysLeft >= days)
            {
                emp.VacationDaysLeft -= days;
                VacationRequested?.Invoke(emp.Name, days);
            }
            else
            {
                Console.WriteLine($"[HR Alert]: Request denied for {emp.Name}. Not enough vacation days left (Available: {emp.VacationDaysLeft}).");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using DataAccessLayer.Repositories.Interfaces;

namespace DataAccessLayer.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        //Singleton Pattern
        private static CustomerRepository instance = null;
        private static readonly object instanceLock = new object();
        private CustomerRepository() { }
        public static CustomerRepository Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new CustomerRepository();
                    }
                    return instance;
                }
            }
        }
        public List<Customer> GetCustomers()
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.Customers.Where(c => c.CustomerStatus == 1).ToList();
            }
        }

        public Customer GetCustomerById(int id)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.Customers.Find(id);
            }
        }
        public Customer GetCustomerByEmail(string email)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.Customers.FirstOrDefault(c => c.EmailAddress.Equals(email));
            }
        }

        public void AddCustomer(Customer customer)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                customer.CustomerStatus = 1;
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                context.Customers.Update(customer);
                context.SaveChanges();
            }
        }

        public void DeleteCustomer(int id)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                Customer customer = GetCustomerById(id);
                if (customer != null)
                {
                    customer.CustomerStatus = 2;
                    context.Customers.Update(customer);
                    context.SaveChanges();
                }
            }
        }
    }
}

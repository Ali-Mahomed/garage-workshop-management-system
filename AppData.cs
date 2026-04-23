using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public static class AppData
    {
        public static List<Customer> Customers { get; } = new List<Customer>();
        public static List<Part> Parts { get; } = new List<Part>();
        public static List<RepairJob> Jobs { get; } = new List<RepairJob>();

        private static readonly string DataFolderPath = Path.Combine(Application.StartupPath, "Data");
        private static readonly string CustomersFilePath = Path.Combine(DataFolderPath, "customers.csv");
        private static readonly string PartsFilePath = Path.Combine(DataFolderPath, "parts.csv");
        private static readonly string JobsFilePath = Path.Combine(DataFolderPath, "jobs.csv");

        public static void LoadAllData()
        {
            EnsureDataFilesExist();
            LoadCustomers();
            LoadParts();
            LoadJobs();
        }

        private static void EnsureDataFilesExist()
        {
            try
            {
                if (!Directory.Exists(DataFolderPath))
                {
                    Directory.CreateDirectory(DataFolderPath);
                }

                if (!File.Exists(CustomersFilePath))
                {
                    File.WriteAllLines(CustomersFilePath, new[]
                    {
                        "CustomerId,FullName,PhoneNumber,Email,Address,VehicleRegistration,VehicleMake,VehicleModel,VehicleYear",
                        "C001,John Smith,0821234567,john@example.com,12 Oak Street,ABC123GP,Toyota,Corolla,2018"
                    });
                }

                if (!File.Exists(PartsFilePath))
                {
                    File.WriteAllLines(PartsFilePath, new[]
                    {
                        "PartId,PartName,Category,QuantityInStock,UnitPrice",
                        "P001,Oil Filter,Engine,20,85.50"
                    });
                }

                if (!File.Exists(JobsFilePath))
                {
                    File.WriteAllLines(JobsFilePath, new[]
                    {
                        "JobId,CustomerId,VehicleRegistration,JobDescription,LabourCost,PartsCost,Status,TotalCost,PartIdUsed,QuantityUsed",
                        "J001,C001,ABC123GP,Standard service,650.00,85.50,Completed,735.50,P001,1"
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating data files: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void LoadCustomers()
        {
            Customers.Clear();
            try
            {
                string[] lines = File.ReadAllLines(CustomersFilePath);
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                    {
                        continue;
                    }

                    string[] fields = lines[i].Split(',');
                    if (fields.Length < 9)
                    {
                        continue;
                    }

                    int vehicleYear;
                    int.TryParse(fields[8], out vehicleYear);

                    Customers.Add(new Customer
                    {
                        CustomerId = fields[0],
                        FullName = fields[1],
                        PhoneNumber = fields[2],
                        Email = fields[3],
                        Address = fields[4],
                        VehicleRegistration = fields[5],
                        VehicleMake = fields[6],
                        VehicleModel = fields[7],
                        VehicleYear = vehicleYear
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void SaveCustomers()
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "CustomerId,FullName,PhoneNumber,Email,Address,VehicleRegistration,VehicleMake,VehicleModel,VehicleYear"
                };

                foreach (Customer customer in Customers)
                {
                    lines.Add(string.Join(",",
                        customer.CustomerId,
                        customer.FullName,
                        customer.PhoneNumber,
                        customer.Email,
                        customer.Address,
                        customer.VehicleRegistration,
                        customer.VehicleMake,
                        customer.VehicleModel,
                        customer.VehicleYear));
                }

                File.WriteAllLines(CustomersFilePath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving customers: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void LoadParts()
        {
            Parts.Clear();
            try
            {
                string[] lines = File.ReadAllLines(PartsFilePath);
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                    {
                        continue;
                    }

                    string[] fields = lines[i].Split(',');
                    if (fields.Length < 5)
                    {
                        continue;
                    }

                    int quantity;
                    int.TryParse(fields[3], out quantity);
                    decimal price;
                    decimal.TryParse(fields[4], NumberStyles.Any, CultureInfo.InvariantCulture, out price);

                    Parts.Add(new Part
                    {
                        PartId = fields[0],
                        PartName = fields[1],
                        Category = fields[2],
                        QuantityInStock = quantity,
                        UnitPrice = price
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading parts: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void SaveParts()
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "PartId,PartName,Category,QuantityInStock,UnitPrice"
                };

                foreach (Part part in Parts)
                {
                    lines.Add(string.Join(",",
                        part.PartId,
                        part.PartName,
                        part.Category,
                        part.QuantityInStock,
                        part.UnitPrice.ToString(CultureInfo.InvariantCulture)));
                }

                File.WriteAllLines(PartsFilePath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving parts: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void LoadJobs()
        {
            Jobs.Clear();
            try
            {
                string[] lines = File.ReadAllLines(JobsFilePath);
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                    {
                        continue;
                    }

                    string[] fields = lines[i].Split(',');
                    if (fields.Length < 10)
                    {
                        continue;
                    }

                    decimal labourCost;
                    decimal.TryParse(fields[4], NumberStyles.Any, CultureInfo.InvariantCulture, out labourCost);
                    decimal partsCost;
                    decimal.TryParse(fields[5], NumberStyles.Any, CultureInfo.InvariantCulture, out partsCost);
                    decimal totalCost;
                    decimal.TryParse(fields[7], NumberStyles.Any, CultureInfo.InvariantCulture, out totalCost);
                    int quantityUsed;
                    int.TryParse(fields[9], out quantityUsed);

                    Jobs.Add(new RepairJob
                    {
                        JobId = fields[0],
                        CustomerId = fields[1],
                        VehicleRegistration = fields[2],
                        JobDescription = fields[3],
                        LabourCost = labourCost,
                        PartsCost = partsCost,
                        Status = fields[6],
                        TotalCost = totalCost,
                        PartIdUsed = fields[8],
                        QuantityUsed = quantityUsed
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading jobs: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void SaveJobs()
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "JobId,CustomerId,VehicleRegistration,JobDescription,LabourCost,PartsCost,Status,TotalCost,PartIdUsed,QuantityUsed"
                };

                foreach (RepairJob job in Jobs)
                {
                    lines.Add(string.Join(",",
                        job.JobId,
                        job.CustomerId,
                        job.VehicleRegistration,
                        job.JobDescription,
                        job.LabourCost.ToString(CultureInfo.InvariantCulture),
                        job.PartsCost.ToString(CultureInfo.InvariantCulture),
                        job.Status,
                        job.TotalCost.ToString(CultureInfo.InvariantCulture),
                        job.PartIdUsed,
                        job.QuantityUsed));
                }

                File.WriteAllLines(JobsFilePath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving jobs: " + ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string GenerateNextId(string prefix, IEnumerable<string> existingIds)
        {
            int highestNumber = 0;
            foreach (string id in existingIds)
            {
                if (!string.IsNullOrWhiteSpace(id) && id.StartsWith(prefix) && id.Length > prefix.Length)
                {
                    int number;
                    if (int.TryParse(id.Substring(prefix.Length), out number))
                    {
                        if (number > highestNumber)
                        {
                            highestNumber = number;
                        }
                    }
                }
            }

            return prefix + (highestNumber + 1).ToString("000");
        }

        public static void SaveAllData()
        {
            SaveCustomers();
            SaveParts();
            SaveJobs();
        }

        public static Customer FindCustomerById(string customerId)
        {
            foreach (Customer customer in Customers)
            {
                if (string.Equals(customer.CustomerId, customerId, StringComparison.OrdinalIgnoreCase))
                {
                    return customer;
                }
            }

            return null;
        }
    }
}

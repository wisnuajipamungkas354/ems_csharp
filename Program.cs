List<Employee> employees = new List<Employee>();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== EMPLOYEE MANAGEMENT SYSTEM ===");

    Console.WriteLine("1. Tampilkan Karyawan");
    Console.WriteLine("2. Tambah Karyawan");
    Console.WriteLine("3. Ubah Karyawan");
    Console.WriteLine("4. Hapus Karyawan");
    Console.WriteLine("5. Keluar"); 

    Console.WriteLine("\nPilih Menu: ");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            Console.WriteLine("\n--- List Karyawan ---");
            Console.WriteLine($"Total: {employees.Count}");
            if (employees.Count < 1)
            {
                Console.WriteLine("Belum ada data karyawan.");
            }
            else
            {
                foreach(Employee employee in employees)
                {
                    Console.WriteLine($"{employee.Id} - {employee.Name} - {employee.Age} - {employee.Salary}");
                }
            }
  
            break;
        case "2":
            Console.WriteLine("\n--- Tambah Karyawan ---");

            Console.WriteLine("Masukkan ID: ");
            int Id = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Masukkan Nama: ");
            string Name = Console.ReadLine() ?? "";

            Console.WriteLine("Masukkan Umur: ");
            int Age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Masukkan Gaji: ");
            decimal Salary = Convert.ToDecimal(Console.ReadLine());

            employees.Add(new Employee(Id, Name, Age, Salary));
            break;
        case "3":
            Console.WriteLine("\n--- Ubah Karyawan ---");
            Console.WriteLine("Masukkan ID Karyawan: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            Employee? result = employees.Find(e => e.Id == searchId);

            if(result != null)
            {
                result.ShowInformation();

                Console.WriteLine("Apa yang ingin kamu ubah?");
                Console.WriteLine("1. Name");
                Console.WriteLine("2. Age");
                Console.WriteLine("3. Sallary");
                Console.WriteLine("4. Kembali ke Main Menu");
                string ubahChoice = Console.ReadLine() ?? "";
                
                switch (ubahChoice)
                {
                    case "1":
                        Console.WriteLine("Masukkan Nama");
                        string name = Console.ReadLine() ?? "";

                        result.Name = name;
                        break;
                    case "2":
                        Console.WriteLine("Masukkan Umur");
                        int age = Convert.ToInt32(Console.ReadLine());

                            result.Age = age;
                        break;
                    case "3":
                        Console.WriteLine("Masukkan Gaji");
                        decimal salary = Convert.ToDecimal(Console.ReadLine());
                        result.Salary = salary;
                    
                        break;
                    default:
                        break;
                }
            }
            else
            {
                Console.WriteLine("Karyawan tidak ditemukan.");
            }

            break;
        case "4":
            Console.WriteLine("\n--- Hapus Karyawan ---");
            Console.WriteLine("Masukkan ID Karyawan: ");
            int searchIdRemove = Convert.ToInt32(Console.ReadLine());

            Employee? resultItem = employees.Find(e => e.Id == searchIdRemove);

            if(resultItem is not null)
            {
                employees.Remove(resultItem);
            }
            else
            {
                Console.WriteLine("Karyawan tidak ditemukan.");
            }
            break;
        case "5":
            Console.WriteLine("\nProgram Selesai.");
            isRunning = false;
            break;
        default:
            Console.WriteLine("\nPilih menu yang tersedia.");
            break;
    }
}

// Employee employee = new Employee(
//     1,
//     "Wisnu",
//     24,
//     6500000
// );

// employee.ShowInformation();

// employee.Name = "Aji";
// employee.Salary = 8500000;
// employee.ShowInformation();
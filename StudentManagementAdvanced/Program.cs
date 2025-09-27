namespace StudentManagementAdvanced
{
    // Lớp SinhVien
    public class SinhVien
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double GPA { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, GPA: {GPA}";
        }
    }

    // Generic Repository
    public class Repository<T>
    {
        private List<T> items = new();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public List<T> Find(Func<T, bool> predicate)
        {
            return items.Where(predicate).ToList();
        }
    }

    class Program
    {
        // Delegate để hiển thị danh sách
        public delegate void DisplayList<T>(List<T> list);

        static void Main(string[] _)
        {
            Repository<SinhVien> repo = new Repository<SinhVien>();

            // Thêm dữ liệu mẫu
            repo.Add(new SinhVien { Id = 1, Name = "Nguyen Van A", GPA = 8.5 });
            repo.Add(new SinhVien { Id = 2, Name = "Tran Thi B", GPA = 7.2 });
            repo.Add(new SinhVien { Id = 3, Name = "Le Van C", GPA = 9.0 });

            DisplayList<SinhVien> display = DisplayStudents;

            while (true)
            {
                Console.WriteLine("\n--- Quản lý Sinh viên ---");
                Console.WriteLine("1. Hiển thị danh sách");
                Console.WriteLine("2. Thêm sinh viên");
                Console.WriteLine("3. Sửa sinh viên");
                Console.WriteLine("4. Xóa sinh viên");
                Console.WriteLine("5. Tìm sinh viên theo tên");
                Console.WriteLine("6. Sắp xếp sinh viên theo GPA");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        display(repo.GetAll());
                        break;

                    case "2":
                        AddStudent(repo);
                        break;

                    case "3":
                        EditStudent(repo);
                        break;

                    case "4":
                        DeleteStudent(repo);
                        break;

                    case "5":
                        SearchStudent(repo, display);
                        break;

                    case "6":
                        SortStudent(repo, display);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Chức năng không hợp lệ!");
                        break;
                }
            }
        }

        static void DisplayStudents(List<SinhVien> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Danh sách rỗng!");
                return;
            }
            foreach (var sv in students)
            {
                Console.WriteLine(sv);
            }
        }

        static void AddStudent(Repository<SinhVien> repo)
        {
            Console.Write("Nhập ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nhập tên: ");
            string name = Console.ReadLine();
            Console.Write("Nhập GPA: ");
            double gpa = double.Parse(Console.ReadLine());

            repo.Add(new SinhVien { Id = id, Name = name, GPA = gpa });
            Console.WriteLine("Thêm sinh viên thành công!");
        }

        static void EditStudent(Repository<SinhVien> repo)
        {
            Console.Write("Nhập ID sinh viên cần sửa: ");
            int id = int.Parse(Console.ReadLine());
            var student = repo.Find(sv => sv.Id == id).FirstOrDefault();
            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên!");
                return;
            }

            Console.Write("Nhập tên mới (để trống nếu giữ nguyên): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrEmpty(name))
                student.Name = name;

            Console.Write("Nhập GPA mới (để trống nếu giữ nguyên): ");
            string gpaInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(gpaInput))
                student.GPA = double.Parse(gpaInput);

            Console.WriteLine("Cập nhật thành công!");
        }

        static void DeleteStudent(Repository<SinhVien> repo)
        {
            Console.Write("Nhập ID sinh viên cần xóa: ");
            int id = int.Parse(Console.ReadLine());
            var student = repo.Find(sv => sv.Id == id).FirstOrDefault();
            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên!");
                return;
            }
            repo.Remove(student);
            Console.WriteLine("Xóa sinh viên thành công!");
        }

        static void SearchStudent(Repository<SinhVien> repo, DisplayList<SinhVien> display)
        {
            Console.Write("Nhập tên sinh viên cần tìm: ");
            string name = Console.ReadLine();
            var results = repo.Find(sv => sv.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            display(results);
        }

        static void SortStudent(Repository<SinhVien> repo, DisplayList<SinhVien> display)
        {
            Console.WriteLine("1. Sắp xếp theo GPA tăng dần");
            Console.WriteLine("2. Sắp xếp theo GPA giảm dần");
            Console.Write("Chọn: ");
            string option = Console.ReadLine();

            List<SinhVien> sortedList = option switch
            {
                "1" => repo.GetAll().OrderBy(sv => sv.GPA).ToList(),
                "2" => repo.GetAll().OrderByDescending(sv => sv.GPA).ToList(),
                _ => repo.GetAll()
            };

            display(sortedList);
        }
    }
}

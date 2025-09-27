namespace ContactList
{
    public class Contact
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }

    internal class Program
    {
        static int NhapSo(string message)
        {
            Console.WriteLine(message);
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("Xin nhập lại số hợp lệ");
                }
            }
        }

        static void Main(string[] _)
        {
            List<Contact> contacts = new();

            while (true)
            {
                Console.WriteLine("---------------------------Menu-----------------------");
                Console.WriteLine("0. Danh sách liên hệ");
                Console.WriteLine("1. Thêm liên hệ");
                Console.WriteLine("2. Sửa liên hệ");
                Console.WriteLine("3. Xóa liên hệ");
                Console.WriteLine("4. Thoát ứng dụng");
                Console.WriteLine("------------------------------------------------------");

                int choice = NhapSo("Xin nhập vào lựa chọn của bạn: ");
                if (choice == 4) break;

                switch (choice)
                {
                    case 0:
                        if (contacts.Count == 0)
                        {
                            Console.WriteLine("Danh sách liên hệ trống!");
                        }
                        else
                        {
                            Console.WriteLine("Danh sách liên hệ:");
                            foreach (var contact in contacts)
                            {
                                Console.WriteLine($"Id: {contact.Id}, Tên: {contact.Name}, Email: {contact.Email}, Số điện thoại: {contact.PhoneNumber}");
                            }
                        }
                        break;

                    case 1:
                        Contact newContact = new();
                        newContact.Id = NhapSo("Id là: ");
                        Console.Write("Tên là: ");
                        newContact.Name = Console.ReadLine();
                        Console.Write("Email là: ");
                        newContact.Email = Console.ReadLine();
                        Console.Write("Số điện thoại là: ");
                        newContact.PhoneNumber = Console.ReadLine();
                        contacts.Add(newContact);
                        Console.WriteLine("Thêm liên hệ thành công!");
                        break;

                    case 2:
                        int editId = NhapSo("Nhập Id của liên hệ muốn sửa: ");
                        var contactToEdit = contacts.FirstOrDefault(c => c.Id == editId);
                        if (contactToEdit == null)
                        {
                            Console.WriteLine("Không tìm thấy liên hệ!");
                        }
                        else
                        {
                            Console.Write("Tên mới (để trống nếu không thay đổi): ");
                            string? newName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newName))
                                contactToEdit.Name = newName;

                            Console.Write("Email mới (để trống nếu không thay đổi): ");
                            string? newEmail = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newEmail))
                                contactToEdit.Email = newEmail;

                            Console.Write("Số điện thoại mới (để trống nếu không thay đổi): ");
                            string? newPhone = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newPhone))
                                contactToEdit.PhoneNumber = newPhone;

                            Console.WriteLine("Sửa liên hệ thành công!");
                        }
                        break;

                    case 3:
                        int deleteId = NhapSo("Nhập Id của liên hệ muốn xóa: ");
                        var contactToDelete = contacts.FirstOrDefault(c => c.Id == deleteId);
                        if (contactToDelete == null)
                        {
                            Console.WriteLine("Không tìm thấy liên hệ!");
                        }
                        else
                        {
                            contacts.Remove(contactToDelete);
                            Console.WriteLine("Xóa liên hệ thành công!");
                        }
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

                Console.WriteLine(); // tạo dòng trống giữa các thao tác
            }
        }
    }
}

using System.Text;
namespace Calculator
{
    internal class Program
    {
        public static double NhapSo(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                if (double.TryParse(Console.ReadLine(), out double number))
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("Vui lòng nhập vào số hợp lệ.");
                }
            }
        }
        static void Main(string[] _)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Chào mừng bạn đến với chương trình tính toán!");
                double num1 = NhapSo("Số thứ nhất là: ");
                double num2 = NhapSo("Số thứ hai là: ");
                double result;
                Console.WriteLine("---------------------------Menu---------------------");
                Console.WriteLine("1. Phép tính (+)");
                Console.WriteLine("2. Phép tính (-)");
                Console.WriteLine("3. Phép tính (*)");
                Console.WriteLine("4. Phép tính (\\)");
                Console.WriteLine("5. Thoát chương trình");
                Console.WriteLine("-----------------------------------------------------");
                double choiceInput = NhapSo("Vui lòng chọn phép tính (1-5): ");
                if (choiceInput == 5)
                {
                    break;
                }

                switch (choiceInput)
                {
                    case 1:
                        result = num1 + num2;
                        Console.WriteLine($"Kết quả của {num1} + {num2} = {result}");
                        Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                        Console.ReadKey();
                        break;
                    case 2:
                        result = num1 - num2;
                        Console.WriteLine($"Kết quả của {num1} - {num2} = {result}");
                        Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                        Console.ReadKey();
                        break;
                    case 3:
                        result = num1 * num2;
                        Console.WriteLine($"Kết quả của {num1} * {num2} = {result}");
                        Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                        Console.ReadKey();
                        break;
                    case 4:
                        if (num2 == 0)
                        {
                            Console.WriteLine("Lỗi: Không thể chia cho 0!");
                        }
                        else
                        {
                            result = num1 / num2;
                            Console.WriteLine($"Kết quả của {num1} / {num2} = {result}");
                        }
                        Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

            }
        }
    }
}

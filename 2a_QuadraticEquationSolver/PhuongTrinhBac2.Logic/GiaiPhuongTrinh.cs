using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhuongTrinhBac2.Logic
{
    public class GiaiPhuongTrinh
    {
        // Phương thức tĩnh để có thể gọi trực tiếp mà không cần tạo đối tượng
        public static string Giai(double a, double b, double c)
        {
            if (a == 0)
            {
                // Giải phương trình bậc nhất: bx + c = 0
                if (b == 0)
                {
                    return c == 0 ? "Phương trình có vô số nghiệm" : "Phương trình vô nghiệm";
                }
                else
                {
                    double x = -c / b;
                    return $"Phương trình có một nghiệm duy nhất: x = {x}";
                }
            }
            else
            {
                // Giải phương trình bậc hai: ax^2 + bx + c = 0
                double delta = b * b - 4 * a * c;

                if (delta > 0)
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    return $"Phương trình có 2 nghiệm phân biệt: x1 = {x1} và x2 = {x2}";
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    return $"Phương trình có nghiệm kép: x1 = x2 = {x}";
                }
                else // delta < 0
                {
                    return "Phương trình vô nghiệm thực";
                }
            }
        }
    }
}

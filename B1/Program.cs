internal class Program
{
    private static void Main(string[] args)
    {
        ex01();
        ex02();
        ex03();
        ex04();
        ex05();
        ex06();
        ex07();
        ex08();
        ex09();
        ex10();
    }
    /// <summary>
    /// Tim tổng của hai số nguyên a và b.
    /// </summary>
    static void ex01()
    {
        Console.WriteLine("Tim tong a va b");
        Console.WriteLine("Nhap a");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nhap b");
        int b = Convert.ToInt32(Console.ReadLine());
        int c = a + b;
        Console.WriteLine($"a + b la {c}");
    }
    /// <summary>
    /// Đổi chỗ hai biến a và b.
    /// </summary>
    static void ex02()
    {
        Console.WriteLine("Doi cho a va b");
        Console.WriteLine("Nhap a");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nhap b");
        int b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Truoc khi doi a la {a}, b la {b}");
        int tam = a;
        a = b;
        b = tam;
        Console.WriteLine($"Dau khi doi a la {a}, b la {b}");
    }
    /// <summary>
    /// Tính tích của hai số thực a và b.
    /// </summary>
    static void ex03()
    {
        Console.WriteLine("Tim tich a va b");// có thể là "," hoặc "." cho số thập phân tùy máy
        Console.WriteLine("Nhap a");
        float a = float.Parse(Console.ReadLine());
        Console.WriteLine("Nhap b");
        float b = float.Parse(Console.ReadLine());
        float c = a * b;
        Console.WriteLine($"tich va a  b la {c}");
    }
    /// <summary>
    /// Đổi feet sang mét.
    /// </summary>
    static void ex04()
    {
        Console.WriteLine("Doi feet sang met");
        Console.WriteLine("Nhap a");
        float a = float.Parse(Console.ReadLine());
        float b = a * 0.3048f; // 1 feet = 0.3048 met
        Console.WriteLine($"ket qua doi tu feet sang met la {b}");
    }
    /// <summary>
    /// Đổi độ C sang độ F và ngược lại.
    /// </summary>
    static void ex05()
    {
        Console.WriteLine("Doi do C sang do F va nguoc lai");
        Console.WriteLine("Nhap do C hoac F");
        float x = float.Parse(Console.ReadLine());
        float f = (x * 9 / 5) + 32; // cong thuc doi tu C sang F
        float c = (x - 32) * 5 / 9; // cong thuc doi tu F sang C
        Console.WriteLine($"Ket qua doi tu C sang F la {f}");
        Console.WriteLine($"Ket qua doi tu F sang C la {c}");
    }
    /// <summary>
    /// Kiểm tra kích thước kiểu dữ liệu.
    /// </summary>
    static void ex06()
    {
        Console.WriteLine("Kiem tra kich thuoc kieu du lieu");
        Console.WriteLine("Kich thuoc la "+ sizeof(int));// Kiem tra kich thuoc cua kieu du lieu int, mình có thể thay đổi int thành các kiểu dữ liệu khác như float, double, char, v.v.
    }
    /// <summary>
    /// Chuyển đổi ký tự sang mã ASCII.
    /// </summary>
    static void ex07()
    {
       char chu= Convert.ToChar(Console.ReadLine());
       int ascii = (int)chu; // Chuyển đổi ký tự sang mã ASCII
       Console.WriteLine($"Ma ASCII cua ky tu '{chu}' la {ascii}");
    }
    /// <summary>
    /// Diện tích hình tròn theo bán kính.
    /// </summary>
    static void ex08()
    {
        Console.WriteLine("Nhap ban kinh hinh tron");
        double r = double.Parse(Console.ReadLine());
        double dienTich = Math.PI * r * r; // Công thức tính diện tích hình tròn
        Console.WriteLine($"Dien tich hinh tron co ban kinh {r} la {dienTich}");
    }
    /// <summary>
    /// Diện tích hình vuông theo cạnh.
    /// </summary>
    static void ex09()
    {
        //Dien tich hinh vuong
        Console.WriteLine("Nhap canh hinh vuong");
        double canh = double.Parse(Console.ReadLine());
        double dienTich = canh * canh; // Công thức tính diện tích hình vuông
        Console.WriteLine($"Dien tich hinh vuong co canh {canh} la {dienTich}");
    }
    /// <summary>
    /// Đổi đối tượng DateTime thành ngày,tháng và năm.
    /// </summary>
    static void ex10()
    {
        Console.WriteLine("Nhap ngay/thang/nam");
        DateTime d= DateTime.Parse(Console.ReadLine());
        Console.WriteLine($"Ngay ban vua nhap la {d.Day} thang {d.Month} nam {d.Year}");
    }
}
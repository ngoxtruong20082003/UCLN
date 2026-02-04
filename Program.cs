namespace UCLN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;

            Console.Write("Nhap a: ");
            if (!int.TryParse(Console.ReadLine(), out a))
            { Console.WriteLine("Nhap loi"); return; }

            Console.Write("Nhap b: ");
            if (!int.TryParse(Console.ReadLine(), out b))
            { Console.WriteLine("Nhap loi"); return; }

            a = Math.Abs(a);
            b = Math.Abs(b);

            if (a == 0 && b == 0)
            {
                Console.WriteLine("Khong xac dinh UCLN");
                return;
            }

            if (a == 0 || b == 0)
            {
                Console.WriteLine("UCLN = " + Math.Max(a, b));
                return;
            }

            while (a != b)
            {
                if (a > b)
                {
                    a = a - b;
                }
                else
                {
                    b = b - a;
                }

            }
            Console.WriteLine("UCLN  = " + a);
        }
    }
}

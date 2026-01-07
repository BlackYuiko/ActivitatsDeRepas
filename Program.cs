namespace RepasoExamen
{
    public class Program
    {
        public static void Main()
        {
            int x = 10;
            int y = 20;

            Modify(x);
            ModifyRef(ref y);

            Console.WriteLine($"x={x}, y={y}");
        }
        public static void Modify(int num)
        {
            num = num + 5;
        }
        public static void ModifyRef(ref int num)
        {
            num = num + 5;
        }
    }
}

/*
 * En C#, els paràmetres es passen per valor per defecte, així que Modify(x) només modifica una còpia de x en un espai de memòria diferent, i el valor original no canvia.
 * Amb ref, com ModifyRef(ref y), el paràmetre es passa per referència, és a dir, el mètode treballa directament sobre la mateixa posició de memòria que la variable original,
 * així que y sí que s'actualitza. Per això, després de cridar-los, x segueix sent 10 i passa a 25.
 */
namespace SSTlikePseudoFileDb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PseudoSSTDb db = new PseudoSSTDb();

            for (int i = 0; i < 3000; i++)
            {
                db.AppendToMem(i, $"value-{i}");
            }

            var a = db.FindInDb(2999);
            var b = db.FindInDb(1999);
            var c = db.FindInDb(999);
            Console.ReadLine();
            
        }
    }
}

using System;

namespace TP_MODUL5_103022400011
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T user)
        {
            Console.WriteLine($"Halo user {user}");
        }
    }

    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser("Fauzan");

            
            DataGeneric<string> dataNIM = new DataGeneric<string>("103022400011");
            dataNIM.PrintData();

            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}
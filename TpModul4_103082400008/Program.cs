
using System;
using TpModul4_103082400008;

namespace tpmodul4_103082400008
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("--- Kelurahan & Kode Pos ---");
            KodePos nomorPos = new KodePos();
            
            Console.Write("Masukkan nama kelurahan: ");

            string inputUser = Console.ReadLine();

            string hasilPencarian = nomorPos.getKodePos(inputUser);
            
            Console.WriteLine("Kode Pos untuk " + inputUser + " adalah: " + hasilPencarian);

            Console.WriteLine(); 
         
            Console.WriteLine("--- doormachine ---");
            doorMachine pintu = new doorMachine();

            pintu.ChangeState("BukaPintu");
            pintu.ChangeState("KunciPintu");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace TpModul4_103082400008
{
    internal class KodePos
    {
        internal string getKodePos(string kelurahan)
        {
            List<string> namaKelurahan = new List<string>();
            namaKelurahan.Add("Batunungggal");
            namaKelurahan.Add("Kujangsari");
            namaKelurahan.Add("Mengger");
            namaKelurahan.Add("Wates");
            namaKelurahan.Add("Cijaura");
            namaKelurahan.Add("Jatisari");
            namaKelurahan.Add("Margasari");
            namaKelurahan.Add("Sekejati");
            namaKelurahan.Add("Kebonwaru");
            namaKelurahan.Add("Maleer");
            namaKelurahan.Add("Samoja");

            List<string> kodePos = new List<string>();
            kodePos.Add("40266");
            kodePos.Add("40287");
            kodePos.Add("40267");
            kodePos.Add("40256");
            kodePos.Add("40287");
            kodePos.Add("40286");
            kodePos.Add("40286");
            kodePos.Add("40286");
            kodePos.Add("40272");
            kodePos.Add("40274");
            kodePos.Add("40273");

            for (int i = 0; i < namaKelurahan.Count; i++)
            {
                if (namaKelurahan[i] == kelurahan)
                {
                    return kodePos[i];
                }
            }
            return "Kode pos tidak ditemukan " + kelurahan;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace OOPRent
{
    public abstract class SewaKendaraan
    {
        private string namaPenyewa {get; set; }
        private string idSewa { get; set; }
        private string tipeMobil { get; set; }
        public virtual void tampilInfo()
        {
            Console.WriteLine($"Nama Penyewa: {namaPenyewa}\nID Sewa: {idSewa}\nTipe Mobil: {tipeMobil}");
        }
        public abstract int hitungTotalSewa();
    }
}

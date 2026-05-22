using System;
using System.Collections.Generic;
using System.Text;

namespace OOPRent
{
    public abstract class SewaRegular : SewaKendaraan
    {
        public int hargaPerHari { get; set; }
        public int lamaHari { get; set; }
        public override void tampilInfo()
        {
                base.tampilInfo();
                Console.WriteLine($"Harga Per Hari: {hargaPerHari}");
                Console.WriteLine($"Lama Hari : {lamaHari}"
        }
        public override int hitungTotalSewa()
        {
            return lamaHari * hargaPerHari;
        }
    }
}
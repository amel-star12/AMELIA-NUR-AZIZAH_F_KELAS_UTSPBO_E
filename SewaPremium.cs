using System;
using System.Collections.Generic;
using System.Text;

namespace OOPRent
{
    public abstract class SewaPremium : SewaKendaraan
    {
        public int hargaPerHari { get; set; }
        public int lamaHari { get; set; }
        public int biayaSopir { get; set; }
        public override void tampilInfo()
        {
                base.tampilInfo();
                Console.WriteLine($"Harga Per Hari: {hargaPerHari}\nBiaya Sopir: {biayaSopir}");
        }
        public override int hitungTotalSewa()
        {
            return (hargaPerHari * lamaHari) + biayaSopir;
        }
    }
}

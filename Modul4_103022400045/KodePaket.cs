using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400045
{
    class KodePaket
    {
        public string[] namaPaket = { "Basic", "Standard", "Premium", "Unlimited", "Gaming", "Streaming",
                                "Family", "Business", "Student", "Traveler"  };

        public string[] kodePaket = { "P201", "P202", "P203", "P204", "P205", "P206", "P207", "P208", "P209", "P210" };

        public string getKodePaket(string nama)
        {
            for (int i = 0; i < namaPaket.Length; i++)
            {
                if (nama == namaPaket[i])
                {
                    return kodePaket[i];
                }
            }
            return "Kode paket tidak ditemukan.";
        }
    }
}

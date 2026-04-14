using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObject6502
{
    internal class Program
    {
        static void Main(string[] args)
        {
          // membuat objek dari class mahasiswa 
          Mahasiswa mahasiswa1 = new Mahasiswa();
          Mahasiswa mahasiswa2 = new Mahasiswa();

            mahasiswa1.Nim = "25.11.6502";
            mahasiswa1.Nama = "Muhammad Winner";
            mahasiswa1.Ipk = 4;

            mahasiswa2.Nim = "25.1.6501";
            mahasiswa2.Nama = "Rizqya Ikhsanul W";
            mahasiswa2.Ipk = 4;

            mahasiswa1.Registrasi();
            mahasiswa1.IsiKrs();

            mahasiswa2.Registrasi();
            mahasiswa2.IsiKrs();


        }
    }
}

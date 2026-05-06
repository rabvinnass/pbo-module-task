using System;
using System.Collections.Generic;

namespace SistemKaryawan
{
    class Karyawan
    {
        public string Nama;
        public double Gaji;

        public Karyawan(string nama, double gaji)
        {
            Nama = nama;
            Gaji = gaji;
        }

        public virtual void Kerja()
        {
            Console.WriteLine(Nama + " sedang melakukan pekerjaannya.");
        }

        public virtual void InfoKaryawan()
        {
            Console.WriteLine("Nama Karyawan : " + Nama);
            Console.WriteLine("Gaji Pokok    : Rp " + Gaji);
        }
    }

    class Tetap : Karyawan
    {
        public double Tunjangan;

        public Tetap(string nama, double gaji, double tunjangan)
            : base(nama, gaji)
        {
            Tunjangan = tunjangan;
        }

        public double TotalGaji()
        {
            return Gaji + Tunjangan;
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " bekerja sebagai pegawai tetap.");
        }

        public override void InfoKaryawan()
        {
            base.InfoKaryawan();
            Console.WriteLine("Tunjangan     : Rp " + Tunjangan);
            Console.WriteLine("Total Gaji    : Rp " + TotalGaji());
        }
    }

    class Kontrak : Karyawan
    {
        public int LamaKontrak;

        public Kontrak(string nama, double gaji, int lama)
            : base(nama, gaji)
        {
            LamaKontrak = lama;
        }

        public void InfoKontrak()
        {
            Console.WriteLine(Nama + " dikontrak selama " + LamaKontrak + " bulan.");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " bekerja dengan sistem kontrak.");
        }

        public override void InfoKaryawan()
        {
            base.InfoKaryawan();
            Console.WriteLine("Durasi Kontrak : " + LamaKontrak + " bulan");
        }
    }

    class Manager : Tetap
    {
        public Manager(string nama, double gaji, double tunjangan)
            : base(nama, gaji, tunjangan) { }

        public void Memimpin()
        {
            Console.WriteLine(Nama + " sedang memimpin jalannya tim.");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " menjalankan tugas sebagai Manager.");
        }
    }

    class Staff : Tetap
    {
        public Staff(string nama, double gaji, double tunjangan)
            : base(nama, gaji, tunjangan) { }

        public void KerjakanTugas()
        {
            Console.WriteLine(Nama + " sedang menyelesaikan pekerjaan.");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " bekerja sebagai Staff operasional.");
        }
    }

    class Magang : Kontrak
    {
        public Magang(string nama, double gaji, int lama)
            : base(nama, gaji, lama) { }

        public void Belajar()
        {
            Console.WriteLine(Nama + " sedang belajar di lingkungan kerja.");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " bekerja sambil menjalani masa magang.");
        }
    }

    class Freelancer : Kontrak
    {
        public Freelancer(string nama, double gaji, int lama)
            : base(nama, gaji, lama) { }

        public void AmbilProyek()
        {
            Console.WriteLine(Nama + " sedang mengerjakan proyek freelance.");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " bekerja sebagai pekerja lepas.");
        }
    }

    class Perusahaan
    {
        public List<Karyawan> ListKaryawan = new List<Karyawan>();

        public void TambahKaryawan(Karyawan k)
        {
            ListKaryawan.Add(k);
            Console.WriteLine(k.Nama + " sudah ditambahkan ke dalam data perusahaan.");
        }

        public void TampilkanKaryawan()
        {
            Console.WriteLine("\n=== Data Karyawan ===");
            foreach (var k in ListKaryawan)
            {
                Console.WriteLine();
                k.InfoKaryawan();
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Perusahaan perusahaan = new Perusahaan();

            Manager m1 = new Manager("Rabvinna", 10000000, 4200000);
            Staff s1 = new Staff("Salsabila", 5000000, 1000000);
            Magang mg1 = new Magang("Chabil", 1500000, 3);
            Freelancer f1 = new Freelancer("Vina", 5000000, 6);

            Console.WriteLine("=== Input Data Karyawan ===");
            perusahaan.TambahKaryawan(m1);
            perusahaan.TambahKaryawan(s1);
            perusahaan.TambahKaryawan(mg1);
            perusahaan.TambahKaryawan(f1);

            perusahaan.TampilkanKaryawan();

            Console.WriteLine("Soal 1");
            m1.Kerja();
            f1.Kerja();
            Console.WriteLine();

            Console.WriteLine("Soal 2");
            m1.Memimpin();
            Console.WriteLine();

            Console.WriteLine("Soal 3");
            m1.InfoKaryawan();
            Console.WriteLine();

            Console.WriteLine("Soal 4");
            mg1.Belajar();
            Console.WriteLine();

            Console.WriteLine("Soal 5");
            Karyawan k = new Staff("Salsabila", 5500000, 800000);
            k.Kerja();
            Console.WriteLine();
        }
    }
}

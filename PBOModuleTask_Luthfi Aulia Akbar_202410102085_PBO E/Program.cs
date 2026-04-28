using System;
using System.Collections.Generic;

namespace SistemProdukToko
{
    // Kelas Base (Induk)
    class Produk
    {
        public string nama { get; set; }
        public double harga { get; set; }

        public virtual void InfoProduk()
        {
            Console.WriteLine($"Nama Produk: {nama}");
            Console.WriteLine($"Harga: Rp{harga}");
        }

        public virtual void Kategori()
        {
            Console.WriteLine("Kategori: Produk Umum");
        }
    }

    // Subclass Elektronik
    class Elektronik : Produk
    {
        public int garansi { get; set; } // dalam hitungan bulan

        public void CekGaransi()
        {
            Console.WriteLine($"Masa Garansi: {garansi} bulan");
        }

        // Override InfoProduk untuk menampilkan garansi juga
        public override void InfoProduk()
        {
            base.InfoProduk(); // Memanggil InfoProduk dari kelas Produk
            Console.WriteLine($"Garansi: {garansi} bulan");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Elektronik");
        }
    }

    // Subclass Makanan
    class Makanan : Produk
    {
        public DateTime tanggalKadaluarsa { get; set; }

        public void CekKadaluarsa()
        {
            Console.WriteLine($"Tanggal Kadaluarsa: {tanggalKadaluarsa.ToShortDateString()}");
        }

        public override void InfoProduk()
        {
            base.InfoProduk();
            Console.WriteLine($"Kadaluarsa pada: {tanggalKadaluarsa.ToShortDateString()}");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Makanan");
        }
    }

    // Subclass turunan dari Elektronik
    class Laptop : Elektronik
    {
        public void InstallSoftware()
        {
            Console.WriteLine($"Sedang menginstal software pada Laptop {nama}...");
        }
    }

    class HP : Elektronik
    {
        public void Telepon()
        {
            Console.WriteLine($"Melakukan panggilan telepon menggunakan HP {nama}...");
        }
    }

    // Subclass turunan dari Makanan
    class Snack : Makanan
    {
        public void Makan()
        {
            Console.WriteLine($"Sedang memakan snack {nama}. Kress kress!");
        }
    }

    class Minuman : Makanan
    {
        public void Dinginkan()
        {
            Console.WriteLine($"Mendinginkan minuman {nama} ke dalam kulkas.");
        }
    }

    // Kelas Toko
    class Toko
    {
        public List<Produk> daftarProduk = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            daftarProduk.Add(produk);
            Console.WriteLine($"{produk.nama} berhasil ditambahkan ke toko.");
        }

        public void DaftarProduk()
        {
            Console.WriteLine("\n=== DAFTAR PRODUK DI TOKO ===");
            foreach (var produk in daftarProduk)
            {
                produk.InfoProduk();
                Console.WriteLine("-----------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // a. Buat objek toko
            Toko tokoBaru = new Toko();

            // b. Buat beberapa objek produk
            Laptop laptop1 = new Laptop { nama = "ROG Zephyrus", harga = 25000000, garansi = 24 };
            HP hp1 = new HP { nama = "Samsung Galaxy S24", harga = 15000000, garansi = 12 };
            Snack snack1 = new Snack { nama = "Doritos", harga = 15000, tanggalKadaluarsa = new DateTime(2026, 12, 1) };
            Minuman minuman1 = new Minuman { nama = "Coca Cola", harga = 8000, tanggalKadaluarsa = new DateTime(2027, 5, 20) };

            // c. Tambahkan ke toko
            Console.WriteLine("--- Menambahkan Produk ---");
            tokoBaru.TambahProduk(laptop1);
            tokoBaru.TambahProduk(hp1);
            tokoBaru.TambahProduk(snack1);
            tokoBaru.TambahProduk(minuman1);

            // d. Tampilkan semua data
            tokoBaru.DaftarProduk();

            // e. Demonstrasikan polymorphism (Soal 5)
            Console.WriteLine("\n--- Demonstrasi Polymorphism ---");
            Produk produkPolymorph = new HP { nama = "iPhone 15", harga = 16000000, garansi = 12 };
            produkPolymorph.Kategori();

            // f. Panggil method khusus
            Console.WriteLine("\n--- Memanggil Method Khusus ---");
            laptop1.InstallSoftware();
            hp1.Telepon();
            snack1.Makan();
            minuman1.Dinginkan();
            laptop1.CekGaransi();
            snack1.CekKadaluarsa();

            Console.ReadLine();
        }
    }
}
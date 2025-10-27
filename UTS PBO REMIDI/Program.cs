using System;
using System.Collections.Generic;

namespace SistemManajemenWarehouse
{
    abstract class Barang
    {
        public string Kode { get; private set; }
        public string Nama { get; private set; }
        private int stok; 

        public int Stok { get { return stok; } }

        public Barang(string kode, string nama, int stokAwal)
        {
            Kode = kode;
            Nama = nama;
            stok = stokAwal >= 0 ? stokAwal : 0;
        }

        public void UbahNama(string namaBaru)
        {
            if (!string.IsNullOrWhiteSpace(namaBaru))
                Nama = namaBaru.Trim();
        }

        public virtual bool Masuk(int jumlah)
        {
            if (jumlah <= 0) return false;
            stok += jumlah;
            return true;
        }

        public virtual bool Keluar(int jumlah, out string pesan)
        {
            pesan = "";
            if (jumlah <= 0)
            {
                pesan = "Jumlah harus lebih dari 0.";
                return false;
            }
            if (jumlah > stok)
            {
                pesan = $"Jumlah ({jumlah}) melebihi stok ({stok}).";
                return false;
            }
            stok -= jumlah;
            return true;
        }

        public string InfoSingkat()
        {
            return $"{Kode} | {Nama} | Jenis: {GetType().Name} | Stok: {stok}";
        }
    }

    class BarangUmum : Barang
    {
        public BarangUmum(string kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }
    }

    class BarangMudahPecah : Barang
    {
        public BarangMudahPecah(string kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }

        public override bool Keluar(int jumlah, out string pesan)
        {
            if (jumlah > 10)
            {
                pesan = "Untuk Barang Mudah Pecah, maksimal 10 unit per transaksi.";
                return false;
            }
            return base.Keluar(jumlah, out pesan);
        }
    }

    class Transaksi
    {
        public DateTime Waktu { get; }
        public string Kode { get; }
        public string Nama { get; }
        public string Tipe { get; }
        public int Jumlah { get; }
        public int StokSetelah { get; }

        public Transaksi(string kode, string nama, string tipe, int jumlah, int stokSetelah)
        {
            Waktu = DateTime.Now;
            Kode = kode;
            Nama = nama;
            Tipe = tipe;
            Jumlah = jumlah;
            StokSetelah = stokSetelah;
        }

        public override string ToString()
        {
            return $"{Waktu:yyyy-MM-dd HH:mm:ss} | {Tipe} | {Kode} - {Nama} | Qty: {Jumlah} | StokAfter: {StokSetelah}";
        }
    }

    class Warehouse
    {
        private List<Barang> daftar = new List<Barang>();
        private List<Transaksi> riwayat = new List<Transaksi>();

        public void MenuTambahBarang()
        {
            Console.WriteLine("\n--- Tambah Barang Baru ---");
            Console.Write("Lanjut menambah barang? (y = lanjut / n = batal): ");
            string konfirmasi = Console.ReadLine().Trim().ToLower();
            if (konfirmasi != "y")
            {
                Console.WriteLine("Penambahan dibatalkan.");
                return;
            }

            Console.Write("Masukkan kode barang: ");
            string kode = Console.ReadLine().Trim();
            Console.Write("Masukkan nama barang: ");
            string nama = Console.ReadLine().Trim();
            Console.Write("Masukkan stok awal (angka): ");
            string stokStr = Console.ReadLine().Trim();
            Console.Write("Pilih jenis (1 = Umum, 2 = MudahPecah): ");
            string jenis = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(kode) ||
                string.IsNullOrWhiteSpace(nama) ||
                string.IsNullOrWhiteSpace(stokStr) ||
                string.IsNullOrWhiteSpace(jenis))
            {
                Console.WriteLine("Gagal: semua kolom harus terisi. Data tidak disimpan.");
                return;
            }

            if (!int.TryParse(stokStr, out int stokAwal) || stokAwal < 0)
            {
                Console.WriteLine("Gagal: stok awal harus bilangan bulat >= 0. Data tidak disimpan.");
                return;
            }

            if (CariBarangByKode(kode) != null)
            {
                Console.WriteLine("Gagal: kode barang sudah ada. Data tidak disimpan.");
                return;
            }
            if (CariBarangByNama(nama) != null)
            {
                Console.WriteLine("Gagal: nama barang sudah ada. Data tidak disimpan.");
                return;
            }

            Barang b;
            if (jenis == "2")
                b = new BarangMudahPecah(kode, nama, stokAwal);
            else
                b = new BarangUmum(kode, nama, stokAwal);

            daftar.Add(b);
            Console.WriteLine("Barang berhasil ditambahkan.");
        }

        public void MenuUbahBarang()
        {
            Console.Write("\nMasukkan kode barang yang ingin diubah: ");
            string kode = Console.ReadLine().Trim();
            var b = CariBarangByKode(kode);
            if (b == null)
            {
                Console.WriteLine("kode tersebut tidak ditemukan");
                return;
            }

            Console.Write($"Nama lama: {GetNama(b)}. Masukkan nama baru: ");
            string namaBaru = Console.ReadLine().Trim();
            if (string.IsNullOrWhiteSpace(namaBaru))
            {
                Console.WriteLine("Nama baru kosong. Perubahan dibatalkan.");
                return;
            }

            var samaNama = CariBarangByNama(namaBaru);
            if (samaNama != null && samaNama.Kode != b.Kode)
            {
                Console.WriteLine("Gagal: nama barang sudah digunakan oleh kode lain. Perubahan dibatalkan.");
                return;
            }

            b.UbahNama(namaBaru);
            Console.WriteLine("Nama barang berhasil diperbarui.");
        }

        public void MenuTransaksi()
        {
            Console.Write("\nMasukkan kode barang untuk transaksi: ");
            string kode = Console.ReadLine().Trim();
            var b = CariBarangByKode(kode);
            if (b == null)
            {
                Console.WriteLine("Barang tidak ditemukan.");
                return;
            }

            Console.Write("Pilih (IN / OUT): ");
            string tipe = Console.ReadLine().Trim().ToUpper();
            Console.Write("Masukkan jumlah: ");
            string jumlahStr = Console.ReadLine().Trim();
            if (!int.TryParse(jumlahStr, out int jumlah) || jumlah <= 0)
            {
                Console.WriteLine("Jumlah tidak valid. Transaksi dibatalkan.");
                return;
            }

            if (tipe == "IN")
            {
                bool ok = b.Masuk(jumlah);
                if (ok)
                {
                    riwayat.Add(new Transaksi(b.Kode, GetNama(b), "IN", jumlah, b.Stok));
                    Console.WriteLine("Transaksi IN berhasil.");
                }
                else
                {
                    Console.WriteLine("Transaksi IN gagal.");
                }
            }
            else if (tipe == "OUT")
            {
                string pesan;
                bool ok = b.Keluar(jumlah, out pesan);
                if (ok)
                {
                    riwayat.Add(new Transaksi(b.Kode, GetNama(b), "OUT", jumlah, b.Stok));
                    Console.WriteLine("Transaksi OUT berhasil.");
                }
                else
                {
                    Console.WriteLine("Transaksi OUT gagal: " + pesan);
                }
            }
            else
            {
                Console.WriteLine("Tipe transaksi tidak dikenal.");
            }
        }

        public void MenuLihatBarang()
        {
            Console.WriteLine("\n--- Daftar Barang ---");
            if (daftar.Count == 0)
            {
                Console.WriteLine("(Belum ada barang)");
                return;
            }
            foreach (var b in daftar)
                Console.WriteLine(b.InfoSingkat());
        }

        public void MenuRingkasan()
        {
            int jenis = daftar.Count;
            int totalUnit = 0;
            foreach (var b in daftar)
                totalUnit += b.Stok;
            Console.WriteLine($"\nRingkasan: Jumlah jenis barang = {jenis} | Total unit = {totalUnit}");
        }

        public void MenuRiwayat()
        {
            Console.WriteLine("\n--- Riwayat Transaksi ---");
            if (riwayat.Count == 0)
            {
                Console.WriteLine("(Belum ada transaksi)");
                return;
            }
            for (int i = riwayat.Count - 1; i >= 0; i--)
                Console.WriteLine(riwayat[i].ToString());
        }

        private Barang CariBarangByKode(string kode)
        {
            foreach (var b in daftar)
                if (string.Equals(b.Kode, kode, StringComparison.OrdinalIgnoreCase))
                    return b;
            return null;
        }

        private Barang CariBarangByNama(string nama)
        {
            foreach (var b in daftar)
                if (string.Equals(GetNama(b), nama, StringComparison.OrdinalIgnoreCase))
                    return b;
            return null;
        }

        private string GetNama(Barang b)
        {
            var info = b.InfoSingkat(); 
            var parts = info.Split('|');
            if (parts.Length >= 2) return parts[1].Trim();
            return "";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var wh = new Warehouse();

            wh.MenuTambahAwal("BRG001", "Paku 3cm", 100, isMudahPecah: false);
            wh.MenuTambahAwal("BRG002", "Gelas Kaca", 50, isMudahPecah: true);
            wh.MenuTambahAwal("BRG003", "Karton Besar", 20, isMudahPecah: false);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n==== SISTEM MANAJEMEN WAREHOUSE ====");
                Console.WriteLine("1. Tambah Barang");
                Console.WriteLine("2. Ubah Barang (ubah nama)");
                Console.WriteLine("3. Lihat Daftar Barang");
                Console.WriteLine("4. Transaksi Barang (IN/OUT)");
                Console.WriteLine("5. Lihat Riwayat Transaksi");
                Console.WriteLine("6. Ringkasan Stok");
                Console.WriteLine("0. Keluar");
                Console.Write("Pilih menu: ");
                var pil = Console.ReadLine().Trim();

                switch (pil)
                {
                    case "1": wh.MenuTambahBarang(); break;
                    case "2": wh.MenuUbahBarang(); break;
                    case "3": wh.MenuLihatBarang(); break;
                    case "4": wh.MenuTransaksi(); break;
                    case "5": wh.MenuRiwayat(); break;
                    case "6": wh.MenuRingkasan(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Pilihan tidak valid."); break;
                }
            }

            Console.WriteLine("Program selesai. Data disimpan hanya di memori selama program berjalan.");
        }
    }

    static class WarehouseExtensions
    {
        public static void MenuTambahAwal(this Warehouse wh, string kode, string nama, int stok, bool isMudahPecah)
        {
            var t = typeof(Warehouse);
            var field = t.GetField("daftar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                var daftar = (List<Barang>)field.GetValue(wh);
                Barang b = isMudahPecah ? new BarangMudahPecah(kode, nama, stok) as Barang : new BarangUmum(kode, nama, stok) as Barang;
                if (daftar.Find(x => string.Equals(x.Kode, kode, StringComparison.OrdinalIgnoreCase)) == null)
                    daftar.Add(b);
            }
        }
    }
}

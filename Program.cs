using System; // menggunakan namespace System untuk akses kelas dasar seperti Console
//
namespace ConsoleApp // mendefinisikan namespace bernama ConsoleApp untuk mengelompokkan kelas-kelas program
{ // memulai blok namespace ConsoleApp
    class Program // mendefinisikan kelas Program yang berisi titik masuk aplikasi
    { // memulai blok kelas Program
        static void Main(string[] args) // metode utama program yang menjadi entry point aplikasi konsol
        { // memulai blok metode Main
            KodeBuah kodeBuah = new KodeBuah(); // membuat instance dari kelas KodeBuah untuk mencari kode buah berdasarkan nama
            Console.Write("Masukkan nama buah: "); // menampilkan prompt kepada pengguna untuk memasukkan nama buah
            string namaBuah = Console.ReadLine() ?? string.Empty; // membaca input pengguna dari konsol dan memastikan tidak null dengan operator null-coalescing
            string hasilKode = kodeBuah.getKodeBuah(namaBuah); // memanggil method getKodeBuah untuk mendapatkan kode buah dari nama yang dimasukkan
            Console.WriteLine($"Kode buah untuk '{namaBuah}' adalah: {hasilKode}"); // menampilkan hasil kode buah yang ditemukan atau pesan tidak ditemukan

            PosisiKarakterGame karakter = new PosisiKarakterGame(); // membuat instance dari kelas PosisiKarakterGame untuk mensimulasikan state karakter
            Console.WriteLine("Simulasi perubahan state karakter dimulai..."); // memberi tahu pengguna bahwa simulasi state akan dimulai
            karakter.TekanS(); // mensimulasikan penekanan tombol S yang mengubah state karakter sesuai aturan state machine
            karakter.TekanS(); // mensimulasikan penekanan tombol S kedua kali untuk melanjutkan perubahan state
            karakter.TekanW(); // mensimulasikan penekanan tombol W untuk mengubah state karakter sesuai aturan
            karakter.TekanW(); // mensimulasikan penekanan tombol W kedua kali untuk mengubah state (misal menuju Terbang)
            Console.WriteLine("Simulasi perubahan state karakter selesai."); // memberi tahu bahwa simulasi telah selesai
            Console.WriteLine("Tekan sembarang tombol untuk keluar..."); // instruksi kepada pengguna untuk menutup program
            Console.ReadKey(); // menunggu pengguna menekan tombol agar jendela konsol tidak langsung tertutup
        } // akhir blok metode Main
    } // akhir blok kelas Program
} // akhir blok namespace ConsoleApp

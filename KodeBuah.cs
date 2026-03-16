using System; // menggunakan namespace System untuk tipe data dasar dan fungsi utilitas
using System.Collections.Generic; // menggunakan namespace untuk koleksi generik seperti Dictionary

namespace ConsoleApp // mendefinisikan namespace ConsoleApp untuk mengelompokkan kelas terkait program
{ // memulai blok namespace ConsoleApp
    public class KodeBuah // mendefinisikan kelas publik KodeBuah yang bertanggung jawab menyediakan kode buah
    { // memulai blok kelas KodeBuah
        private readonly Dictionary<string, string> tabel; // mendeklarasikan dictionary privat dan readonly untuk menyimpan pemetaan nama buah ke kode

        public KodeBuah() // konstruktor publik untuk inisialisasi objek KodeBuah
        { // memulai blok konstruktor
            tabel = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) // membuat instance Dictionary dengan perbandingan key tidak sensitif terhadap huruf besar/kecil
            { // memulai inisialisasi koleksi dengan nilai awal sesuai tabel yang diminta
                { "Apel", "A00" }, // memasukkan pasangan kunci-nilai untuk Apel => A00
                { "Aprikot", "B00" }, // memasukkan pasangan kunci-nilai untuk Aprikot => B00
                { "Alpukat", "C00" }, // memasukkan pasangan kunci-nilai untuk Alpukat => C00
                { "Pisang", "D00" }, // memasukkan pasangan kunci-nilai untuk Pisang => D00
                { "Paprika", "E00" }, // memasukkan pasangan kunci-nilai untuk Paprika => E00
                { "Blackberry", "F00" }, // memasukkan pasangan kunci-nilai untuk Blackberry => F00
                { "Ceri", "H00" }, // memasukkan pasangan kunci-nilai untuk Ceri => H00
                { "Kelapa", "I00" }, // memasukkan pasangan kunci-nilai untuk Kelapa => I00
                { "Jagung", "J00" }, // memasukkan pasangan kunci-nilai untuk Jagung => J00
                { "Kurma", "K00" }, // memasukkan pasangan kunci-nilai untuk Kurma => K00
                { "Durian", "L00" }, // memasukkan pasangan kunci-nilai untuk Durian => L00
                { "Anggur", "M00" }, // memasukkan pasangan kunci-nilai untuk Anggur => M00
                { "Melon", "N00" }, // memasukkan pasangan kunci-nilai untuk Melon => N00
                { "Semangka", "O00" } // memasukkan pasangan kunci-nilai untuk Semangka => O00
            }; // akhir inisialisasi dictionary tabel
        } // akhir blok konstruktor

        public string getKodeBuah(string namaBuah) // mendefinisikan method publik yang menerima nama buah dan mengembalikan kode buah sebagai string
        { // memulai blok method getKodeBuah
            if (string.IsNullOrWhiteSpace(namaBuah)) // memeriksa apakah input nama buah null, kosong, atau hanya whitespace
            { // memulai blok kondisi
                return "Nama buah kosong"; // mengembalikan pesan jika input tidak valid
            } // akhir blok kondisi

            string key = namaBuah.Trim(); // membersihkan spasi di sekitar input dan menyimpannya ke variabel lokal key

            if (tabel.TryGetValue(key, out var kode)) // mencoba mengambil nilai dari dictionary berdasarkan key yang telah dibersihkan
            { // memulai blok jika ditemukan
                return kode; // mengembalikan kode buah jika ditemukan dalam dictionary
            } // akhir blok jika ditemukan

            return "Tidak ditemukan"; // mengembalikan pesan jika nama buah tidak ada dalam tabel
        } // akhir blok method getKodeBuah
    } // akhir blok kelas KodeBuah
} // akhir blok namespace ConsoleApp

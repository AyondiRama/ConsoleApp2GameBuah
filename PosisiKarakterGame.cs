using System; // menggunakan namespace System untuk akses Console dan tipe dasar

namespace ConsoleApp // mendefinisikan namespace ConsoleApp untuk mengelompokkan kelas terkait program
{ // memulai blok namespace ConsoleApp
    public enum State // mendefinisikan enum publik State yang menyatakan berbagai posisi karakter
    { // memulai blok enum State
        Berdiri, // nilai enum untuk posisi berdiri
        Jongkok, // nilai enum untuk posisi jongkok
        Tengkurap, // nilai enum untuk posisi tengkurap
        Terbang // nilai enum untuk posisi terbang
    } // akhir blok enum State

    public class PosisiKarakterGame // mendefinisikan kelas publik PosisiKarakterGame untuk mengelola state karakter
    { // memulai blok kelas PosisiKarakterGame
        private State currentState; // menyimpan state saat ini dari karakter dalam variabel privat

        public PosisiKarakterGame() // konstruktor publik untuk inisialisasi objek PosisiKarakterGame
        { // memulai blok konstruktor
            currentState = State.Berdiri; // mengatur state awal karakter menjadi Berdiri sesuai spesifikasi
            Console.WriteLine($"State awal karakter: {currentState}"); // menampilkan state awal ke konsol agar pengguna tahu kondisi awal
        } // akhir blok konstruktor

        public void TekanW() // method publik untuk mensimulasikan penekanan tombol W
        { // memulai blok method TekanW
            State previous = currentState; // menyimpan nilai state sebelumnya untuk keperluan pelaporan perubahan

            if (currentState == State.Berdiri) // memeriksa jika state saat ini adalah Berdiri
            { // memulai blok kondisi
                currentState = State.Terbang; // mengubah state dari Berdiri menjadi Terbang saat tombol W ditekan
            } // akhir blok kondisi
            else if (currentState == State.Terbang) // memeriksa jika state saat ini adalah Terbang
            { // memulai blok kondisi
                currentState = State.Berdiri; // mengubah state dari Terbang kembali ke Berdiri saat tombol W ditekan lagi
            } // akhir blok kondisi
            else if (currentState == State.Jongkok) // memeriksa jika state saat ini adalah Jongkok
            { // memulai blok kondisi
                currentState = State.Berdiri; // mengubah state dari Jongkok ke Berdiri saat tombol W ditekan untuk bangkit
            } // akhir blok kondisi
            else if (currentState == State.Tengkurap) // memeriksa jika state saat ini adalah Tengkurap
            { // memulai blok kondisi
                currentState = State.Jongkok; // mengubah state dari Tengkurap ke Jongkok saat tombol W ditekan untuk naik sedikit
            } // akhir blok kondisi

            if (previous != currentState) // memeriksa apakah state berubah setelah penekanan tombol W
            { // memulai blok kondisi
                Console.WriteLine($"State berubah: {previous} -> {currentState}"); // menampilkan perubahan state ke konsol
            } // akhir blok kondisi
            else // jika state tidak berubah
            { // memulai blok else
                Console.WriteLine($"Tidak ada perubahan state: {currentState}"); // menampilkan bahwa tidak ada perubahan state
            } // akhir blok else
        } // akhir blok method TekanW

        public void TekanS() // method publik untuk mensimulasikan penekanan tombol S
        { // memulai blok method TekanS
            State previous = currentState; // menyimpan state sebelumnya untuk pelaporan perubahan

            if (currentState == State.Berdiri) // memeriksa jika state saat ini adalah Berdiri
            { // memulai blok kondisi
                currentState = State.Jongkok; // mengubah state dari Berdiri menjadi Jongkok saat tombol S ditekan
            } // akhir blok kondisi
            else if (currentState == State.Jongkok) // memeriksa jika state saat ini adalah Jongkok
            { // memulai blok kondisi
                currentState = State.Tengkurap; // mengubah state dari Jongkok menjadi Tengkurap saat tombol S ditekan
            } // akhir blok kondisi
            else if (currentState == State.Tengkurap) // memeriksa jika state saat ini adalah Tengkurap
            { // memulai blok kondisi
                currentState = State.Berdiri; // mengubah state dari Tengkurap kembali ke Berdiri saat tombol S ditekan
            } // akhir blok kondisi
            else if (currentState == State.Terbang) // memeriksa jika state saat ini adalah Terbang
            { // memulai blok kondisi
                currentState = State.Berdiri; // menekan S saat terbang membuat karakter mendarat dan kembali ke Berdiri
            } // akhir blok kondisi

            if (previous != currentState) // memeriksa apakah state berubah setelah penekanan tombol S
            { // memulai blok kondisi
                Console.WriteLine($"State berubah: {previous} -> {currentState}"); // menampilkan perubahan state ke konsol
            } // akhir blok kondisi
            else // jika tidak ada perubahan state
            { // memulai blok else
                Console.WriteLine($"Tidak ada perubahan state: {currentState}"); // menampilkan message bahwa state tetap sama
            } // akhir blok else
        } // akhir blok method TekanS
    } // akhir blok kelas PosisiKarakterGame
} // akhir blok namespace ConsoleApp

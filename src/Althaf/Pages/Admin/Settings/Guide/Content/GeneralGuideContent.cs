

namespace Althaf.Web.Pages.Admin.Settings.Guide.Content;

public static class GeneralGuideContent
{
    public const string NavigationHtml = """
        <p>Selamat datang di <strong>Barcelle</strong>! Halaman ini adalah ruang kerja harian Anda untuk mengurus pesanan pelanggan, jadwal foto developer, dan tampilan website tanpa perlu paham hal teknis komputer.</p>

        <h5>Rutinitas Singkat Setiap Pagi (Cukup 2 Menit)</h5>
        <ol>
            <li>Buka menu <strong>Daftar Pesanan</strong> di sisi kiri, lalu lihat kotak <strong>Perlu Dihubungi</strong>. Kalau angkanya lebih dari 0, klik kotak tersebut untuk langsung melihat siapa saja yang baru mendaftar.</li>
            <li>Buka menu <strong>Jadwal Booking</strong> untuk melihat apakah ada sesi foto hari ini atau besok, serta memastikan tidak ada pelanggan yang jadwalnya sudah dekat tapi belum bayar.</li>
            <li>Buka menu <strong>Tiket Bantuan</strong> jika ada pelanggan yang mengirim keluhan atau pertanyaan.</li>
        </ol>

        <h5>Cara Cepat Berpindah Menu</h5>
        <ul>
            <li><strong>Menu di sisi kiri</strong>: hanya menampilkan bagian yang sesuai dengan tugas Anda. Jika ada menu yang tidak muncul, artinya memang tidak perlu Anda urus.</li>
            <li><strong>Jejak halaman di kiri atas</strong>: misalnya <em>Dashboard &gt; Daftar Pesanan</em>. Anda bisa klik kata tersebut kapan saja untuk kembali ke halaman sebelumnya.</li>
            <li><strong>Tombol kaca pembesar di kanan atas</strong>: klik untuk langsung mengetik nama halaman yang ingin dituju tanpa repot mencari satu per satu.</li>
        </ul>

        <h5>Arti Warna Peringatan di Kotak Angka</h5>
        <ul>
            <li><strong>Warna oranye / cokelat hangat</strong>: perlu perhatian Anda hari ini (misalnya ada pesanan baru atau pelanggan belum transfer lebih dari 3 hari).</li>
            <li><strong>Warna biru tenang</strong>: informasi jadwal dekat yang perlu Anda pantau.</li>
            <li><strong>Warna hijau</strong>: kondisi aman atau target sudah selesai.</li>
        </ul>
        """;

    public const string AccountSecurityHtml = """
        <p>Akun Anda menyimpan data nomor telepon pelanggan dan catatan pembayaran developer. Karena itu, menjaga keamanan akun sama pentingnya dengan mengunci pintu developer saat pulang.</p>

        <h5>Kapan Sebaiknya Mengganti Kata Sandi?</h5>
        <ul>
            <li>Saat pertama kali menerima akun dari pemilik developer.</li>
            <li>Jika pernah masuk di komputer bersama atau merasa ada orang lain yang melihat kata sandi Anda.</li>
        </ul>

        <h5>Cara Mengganti Kata Sandi</h5>
        <ol>
            <li>Klik foto profil Anda di pojok kanan atas layar, lalu pilih <strong>Pengaturan Akun</strong>.</li>
            <li>Klik <strong>Login &amp; Keamanan</strong>, lalu klik tombol <strong>Ubah kata sandi</strong>.</li>
            <li>Masukkan kata sandi lama, lalu buat kata sandi baru (minimal campurkan huruf besar, huruf kecil, angka, dan tanda baca seperti <code>!</code> atau <code>@</code>).</li>
            <li>Klik <strong>Simpan kata sandi</strong>. Anda tetap bisa lanjut bekerja tanpa perlu masuk ulang.</li>
        </ol>

        <h5>Apa Itu Verifikasi Dua Langkah (Kunci Ganda Lewat HP)?</h5>
        <p>Bayangkan seperti masuk rumah pakai 2 kunci: kunci pertama adalah kata sandi, kunci kedua adalah <strong>6 angka rahasia</strong> yang muncul di HP Anda. Jadi meskipun orang lain tahu kata sandi Anda, mereka tetap tidak bisa masuk tanpa HP Anda.</p>
        <ol>
            <li>Di menu <strong>Login &amp; Keamanan</strong>, klik <strong>Aktifkan</strong> pada bagian <em>Verifikasi Dua Langkah</em>.</li>
            <li>Pasang aplikasi <strong>Google Authenticator</strong> (gratis di Play Store / App Store) di HP Anda.</li>
            <li>Buka aplikasinya, tekan tanda <strong>+</strong>, lalu arahkan kamera HP ke kotak QR yang muncul di layar komputer.</li>
            <li>Ketik 6 angka yang muncul di HP ke kolom verifikasi di komputer, lalu klik <strong>Verifikasi &amp; Aktifkan</strong>.</li>
            <li><strong>Penting:</strong> Setelah aktif, akan muncul <strong>10 kode cadangan</strong>. Catat di buku catatan atau simpan di tempat aman. Kode ini berguna kalau suatu saat HP Anda hilang atau rusak.</li>
        </ol>
        """;

    public static IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("umum-navigasi", "Panduan Umum", "Mulai Bekerja di Dashboard", "Rutinitas pagi 2 menit, cara pindah menu, dan arti warna kotak angka.", "compass", NavigationHtml),
        new("umum-keamanan", "Panduan Umum", "Menjaga Keamanan Akun", "Cara ganti kata sandi dan memasang kunci ganda lewat HP dengan mudah.", "shield-check", AccountSecurityHtml)
    ];
}

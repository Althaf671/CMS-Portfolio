

namespace Althaf.Web.Pages.Admin.Settings.Guide.Content;

public static class CrmGuideContent
{
    public const string InquiryBookingHtml = """
        <p>Supaya pekerjaan tidak campur aduk, urusan pelanggan dibagi menjadi <strong>2 halaman</strong> yang saling terhubung:</p>

        <h5>Dari Mana Pesanan &amp; Booking Masuk?</h5>
        <ul>
            <li><strong>Dari Pengunjung Website (Tanpa Login):</strong> Pengunjung situs bisa langsung mengisi formulir pesanan publik yang tersedia di website. Begitu dikirim, pesanan otomatis masuk ke halaman <strong>Daftar Pesanan</strong> di dashboard admin.</li>
            <li><strong>Permintaan Jadwal Booking dari Pengunjung:</strong> Di website <strong>tidak ada formulir booking terpisah</strong>. Jika pengunjung ingin memesan sesi foto pada tanggal tertentu, mereka cukup mengisi tanggal yang diinginkan di formulir pesanan tersebut, lalu admin yang menghubungi dan mengonfirmasi jadwalnya.</li>
            <li><strong>Dicatat Manual oleh Admin:</strong> Jika ada pelanggan yang memesan lewat WhatsApp, Instagram, atau datang langsung ke developer, admin bisa mencatatnya sendiri lewat tombol <strong>Buat Pesanan</strong> atau <strong>Buat Booking</strong> di dashboard.</li>
        </ul>

        <h5>1. Daftar Pesanan (Untuk Follow-Up &amp; Pembayaran)</h5>
        <p>Semua pesanan masuk berkumpul di sini. Ikuti alur 4 kotak dari kiri ke kanan:</p>
        <ol>
            <li><strong>Perlu Dihubungi (Menunggu)</strong>: pesanan baru masuk. Klik tombol <strong>Hubungi / Nomor Telepon</strong> di detail pesanan untuk langsung membuka WhatsApp pelanggan — <strong>status pesanan akan otomatis berubah menjadi <em>Dihubungi</em></strong> saat Anda diarahkan ke WhatsApp.</li>
            <li><strong>Menunggu Pembayaran (Dihubungi)</strong>: pelanggan sudah diberi info tapi belum transfer. Jika kotak ini memberi peringatan <em>"X orang belum transfer &gt; 3 hari"</em>, klik kotaknya lalu kirim pesan pengingat ramah ke pelanggan tersebut.</li>
            <li><strong>Jadwal Aktif (Dibayar)</strong>: pelanggan sudah transfer dan lunas. Sesi siap dijalankan sesuai tanggal.</li>
            <li><strong>Pesanan Selesai (Selesai)</strong>: sesi foto sudah beres dan hasil sudah diserahkan.</li>
        </ol>
        <p><strong>Tips cepat:</strong> Klik langsung salah satu dari 4 kotak di atas untuk menyaring tabel secara otomatis. Klik sekali lagi untuk menampilkan semua pesanan.</p>

        <h5>2. Jadwal Booking (Untuk Cek Kalender Studio)</h5>
        <p>Gunakan halaman ini saat pelanggan bertanya <em>"Tanggal sekian developer kosong nggak?"</em></p>
        <ul>
            <li>Kalender di sebelah kiri menampilkan semua sesi yang sudah terjadwal. Tanggal hari ini ditandai lingkaran hijau.</li>
            <li>Ingin mencatat booking baru di tanggal tertentu? <strong>Klik langsung kotak tanggalnya di kalender</strong> — formulir pesanan akan terbuka dengan tanggal yang sudah terisi otomatis.</li>
            <li><strong>Catatan penting:</strong> Anda hanya bisa mengklik <strong>tanggal hari ini atau tanggal yang akan datang</strong>. Tanggal yang sudah lewat (masa lalu) tidak bisa diklik untuk membuat jadwal baru.</li>
            <li>Perhatikan kotak <strong>Belum Lunas</strong> di sebelah kanan kalender: ini memberi tahu jika ada sesi yang tinggal 3 hari lagi tapi pelanggannya belum membayar.</li>
        </ul>
        """;

    public const string InvoicesHtml = """
        <p>Menu <strong>Riwayat Invoice</strong> mencatat semua transaksi yang sudah berstatus <em>Dibayar</em> agar Anda bisa memantau pemasukan dan menyimpan bukti nota pelanggan.</p>

        <h5>Cara Kerja Perhitungan Invoice (Penting Dibaca)</h5>
        <ul>
            <li><strong>Tanpa payment gateway otomatis:</strong> Pembayaran dilakukan lewat transfer manual oleh pelanggan, bukan verifikasi otomatis dari bank.</li>
            <li><strong>Harga dikunci saat status menjadi <em>Dibayar</em>:</strong> Sebelum pesanan berstatus <em>Dibayar</em>, harga masih mengikuti daftar paket. Begitu status diubah ke <em>Dibayar</em>, harga paket yang dipilih langsung dicatat dan dikunci ke dalam rincian invoice — sehingga perubahan harga paket di kemudian hari tidak mengubah angka invoice lama.</li>
            <li><strong>Selalu cek bukti transaksi:</strong> Karena total di invoice dihitung dari harga paket yang tercatat, <strong>angka tersebut bukan bukti uang sudah masuk rekening</strong>. Selalu periksa foto bukti transfer di halaman detail dan cocokkan dengan mutasi rekening developer.</li>
        </ul>

        <h5>Apa yang Bisa Anda Cek di Sini?</h5>
        <ul>
            <li><strong>Pendapatan Bulan Ini &amp; Hari Ini</strong>: langsung terlihat di kotak atas tanpa perlu merekap satu per satu.</li>
            <li><strong>Mencari Nota Pelanggan</strong>: ketik nama pelanggan atau nomor invoice (contoh: <code>INV-20261128-0001</code>) di kotak pencarian tabel.</li>
            <li><strong>Cek Bukti Transfer &amp; Unduh PDF</strong>: klik tombol <strong>Detail</strong> di sebelah kanan baris invoice untuk memperbesar foto bukti transfer pelanggan dan mengunduh nota PDF.</li>
        </ul>
        """;

    public const string TicketingHtml = """
        <p>Menu <strong>Tiket Bantuan</strong> adalah tempat resmi menampung komplain, laporan kendala, atau pengaduan pelanggan supaya tidak tenggelam di chat WhatsApp dan bisa dipantau sampai tuntas.</p>

        <h5>Dari Mana Tiket Masuk?</h5>
        <ul>
            <li><strong>Dicatat Manual oleh Admin:</strong> Jika pelanggan mengadu lewat WhatsApp, Instagram, atau datang langsung, admin membuat tiket secara manual lewat tombol <strong>Buat Tiket</strong> dan mengisi kategori serta prioritasnya.</li>
            <li><strong>Dari Pengunjung Website (Tanpa Login):</strong> Pengunjung dapat mengirim pengaduan langsung melalui formulir pengaduan khusus di halaman publik (lebih ringkas untuk pelanggan). Tiket yang dikirim pengunjung otomatis masuk dengan prioritas <strong>Tinggi (High)</strong> agar langsung terlihat.</li>
            <li><strong>Status Awal Otomatis:</strong> Setiap tiket baru — baik dari admin maupun pengunjung — otomatis dimulai dengan status <strong>Terbuka (Open)</strong>.</li>
        </ul>

        <h5>Mengenal Kategori, Prioritas, &amp; Status Tiket</h5>
        <ul>
            <li><strong>Kategori:</strong> <em>Hasil Foto</em>, <em>Keterlambatan</em>, <em>Pembayaran</em>, <em>Jasa</em>, dan <em>Lainnya</em>.</li>
            <li><strong>Level Prioritas:</strong> <em>Rendah (Low)</em>, <em>Normal</em>, dan <em>Tinggi (High)</em>.</li>
            <li><strong>Alur Status:</strong> <em>Terbuka (Open)</em> &rarr; <em>Sedang Diproses (In Progress)</em> &rarr; <em>Selesai (Resolved)</em> &rarr; <em>Ditutup (Closed)</em>.</li>
        </ul>

        <h5>Menghubungkan Tiket dengan Pesanan (Opsional)</h5>
        <ul>
            <li><strong>Pencocokan manual oleh admin:</strong> Saat tiket dibuat (baik oleh pengunjung maupun admin), data yang diisi adalah identitas pelapor (<em>nama, email, dan nomor telepon</em>).</li>
            <li><strong>Cara menautkan:</strong> Di formulir <strong>Buat / Edit Tiket</strong>, tersedia pilihan dropdown <strong>Pesanan Terkait</strong> yang menampilkan daftar pesanan lengkap dengan nama, email, dan nomor telepon pelanggan. Jika identitas pelapor cocok dengan salah satu pesanan sebelumnya, pilih pesanan tersebut agar tiket tercatat terhubung dengannya.</li>
            <li><strong>Tidak wajib terhubung ke pesanan:</strong> Tidak semua pengaduan berkaitan dengan pesanan tertentu (misalnya keluhan fasilitas umum seperti area parkir sempit atau ruangan kurang dingin). Jika memang tidak terkait pesanan mana pun, cukup biarkan kolom pesanan terkait kosong.</li>
        </ul>

        <h5>Cara Menangani &amp; Menyelesaikan Tiket</h5>
        <ol>
            <li><strong>Prioritaskan yang mendesak:</strong> Cek kotak <strong>Prioritas Tinggi</strong> lebih dulu, lalu lanjut ke <strong>Belum Ditangani</strong>.</li>
            <li><strong>Selesaikan lewat WhatsApp atau Email:</strong> Tiket hanya berfungsi sebagai pencatatan; komunikasi penyelesaian tetap dilakukan langsung ke pelanggan lewat WhatsApp atau email. Saat sedang ditangani, ubah status ke <strong>Sedang Diproses</strong>.</li>
            <li><strong>Unggah Arsip Percakapan (Sangat Disarankan):</strong> Setelah komunikasi selesai, ekspor bukti chat WhatsApp atau email lalu unggah ke bagian <strong>Arsip Percakapan</strong> di halaman detail tiket sebagai bukti. Bagian ini <em>tidak wajib</em> (opsional), tetapi sangat disarankan untuk dokumentasi developer.</li>
            <li><strong>Isi Catatan Penyelesaian (Wajib):</strong> Saat masalah sudah beres, isi <strong>Catatan Penyelesaian (Resolution Note)</strong> dengan kesimpulan akhir penanganan (bahasa bebas). Begitu dikirim, status tiket otomatis berubah menjadi <strong>Selesai (Resolved)</strong> dan <strong>tidak bisa dibatalkan (undo)</strong>.</li>
            <li><strong>Tutup Tiket:</strong> Setelah berstatus <em>Selesai</em>, tombol <strong>Tutup Tiket (Close)</strong> akan muncul jika tiket sudah benar-benar tuntas dan tidak memerlukan tindak lanjut lagi.</li>
        </ol>
        """;

    public static IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("crm-inquiries-booking", "Pelanggan & Transaksi (CRM)", "Menangani Pesanan & Jadwal", "Alur kerja dari pesan masuk, pengingat transfer, hingga cek kalender developer.", "calendar-check", InquiryBookingHtml),
        new("crm-invoices", "Pelanggan & Transaksi (CRM)", "Mengecek Invoice & Pendapatan", "Cara membaca ringkasan pendapatan, cek bukti transfer, dan unduh nota.", "receipt-text", InvoicesHtml),
        new("crm-ticketing", "Pelanggan & Transaksi (CRM)", "Menangani Keluhan & Tiket", "Cara memprioritaskan komplain pelanggan agar tidak terlewat.", "headset", TicketingHtml)
    ];
}

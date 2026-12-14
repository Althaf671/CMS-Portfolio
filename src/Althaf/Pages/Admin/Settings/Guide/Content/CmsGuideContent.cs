

namespace Althaf.Web.Pages.Admin.Settings.Guide.Content;

public static class CmsGuideContent
{
    public const string DifferenceHtml = """
        <p>Karena sama-sama punya pengelompokan (<em>Kategori &amp; Projek</em> vs <em>Jasa &amp; Paket</em>), admin baru sering mengira kedua menu ini sama. Padahal fungsinya sangat berbeda:</p>

        <h5>Cara Paling Mudah Mengingatnya</h5>
        <ul>
            <li><strong>Blog Portfolio = Album Pajangan Hasil Foto</strong><br />
            Tujuannya <strong>memamerkan kualitas hasil jepretan developer</strong> supaya pengunjung tertarik. Isinya murni foto/projek yang dikelompokkan ke dalam <em>Kategori</em> (mis. album Prewedding, Wisuda, Keluarga). Tidak ada harga dan tidak bisa langsung dipesan.</li>
            <li><strong>Jasa Developer = Daftar Menu Harga</strong><br />
            Tujuannya <strong>menawarkan jasa yang bisa dibeli pelanggan</strong>. Isinya <em>Jasa</em> (jenis jasa) dan <em>Paket</em> (harga, durasi sesi, fasilitas, serta apakah perlu booking jadwal). Data di sini dipakai saat pelanggan mengisi formulir pesanan.</li>
        </ul>

        <h5>Contoh Praktis Sehari-hari</h5>
        <ul>
            <li>Kalau Anda baru selesai memotret klien wisuda dan ingin <strong>memajang fotonya di website</strong> &rarr; buka <strong>Blog Portfolio</strong>.</li>
            <li>Kalau pemilik developer ingin <strong>menaikkan harga paket wisuda</strong> atau menambah paket promo baru &rarr; buka <strong>Jasa Developer</strong>.</li>
        </ul>
        """;

    public const string PortfolioHtml = """
        <p>Menu <strong>Blog Portfolio</strong> adalah etalase hasil foto developer Anda di website. Semua foto yang Anda publikasikan di sini akan dilihat oleh calon pelanggan sebelum mereka memutuskan memesan.</p>

        <h5>Bedanya Kategori dan Projek</h5>
        <ul>
            <li><strong>Kategori</strong> adalah album besarnya, misalnya <em>Prewedding</em>, <em>Wisuda</em>, atau <em>Foto Keluarga</em>.</li>
            <li><strong>Projek</strong> adalah foto-foto yang Anda masukkan ke dalam kategori tersebut.</li>
        </ul>

        <h5>Langkah Menambah Foto Baru ke Website</h5>
        <ol>
            <li>Buka menu <strong>Blog Portfolio</strong>, lalu klik tombol hijau <strong>Tambah</strong> di pojok kanan atas.</li>
            <li>Pilih <strong>Tambah Projek</strong>. Jika kategorinya belum ada, buat dulu lewat <strong>Tambah Kategori</strong>.</li>
            <li>Isi judul foto, pilih kategorinya, unggah gambar terbaik, lalu tentukan statusnya:
                <ul>
                    <li><strong>Draft</strong>: foto disimpan dulu di belakang layar (belum tampil di website). Cocok kalau masih menunggu persetujuan pemilik developer.</li>
                    <li><strong>Dipublikasi</strong>: foto langsung tampil di website dan bisa dilihat semua pengunjung.</li>
                </ul>
            </li>
        </ol>

        <h5>Hal yang Sering Terlewat</h5>
        <p>Perhatikan kotak <strong>Kategori Aktif</strong> di bagian atas. Jika tertulis <em>"1 kategori Belum ada projek "</em>, artinya ada album yang sudah tampil di website tapi isinya masih kosong. Segera tambahkan minimal 1 foto atau nonaktifkan kategorinya sementara agar website tetap terlihat profesional.</p>
        """;

    public const string OfferingCategoriesHtml = """
        <p>Menu <strong>Jasa Developer</strong> adalah daftar menu harga developer Anda. Apa pun yang Anda ubah di sini (nama jasa, harga, durasi foto, atau status aktif) akan menjadi acuan saat pelanggan memesan.</p>

        <h5>Bedanya Jasa dan Paket</h5>
        <ul>
            <li><strong>Jasa</strong> adalah jenis jasa utamanya (contoh: <em>Sewa Studio</em>, <em>Foto Wisuda</em>, <em>Cetak Bingkai</em>).</li>
            <li><strong>Paket</strong> adalah pilihan harga di dalam jasa tersebut (contoh: <em>Paket Wisuda Silver Rp 450.000</em>, <em>Paket Wisuda Gold Rp 850.000</em>).</li>
        </ul>

        <h5>Kapan Menyalakan Opsi "Membutuhkan Jadwal"?</h5>
        <ul>
            <li><strong>Nyalakan</strong> untuk jasa yang memakai ruang developer atau fotografer pada jam tertentu (seperti <em>Sewa Studio</em> atau <em>Foto Keluarga</em>), supaya pelanggan diminta memilih tanggal booking.</li>
            <li><strong>Matikan</strong> untuk jasa yang tidak perlu jadwal ruangan (seperti <em>Cetak Bingkai</em> atau <em>Edit Foto</em>).</li>
        </ul>

        <h5>Tips Mengelola Harga &amp; Paket</h5>
        <ul>
            <li>Jika suatu paket sedang promo berakhir atau sementara tidak tersedia, <strong>jangan langsung dihapus</strong> — cukup ubah statusnya menjadi <strong>Nonaktif</strong> supaya data pesanan lama tetap aman.</li>
            <li>Lihat kotak <strong>Total Pemesan</strong> di bagian atas untuk tahu paket mana yang paling laris bulan ini.</li>
        </ul>
        """;

    public static IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("cms-perbedaan", "Tampilan Website (CMS)", "Beda Portfolio & Jasa Developer", "Penjelasan singkat agar tidak tertukar antara galeri foto dan menu harga.", "layers", DifferenceHtml),
        new("cms-portfolio", "Tampilan Website (CMS)", "Mengelola Galeri Portfolio", "Cara menambah album kategori, mengunggah foto, dan mengatur draft.", "images", PortfolioHtml),
        new("cms-offering-categories", "Tampilan Website (CMS)", "Mengatur Jasa & Harga Paket", "Cara membuat daftar jasa, paket harga, durasi sesi, dan menonaktifkan paket.", "camera", OfferingCategoriesHtml)
    ];
}



namespace Althaf.Web.Pages.Admin.Settings.Guide.Content;

public static class FileToolsGuideContent
{
    public const string FileToolsHtml = """
        <p><strong>Utilitas File</strong> adalah kumpulan alat bawaan untuk mengolah dokumen PDF dan gambar langsung di dalam dashboard Barcelle.</p>

        <h5>Kenapa Harus Pakai Alat Bawaan Ini?</h5>
        <p>Banyak kasus kebocoran data perusahaan terjadi karena dokumen internal (seperti invoice, kontrak, KTP, atau bukti transfer pelanggan) diunggah ke situs pengolah PDF/gambar gratis di internet. Dengan <strong>Utilitas File</strong> bawaan Barcelle, semua file diproses di lingkungan developer sendiri sehingga jauh lebih aman dan terjaga privasinya.</p>

        <h5>Alat Pengolah PDF</h5>
        <ul>
            <li><strong>Compress PDF:</strong> Mengecilkan ukuran file PDF agar ringan dikirim lewat WhatsApp atau email tanpa merusak keterbacaan.</li>
            <li><strong>Image to PDF:</strong> Mengubah satu atau beberapa foto/gambar (misalnya foto bukti transfer atau scan dokumen) menjadi satu file PDF rapi.</li>
            <li><strong>Merge PDF:</strong> Menggabungkan beberapa file PDF terpisah menjadi satu dokumen utuh.</li>
            <li><strong>Split PDF:</strong> Memisahkan halaman tertentu dari satu file PDF besar menjadi file tersendiri.</li>
            <li><strong>Rotate PDF:</strong> Memutar halaman PDF yang posisinya miring atau terbalik agar lurus dan enak dibaca.</li>
            <li><strong>PDF Metadata:</strong> Melihat atau merapikan informasi tersembunyi di dalam file PDF (seperti judul dokumen dan pembuatnya).</li>
            <li><strong>PDF OCR:</strong> Membaca teks dari file PDF hasil scan/foto supaya teksnya bisa disalin dan dicari.</li>
            <li><strong>Digital Signature:</strong> Membubuhkan tanda tangan digital resmi pada dokumen PDF developer (seperti surat perjanjian atau nota resmi).</li>
        </ul>

        <h5>Alat Pengolah Gambar</h5>
        <ul>
            <li><strong>Image Compressor:</strong> Memperkecil ukuran file foto sebelum diunggah ke website atau dikirim ke pelanggan agar lebih cepat dibuka.</li>
            <li><strong>Convert Image to PDF:</strong> Mengubah file gambar menjadi dokumen PDF siap cetak atau kirim.</li>
            <li><strong>Convert Image to WebP:</strong> Mengubah foto (JPG/PNG) menjadi format <em>WebP</em> yang jauh lebih ringan untuk kebutuhan tampilan website developer.</li>
        </ul>

        <p><strong>Catatan:</strong> Anda tidak perlu menghafal cara pakainya di sini — langkah-langkah penggunaan sudah disediakan langsung di halaman masing-masing alat saat Anda membukanya.</p>
        """;

    public static IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("utilitas-file", "Utilitas", "Utilitas File (PDF & Gambar)", "Olah dokumen PDF dan gambar dengan aman langsung di dalam dashboard.", "file-cog", FileToolsHtml)
    ];
}

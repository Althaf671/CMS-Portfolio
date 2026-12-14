

namespace Althaf.Web.Pages.Admin.Settings.Guide.Content;

public static class SettingsGuideContent
{
    public const string SettingsHtml = """
        <p>Halaman <strong>Pengaturan</strong> adalah pusat kontrol untuk akun pribadi Anda dan pengaturan sistem dashboard. Menu yang tampil di sini menyesuaikan hak akses Anda.</p>

        <h5>Menu untuk Semua Admin</h5>
        <ul>
            <li><strong>Profil Saya:</strong> Menampilkan nama pengguna, email, nomor telepon, peran (role), dan status verifikasi dua langkah (MFA) akun Anda.</li>
            <li><strong>Login &amp; Keamanan:</strong> Tempat mengganti <em>Kata Sandi</em>, mengatur <em>Verifikasi Dua Langkah (MFA)</em>, serta memantau <em>Sesi Aktif</em> (perangkat apa saja yang sedang masuk dengan akun Anda).</li>
            <li><strong>Bahasa:</strong> Mengatur bahasa tampilan dashboard. Pengaturan bahasa berlaku <strong>khusus untuk akun Anda sendiri</strong> — jika Anda mengganti bahasa, tampilan admin lain tidak akan ikut berubah.</li>
            <li><strong>Tentang Aplikasi:</strong> Menampilkan versi Barcelle saat ini, informasi lisensi, dan tautan cepat ke halaman Panduan.</li>
        </ul>

        <h5>Menu Khusus SuperAdmin</h5>
        <ul>
            <li><strong>Notifikasi (Global):</strong> Pengaturan pemberitahuan yang berlaku untuk seluruh sistem developer. Menu ini hanya tampil dan dapat diakses oleh <strong>SuperAdmin</strong>.</li>
            <li><strong>Log Aktivitas:</strong> Catatan riwayat aksi penting yang dilakukan di dashboard untuk keperluan audit dan keamanan. Menu ini juga hanya dapat dilihat oleh <strong>SuperAdmin</strong>.</li>
        </ul>
        """;

    public static IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("pengaturan-dashboard", "Pengaturan", "Mengenal Menu Pengaturan", "Fungsi tiap menu pengaturan, bahasa per-akun, sesi aktif, dan batas akses SuperAdmin.", "settings", SettingsHtml)
    ];
}

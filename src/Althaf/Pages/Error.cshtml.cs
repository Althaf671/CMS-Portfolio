/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Althaf.Web.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    public ErrorModel(IWebHostEnvironment env)
    {
        _env = env;
    }

    public new int StatusCode { get; private set; } = 500;
    public string Title { get; private set; } = "";
    public string Message { get; private set; } = "";
    public string RequestId { get; private set; } = "";
    public bool ShowDetails { get; private set; }
    public string? RequestPath { get; private set; }
    public string? ExceptionType { get; private set; }
    public string? ExceptionMessage { get; private set; }
    public string? StackTrace { get; private set; }

    public void OnGet(int? statusCode)
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var ex = feature?.Error;

        StatusCode = statusCode ?? (ex is not null ? 500 : 500);
        RequestPath = feature?.Path;

        (Title, Message) = ex?.GetBaseException() switch
        {
            SocketException => ("Database tidak dapat dihubungi",
                                "Server tidak bisa terhubung ke database. Coba lagi beberapa saat."),
            _ => StatusCode switch
            {
                404 => ("Halaman tidak ditemukan", "Halaman yang kamu cari tidak ada atau sudah dipindahkan."),
                403 => ("Akses ditolak", "Kamu tidak punya izin untuk membuka halaman ini."),
                401 => ("Perlu login", "Silakan login terlebih dahulu."),
                _ => ("Terjadi kesalahan", "Maaf, ada masalah di sisi server. Tim kami sudah dicatat.")
            }
        };

        ShowDetails = _env.IsDevelopment() && ex is not null;
        if (ShowDetails)
        {
            ExceptionType = ex!.GetType().FullName;
            ExceptionMessage = ex.Message;
            StackTrace = ex.ToString();
        }
    }
}
// Dimuat SEKALI di layout (<head> dengan defer). Semua listener dipasang ke `document`
// supaya tetap jalan walau konten diganti htmx.

(() => {
    if (window.__siteInit) return;
    window.__siteInit = true;

    const OVERLAY = '.modal, .offcanvas';
    const OPEN_OVERLAY = '.modal.show, .offcanvas.show';
    const MAIN = '#main';

    // =====================================================================
    // Helpers
    // =====================================================================

    const overlayInstance = (el) =>
        bootstrap.Modal.getInstance(el) ?? bootstrap.Offcanvas.getInstance(el);

    const removeBackdrops = () => {
        document.querySelectorAll('.modal-backdrop, .offcanvas-backdrop').forEach((el) => el.remove());
    };

    // Hapus backdrop yatim + bersihkan state <body>
    const cleanupBackdrops = () => {
        if (document.querySelector(OPEN_OVERLAY)) return; // masih ada yang terbuka

        removeBackdrops();
        document.body.classList.remove('modal-open');
        document.body.style.removeProperty('overflow');
        document.body.style.removeProperty('padding-right');
    };

    const initTooltips = () => {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((el) => {
            bootstrap.Tooltip.getOrCreateInstance(el);
        });
    };

    const refreshUi = () => {
        cleanupBackdrops();
        window.lucide?.createIcons(); // idempotent
        initTooltips();
    };

    // =====================================================================
    // Modal / Offcanvas
    // =====================================================================

    // Bootstrap membuat backdrop SETELAH event show, jadi backdrop yang ada saat ini adalah sisa.
    const onOverlayShow = (e) => {
        const el = e.target;
        if (!(el instanceof HTMLElement)) return;
        const otherOpen = [...document.querySelectorAll(OPEN_OVERLAY)].some((o) => o !== el);
        if (!otherOpen) removeBackdrops();
    };
    document.addEventListener('show.bs.modal', onOverlayShow);
    document.addEventListener('show.bs.offcanvas', onOverlayShow);

    // Backdrop modal mulai memudar bersamaan dengan modal
    document.addEventListener('hide.bs.modal', () => {
        document.querySelectorAll('.modal-backdrop').forEach((b) => b.classList.remove('show'));
    });

    document.addEventListener('hidden.bs.modal', () => setTimeout(cleanupBackdrops, 50));
    document.addEventListener('hidden.bs.offcanvas', () => setTimeout(cleanupBackdrops, 50));

    // =====================================================================
    // HTMX
    // =====================================================================

    // Lampirkan CSRF token otomatis ke semua request HTMX non-GET
    document.addEventListener('htmx:configRequest', (e) => {
        if (e.detail?.verb === 'get') return;
        const token = document.querySelector('meta[name="csrf-token"]')?.getAttribute('content');
        if (token) {
            e.detail.headers['X-CSRF-TOKEN'] = token;
        }
    });

    // Elemen modal/offcanvas/tooltip dibuang htmx saat instance-nya masih hidup:
    // backdrop & tooltip tertinggal. Dispose dulu sebelum elemennya hilang.
    document.addEventListener('htmx:beforeCleanupElement', (e) => {
        const el = e.target;
        if (!(el instanceof HTMLElement)) return;

        if (el.matches(OVERLAY)) {
            overlayInstance(el)?.dispose();
            setTimeout(cleanupBackdrops, 0);
        } else if (el.matches('[data-bs-toggle="tooltip"]')) {
            bootstrap.Tooltip.getInstance(el)?.dispose();
            document.querySelectorAll('.tooltip').forEach((t) => t.remove());
        }
    });

    // Pengaman: request non-GET (delete, post, dll) yang menarget #main tapi response-nya
    // bukan halaman penuh (204, JSON, potongan HTML) tidak akan mengubah apa pun di layar.
    // Daripada UI basi, ambil ulang halaman saat ini ke #main.
    document.addEventListener('htmx:beforeSwap', (e) => {
        const d = e.detail;
        if (!d?.requestConfig || d.requestConfig.verb === 'get') return;
        if (d.target?.id !== 'main') return;

        const status = d.xhr?.status ?? 0;
        if (status < 200 || status >= 300) return;

        const hasMain = status !== 204 && /\sid=["']main["']/.test(d.xhr.responseText || '');
        if (hasMain) return;

        d.shouldSwap = false;
        htmx.ajax('GET', location.href, { target: MAIN, select: MAIN, swap: 'outerHTML' });
    });

    document.addEventListener('htmx:afterSettle', refreshUi);
    document.addEventListener('htmx:historyRestore', refreshUi);

    // =====================================================================
    // Global Submit Button Spinner (Login, Modal, Workflow, Settings, dll.)
    // =====================================================================

    const restoreSpinners = () => {
        document.querySelectorAll('[data-spinner-active="true"]').forEach((btn) => {
            if (btn.dataset.originalHtml !== undefined) {
                btn.innerHTML = btn.dataset.originalHtml;
                delete btn.dataset.originalHtml;
            }
            btn.disabled = false;
            delete btn.dataset.spinnerActive;
        });
    };

    document.addEventListener('submit', (e) => {
        const form = e.target;
        if (!(form instanceof HTMLFormElement)) return;
        if (e.defaultPrevented) return;
        if (form.dataset.noSpinner === 'true'
            || form.closest('.form-drawer, .offcanvas[data-form-drawer]')) return;

        // Hormati HTML5 & jQuery Unobtrusive Validation
        if (typeof form.checkValidity === 'function' && !form.checkValidity()) return;
        if (window.jQuery && jQuery(form).data('validator') && !jQuery(form).valid()) return;

        const btn = (e.submitter instanceof HTMLButtonElement ? e.submitter : null)
            ?? form.querySelector('button[type="submit"]:not(:disabled)');
        if (!btn || btn.dataset.spinnerActive === 'true') return;

        btn.dataset.originalHtml = btn.innerHTML;
        btn.dataset.spinnerActive = 'true';
        btn.disabled = true;

        const label = btn.textContent?.trim();
        const spinner = '<span class="spinner-border spinner-border-sm flex-shrink-0" style="width: 0.9rem; height: 0.9rem; border-width: 0.14em;" role="status" aria-hidden="true"></span>';

        if (label) {
            btn.innerHTML = `<span class="d-inline-flex align-items-center justify-content-center gap-2">${spinner}<span>${label}</span></span>`;
        } else {
            btn.innerHTML = spinner;
        }
    });

    window.addEventListener('pageshow', restoreSpinners);
    document.addEventListener('htmx:afterRequest', restoreSpinners);
    document.addEventListener('htmx:responseError', restoreSpinners);

    // =====================================================================
    // Init
    // =====================================================================

    refreshUi();
})();

// Indonesian currency input mask (UI formatted id-ID, raw decimal submitted to backend)
(() => {
    const fmt = new Intl.NumberFormat('id-ID');

    function initCurrency(input) {
        if (input.dataset.currencyReady === 'true') return;
        input.dataset.currencyReady = 'true';

        const hidden = document.createElement('input');
        hidden.type = 'hidden';
        hidden.name = input.name;
        hidden.value = input.value;

        input.removeAttribute('name');
        input.type = 'text';
        input.inputMode = 'numeric';
        input.autocomplete = 'off';
        input.parentNode.insertBefore(hidden, input.nextSibling);

        const formatDisplay = (raw) => {
            const digits = String(raw || '').replace(/[^\d]/g, '');
            if (!digits) {
                hidden.value = '';
                input.value = '';
                return;
            }
            hidden.value = digits;
            input.value = fmt.format(Number(digits));
        };

        if (input.value) {
            const normalized = String(input.value).trim().replace(',', '.');
            const initialNum = Math.trunc(Number(normalized));
            if (!Number.isNaN(initialNum) && initialNum > 0) {
                formatDisplay(String(initialNum));
            } else {
                hidden.value = '';
                input.value = '';
            }
        }

        input.addEventListener('input', () => formatDisplay(input.value));
    }

    function scan(root = document) {
        root.querySelectorAll('input[data-currency-id]').forEach(initCurrency);
    }

    if (!window.__currencyIdBound) {
        window.__currencyIdBound = true;
        document.addEventListener('DOMContentLoaded', () => scan());
        document.addEventListener('htmx:afterSettle', () => scan());
        document.addEventListener('shown.bs.offcanvas', e => scan(e.target));
        document.addEventListener('shown.bs.modal', e => scan(e.target));
    }

    scan();
})();

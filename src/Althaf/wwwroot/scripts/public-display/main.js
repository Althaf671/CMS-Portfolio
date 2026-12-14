import { Animation } from "./animation.js";
import {
    ASSET_TYPE,
    SVG,
    CAPABILITY_ICONS
} from "./constants.js";
import { Helper } from "./helper.js";

const helper = new Helper();
const animation = new Animation();

// Bootstrap 5 Tooltips & Toast helper
const initTooltips = () => {
    if (!window.bootstrap?.Tooltip) return;
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((el) => {
        new window.bootstrap.Tooltip(el);
    });
};

const showToast = (message) => {
    const toastEl = document.getElementById("publicToast");
    const toastBody = document.getElementById("publicToastBody");
    if (!toastEl || !toastBody || !window.bootstrap?.Toast) return;

    toastBody.textContent = message;
    window.bootstrap.Toast.getOrCreateInstance(toastEl, { delay: 3000 }).show();
};

if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", initTooltips);
} else {
    initTooltips();
}

const currentYear = document.querySelector("#copyright-year");
if (currentYear) currentYear.textContent = helper.getCurrentYear();

const currentTime = document.querySelector("#current-time");
if (currentTime) currentTime.textContent = helper.getCurrentTime();

// Header scroll shadow
const header = document.querySelector("header");
if (header) {
    const onScroll = () => {
        header.classList.toggle("shadow-sm", window.scrollY > 20);
    };
    window.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
}

// Background music control
const playIconContainer = document.querySelector("#play-icon");
const audio = document.querySelector("#background-audio");
const toggle = document.querySelector("#play-bg");

if (playIconContainer && audio && toggle) {
    const playIcon = helper.loadImage(SVG.PLAY_ICON, ASSET_TYPE.SVG);
    playIcon.classList.add("icon-play");
    playIcon.width = 16;
    playIcon.height = 16;
    playIconContainer.appendChild(playIcon);

    const stopIcon = helper.loadImage(SVG.STOP_ICON, ASSET_TYPE.SVG);
    stopIcon.classList.add("icon-stop", "d-none");
    stopIcon.width = 16;
    stopIcon.height = 16;
    playIconContainer.appendChild(stopIcon);

    let shouldResumeAudio = false;

    toggle.addEventListener("click", () => {
        if (audio.paused) {
            helper.playAudio(audio, toggle);
            showToast("Musik latar diputar.");
        } else {
            helper.stopAudio(audio, toggle);
            showToast("Musik latar dihentikan.");
        }
    });

    document.addEventListener("visibilitychange", () => {
        if (document.hidden) {
            shouldResumeAudio = !audio.paused;
            if (shouldResumeAudio) {
                helper.stopAudio(audio, toggle);
            }
        } else if (shouldResumeAudio) {
            helper.playAudio(audio, toggle);
        }
    });
}

// Scroll progress
const percentage = document.querySelector("#scroll-percentage");
const progressBar = document.querySelector("#scroll-progress-bar");
if (percentage && progressBar) {
    window.addEventListener("scroll", () => {
        animation.updateScrollProgress(percentage, progressBar);
    });
    window.addEventListener("resize", () => {
        animation.updateScrollProgress(percentage, progressBar);
    });
    animation.updateScrollProgress(percentage, progressBar);
}

// Back to top
const backToTop = document.querySelector("#back-to-top");
if (backToTop) {
    backToTop.addEventListener("click", () => {
        window.scrollTo({ top: 0, behavior: "smooth" });
    });
}

// Copyright icon
const copyrightContainer = document.querySelector("#copyright-icon");
if (copyrightContainer) {
    const image = helper.loadImage(SVG.COPYRIGHT, ASSET_TYPE.SVG);
    image.width = 14;
    image.height = 14;
    copyrightContainer.appendChild(image);
}

// PORTFOLIO PAGE: Filter Tabs & Modal Detail
const initPortfolioPage = () => {
    const filterTabs = document.getElementById("portfolioFilterTabs");
    const items = document.querySelectorAll(".portfolio-item-col");

    if (filterTabs && items.length > 0) {
        filterTabs.addEventListener("click", (event) => {
            const btn = event.target.closest("button[data-filter]");
            if (!btn) return;

            const filter = btn.dataset.filter;

            filterTabs.querySelectorAll("button[data-filter]").forEach((b) => {
                const isActive = b === btn;
                b.classList.toggle("active", isActive);
                b.classList.toggle("bg-dark", isActive);
                b.classList.toggle("text-white", isActive);
                b.classList.toggle("text-dark", !isActive);
                b.classList.toggle("border", !isActive);
            });

            items.forEach((col) => {
                const match = filter === "all" || col.dataset.category === filter;
                col.classList.toggle("d-none", !match);
            });
        });
    }

    const modalEl = document.getElementById("portfolioDetailModal");
    if (modalEl) {
        modalEl.addEventListener("show.bs.modal", (event) => {
            const card = event.relatedTarget;
            if (!card) return;

            document.getElementById("portfolioModalTitle").textContent = card.dataset.title || "";
            document.getElementById("portfolioModalCategory").textContent = card.dataset.category || "";
            document.getElementById("portfolioModalStatus").textContent = card.dataset.status || "";
            document.getElementById("portfolioModalRole").textContent = card.dataset.role || "-";
            document.getElementById("portfolioModalClient").textContent = card.dataset.client || "-";
            document.getElementById("portfolioModalSource").textContent = card.dataset.source || "-";

            const imgWrap = document.getElementById("portfolioModalImageWrap");
            const imgEl = document.getElementById("portfolioModalImage");
            if (card.dataset.image) {
                imgEl.src = card.dataset.image;
                imgEl.alt = card.dataset.title || "";
                imgWrap.classList.remove("d-none");
            } else {
                imgWrap.classList.add("d-none");
            }

            const fullDesc = card.querySelector(".portfolio-full-desc");
            document.getElementById("portfolioModalDesc").innerHTML = fullDesc ? fullDesc.innerHTML : "";

            const techContainer = document.getElementById("portfolioModalTech");
            const techWrap = document.getElementById("portfolioModalTechWrap");
            techContainer.innerHTML = "";
            try {
                const techList = JSON.parse(card.dataset.tech || "[]");
                if (techList.length > 0) {
                    techList.forEach((t) => {
                        const badge = document.createElement("span");
                        badge.className = "badge rounded-pill text-bg-light border text-dark fw-normal";
                        badge.textContent = t;
                        techContainer.appendChild(badge);
                    });
                    techWrap.classList.remove("d-none");
                } else {
                    techWrap.classList.add("d-none");
                }
            } catch {
                techWrap.classList.add("d-none");
            }

            const linkEl = document.getElementById("portfolioModalLink");
            if (card.dataset.url) {
                linkEl.href = card.dataset.url;
                linkEl.classList.remove("d-none");
            } else {
                linkEl.classList.add("d-none");
            }
        });
    }
};

// CONTACT PAGE: Live Validation, Disabled Submit Until Valid, & Alerts
const initContactPage = () => {
    const form = document.getElementById("contact-form");
    if (!form) return;

    const submitBtn = document.getElementById("contact-submit");
    const alertSuccess = document.getElementById("contact-alert-success");
    const alertError = document.getElementById("contact-alert-error");

    const nameInput = document.getElementById("contact-name");
    const emailInput = document.getElementById("contact-mail");
    const phoneInput = document.getElementById("contact-phone");
    const subjectInput = document.getElementById("contact-subject");
    const messageInput = document.getElementById("contact-message");
    const termsInput = document.getElementById("contact-terms");

    const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
    const PHONE_REGEX = /^[0-9+\-\s()]{9,20}$/;

    const validators = [
        { el: nameInput, check: (v) => v.trim().length >= 2 },
        { el: emailInput, check: (v) => EMAIL_REGEX.test(v.trim()) },
        { el: phoneInput, check: (v) => PHONE_REGEX.test(v.trim()) },
        { el: subjectInput, check: (v) => v.trim().length > 0 },
        { el: messageInput, check: (v) => v.trim().length >= 10 },
        { el: termsInput, check: (_, el) => el.checked }
    ];

    const validateField = ({ el, check }, showFeedback) => {
        const isValid = check(el.value ?? "", el);
        if (showFeedback) {
            el.classList.toggle("is-valid", isValid);
            el.classList.toggle("is-invalid", !isValid);
        }
        return isValid;
    };

    const updateSubmitState = () => {
        const allValid = validators.every((v) => v.check(v.el.value ?? "", v.el));
        submitBtn.disabled = !allValid;
        return allValid;
    };

    validators.forEach((v) => {
        const evt = v.el.type === "checkbox" || v.el.tagName === "SELECT" ? "change" : "input";
        v.el.addEventListener(evt, () => {
            validateField(v, true);
            alertError?.classList.add("d-none");
            updateSubmitState();
        });
    });

    form.addEventListener("submit", (event) => {
        event.preventDefault();

        const results = validators.map((v) => validateField(v, true));
        const allValid = results.every(Boolean);

        if (!allValid) {
            alertSuccess?.classList.add("d-none");
            alertError?.classList.remove("d-none");
            return;
        }

        alertError?.classList.add("d-none");
        alertSuccess?.classList.remove("d-none");
        showToast("Pesan berhasil divalidasi dan siap dikirim!");

        const subject = `[Portofolio] ${subjectInput.value} - ${nameInput.value.trim()}`;
        const body = [
            `Nama: ${nameInput.value.trim()}`,
            `Email: ${emailInput.value.trim()}`,
            `Telepon: ${phoneInput.value.trim()}`,
            `Subjek: ${subjectInput.value}`,
            "",
            messageInput.value.trim()
        ].join("\n");

        window.location.href = `mailto:althafmain@gmail.com?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`;

        form.reset();
        validators.forEach((v) => v.el.classList.remove("is-valid", "is-invalid"));
        updateSubmitState();
    });

    updateSubmitState();
};

const page = document.body.dataset.page;

if (page === "portfolio") {
    initPortfolioPage();
}

if (page === "contact") {
    initContactPage();
}

// Data loader for Home & Capabilities
if (page === "home" || page === "capabilities") {
    helper.loadData("/data.json")
        .then((data) => {
            const byId = (id) => document.getElementById(id);

            const el = (tag, className, text, attrs) => {
                const node = document.createElement(tag);
                if (className) node.className = className;
                if (text !== undefined && text !== null) node.textContent = text;
                if (attrs) Object.entries(attrs).forEach(([k, v]) => node.setAttribute(k, v));
                return node;
            };

            const findContact = (key) =>
                data.about.contact.find((item) => item[key])?.[key];

            const linkedIn = findContact("linkedIn");

            const renderHero = () => {
                const shortDesc = byId("short-description");
                if (shortDesc) shortDesc.textContent = data.about["short-description"];

                const roleList = document.querySelector(".list-role-domicile ol");
                if (roleList) {
                    roleList.innerHTML = "";
                    [
                        ["Role", data.about.role[0]],
                        ["Experience", data.about.yoe],
                        ["Based in", data.about.domicile]
                    ].forEach(([label, value]) => {
                        const li = el("li", "d-flex flex-column");
                        li.append(
                            el("span", "text-uppercase small text-secondary fw-semibold", label),
                            el("span", "fw-medium text-dark", value)
                        );
                        roleList.appendChild(li);
                    });
                }

                const heroName = byId("hero-name");
                if (heroName) heroName.textContent = data.about.name;

                const heroLinkedIn = byId("hero-linkedin");
                if (heroLinkedIn && linkedIn) heroLinkedIn.href = linkedIn;
            };

            const renderSkills = () => {
                const grid = document.querySelector(".skills-grid");
                if (!grid) return;

                data.skills.forEach((item) => {
                    const col = el("div", "col-12 col-md-4");
                    const card = el("div", "card feature-card h-100 border rounded-4 p-4 shadow-sm");

                    const icon = helper.loadImage(CAPABILITY_ICONS[item.icon], ASSET_TYPE.SVG);
                    icon.alt = "";
                    icon.width = 28;
                    icon.height = 28;

                    const iconBox = el("div", "d-inline-flex align-items-center justify-content-center bg-light border rounded-3 mb-3 p-2 align-self-start");
                    iconBox.appendChild(icon);

                    const body = el("div");
                    body.append(
                        el("h4", "h6 fw-medium mb-2", item.name),
                        el("p", "text-secondary mb-0 small", item.description)
                    );

                    card.append(iconBox, body);
                    col.appendChild(card);
                    grid.appendChild(col);
                });
            };

            const renderTechMarquee = () => {
                const track = byId("tech-marquee-track");
                if (!track) return;

                data.techstacks.forEach((name) => {
                    track.appendChild(
                        el("span", "badge rounded-pill text-bg-light border text-dark fw-normal px-3 py-2", name)
                    );
                });
            };

            const renderApproach = () => {
                const template = document.querySelector(".approach-card");
                if (!template) return;

                const blank = template.cloneNode(true);
                let last = template;

                data["design-approach"].forEach((approach, i) => {
                    let card = template;

                    if (i > 0) {
                        card = blank.cloneNode(true);
                        card.removeAttribute("id");
                        card.removeAttribute("aria-labelledby");
                        card.querySelectorAll("[id]").forEach((n) => n.removeAttribute("id"));
                        card.querySelector(".section-label")?.remove();

                        last.after(card);
                        last = card;
                    }

                    const q = (selector) => card.querySelector(selector);

                    q(".approach-card__title").textContent = approach.header.title;
                    q(".approach-card__lead").textContent = approach.header.lead;

                    const descEl = q(".approach-card__description");
                    descEl.textContent = "";
                    const [before, after] = approach.description.split(approach.highlight);
                    descEl.append(
                        before,
                        el("strong", "text-dark", approach.highlight),
                        after ?? ""
                    );

                    const detailsEl = q(".approach-card__details");
                    detailsEl.innerHTML = "";
                    approach.details.forEach((text) =>
                        detailsEl.appendChild(el("li", "mb-2 text-secondary", text))
                    );

                    q(".approach-card__footer span:first-child").textContent = approach.footer.label;
                    q(".approach-card__index").textContent = approach.footer.hint;

                    const stack = q(".approach-stack");
                    stack.innerHTML = "";

                    approach.images.forEach((item) => {
                        const button = el("button", "btn p-0 border-0 w-100 text-start", "", {
                            type: "button",
                            "aria-label": "Tampilkan contoh kode berikutnya"
                        });

                        const img = helper.loadImage(item.name, ASSET_TYPE.WEBP);
                        img.alt = item.alt;
                        img.loading = "lazy";
                        img.className = "img-fluid rounded-3 border shadow-sm w-100";

                        button.appendChild(img);
                        stack.appendChild(button);
                    });

                    const items = [...stack.children];
                    let active = 0;

                    items.forEach((item) => {
                        item.addEventListener("click", () => {
                            active = (active + 1) % items.length;
                            helper.updateCodeStack(items, active);
                        });
                    });

                    helper.updateCodeStack(items, active);
                });
            };

            const renderCapabilitiesPage = () => {
                const c = data["capabilities-page"];
                if (!c) return;

                const COLUMNS = ["type", "stack", "cost", "duration", "deliverable"];

                byId("capabilities-title").textContent = c.title;
                byId("capabilities-lead").textContent = c.lead;
                byId("capabilities-note").textContent = c.note;
                byId("capabilities-caption").textContent = c.caption;

                const headRow = byId("capabilities-head");
                COLUMNS.forEach((key, i) => {
                    const th = el("th", "small text-uppercase text-secondary fw-semibold py-3", null, { scope: "col" });
                    th.append(
                        el("span", "font-monospace me-1", String(i + 1).padStart(2, "0")),
                        `· ${c.columns[key]}`
                    );
                    headRow.appendChild(th);
                });

                const table = byId("capabilities-table");

                c.items.forEach((item) => {
                    const tbody = el("tbody");

                    item.options.forEach((option, i) => {
                        const tr = el("tr");

                        if (i === 0) {
                            const th = el("th", "align-top py-3", null, {
                                scope: "rowgroup",
                                rowspan: String(item.options.length)
                            });
                            th.append(
                                el("div", "fw-semibold text-dark mb-1", item.type),
                                el("div", "small fw-normal text-secondary", item.summary)
                            );
                            tr.appendChild(th);
                        }

                        const stackCell = el("td", "align-top py-3");
                        const stack = el("div", "d-flex flex-column gap-2");

                        if (option.label) {
                            stack.appendChild(el("span", "small fw-semibold text-dark", option.label));
                        }

                        const chips = el("ul", "list-unstyled d-flex flex-wrap gap-1 mb-0");
                        option.stack.forEach((name) =>
                            chips.appendChild(el("li", "badge rounded-pill text-bg-light border text-dark fw-normal", name))
                        );
                        stack.appendChild(chips);
                        stackCell.appendChild(stack);

                        tr.append(
                            stackCell,
                            el("td", "align-top py-3 fw-semibold text-nowrap font-monospace", option.cost),
                            el("td", "align-top py-3 text-nowrap text-secondary", option.duration),
                            el("td", "align-top py-3 small text-secondary", option.deliverable)
                        );

                        tbody.appendChild(tr);
                    });

                    table.appendChild(tbody);
                });
            };

            const renderFaq = () => {
                const f = data["capabilities-page"].faq;
                const list = byId("faq-list");
                if (!f || !list) return;

                byId("faq-title").textContent = f.title;

                f.items.forEach((entry, i) => {
                    const headingId = `faq-heading-${i}`;
                    const collapseId = `faq-collapse-${i}`;

                    const item = el("div", "accordion-item");

                    const headerEl = el("h3", "accordion-header", null, { id: headingId });
                    const button = el("button", "accordion-button collapsed fw-medium", entry.question, {
                        type: "button",
                        "data-bs-toggle": "collapse",
                        "data-bs-target": `#${collapseId}`,
                        "aria-expanded": "false",
                        "aria-controls": collapseId
                    });
                    headerEl.appendChild(button);

                    const collapse = el("div", "accordion-collapse collapse", null, {
                        id: collapseId,
                        "aria-labelledby": headingId,
                        "data-bs-parent": "#faq-list"
                    });

                    const body = el("div", "accordion-body text-secondary", entry.answer);
                    collapse.appendChild(body);

                    item.append(headerEl, collapse);
                    list.appendChild(item);
                });
            };

            if (page === "home") {
                renderHero();
                renderSkills();
                renderTechMarquee();
                renderApproach();
            }

            if (page === "capabilities") {
                renderCapabilitiesPage();
                renderFaq();
            }
        });
}

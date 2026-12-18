(function () {
    'use strict';

    const TEMPLATES = [
        {
            id: 'crt-vcr', name: 'Midnight CRT', key: '1', accent: '#5ce1ff',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#040711"/><rect x="20" y="10" width="80" height="46" rx="7" fill="#1e2430" stroke="rgba(255,255,255,0.22)"/><rect x="26" y="15" width="54" height="36" rx="5" fill="#0a297a"/><rect x="33" y="27" width="38" height="4" rx="2" fill="#a5f3fc"/><rect x="33" y="34" width="24" height="4" rx="2" fill="#7dd3fc"/><circle cx="90" cy="24" r="4" fill="#3f4654"/><circle cx="90" cy="36" r="4" fill="#3f4654"/></svg>`
        },
        {
            id: 'constellation', name: 'Starlight Constellation', key: '2', accent: '#a5b4fc',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#05091d"/><line x1="20" y1="46" x2="48" y2="20" stroke="#60a5fa" stroke-width="1.3" opacity="0.55"/><line x1="48" y1="20" x2="78" y2="40" stroke="#fde68a" stroke-width="1.8"/><line x1="78" y1="40" x2="102" y2="18" stroke="#a5b4fc" stroke-width="1.2" stroke-dasharray="3 3" opacity="0.6"/><circle cx="20" cy="46" r="2.2" fill="#93c5fd"/><circle cx="48" cy="20" r="3" fill="#bfdbfe"/><circle cx="78" cy="40" r="5" fill="#ffffff"/><circle cx="102" cy="18" r="2.2" fill="#818cf8"/></svg>`
        },
        {
            id: 'rose-briar', name: 'Briar & Rose', key: '3', accent: '#fb7185',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#a81214"/><path d="M22 44 Q38 18 58 34 T98 20" fill="none" stroke="#2D5BFF" stroke-width="2.4"/><rect x="20" y="28" width="80" height="9" rx="3" fill="#FFF8F2" opacity="0.92"/><circle cx="38" cy="22" r="6" fill="#FFF1E0"/><circle cx="68" cy="34" r="6.5" fill="#FFB7C5"/><circle cx="94" cy="20" r="5.5" fill="#FFD23F"/></svg>`
        },
        {
            id: 'kinetic-pop', name: 'Kinetic Pop', key: '4', accent: '#f26d99',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#F6EAD2"/><circle cx="96" cy="18" r="9" fill="#F26D99"/><circle cx="96" cy="33" r="9" fill="#D5D262"/><circle cx="96" cy="48" r="9" fill="none" stroke="#F26D99" stroke-width="1.2"/><rect x="14" y="14" width="52" height="15" rx="4" fill="#D5D262"/><rect x="20" y="32" width="44" height="11" rx="3" fill="#F26D99"/><line x1="16" y1="51" x2="74" y2="51" stroke="#F26D99" stroke-width="2"/></svg>`
        },
        {
            id: 'fisheye-3d', name: 'Fisheye 3D', key: '5', accent: '#38bdf8',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#060919"/><ellipse cx="60" cy="33" rx="50" ry="29" fill="none" stroke="#38bdf8" stroke-width="1" opacity="0.35"/><path d="M12 15 Q60 3 108 15" fill="none" stroke="#38bdf8" stroke-width="0.9" opacity="0.4"/><path d="M12 51 Q60 63 108 51" fill="none" stroke="#818cf8" stroke-width="0.9" opacity="0.4"/><rect x="40" y="23" width="40" height="20" rx="5" fill="#0f172a" stroke="#38bdf8" stroke-width="1.6"/><rect x="47" y="30" width="26" height="4.5" rx="2" fill="#f8fafc"/></svg>`
        },
        {
            id: 'newsprint-cut', name: 'Newsprint Match-Cut', key: '6', accent: '#f7ee4c',
            svg: `<svg viewBox="0 0 120 66"><rect width="120" height="66" fill="#efece0"/><rect x="14" y="9" width="84" height="4" rx="1" fill="#1a1916" opacity="0.22"/><rect x="10" y="19" width="96" height="4.5" rx="1" fill="#1a1916" opacity="0.48"/><rect x="44" y="28" width="32" height="10" rx="1" fill="#f7ee4c"/><rect x="12" y="31" width="26" height="4.5" rx="1" fill="#1a1916" opacity="0.85"/><rect x="47" y="31" width="26" height="4.5" rx="1" fill="#151411"/><rect x="82" y="31" width="26" height="4.5" rx="1" fill="#1a1916" opacity="0.85"/><rect x="16" y="43" width="88" height="4.5" rx="1" fill="#1a1916" opacity="0.48"/><rect x="12" y="53" width="80" height="4" rx="1" fill="#1a1916" opacity="0.22"/></svg>`
        },
        {
            id: 'fav-mix', name: 'Favourite Mix (Auto)', key: '7', accent: '#fbbf24', isMeta: true,
            svg: `<svg viewBox="0 0 120 66"><rect x="0" y="0" width="60" height="33" fill="#091538"/><rect x="60" y="0" width="60" height="33" fill="#a81214"/><rect x="0" y="33" width="60" height="33" fill="#efece0"/><rect x="60" y="33" width="60" height="33" fill="#F6EAD2"/><circle cx="60" cy="33" r="14" fill="#0c0f18" stroke="#fbbf24" stroke-width="1.8"/><path d="M60 22.5 L63.1 28.8 L70 29.8 L65 34.7 L66.2 41.6 L60 38.3 L53.8 41.6 L55 34.7 L50 29.8 L56.9 28.8 Z" fill="#fde047"/></svg>`
        }
    ];

    let cfg = {
        port: 41937,
        template: 'fav-mix',
        pauseMode: 'any-app',
        ignoreConsoleWindow: true,
        fps: 30,
        dprCap: 1.0,
        fxLevel: 'full',
        glowIntensity: 100,
        revealMode: 'type',
        favorites: [],
        checkUpdatesOnStart: true
    };
    let runtime = { serverUp: false, wpHostRunning: false, wpPaused: false, wpReason: '', trackText: 'Idle' };

    const tplGrid = document.getElementById('template-grid');
    const lblFavSummary = document.getElementById('lbl-fav-summary');
    const lblBackend = document.getElementById('lbl-backend');
    const dotBackend = document.getElementById('dot-backend');
    const lblWallpaper = document.getElementById('lbl-wallpaper');
    const dotWallpaper = document.getElementById('dot-wallpaper');
    const lblTrack = document.getElementById('lbl-track');
    const btnToggleWp = document.getElementById('btn-toggle-wp');
    const btnOpenStudio = document.getElementById('btn-open-studio');
    const btnCheckUpdates = document.getElementById('btn-check-updates');
    const btnIgnoreConsole = document.getElementById('btn-ignore-console');
    const btnUpdStart = document.getElementById('btn-upd-start');
    const rngGlow = document.getElementById('rng-glow');
    const saveIndicator = document.getElementById('save-indicator');
    const updateBanner = document.getElementById('update-banner');
    const updateBannerText = document.getElementById('update-banner-text');
    const updateBannerLink = document.getElementById('update-banner-link');
    const btnCloseUpdate = document.getElementById('btn-close-update');

    // Pointer-tracking optical reflections on all Liquid Glass panels
    document.querySelectorAll('.lg-card').forEach(card => {
        card.addEventListener('pointermove', e => {
            const r = card.getBoundingClientRect();
            if (r.width <= 0 || r.height <= 0) return;
            const px = Math.max(0, Math.min(100, ((e.clientX - r.left) / r.width) * 100));
            const py = Math.max(0, Math.min(100, ((e.clientY - r.top) / r.height) * 100));
            card.style.setProperty('--mx', px.toFixed(1) + '%');
            card.style.setProperty('--my', py.toFixed(1) + '%');
        });
    });

    function spawnRipple(el, ev) {
        const r = el.getBoundingClientRect();
        const span = document.createElement('span');
        span.className = 'lg-ripple';
        const size = Math.max(r.width, r.height) * 0.55;
        span.style.width = size + 'px';
        span.style.height = size + 'px';
        span.style.left = (ev.clientX - r.left) + 'px';
        span.style.top = (ev.clientY - r.top) + 'px';
        el.appendChild(span);
        setTimeout(() => span.remove(), 560);
    }

    function flashSaved(msg, color) {
        if (!saveIndicator) return;
        saveIndicator.textContent = msg || 'Saved & Synced';
        saveIndicator.style.color = color || '#86efac';
        saveIndicator.style.opacity = '1';
    }

    async function saveConfig() {
        flashSaved('Saving...', '#bae6fd');
        try {
            const r = await fetch('/api/console/config', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(cfg)
            });
            if (r.ok) {
                const res = await r.json();
                const nextCfg = res.config || res;
                cfg = Object.assign(cfg, nextCfg);
                if (typeof cfg.favorites === 'string') cfg.favorites = cfg.favorites ? [cfg.favorites] : [];
                if (!Array.isArray(cfg.favorites)) cfg.favorites = [];
                if (res.backendSynced === false) {
                    flashSaved('Saved (Start/Restart Wallpaper to apply live)', '#fde047');
                } else {
                    flashSaved('Saved & Synced Live', '#86efac');
                }
            } else {
                flashSaved('Save error', '#f87171');
            }
        } catch {
            flashSaved('Console bridge disconnected — reopen Open_Console.bat', '#f87171');
        }
    }

    function renderTemplates() {
        tplGrid.innerHTML = '';
        const favs = Array.isArray(cfg.favorites) ? cfg.favorites : [];
        lblFavSummary.textContent = `${favs.length} Favourite${favs.length === 1 ? '' : 's'}`;

        const activeMeta = TEMPLATES.find(t => t.id === cfg.template);
        if (activeMeta) {
            document.documentElement.style.setProperty('--accent', activeMeta.accent);
        }

        TEMPLATES.forEach((tpl, idx) => {
            const isActive = cfg.template === tpl.id;
            const isFav = favs.includes(tpl.id);
            const card = document.createElement('button');
            card.type = 'button';
            card.className = 'tpl-card' + (isActive ? ' active' : '');
            card.style.setProperty('--tpl-accent', tpl.accent);
            card.style.animationDelay = (idx * 35) + 'ms';

            const favTag = tpl.isMeta
                ? (favs.length > 0 ? `${favs.length} favs` : 'All')
                : `#${tpl.key}`;

            card.innerHTML = `
                <div class="tpl-thumb">${tpl.svg}</div>
                <div class="tpl-meta">
                    <span class="tpl-name">${tpl.name}</span>
                    <span class="tpl-key">${favTag}</span>
                </div>`;

            if (!tpl.isMeta) {
                const star = document.createElement('span');
                star.className = 'tpl-star' + (isFav ? ' is-fav' : '');
                star.innerHTML = isFav ? '&#9733;' : '&#9734;';
                star.title = isFav ? 'Remove from Favourites' : 'Add to Favourites';
                star.addEventListener('click', ev => {
                    ev.stopPropagation();
                    const cur = Array.isArray(cfg.favorites) ? cfg.favorites.slice() : [];
                    if (cur.includes(tpl.id)) {
                        cfg.favorites = cur.filter(x => x !== tpl.id);
                    } else {
                        cfg.favorites = cur.concat(tpl.id);
                    }
                    renderTemplates();
                    saveConfig();
                });
                card.appendChild(star);
            }

            // 3D magnetic mouse hover reaction + optical reflection
            card.addEventListener('pointermove', ev => {
                const r = card.getBoundingClientRect();
                const nx = (ev.clientX - r.left) / r.width;
                const ny = (ev.clientY - r.top) / r.height;
                card.style.setProperty('--cmx', (nx * 100).toFixed(1) + '%');
                card.style.setProperty('--cmy', (ny * 100).toFixed(1) + '%');
                const rx = (0.5 - ny) * 9;
                const ry = (nx - 0.5) * 11;
                card.style.transform = `perspective(700px) rotateX(${rx.toFixed(2)}deg) rotateY(${ry.toFixed(2)}deg) translateY(-2px) scale(1.025)`;
            });
            card.addEventListener('pointerleave', () => {
                card.style.transform = '';
            });
            card.addEventListener('click', ev => {
                spawnRipple(card, ev);
                cfg.template = tpl.id;
                renderTemplates();
                saveConfig();
            });

            tplGrid.appendChild(card);
        });
    }

    function renderSettings() {
        document.querySelectorAll('.seg-group').forEach(grp => {
            const key = grp.dataset.setting;
            const curVal = String(cfg[key]);
            grp.querySelectorAll('.lg-pill').forEach(btn => {
                btn.classList.toggle('active', String(btn.dataset.val) === curVal);
            });
        });

        const pauseMap = { 'any-app': 'Any App', 'maximized': 'Maximized', 'off': 'Off' };
        document.getElementById('val-pause').textContent = pauseMap[cfg.pauseMode] || cfg.pauseMode;
        document.getElementById('val-fps').textContent = `${cfg.fps} fps`;
        document.getElementById('val-dpr').textContent = `${cfg.dprCap}x`;
        const fxMap = { full: 'Full', subtle: 'Subtle', clean: 'Clean' };
        document.getElementById('val-fx').textContent = fxMap[cfg.fxLevel] || cfg.fxLevel;
        const revMap = { type: 'VCR', karaoke: 'Karaoke', fade: 'Glow' };
        document.getElementById('val-reveal').textContent = revMap[cfg.revealMode] || cfg.revealMode;
        document.getElementById('val-glow').textContent = `${cfg.glowIntensity}%`;
        rngGlow.value = String(cfg.glowIntensity);

        btnIgnoreConsole.setAttribute('aria-pressed', cfg.ignoreConsoleWindow ? 'true' : 'false');
        btnUpdStart.setAttribute('aria-pressed', cfg.checkUpdatesOnStart ? 'true' : 'false');
    }

    function renderRuntime() {
        dotBackend.className = 'dot ' + (runtime.serverUp ? 'ok' : 'err');
        lblBackend.textContent = runtime.serverUp ? `Backend Online :${cfg.port}` : 'Backend Offline';

        if (!runtime.wpHostRunning) {
            dotWallpaper.className = 'dot';
            lblWallpaper.textContent = 'Wallpaper Stopped';
            btnToggleWp.textContent = 'Start Wallpaper';
            btnToggleWp.className = 'lg-btn primary';
        } else if (runtime.wpPaused) {
            dotWallpaper.className = 'dot warn';
            lblWallpaper.textContent = runtime.wpReason ? `Paused (${runtime.wpReason})` : 'Paused (App Open)';
            btnToggleWp.textContent = 'Stop Wallpaper';
            btnToggleWp.className = 'lg-btn danger';
        } else {
            dotWallpaper.className = 'dot ok';
            lblWallpaper.textContent = 'Wallpaper Active';
            btnToggleWp.textContent = 'Stop Wallpaper';
            btnToggleWp.className = 'lg-btn danger';
        }

        lblTrack.textContent = runtime.trackText || 'Idle';
    }

    // Segmented button handlers
    document.querySelectorAll('.seg-group').forEach(grp => {
        const key = grp.dataset.setting;
        grp.querySelectorAll('.lg-pill').forEach(btn => {
            btn.addEventListener('click', ev => {
                spawnRipple(btn, ev);
                const raw = btn.dataset.val;
                if (key === 'fps') cfg[key] = parseInt(raw, 10) || 30;
                else if (key === 'dprCap') cfg[key] = parseFloat(raw) || 1.0;
                else cfg[key] = raw;
                renderSettings();
                saveConfig();
            });
        });
    });

    btnIgnoreConsole.addEventListener('click', () => {
        cfg.ignoreConsoleWindow = !cfg.ignoreConsoleWindow;
        renderSettings();
        saveConfig();
    });

    btnUpdStart.addEventListener('click', () => {
        cfg.checkUpdatesOnStart = !cfg.checkUpdatesOnStart;
        renderSettings();
        saveConfig();
    });

    let glowDebounce = null;
    rngGlow.addEventListener('input', () => {
        cfg.glowIntensity = parseInt(rngGlow.value, 10) || 0;
        document.getElementById('val-glow').textContent = `${cfg.glowIntensity}%`;
        clearTimeout(glowDebounce);
        glowDebounce = setTimeout(saveConfig, 60);
    });

    btnToggleWp.addEventListener('click', async ev => {
        spawnRipple(btnToggleWp, ev);
        const action = runtime.wpHostRunning ? 'stop' : 'start';
        btnToggleWp.textContent = action === 'start' ? 'Starting...' : 'Stopping...';
        try {
            await fetch(`/api/console/wallpaper?action=${action}`, { method: 'POST' });
        } catch {}
        setTimeout(pollStatus, 650);
    });

    btnOpenStudio.addEventListener('click', async ev => {
        spawnRipple(btnOpenStudio, ev);
        try { await fetch('/api/console/studio', { method: 'POST' }); } catch {}
    });

    btnCheckUpdates.addEventListener('click', async ev => {
        spawnRipple(btnCheckUpdates, ev);
        updateBanner.hidden = false;
        updateBannerText.textContent = 'Checking GitHub for updates...';
        try {
            const r = await fetch('/api/console/updates', { cache: 'no-store' });
            const d = await r.json();
            updateBannerText.textContent = d.summary || 'Update check complete.';
            if (d.url) updateBannerLink.href = d.url;
        } catch {
            updateBannerText.textContent = 'Could not reach GitHub API.';
        }
    });

    btnCloseUpdate.addEventListener('click', () => { updateBanner.hidden = true; });

    // Keyboard shortcuts 1-7
    window.addEventListener('keydown', ev => {
        if (ev.key >= '1' && ev.key <= '7') {
            const t = TEMPLATES.find(x => x.key === ev.key);
            if (t) {
                cfg.template = t.id;
                renderTemplates();
                saveConfig();
            }
        }
    });

    async function pollStatus() {
        try {
            const r = await fetch('/api/console/status', { cache: 'no-store' });
            if (r.ok) {
                runtime = await r.json();
                renderRuntime();
            }
        } catch {}
    }

    async function init() {
        try {
            const r = await fetch('/api/console/config', { cache: 'no-store' });
            if (r.ok) {
                cfg = Object.assign(cfg, await r.json());
                if (typeof cfg.favorites === 'string') cfg.favorites = cfg.favorites ? [cfg.favorites] : [];
                if (!Array.isArray(cfg.favorites)) cfg.favorites = [];
            }
        } catch {}
        renderTemplates();
        renderSettings();
        await pollStatus();
        setInterval(pollStatus, 1200);
    }

    init();
})();

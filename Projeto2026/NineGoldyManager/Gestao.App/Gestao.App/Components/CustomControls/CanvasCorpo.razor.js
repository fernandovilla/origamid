// Módulo ES carregado via IJSRuntime.InvokeAsync<IJSObjectReference>("import", ...)
// Os traços são guardados em coordenadas normalizadas (0..1), então o desenho
// acompanha o redimensionamento da tela e a rotação do tablet.

const estados = new WeakMap();
const LARGURA_REF = 500; // espessura (w) é relativa a um canvas de 500px de largura

export function iniciar(canvas, img, dotnetRef, jsonInicial) {
    const est = {
        canvas, img, dotnetRef,
        ctx: canvas.getContext('2d'),
        tracos: [], atual: null,
        ferramenta: 'caneta', cor: '#d6336c', espessura: 3,
        pointerId: null
    };
    estados.set(canvas, est);

    if (jsonInicial) {
        try { est.tracos = JSON.parse(jsonInicial) ?? []; } catch { est.tracos = []; }
    }

    est.ro = new ResizeObserver(() => ajustarTamanho(est));
    est.ro.observe(canvas);

    est.onDown = e => aoPressionar(est, e);
    est.onMove = e => aoMover(est, e);
    est.onUp = e => aoSoltar(est, e);
    est.onMenu = e => e.preventDefault();

    canvas.addEventListener('pointerdown', est.onDown);
    canvas.addEventListener('pointermove', est.onMove);
    canvas.addEventListener('pointerup', est.onUp);
    canvas.addEventListener('pointercancel', est.onUp);
    canvas.addEventListener('contextmenu', est.onMenu);

    ajustarTamanho(est);
}

export function destruir(canvas) {
    const est = estados.get(canvas);
    if (!est) return;
    est.ro.disconnect();
    canvas.removeEventListener('pointerdown', est.onDown);
    canvas.removeEventListener('pointermove', est.onMove);
    canvas.removeEventListener('pointerup', est.onUp);
    canvas.removeEventListener('pointercancel', est.onUp);
    canvas.removeEventListener('contextmenu', est.onMenu);
    estados.delete(canvas);
}

export function definirFerramenta(canvas, f) { 
    const e = estados.get(canvas); if (e) e.ferramenta = f; 
}

export function definirCor(canvas, c) { 
    const e = estados.get(canvas); if (e) e.cor = c; 
}

export function definirEspessura(canvas, w) { 
    const e = estados.get(canvas); if (e) e.espessura = w; 
}

export function desfazer(canvas) {
    const est = estados.get(canvas);
    if (!est || !est.tracos.length) return;
    est.tracos.pop();
    redesenhar(est); notificar(est);
}

export function limpar(canvas) {
    const est = estados.get(canvas);
    if (!est) return;
    est.tracos = [];
    redesenhar(est); notificar(est);
}

export function carregar(canvas, json) {
    const est = estados.get(canvas);
    if (!est) return;
    try { est.tracos = json ? JSON.parse(json) : []; } catch { est.tracos = []; }
    redesenhar(est);
}

// Retorna "data:image/png;base64,..." com o corpo + desenho mesclados
export async function exportarPng(canvas) {
    const est = estados.get(canvas);
    if (!est) return null;
    try { await est.img.decode(); } catch { /* segue mesmo assim */ }

    const out = document.createElement('canvas');
    out.width = est.img.naturalWidth || canvas.width;
    out.height = est.img.naturalHeight || canvas.height;
    const ctx = out.getContext('2d');
    ctx.fillStyle = '#fff';
    ctx.fillRect(0, 0, out.width, out.height);
    ctx.drawImage(est.img, 0, 0, out.width, out.height);
    for (const t of est.tracos) desenharTraco(ctx, t, out.width, out.height);
    return out.toDataURL('image/png');
}

// ---------- internos ----------

function ajustarTamanho(est) {
    const { canvas } = est;
    const dpr = window.devicePixelRatio || 1;
    const w = Math.round(canvas.clientWidth * dpr);
    const h = Math.round(canvas.clientHeight * dpr);

    if (w === 0 || h === 0) return;

    if (canvas.width !== w || canvas.height !== h) {
        canvas.width = w;
        canvas.height = h;
    }

    redesenhar(est);
}

function posicao(est, e) {
    const r = est.canvas.getBoundingClientRect();
    return [(e.clientX - r.left) / r.width, (e.clientY - r.top) / r.height];
}

function aoPressionar(est, e) {
    if (e.pointerType === 'mouse' && e.button !== 0) return;
    if (est.pointerId !== null) return; // ignora segundo dedo
    
    e.preventDefault();
    est.pointerId = e.pointerId;
    est.canvas.setPointerCapture(e.pointerId);

    if (est.ferramenta === 'borracha') {
        apagarEm(est, e);
    } else {
        est.atual = { c: est.cor, w: est.espessura, p: [posicao(est, e)] };
        redesenhar(est);
    }
}

function aoMover(est, e) {
    if (e.pointerId !== est.pointerId) return;
    e.preventDefault();

    if (est.ferramenta === 'borracha') { apagarEm(est, e); return; }
    if (!est.atual) return;

    const eventos = e.getCoalescedEvents ? e.getCoalescedEvents() : [e];
    for (const ev of (eventos.length ? eventos : [e])) est.atual.p.push(posicao(est, ev));
    redesenhar(est);
}

function aoSoltar(est, e) {
    if (e.pointerId !== est.pointerId) return;
    est.pointerId = null;
    if (est.atual) {
        est.tracos.push(est.atual);
        est.atual = null;
        redesenhar(est);
        notificar(est);
    }
}

// Borracha de traço: remove o traço inteiro que o dedo/caneta tocar
function apagarEm(est, e) {
    const r = est.canvas.getBoundingClientRect();
    const px = e.clientX - r.left, py = e.clientY - r.top;
    const raio = 14;
    const antes = est.tracos.length;
    est.tracos = est.tracos.filter(t => !tracoTocado(t, px, py, raio, r.width, r.height));

    if (est.tracos.length !== antes) { 
        redesenhar(est); 
        notificar(est); 
    }
}

function tracoTocado(t, px, py, raio, W, H) {
    const folga = raio + (t.w * W / LARGURA_REF) / 2;
    const p = t.p;
    if (p.length === 1) return Math.hypot(p[0][0] * W - px, p[0][1] * H - py) <= folga;
    for (let i = 1; i < p.length; i++) {
        if (distSegmento(px, py, p[i-1][0]*W, p[i-1][1]*H, p[i][0]*W, p[i][1]*H) <= folga) return true;
    }
    return false;
}

function distSegmento(px, py, x1, y1, x2, y2) {
    const dx = x2 - x1, dy = y2 - y1;
    const len2 = dx*dx + dy*dy;
    let t = len2 ? ((px - x1) * dx + (py - y1) * dy) / len2 : 0;
    t = Math.max(0, Math.min(1, t));
    return Math.hypot(px - (x1 + t*dx), py - (y1 + t*dy));
}

function redesenhar(est) {
    const { ctx, canvas } = est;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    for (const t of est.tracos) desenharTraco(ctx, t, canvas.width, canvas.height);
    if (est.atual) {
        desenharTraco(ctx, est.atual, canvas.width, canvas.height);
    }
}

function desenharTraco(ctx, t, W, H) {
    const p = t.p;
    if (!p.length) return;
    const largura = Math.max(1, t.w * W / LARGURA_REF);
    ctx.strokeStyle = t.c; ctx.fillStyle = t.c;
    ctx.lineWidth = largura; ctx.lineCap = 'round'; ctx.lineJoin = 'round';

    if (p.length === 1) {
        ctx.beginPath();
        ctx.arc(p[0][0] * W, p[0][1] * H, largura / 2, 0, Math.PI * 2);
        ctx.fill();
        return;
    }

    ctx.beginPath();
    ctx.moveTo(p[0][0] * W, p[0][1] * H);

    for (let i = 1; i < p.length - 1; i++) {
        const mx = (p[i][0] + p[i+1][0]) / 2 * W;
        const my = (p[i][1] + p[i+1][1]) / 2 * H;
        ctx.quadraticCurveTo(p[i][0] * W, p[i][1] * H, mx, my); // suaviza o traço
    }

    const u = p[p.length - 1];
    ctx.lineTo(u[0] * W, u[1] * H);
    ctx.stroke();
}

function notificar(est) {
    est.dotnetRef.invokeMethodAsync('OnDesenhoAlterado', JSON.stringify(est.tracos));
}

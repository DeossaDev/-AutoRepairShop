// Home.razor.js — mejoras progresivas de la pantalla de inicio.
// La página funciona sin esto; aquí solo hay comodidad: saludo, fecha,
// atajos de teclado y la luz que sigue al puntero.

let limpiezas = [];

export function activar() {
    const raiz = document.querySelector(".inicio");
    if (!raiz) return;

    pintarSaludoYFecha(raiz);
    activarAtajos(raiz);
    activarLuz(raiz);
}

export function desactivar() {
    limpiezas.forEach((limpiar) => limpiar());
    limpiezas = [];
}

function pintarSaludoYFecha(raiz) {
    const ahora = new Date();
    const hora = ahora.getHours();
    const saludo = hora < 12 ? "Buenos días" : hora < 19 ? "Buenas tardes" : "Buenas noches";

    const elSaludo = raiz.querySelector("[data-saludo]");
    if (elSaludo) elSaludo.textContent = saludo;

    const elFecha = raiz.querySelector("[data-fecha]");
    if (elFecha) {
        elFecha.textContent = new Intl.DateTimeFormat("es", {
            weekday: "long",
            day: "numeric",
            month: "long",
        }).format(ahora);
        elFecha.dateTime = ahora.toISOString().slice(0, 10);
    }
}

// C abre Carros, M abre Motos. Sin animación extra: es una acción de teclado frecuente.
function activarAtajos(raiz) {
    const alTeclear = (e) => {
        if (e.ctrlKey || e.metaKey || e.altKey || e.repeat) return;

        const destino = e.target;
        const escribiendo =
            destino instanceof HTMLElement &&
            (destino.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(destino.tagName));
        if (escribiendo) return;

        const modulo = raiz.querySelector(`[data-atajo="${e.key.toLowerCase()}"]`);
        // click() sobre el <a> deja que Blazor navegue sin recargar la página
        modulo?.querySelector(".modulo__enlace")?.click();
    };

    document.addEventListener("keydown", alTeclear);
    limpiezas.push(() => document.removeEventListener("keydown", alTeclear));
}

// Un foco de luz que sigue al puntero dentro de cada tarjeta (solo con ratón).
function activarLuz(raiz) {
    if (!matchMedia("(hover: hover) and (pointer: fine)").matches) return;

    for (const modulo of raiz.querySelectorAll(".modulo")) {
        const luz = modulo.querySelector(".modulo__luz");
        if (!luz) continue;

        let cuadro = 0;
        const alMover = (e) => {
            cancelAnimationFrame(cuadro);
            cuadro = requestAnimationFrame(() => {
                const caja = modulo.getBoundingClientRect();
                // transform: corre en el compositor y no recalcula estilos de los hijos
                luz.style.transform = `translate(${e.clientX - caja.left}px, ${e.clientY - caja.top}px)`;
            });
        };

        modulo.addEventListener("pointermove", alMover);
        limpiezas.push(() => {
            cancelAnimationFrame(cuadro);
            modulo.removeEventListener("pointermove", alMover);
        });
    }
}

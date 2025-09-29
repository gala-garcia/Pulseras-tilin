// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const $ = (s) => document.querySelector(s);
const login = $("#loginModal");
const drawer = $("#cartDrawer");
const backdrop = $("#backdrop");

function open(el) { el?.setAttribute("aria-hidden", "false"); backdrop?.removeAttribute("hidden"); }
function close(el) { el?.setAttribute("aria-hidden", "true"); backdrop?.setAttribute("hidden", ""); }

document.addEventListener("click", (e) => {
    if (e.target.matches("[data-open-login]")) open(login);
    if (e.target.matches("[data-close-login]")) close(login);
    if (e.target.matches("[data-open-cart]")) open(drawer);
    if (e.target.matches("[data-close-cart]")) close(drawer);
    if (e.target === backdrop) { close(login); close(drawer); }
});

// Demo: “Añadir”
document.addEventListener("click", (e) => {
    if (e.target.matches("[data-add]")) {
        alert("Añadido al carrito (demo)");
        open(drawer);
    }
});

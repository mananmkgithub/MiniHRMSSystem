// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function togglePassword() {
    const password = document.getElementById("password");
    const btn = event.currentTarget;
    if (password.type === "password") {
        password.type = "text";
        btn.textContent = "Hide";
    } else {
        password.type = "password";
        btn.textContent = "Show";
    }
}
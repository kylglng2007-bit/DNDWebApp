document.querySelectorAll("[data-password-toggle]").forEach((button) => {
    button.addEventListener("click", () => {
        const input = document.getElementById(button.dataset.passwordToggle);
        if (!(input instanceof HTMLInputElement)) {
            return;
        }

        const revealPassword = input.type === "password";
        input.type = revealPassword ? "text" : "password";
        button.setAttribute("aria-pressed", String(revealPassword));
        button.textContent = revealPassword ? "Hide" : "Show";
        button.setAttribute("aria-label", `${revealPassword ? "Hide" : "Show"} ${input.labels?.[0]?.textContent?.toLowerCase() ?? "password"}`);
    });
});

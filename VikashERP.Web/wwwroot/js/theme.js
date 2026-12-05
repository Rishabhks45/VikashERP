window.vikashTheme = {
    apply(enabled) {
        const root = document.documentElement;
        root.classList.toggle("dark", enabled);
        root.classList.toggle("mud-theme-dark", enabled);
    }
};

try {
    window.vikashTheme.apply(localStorage.getItem("vikash-dark-mode") === "true");
} catch {
    // Storage can be disabled; use the default light theme.
}

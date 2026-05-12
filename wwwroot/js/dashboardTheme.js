window.dashboardTheme = {
    apply: function (theme, accentColor) {
        const selectedTheme = theme || "light";
        const selectedAccent = accentColor || "#2563eb";

        document.body.dataset.dashboardTheme = selectedTheme;
        document.documentElement.style.setProperty("--active-accent-color", selectedAccent);
    }
};

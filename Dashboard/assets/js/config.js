/**
 * SouqPlus Dashboard — API configuration
 * Uses same origin when served via ASP.NET; falls back to localhost when opened as file.
 */
(function () {
    const DEFAULT_ORIGIN = 'http://localhost:5102';

    function resolveOrigin() {
        if (window.location.protocol === 'http:' || window.location.protocol === 'https:') {
            return window.location.origin;
        }
        return DEFAULT_ORIGIN;
    }

    const origin = resolveOrigin();

    window.APP_CONFIG = {
        origin,
        apiBaseUrl: `${origin}/api`,
        fileBaseUrl: origin,
        loginPath: 'index.html',
        dashboardPath: 'dashboard.html'
    };

    window.BASE_URL = APP_CONFIG.apiBaseUrl;
    window.FILE_BASE_URL = APP_CONFIG.fileBaseUrl;
})();

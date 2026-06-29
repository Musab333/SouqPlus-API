class AuthService {
    static clearSession() {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('user');
    }

    static async login(username, password) {
        try {
            const response = await fetch(`${BASE_URL}/Authentication/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ Username: username, Password: password })
            });

            if (!response.ok) {
                const error = await response.json().catch(() => ({}));
                throw new Error(error.Message || error.message || 'فشل تسجيل الدخول');
            }

            const data = await response.json();
            const accessToken = data.accessToken || data.AccessToken;
            const refreshToken = data.refreshToken || data.RefreshToken;

            if (!accessToken || !refreshToken) {
                throw new Error('استجابة تسجيل الدخول غير مكتملة');
            }

            this.setTokens(accessToken, refreshToken);
            this.setUserData(data);
            return data;
        } catch (error) {
            console.error('Login Error:', error);
            if (error.message === 'Failed to fetch' || error.name === 'TypeError') {
                throw new Error('تعذّر الاتصال بالخادم. شغّل API ثم افتح اللوحة عبر: http://localhost:5102/dashboard/views/index.html');
            }
            throw error;
        }
    }

    static async refreshToken() {
        const refreshToken = localStorage.getItem('refreshToken');
        if (!refreshToken) throw new Error('No refresh token available');

        try {
            const response = await fetch(
                `${BASE_URL}/Authentication/RefreshToken?refreshToken=${encodeURIComponent(refreshToken)}`,
                {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
                    }
                }
            );

            if (!response.ok) {
                this.logout();
                throw new Error('Refresh token expired');
            }

            const data = await response.json();
            const newAccessToken = typeof data === 'string' ? data : (data.accessToken || data.AccessToken);

            if (newAccessToken) {
                localStorage.setItem('accessToken', newAccessToken);
                return newAccessToken;
            }
            throw new Error('Invalid response from refresh token endpoint');
        } catch (error) {
            if (error.message.includes('Refresh token expired') || error.message.includes('401')) {
                this.logout();
            }
            throw error;
        }
    }

    static setTokens(accessToken, refreshToken) {
        localStorage.setItem('accessToken', accessToken);
        localStorage.setItem('refreshToken', refreshToken);
    }

    static setUserData(data) {
        const role = data.roleCode ?? data.RoleCode;
        const user = {
            id: data.id || data.Id,
            name: data.name || data.Name,
            email: data.email || data.Email,
            phone: data.phonNumber || data.PhonNumber,
            role: typeof role === 'string' ? role.toLowerCase() : role
        };
        localStorage.setItem('user', JSON.stringify(user));
    }

    static getAccessToken() {
        return localStorage.getItem('accessToken');
    }

    static getUser() {
        const user = localStorage.getItem('user');
        return user ? JSON.parse(user) : null;
    }

    static isLoggedIn() {
        return !!localStorage.getItem('accessToken');
    }

    static logout() {
        this.clearSession();
        window.location.href = APP_CONFIG.loginPath;
    }

    static async fetchWithAuth(url, options = {}) {
        const token = this.getAccessToken();

        if (!token) {
            this.logout();
            return;
        }

        if (!options.headers) options.headers = {};

        const authHeader = `Bearer ${token.trim()}`;

        if (options.headers instanceof Headers) {
            options.headers.set('Authorization', authHeader);
            if (!options.headers.has('Content-Type')) {
                options.headers.set('Content-Type', 'application/json');
            }
        } else {
            options.headers['Authorization'] = authHeader;
            if (!options.headers['Content-Type']) {
                options.headers['Content-Type'] = 'application/json';
            }
        }

        let response = await fetch(url, options);

        if (response.status === 401) {
            try {
                const newToken = await this.refreshToken();
                if (newToken) {
                    const newAuthHeader = `Bearer ${newToken.trim()}`;
                    if (options.headers instanceof Headers) {
                        options.headers.set('Authorization', newAuthHeader);
                    } else {
                        options.headers['Authorization'] = newAuthHeader;
                    }
                    response = await fetch(url, options);
                }
            } catch (err) {
                this.logout();
                throw err;
            }
        }

        return response;
    }
}

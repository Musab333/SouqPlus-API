document.addEventListener('DOMContentLoaded', () => {
    const loginForm = document.getElementById('loginForm');
    const loginBtnText = document.getElementById('loginBtnText');
    const loginSpinner = document.getElementById('loginSpinner');
    const loginAlert = document.getElementById('loginAlert');
    const togglePassword = document.getElementById('togglePassword');
    const passwordInput = document.getElementById('password');

    if (AuthService.isLoggedIn() && window.location.pathname.includes('index.html')) {
        window.location.href = APP_CONFIG.dashboardPath;
    }

    if (togglePassword) {
        togglePassword.addEventListener('click', () => {
            const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
            passwordInput.setAttribute('type', type);
            togglePassword.querySelector('i').classList.toggle('fa-eye');
            togglePassword.querySelector('i').classList.toggle('fa-eye-slash');
        });
    }

    if (loginForm) {
        loginForm.addEventListener('submit', async (e) => {
            e.preventDefault();

            const username = document.getElementById('username').value.trim();
            const password = passwordInput.value;
            const submitBtn = loginForm.querySelector('button[type="submit"]');

            loginBtnText.classList.add('d-none');
            loginSpinner.classList.remove('d-none');
            loginAlert.classList.add('d-none');
            submitBtn.disabled = true;

            try {
                const data = await AuthService.login(username, password);
                const role = data.roleCode ?? data.RoleCode ?? AuthService.getUser()?.role;

                if (!isAdminRole(role)) {
                    AuthService.clearSession();
                    throw new Error('هذه اللوحة متاحة لمدير النظام فقط');
                }

                loginBtnText.innerText = 'تم بنجاح!';
                loginBtnText.classList.remove('d-none');
                loginSpinner.classList.add('d-none');

                window.location.href = APP_CONFIG.dashboardPath;
            } catch (error) {
                loginAlert.querySelector('span').innerText = error.message || 'بيانات الدخول غير صحيحة';
                loginAlert.classList.remove('d-none');

                loginBtnText.innerText = 'تسجيل الدخول';
                loginBtnText.classList.remove('d-none');
                loginSpinner.classList.add('d-none');
                submitBtn.disabled = false;
            }
        });
    }
});

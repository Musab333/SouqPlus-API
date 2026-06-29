/**
 * Shared utilities for SouqPlus Admin Dashboard
 */

const ADMIN_ROLE = 3;

function isAdminRole(role) {
    if (role === ADMIN_ROLE || role === '3') return true;
    if (typeof role === 'string') {
        const normalized = role.toLowerCase();
        return normalized === 'admin' || normalized === 'administrator';
    }
    return Number(role) === ADMIN_ROLE;
}

const NAV_ITEMS = [
    { id: 'dashboard', href: 'dashboard.html', icon: 'fa-chart-pie', label: 'لوحة التحكم' },
    { id: 'orders', href: 'orders.html', icon: 'fa-shopping-bag', label: 'الطلبات' },
    { id: 'products', href: 'products.html', icon: 'fa-box', label: 'المنتجات' },
    { id: 'categories', href: 'categories.html', icon: 'fa-tags', label: 'التصنيفات' },
    { id: 'vendors', href: 'vendors.html', icon: 'fa-store', label: 'البائعون' },
    { id: 'customers', href: 'customers.html', icon: 'fa-users', label: 'العملاء' }
];

function pick(obj, ...keys) {
    for (const key of keys) {
        if (obj[key] !== undefined && obj[key] !== null) return obj[key];
    }
    return null;
}

function resolveImageUrl(path, fallbackName = 'Item') {
    if (!path) {
        return `https://ui-avatars.com/api/?name=${encodeURIComponent(fallbackName)}&background=f3e5f5&color=9C27B0`;
    }
    return `${FILE_BASE_URL}/${path.replace(/\\/g, '/')}`;
}

function formatDate(dateStr) {
    if (!dateStr) return '—';
    return new Date(dateStr).toLocaleDateString('ar-SA', {
        year: 'numeric', month: 'short', day: 'numeric',
        hour: '2-digit', minute: '2-digit'
    });
}

function formatCurrency(amount) {
    if (amount == null) return '—';
    return `${Number(amount).toFixed(2)} ر.س`;
}

function getRoleName(role) {
    if (isAdminRole(role)) return 'مدير النظام';
    const r = Number(role);
    if (r === 1) return 'عميل';
    if (r === 2) return 'بائع';
    if (typeof role === 'string' && role.toLowerCase() === 'vendor') return 'بائع';
    if (typeof role === 'string' && role.toLowerCase() === 'customer') return 'عميل';
    return 'مستخدم';
}

function getOrderStatusBadge(status) {
    const s = (status || '').toLowerCase();
    if (s.includes('pending') || s.includes('قيد')) return 'bg-pending';
    if (s.includes('processing') || s.includes('معالجة')) return 'bg-processing';
    if (s.includes('shipped') || s.includes('شحن')) return 'bg-shipped';
    if (s.includes('delivered') || s.includes('تسليم') || s.includes('completed')) return 'bg-completed';
    if (s.includes('cancelled') || s.includes('ملغي')) return 'bg-cancelled';
    return 'bg-light text-dark';
}

function getPaymentStatusBadge(status) {
    const s = (status || '').toLowerCase();
    if (s.includes('paid') || s.includes('مدفوع')) return 'bg-completed';
    if (s.includes('pending') || s.includes('قيد')) return 'bg-pending';
    if (s.includes('failed') || s.includes('فشل')) return 'bg-cancelled';
    return 'bg-light text-dark';
}

function renderSidebar(activeId) {
    const container = document.getElementById('sidebarNav');
    if (!container) return;

    let html = NAV_ITEMS.map(item => `
        <a class="nav-link ${activeId === item.id ? 'active' : ''}" href="${item.href}">
            <i class="fas ${item.icon}"></i> ${item.label}
        </a>
    `).join('');

    html += `
        <hr class="my-4 sidebar-divider">
        <a class="nav-link nav-link-logout" href="#" onclick="AuthService.logout(); return false;">
            <i class="fas fa-power-off"></i> تسجيل الخروج
        </a>
    `;

    container.innerHTML = html;
}

function initPage(activeId, options = {}) {
    if (!AuthService.isLoggedIn()) {
        window.location.href = APP_CONFIG.loginPath;
        return false;
    }

    const user = AuthService.getUser();
    if (!user) {
        window.location.href = APP_CONFIG.loginPath;
        return false;
    }

    if (!options.skipAdminCheck && !isAdminRole(user.role)) {
        alert('هذه اللوحة متاحة لمدير النظام فقط.');
        AuthService.clearSession();
        window.location.href = APP_CONFIG.loginPath;
        return false;
    }

    renderSidebar(activeId);

    const displayName = document.getElementById('displayName');
    const displayRole = document.getElementById('displayRole');
    const userAvatar = document.getElementById('userAvatar');

    if (displayName) displayName.innerText = user.name || user.email;
    if (displayRole) displayRole.innerText = getRoleName(user.role);
    if (userAvatar) {
        userAvatar.src = `https://ui-avatars.com/api/?name=${encodeURIComponent(user.name || 'Admin')}&background=f3e5f5&color=9C27B0`;
    }

    return true;
}

function renderPagination(containerId, infoId, currentPage, totalCount, pageSize, onPageChange) {
    const totalPages = Math.ceil(totalCount / pageSize);
    const container = document.getElementById(containerId);
    const info = document.getElementById(infoId);

    if (info) {
        const start = totalCount === 0 ? 0 : currentPage * pageSize + 1;
        const end = Math.min((currentPage + 1) * pageSize, totalCount);
        info.innerText = `عرض ${start}–${end} من ${totalCount}`;
    }

    if (!container) return;

    if (totalPages <= 1) {
        container.innerHTML = '';
        return;
    }

    let html = `
        <li class="page-item ${currentPage === 0 ? 'disabled' : ''}">
            <a class="page-link" href="#" onclick="event.preventDefault(); ${onPageChange}(${currentPage - 1})">السابق</a>
        </li>
    `;

    for (let i = 0; i < totalPages; i++) {
        html += `
            <li class="page-item ${currentPage === i ? 'active' : ''}">
                <a class="page-link" href="#" onclick="event.preventDefault(); ${onPageChange}(${i})">${i + 1}</a>
            </li>
        `;
    }

    html += `
        <li class="page-item ${currentPage >= totalPages - 1 ? 'disabled' : ''}">
            <a class="page-link" href="#" onclick="event.preventDefault(); ${onPageChange}(${currentPage + 1})">التالي</a>
        </li>
    `;

    container.innerHTML = html;
}

function showToast(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `dashboard-toast toast-${type}`;
    toast.innerHTML = `<i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-circle'} me-2"></i>${message}`;
    document.body.appendChild(toast);
    setTimeout(() => toast.classList.add('show'), 10);
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

function showTableLoading(tbodyId, cols = 5) {
    const body = document.getElementById(tbodyId);
    if (body) {
        body.innerHTML = `
            <tr>
                <td colspan="${cols}" class="text-center py-5">
                    <div class="spinner-border spinner-border-sm text-primary" role="status"></div>
                    <p class="text-muted text-xs mt-2 mb-0">جاري التحميل...</p>
                </td>
            </tr>
        `;
    }
}

function showTableError(tbodyId, message, cols = 5) {
    const body = document.getElementById(tbodyId);
    if (body) {
        body.innerHTML = `<tr><td colspan="${cols}" class="text-center py-5 text-danger">${message}</td></tr>`;
    }
}

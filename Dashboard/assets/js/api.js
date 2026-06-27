/**
 * SouqPlus E-commerce API Service
 * All endpoints for the Admin Dashboard
 */
const BASE_URL = 'http://localhost:5102/api';
const FILE_BASE_URL = 'http://localhost:5102';

const ApiService = {
    // ─── Authentication ───────────────────────────────────────────
    async resetUserPassword(userId, newPassword) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Authentication/ResetUserPasswordByAdmin`, {
            method: 'POST',
            body: JSON.stringify({ UserId: userId, NewPassword: newPassword })
        });
        return response;
    },

    // ─── Categories ───────────────────────────────────────────────
    async getAllCategories() {
        const response = await fetch(`${BASE_URL}/Category/GetAll`);
        if (!response.ok) throw new Error('Failed to load categories');
        return response.json();
    },

    async getCategoryById(id) {
        const response = await fetch(`${BASE_URL}/Category/GetById/${id}`);
        if (!response.ok) throw new Error('Failed to load category');
        return response.json();
    },

    async createCategory(data) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Category/Create`, {
            method: 'POST',
            body: JSON.stringify(data)
        });
        return response;
    },

    async updateCategory(id, data) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Category/Update/${id}`, {
            method: 'POST',
            body: JSON.stringify(data)
        });
        return response;
    },

    async deleteCategory(id) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Category/Delete/${id}`, {
            method: 'DELETE'
        });
        return response;
    },

    // ─── Products ─────────────────────────────────────────────────
    async getAllProducts(params = {}) {
        const response = await fetch(`${BASE_URL}/Product/GetAll`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                PageIndex: params.pageIndex ?? 0,
                PageSize: params.pageSize ?? 10,
                SearchTerm: params.searchTerm ?? null,
                CategoryId: params.categoryId ?? null,
                VendorId: params.vendorId ?? null,
                MinPrice: params.minPrice ?? null,
                MaxPrice: params.maxPrice ?? null
            })
        });
        if (!response.ok) throw new Error('Failed to load products');
        return response.json();
    },

    async getProductById(id) {
        const response = await fetch(`${BASE_URL}/Product/GetById/${id}`);
        if (!response.ok) throw new Error('Failed to load product');
        return response.json();
    },

    async deleteProduct(id) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Product/Delete/${id}`, {
            method: 'DELETE'
        });
        return response;
    },

    // ─── Orders ───────────────────────────────────────────────────
    async getAllOrders(params = {}) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Order/GetAllOrders`, {
            method: 'POST',
            body: JSON.stringify({
                PageIndex: params.pageIndex ?? 0,
                PageSize: params.pageSize ?? 10,
                OrderStatus: params.orderStatus ?? null,
                SearchTerm: params.searchTerm ?? null
            })
        });
        if (!response.ok) throw new Error('Failed to load orders');
        return response.json();
    },

    async getOrderById(id) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Order/GetById/${id}`);
        if (!response.ok) throw new Error('Failed to load order');
        return response.json();
    },

    // ─── Customers ────────────────────────────────────────────────
    async getAllCustomers(params = {}) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Customer/GetAllClientUsers`, {
            method: 'POST',
            body: JSON.stringify({
                PageIndex: params.pageIndex ?? 0,
                PageSize: params.pageSize ?? 10,
                SearchTerm: params.searchTerm ?? null
            })
        });
        if (!response.ok) throw new Error('Failed to load customers');
        return response.json();
    },

    // ─── Vendors ──────────────────────────────────────────────────
    async getAllVendors(params = {}) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Vendor/GetAllVendorUsers`, {
            method: 'POST',
            body: JSON.stringify({
                PageIndex: params.pageIndex ?? 0,
                PageSize: params.pageSize ?? 10,
                SearchTerm: params.searchTerm ?? null
            })
        });
        if (!response.ok) throw new Error('Failed to load vendors');
        return response.json();
    },

    async getVendorById(id) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Vendor/GetVendorUserById/${id}`);
        if (!response.ok) throw new Error('Failed to load vendor');
        return response.json();
    },

    async deleteVendor(id) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Vendor/DeleteVendorUser/${id}`, {
            method: 'DELETE'
        });
        return response;
    },

    // ─── Payments ─────────────────────────────────────────────────
    async getAllPayments(params = {}) {
        const response = await AuthService.fetchWithAuth(`${BASE_URL}/Payment/GetAll`, {
            method: 'POST',
            body: JSON.stringify({
                PageIndex: params.pageIndex ?? 0,
                PageSize: params.pageSize ?? 10
            })
        });
        if (!response.ok) throw new Error('Failed to load payments');
        return response.json();
    }
};

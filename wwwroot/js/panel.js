// Yönetim paneli ortak AJAX yardımcıları
const token = $('#tokenForm input[name="__RequestVerificationToken"]').val();

// Tüm AJAX isteklerine anti-forgery token ekle
$.ajaxSetup({
    headers: { 'RequestVerificationToken': token }
});

// Sağ üstte bildirim
function showToast(message, ok = true) {
    const id = 't' + Date.now();
    $('#toasts').append(`
        <div id="${id}" class="toast align-items-center border-0 ${ok ? 'text-bg-success' : 'text-bg-danger'}">
            <div class="d-flex">
                <div class="toast-body">${message}</div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    const el = document.getElementById(id);
    new bootstrap.Toast(el, { delay: 2500 }).show();
    el.addEventListener('hidden.bs.toast', () => el.remove());
}

// AJAX hatalarını tek yerden yakala
$(document).ajaxError(function (e, xhr) {
    showToast(xhr.status === 403 || xhr.status === 401 ? 'Yetkiniz yok, tekrar giriş yapın.' : 'Sunucu hatası oluştu.', false);
});

function formatTL(n) {
    return Number(n).toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + ' ₺';
}

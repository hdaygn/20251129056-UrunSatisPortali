// Ortak AJAX ayarı: her isteğe anti-forgery token eklenir
const token = $('#tokenForm input[name="__RequestVerificationToken"]').val();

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

// AJAX: Sepete ekle (mağaza sayfaları)
$(document).on('click', '.add-to-cart', function () {
    const $btn = $(this);
    const qty = parseInt($('#quantity').val() || '1', 10);

    $.ajax({
        url: '/Cart/Add',
        type: 'POST',
        data: { productId: $btn.data('id'), quantity: qty },
        headers: { 'RequestVerificationToken': token },
        beforeSend: () => $btn.prop('disabled', true),
        success: function (res) {
            showToast(res.message, res.success);
            if (res.success) $('#cartCount').text(res.count);
        },
        error: () => showToast('Bir hata oluştu.', false),
        complete: () => $btn.prop('disabled', false)
    });
});

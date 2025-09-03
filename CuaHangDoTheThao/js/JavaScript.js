
    function confirmDelete(id) {
        if (confirm('Bạn có chắc chắn muốn xóa sản phẩm này khỏi giỏ hàng không?')) {
        window.location.href = '/ShoppingCart/XoaGioHang/' + id;
        }
    }


    function confirmDelete(id) {
        var dialog = document.getElementById('confirmationDialog');
    dialog.style.display = 'block'; // Hiển thị hộp thoại

    var confirmBtn = dialog.querySelector('.confirm');
    var cancelBtn = dialog.querySelector('.cancel');

    confirmBtn.onclick = function() {
        window.location.href = '/ShoppingCart/XoaGioHang/' + id; // Thực hiện xóa khi xác nhận
        };

    cancelBtn.onclick = function() {
        dialog.style.display = 'none'; // Ẩn hộp thoại nếu hủy bỏ
        };
    }


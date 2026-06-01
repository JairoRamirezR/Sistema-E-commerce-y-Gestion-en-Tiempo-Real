function addToCart(dishId, dishName, dishPrice, quantity = 1) {
    $.ajax({
        url: '/Customer/Cart/AddToCart',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ dishId: dishId, dishName: dishName, dishPrice: dishPrice, quantity: quantity }),
        success: function (response) {
            if (response.success) {
                toastr.success(response.message);
                updateCartIcon();
            } else {
                toastr.error(response.message);
                if (response.redirectUrl) {
                    setTimeout(() => { window.location.href = response.redirectUrl; }, 1000);
                }
            }
        },
        error: function (xhr, status, error) {
            console.error("Error adding to cart:", error);
            toastr.error("An error occurred while adding to cart. Please try again.");
        }
    });
}

function updateCartIcon() {
    $.ajax({
        url: '/Customer/Cart/GetCartData',
        type: 'GET',
        success: function (data) {
            let cart = data.cartItems || [];
            let totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);
            const cartIcon = document.getElementById('cart-icon');
            if (cartIcon) {
                cartIcon.textContent = totalItems;
            }
        },
        error: function (xhr, status, error) {
            console.error("Error updating cart icon:", error);
        }
    });
}

$('#proceed-to-checkout-btn').on('click', function () {
    Swal.fire({
        title: 'Confirm Order',
        text: "Are you sure you want to place this order?",
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Yes, place order!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: '/Customer/Cart/PlaceOrder',
                type: 'POST',
                contentType: 'application/json',
                success: function (response) {
                    if (response.success) {
                        updateCartIcon();
                        Swal.fire({
                            title: 'Order Placed!',
                            text: response.message,
                            icon: 'success',
                            confirmButtonText: 'OK'
                        }).then(() => {
                            window.location.href = '/Customer/Home/Index';
                        });
                    } else {
                        if (response.redirectUrl) {
                            toastr.error(response.message);
                            window.location.href = response.redirectUrl;
                        } else {
                            toastr.error(response.message || "Error processing your order.");
                        }
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error placing order:", error);
                    toastr.error("An error occurred while trying to process your order. Please try again.");
                }
            });
        }
    });
});
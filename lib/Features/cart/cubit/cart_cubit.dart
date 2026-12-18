import 'package:flutter_application_hungray/Core/Network/api_erorr.dart';
import 'package:flutter_application_hungray/Features/cart/cubit/cart_states.dart';
import 'package:flutter_application_hungray/Features/product/data/cart_repo.dart';
import 'package:flutter_bloc/flutter_bloc.dart';

class CartCubit extends Cubit<CartState> {
  CartCubit() : super(const CartState());

  final CartRepo cartRepo = CartRepo();

  Future<void> fetchCart() async {
    try {
      final response = await cartRepo.getCartData();
      if (isClosed) return;
      emit(
        state.copyWith(
          isLoading: false,
          cart: response,
          quantities:
              response.cartData.items.map((item) => item.quantity).toList(),
        ),
      );
    } catch (e) {
      if (isClosed) return;
      emit(
        state.copyWith(
          isLoading: false,
          message: switch (e is ApiErorr ? e.statusCode : null) {
            401 => 'Log in from Profile to view your cart.',
            403 => 'This account cannot access the cart.',
            407 || 408 => 'The request timed out. Please try again.',
            503 => 'Cannot reach the cart service. Please try again later.',
            _ => 'The cart is unavailable. Please try again.',
          },
        ),
      );
    }
  }

  Future<void> removeItem(int itemId) async {
    try {
      await cartRepo.removeFromCart(itemId.toString());
      await fetchCart();
    } catch (e) {
      if (isClosed) return;
      emit(
        state.copyWith(
          message: 'Could not remove this item. Please try again.',
        ),
      );
    }
  }

  void increment(int index) {
    final quantities = [...state.quantities];
    quantities[index] += 1;
    emit(state.copyWith(quantities: quantities));
  }

  void decrement(int index) {
    if (state.quantities[index] == 1) return;
    final quantities = [...state.quantities];
    quantities[index] -= 1;
    emit(state.copyWith(quantities: quantities));
  }
}

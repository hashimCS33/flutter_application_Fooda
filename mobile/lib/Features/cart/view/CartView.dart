import 'package:skeletonizer/skeletonizer.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Features/cart/cubit/cart_cubit.dart';
import 'package:flutter_application_hungray/Features/cart/cubit/cart_states.dart';
import 'package:flutter_application_hungray/Features/cart/widgets/cart_item.dart';
import 'package:flutter_application_hungray/Features/checkout/views/checkout_view.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';

class CartView extends StatelessWidget {
  const CartView({super.key});

  @override
  Widget build(BuildContext context) {
    return BlocListener<CartCubit, CartState>(
      listenWhen:
          (p, c) =>
              c.message != null && (c.cart?.cartData.items.isNotEmpty ?? false),
      listener: (context, state) {
        ScaffoldMessenger.of(context).showSnackBar(
          CustomSnackBar(state.message!, bottom: AppSpacing.navClearance),
        );
      },
      child: _buildBody(context),
    );
  }

  Widget _buildBody(BuildContext context) {
    final cubit = context.read<CartCubit>();
    final state = context.watch<CartCubit>().state;
    final isLoading = state.isLoading;
    final cartResponse = state.cart;
    final quantitys = state.quantities;
    Future<void> fetchCart() => cubit.fetchCart();
    final items = cartResponse?.cartData.items ?? [];
    final failed = state.message != null && items.isEmpty;
    return Scaffold(
      appBar: AppBar(
        automaticallyImplyLeading: false,
        title: const Text('Your cart'),
      ),
      body: SafeArea(
        top: false,
        child: Center(
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 680),
            child: Column(
              children: [
                Expanded(
                  child: RefreshIndicator(
                    onRefresh: fetchCart,
                    child: CustomScrollView(
                      physics: const AlwaysScrollableScrollPhysics(),
                      slivers: [
                        if (isLoading)
                          SliverPadding(
                            padding: const EdgeInsets.all(AppSpacing.page),
                            sliver: SliverList.builder(
                              itemCount: 3,
                              itemBuilder:
                                  (_, index) => Skeletonizer(
                                    child: const Padding(
                                      padding: EdgeInsets.only(bottom: 12),
                                      child: Card(
                                        child: Padding(
                                          padding: EdgeInsets.all(16),
                                          child: Row(
                                            children: [
                                              Bone.square(size: 72),
                                              Gap(16),
                                              Expanded(
                                                child: Column(
                                                  crossAxisAlignment:
                                                      CrossAxisAlignment.start,
                                                  children: [
                                                    Bone.text(words: 2),
                                                    Gap(12),
                                                    Bone.text(words: 1),
                                                  ],
                                                ),
                                              ),
                                            ],
                                          ),
                                        ),
                                      ),
                                    ),
                                  ),
                            ),
                          )
                        else if (items.isEmpty)
                          SliverFillRemaining(
                            hasScrollBody: false,
                            child: Padding(
                              padding: const EdgeInsets.all(AppSpacing.page),
                              child: Column(
                                mainAxisAlignment: MainAxisAlignment.center,
                                children: [
                                  CircleAvatar(
                                    radius: 36,
                                    backgroundColor: AppColors.chip,
                                    child: Icon(
                                      failed
                                          ? Icons.cloud_off_rounded
                                          : Icons.shopping_bag_outlined,
                                      size: 32,
                                      color: AppColors.primary,
                                    ),
                                  ),
                                  const Gap(16),
                                  Text(
                                    failed
                                        ? state.message!
                                        : 'Your cart is empty',
                                    textAlign: TextAlign.center,
                                    style: const TextStyle(
                                      fontSize: 20,
                                      fontWeight: FontWeight.bold,
                                    ),
                                  ),
                                  const Gap(8),
                                  if (failed)
                                    ElevatedButton(
                                      onPressed: fetchCart,
                                      child: const Text('Retry'),
                                    )
                                  else
                                    const Text(
                                      'Items you add will appear here.',
                                      textAlign: TextAlign.center,
                                      style: TextStyle(
                                        color: AppColors.textMuted,
                                      ),
                                    ),
                                ],
                              ),
                            ),
                          )
                        else
                          SliverPadding(
                            padding: const EdgeInsets.fromLTRB(20, 12, 20, 16),
                            sliver: SliverList.separated(
                              itemCount: items.length,
                              separatorBuilder:
                                  (_, index) => const Gap(AppSpacing.md),
                              itemBuilder: (_, index) {
                                final item = items[index];
                                return CartItem(
                                  image: item.image,
                                  text: item.name,
                                  desc: 'Veggie Burger',
                                  spicy: item.spicy,
                                  onAdd: () => cubit.increment(index),
                                  onMins: () => cubit.decrement(index),
                                  onRemoveItem:
                                      () => cubit.removeItem(item.item_id),
                                  num: quantitys[index],
                                );
                              },
                            ),
                          ),
                      ],
                    ),
                  ),
                ),
                Padding(
                  padding: const EdgeInsets.fromLTRB(
                    20,
                    8,
                    20,
                    AppSpacing.navClearance,
                  ),
                  child: ElevatedButton(
                    onPressed:
                        cartResponse == null
                            ? null
                            : () => Navigator.push(
                              context,
                              MaterialPageRoute(
                                builder:
                                    (context) => CheckoutView(
                                      totalpric:
                                          cartResponse.cartData.total_price,
                                    ),
                              ),
                            ),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        const Flexible(child: Text('Checkout')),
                        Flexible(
                          child: Row(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              if (cartResponse != null)
                                Flexible(
                                  child: Text(
                                    '\$${cartResponse.cartData.total_price}',
                                    style: const TextStyle(
                                      color: AppColors.accent,
                                      fontWeight: FontWeight.bold,
                                    ),
                                  ),
                                ),
                              const Gap(8),
                              const Icon(Icons.arrow_forward_rounded, size: 20),
                            ],
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

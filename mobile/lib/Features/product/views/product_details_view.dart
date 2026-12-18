import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/product/cubit/product_details_cubit.dart';
import 'package:flutter_application_hungray/Features/product/cubit/product_details_states.dart';
import 'package:flutter_application_hungray/Features/product/widget/spicy_slider.dart';
import 'package:flutter_application_hungray/Features/product/widget/topping_card.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';
import 'package:skeletonizer/skeletonizer.dart';

/// One topping or side option as shown in a horizontal list.
typedef _Extra = ({int id, String name, String image});

class ProductDetailsView extends StatelessWidget {
  const ProductDetailsView({
    super.key,
    required this.productimage,
    required this.productid,
    required this.productPrice,
  });
  final String productimage;
  final int productid;
  final String productPrice;

  @override
  Widget build(BuildContext context) {
    return BlocProvider(
      create: (_) => ProductDetailsCubit(productId: productid)..load(),
      child: BlocListener<ProductDetailsCubit, ProductDetailsState>(
        listenWhen: (p, c) => c.message != null,
        listener: (context, state) {
          ScaffoldMessenger.of(
            context,
          ).showSnackBar(SnackBar(content: Text(state.message!)));
        },
        child: Scaffold(
          appBar: AppBar(
            title: const Text('Product Details'),
            leading: IconButton(
              icon: const Icon(Icons.arrow_back),
              onPressed: () => Navigator.pop(context),
            ),
          ),
          body: SingleChildScrollView(
            padding: const EdgeInsets.only(bottom: AppSpacing.page),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                // Only the slider rebuilds while it is being dragged.
                BlocSelector<ProductDetailsCubit, ProductDetailsState, double>(
                  selector: (state) => state.spicy,
                  builder:
                      (context, spicy) => SpicySlider(
                        productimage: productimage,
                        sliderValue: spicy,
                        onSliderChanged:
                            context.read<ProductDetailsCubit>().setSpicy,
                      ),
                ),
                const Gap(AppSpacing.lg),
                const _Extras(),
              ],
            ),
          ),
          bottomNavigationBar: _BottomBar(price: productPrice),
        ),
      ),
    );
  }
}

/// Toppings and side options, with loading and error states.
class _Extras extends StatelessWidget {
  const _Extras();

  @override
  Widget build(BuildContext context) {
    return BlocBuilder<ProductDetailsCubit, ProductDetailsState>(
      buildWhen:
          (p, c) =>
              p.isLoading != c.isLoading ||
              p.hasError != c.hasError ||
              p.toppings != c.toppings ||
              p.sideOptions != c.sideOptions ||
              p.selectedToppings != c.selectedToppings ||
              p.selectedSideOptions != c.selectedSideOptions,
      builder: (context, state) {
        final cubit = context.read<ProductDetailsCubit>();
        if (state.hasError) {
          return Center(
            child: Column(
              children: [
                const Text(
                  'Could not load the extras',
                  style: TextStyle(color: AppColors.textMuted, fontSize: 15),
                ),
                const Gap(AppSpacing.md),
                ElevatedButton(
                  onPressed: cubit.load,
                  child: const Text('Retry'),
                ),
              ],
            ),
          );
        }
        return Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _ExtraSection(
              title: 'Toppings',
              isLoading: state.isLoading,
              items: [
                for (final t in state.toppings)
                  (id: t.id, name: t.name, image: t.image),
              ],
              selected: state.selectedToppings,
              onTap: cubit.toggleTopping,
            ),
            const Gap(AppSpacing.md),
            _ExtraSection(
              title: 'Side Options',
              isLoading: state.isLoading,
              items: [
                for (final o in state.sideOptions)
                  (id: o.id, name: o.name, image: o.image),
              ],
              selected: state.selectedSideOptions,
              onTap: cubit.toggleSideOption,
            ),
          ],
        );
      },
    );
  }
}

class _ExtraSection extends StatelessWidget {
  const _ExtraSection({
    required this.title,
    required this.isLoading,
    required this.items,
    required this.selected,
    required this.onTap,
  });

  final String title;
  final bool isLoading;
  final List<_Extra> items;
  final List<int> selected;
  final ValueChanged<int> onTap;

  @override
  Widget build(BuildContext context) {
    final textScaler = MediaQuery.textScalerOf(context);
    final height = 170 + (textScaler.scale(14) - 14) * 3;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Padding(
          padding: const EdgeInsets.symmetric(horizontal: AppSpacing.page),
          child: CustomText(
            text: title,
            fontweight: FontWeight.bold,
            fontsize: 20,
            color: AppColors.textPrimary,
          ),
        ),
        if (!isLoading && items.isEmpty)
          const Padding(
            padding: EdgeInsets.all(AppSpacing.page),
            child: Text(
              'Nothing available',
              style: TextStyle(color: AppColors.textMuted),
            ),
          )
        else
          SizedBox(
            height: height,
            child: Skeletonizer(
              enabled: isLoading,
              child: ListView.separated(
                scrollDirection: Axis.horizontal,
                padding: const EdgeInsets.symmetric(
                  horizontal: AppSpacing.page,
                  vertical: AppSpacing.md,
                ),
                itemCount: isLoading ? 3 : items.length,
                separatorBuilder: (_, _) => const Gap(AppSpacing.md),
                itemBuilder: (context, index) {
                  if (isLoading) {
                    return ToppingCard(
                      title: 'Loading',
                      imageurl: '',
                      onAddTap: () {},
                    );
                  }
                  final item = items[index];
                  return ToppingCard(
                    title: item.name,
                    imageurl: item.image,
                    selected: selected.contains(item.id),
                    onAddTap: () => onTap(item.id),
                  );
                },
              ),
            ),
          ),
      ],
    );
  }
}

class _BottomBar extends StatelessWidget {
  const _BottomBar({required this.price});

  final String price;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.all(AppSpacing.page),
      decoration: const BoxDecoration(
        color: AppColors.primary,
        borderRadius: BorderRadius.vertical(
          top: Radius.circular(AppRadius.pill),
        ),
      ),
      child: SafeArea(
        top: false,
        child: SizedBox(
          width: double.infinity,
          child: Wrap(
            alignment: WrapAlignment.spaceBetween,
            spacing: 12,
            runSpacing: 10,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                mainAxisSize: MainAxisSize.min,
                children: [
                  const CustomText(
                    text: 'Price',
                    color: Colors.white70,
                    fontsize: 14,
                  ),
                  const Gap(6),
                  CustomText(
                    text: '\$ $price',
                    fontweight: FontWeight.bold,
                    fontsize: 24,
                    color: Colors.white,
                    maxLines: 1,
                  ),
                ],
              ),
              BlocSelector<ProductDetailsCubit, ProductDetailsState, bool>(
                selector: (state) => state.isAdding,
                builder:
                    (context, isAdding) => ElevatedButton.icon(
                      // Disabled while sending, so a double tap adds only once.
                      onPressed:
                          isAdding
                              ? null
                              : context.read<ProductDetailsCubit>().addToCart,
                      style: ElevatedButton.styleFrom(
                        backgroundColor: AppColors.accent,
                        foregroundColor: AppColors.primary,
                        disabledBackgroundColor: Colors.white70,
                      ),
                      icon:
                          isAdding
                              ? const CupertinoActivityIndicator(
                                color: AppColors.primary,
                              )
                              : const Icon(
                                Icons.shopping_cart_checkout_outlined,
                              ),
                      label: const Text(
                        'Add to Cart',
                        style: TextStyle(fontWeight: FontWeight.bold),
                      ),
                    ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

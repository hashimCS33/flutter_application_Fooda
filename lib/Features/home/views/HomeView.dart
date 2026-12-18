import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/home/Widgets/card_item.dart';
import 'package:flutter_application_hungray/Features/home/Widgets/food_catrgory.dart';
import 'package:flutter_application_hungray/Features/home/Widgets/search_field.dart';
import 'package:flutter_application_hungray/Features/home/Widgets/user_header.dart';
import 'package:flutter_application_hungray/Features/home/cubit/home_cubit.dart';
import 'package:flutter_application_hungray/Features/home/cubit/home_states.dart';
import 'package:flutter_application_hungray/Features/home/data/model/product_model.dart';
import 'package:flutter_application_hungray/Features/product/views/product_details_view.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';
import 'package:skeletonizer/skeletonizer.dart';

class HomeView extends StatefulWidget {
  const HomeView({super.key});

  @override
  State<HomeView> createState() => _HomeViewState();
}

class _HomeViewState extends State<HomeView> {
  final TextEditingController _searchController = TextEditingController();

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final cubit = context.read<HomeCubit>();
    final textScaler = MediaQuery.textScalerOf(context);
    // Grow the fixed heights when the user uses a larger system font.
    final headerHeight =
        156 + (textScaler.scale(16) - 16).clamp(0, double.infinity) * 5.8;
    final categoryHeight = 62 + (textScaler.scale(16) - 16) * 1.4;

    return GestureDetector(
      onTap: () => FocusScope.of(context).unfocus(),
      child: Scaffold(
        // Tell the user when a pull to refresh fails but old results stay.
        body: BlocListener<HomeCubit, HomeState>(
          listenWhen:
              (previous, current) =>
                  !previous.hasError &&
                  current.hasError &&
                  current.products.isNotEmpty,
          listener:
              (context, state) => ScaffoldMessenger.of(context).showSnackBar(
                CustomSnackBar(
                  'Could not refresh. Please try again.',
                  bottom: AppSpacing.navClearance,
                ),
              ),
          child: ScrollConfiguration(
            // Disable the Android stretch overscroll effect that reveals a blank gap above the pinned header.
            behavior: ScrollConfiguration.of(
              context,
            ).copyWith(overscroll: false),
            child: RefreshIndicator(
              onRefresh: cubit.refresh,
              edgeOffset:
                  MediaQuery.paddingOf(context).top +
                  headerHeight +
                  categoryHeight,
              child: CustomScrollView(
                physics: const AlwaysScrollableScrollPhysics(),
                keyboardDismissBehavior:
                    ScrollViewKeyboardDismissBehavior.onDrag,
                slivers: [
                  SliverAppBar(
                    backgroundColor: AppColors.canvas,
                    scrolledUnderElevation: 0,
                    shadowColor: Colors.black26,
                    automaticallyImplyLeading: false,
                    pinned:
                        MediaQuery.sizeOf(context).height >
                        headerHeight + categoryHeight + 320,
                    toolbarHeight: headerHeight,
                    flexibleSpace: SafeArea(
                      bottom: false,
                      child: Column(
                        children: [
                          const Gap(AppSpacing.md),
                          const UserHeader(),
                          const Gap(AppSpacing.lg),
                          SearchField(
                            controller: _searchController,
                            onChanged: cubit.onSearchChanged,
                          ),
                        ],
                      ),
                    ),
                    bottom: PreferredSize(
                      preferredSize: Size.fromHeight(categoryHeight),
                      child: BlocSelector<HomeCubit, HomeState, int>(
                        selector: (state) => state.selectedCategory,
                        builder:
                            (context, selected) => FoodCategory(
                              category: HomeState.categories,
                              selectedIndex: selected,
                              onSelected: cubit.selectCategory,
                            ),
                      ),
                    ),
                  ),
                  BlocBuilder<HomeCubit, HomeState>(
                    buildWhen:
                        (previous, current) =>
                            previous.isLoading != current.isLoading ||
                            previous.hasError != current.hasError ||
                            previous.products != current.products ||
                            previous.selectedCategory !=
                                current.selectedCategory ||
                            previous.favorites != current.favorites,
                    builder: (context, state) {
                      if (state.isLoading) return const _LoadingGrid();
                      final products = state.visibleProducts;
                      if (products.isNotEmpty) {
                        return _ProductGrid(
                          products: products,
                          favorites: state.favorites,
                          onFavoriteTap: cubit.toggleFavorite,
                        );
                      }
                      if (state.hasError && state.products.isEmpty) {
                        return _Message(
                          icon: Icons.cloud_off,
                          text: 'Could not load the food list',
                          onRetry: cubit.retry,
                        );
                      }
                      return const _Message(
                        icon: Icons.search_off,
                        text: 'No food found',
                      );
                    },
                  ),
                  SliverToBoxAdapter(
                    child: Gap(
                      AppSpacing.navClearance +
                          MediaQuery.paddingOf(context).bottom,
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}

/// Grid layout shared by the products and their loading skeleton.
SliverGridDelegate _gridDelegate(BuildContext context) {
  final textScaler = MediaQuery.textScalerOf(context);
  return SliverGridDelegateWithMaxCrossAxisExtent(
    maxCrossAxisExtent: 220,
    crossAxisSpacing: AppSpacing.md,
    mainAxisSpacing: AppSpacing.md,
    mainAxisExtent: 260 + (textScaler.scale(15) - 15) * 7,
  );
}

const EdgeInsets _gridPadding = EdgeInsets.all(AppSpacing.page);

class _ProductGrid extends StatelessWidget {
  const _ProductGrid({
    required this.products,
    required this.favorites,
    required this.onFavoriteTap,
  });

  final List<ProductModel> products;
  final Set<int> favorites;
  final ValueChanged<int> onFavoriteTap;

  @override
  Widget build(BuildContext context) {
    return SliverPadding(
      padding: _gridPadding,
      sliver: SliverGrid.builder(
        gridDelegate: _gridDelegate(context),
        itemCount: products.length,
        itemBuilder: (context, index) {
          final product = products[index];
          return GestureDetector(
            onTap: () {
              // Navigate to the product details view when a card is tapped
              Navigator.push(
                context,
                MaterialPageRoute(
                  builder:
                      (context) => ProductDetailsView(
                        productimage: product.image,
                        productid: product.id,
                        productPrice: product.price,
                      ),
                ),
              );
            },
            child: CardItem(
              image: product.image,
              name: product.name,
              description: product.desc,
              rating: product.rate,
              isFavorite: favorites.contains(product.id),
              onFavoriteTap: () => onFavoriteTap(product.id),
            ),
          );
        },
      ),
    );
  }
}

class _LoadingGrid extends StatelessWidget {
  const _LoadingGrid();

  @override
  Widget build(BuildContext context) {
    return SliverPadding(
      padding: _gridPadding,
      sliver: Skeletonizer.sliver(
        child: SliverGrid.builder(
          gridDelegate: _gridDelegate(context),
          itemCount: 6,
          itemBuilder:
              (context, index) => const CardItem(
                image: '',
                name: 'Loading food name',
                description: 'Loading the food description',
                rating: '4.5',
              ),
        ),
      ),
    );
  }
}

class _Message extends StatelessWidget {
  const _Message({required this.icon, required this.text, this.onRetry});

  final IconData icon;
  final String text;
  final VoidCallback? onRetry;

  @override
  Widget build(BuildContext context) {
    return SliverFillRemaining(
      hasScrollBody: false,
      child: Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(icon, size: 64, color: AppColors.primary),
            const Gap(AppSpacing.md),
            Text(
              text,
              style: const TextStyle(color: AppColors.textMuted, fontSize: 15),
            ),
            if (onRetry != null) ...[
              const Gap(AppSpacing.lg),
              ElevatedButton(onPressed: onRetry, child: const Text('Retry')),
            ],
          ],
        ),
      ),
    );
  }
}

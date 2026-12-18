import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_cubit.dart';
import 'package:flutter_application_hungray/Features/cart/cubit/cart_cubit.dart';
import 'package:flutter_application_hungray/Features/home/cubit/home_cubit.dart';
import 'package:flutter_application_hungray/Features/orderHistory/cubit/orders_cubit.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_application_hungray/Features/cart/view/CartView.dart';
import 'package:flutter_application_hungray/Features/auth/view/profile_view.dart';
import 'package:flutter_application_hungray/Features/home/views/HomeView.dart';
import 'package:flutter_application_hungray/Features/orderHistory/view/order_history_view.dart';

class Root extends StatefulWidget {
  const Root({super.key});

  @override
  State<Root> createState() => _RootState();
}

class _RootState extends State<Root> {
  late PageController cntroller;
  int currentScreen = 0;

  static const int _pageCount = 4;

  @override
  void initState() {
    super.initState();
    cntroller = PageController(initialPage: currentScreen);
  }

  @override
  void dispose() {
    cntroller.dispose();
    super.dispose();
  }

  Widget _buildPage(int index) {
    switch (index) {
      case 0:
        return MultiBlocProvider(
          providers: [
            BlocProvider(create: (_) => HomeCubit()..getProducts()),
            BlocProvider(create: (_) => ProfileCubit()..refresh(silent: true)),
          ],
          child: const HomeView(),
        );
      case 1:
        return BlocProvider(
          create: (_) => CartCubit()..fetchCart(),
          child: const CartView(),
        );
      case 2:
        return BlocProvider(
          create: (_) => OrdersCubit()..fetchOrders(),
          child: const OrderHistoryView(),
        );
      case 3:
      default:
        return BlocProvider(
          create: (_) => ProfileCubit()..load(),
          child: const ProfileView(),
        );
    }
  }

  void _onTapNavItem(int index) {
    cntroller.animateToPage(
      index,
      duration: const Duration(milliseconds: 300),
      curve: Curves.easeInOut,
    );
    setState(() => currentScreen = index);
  }

  Widget _buildNavItem({
    required int index,
    required IconData icon,
    required IconData selectedIcon,
    required String label,
  }) {
    final bool selected = currentScreen == index;
    final color = selected ? AppColors.primary : AppColors.textMuted;

    return Expanded(
      child: Semantics(
        button: true,
        selected: selected,
        child: GestureDetector(
          behavior: HitTestBehavior.opaque,
          onTap: () => _onTapNavItem(index),
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              AnimatedContainer(
                duration: const Duration(milliseconds: 250),
                curve: Curves.easeInOut,
                width: 56,
                height: 32,
                decoration: BoxDecoration(
                  color: selected ? AppColors.primary : Colors.transparent,
                  borderRadius: BorderRadius.circular(AppRadius.pill),
                ),
                child: Icon(
                  selected ? selectedIcon : icon,
                  color: selected ? AppColors.accent : color,
                  size: 22,
                ),
              ),
              const SizedBox(height: 4),
              Text(
                label,
                maxLines: 1,
                // The bar has a fixed height, so limit very large system fonts.
                textScaler: MediaQuery.textScalerOf(
                  context,
                ).clamp(maxScaleFactor: 1.2),
                style: TextStyle(
                  fontSize: 12,
                  fontWeight: selected ? FontWeight.w700 : FontWeight.w500,
                  color: color,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Stack(
        children: [
          PageView.custom(
            controller: cntroller,
            physics: const NeverScrollableScrollPhysics(),
            childrenDelegate: SliverChildBuilderDelegate(
              (context, index) => _buildPage(index),
              childCount: _pageCount,
            ),
          ),
          Positioned(
            left: AppSpacing.lg,
            right: AppSpacing.lg,
            bottom: AppSpacing.md,
            child: SafeArea(
              top: false,
              child: Container(
                height: 70,
                padding: const EdgeInsets.symmetric(horizontal: AppSpacing.sm),
                decoration: const BoxDecoration(
                  color: AppColors.surface,
                  borderRadius: BorderRadius.all(
                    Radius.circular(AppRadius.pill),
                  ),
                  boxShadow: [
                    BoxShadow(
                      color: Color(0x1C10382A),
                      blurRadius: 20,
                      offset: Offset(0, 4),
                    ),
                  ],
                ),
                child: Row(
                  children: [
                    _buildNavItem(
                      index: 0,
                      icon: CupertinoIcons.home,
                      selectedIcon: CupertinoIcons.house_fill,
                      label: 'Home',
                    ),
                    _buildNavItem(
                      index: 1,
                      icon: CupertinoIcons.cart,
                      selectedIcon: CupertinoIcons.cart_fill,
                      label: 'Cart',
                    ),
                    _buildNavItem(
                      index: 2,
                      icon: Icons.receipt_long_outlined,
                      selectedIcon: Icons.receipt_long,
                      label: 'History',
                    ),
                    _buildNavItem(
                      index: 3,
                      icon: CupertinoIcons.person,
                      selectedIcon: CupertinoIcons.person_fill,
                      label: 'Profile',
                    ),
                  ],
                ),
              ),
            ),
          ),
        ],
      ),
    );
  }
}

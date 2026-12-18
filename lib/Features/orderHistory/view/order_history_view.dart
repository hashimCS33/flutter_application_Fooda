import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:skeletonizer/skeletonizer.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Features/orderHistory/cubit/orders_cubit.dart';
import 'package:flutter_application_hungray/Features/orderHistory/cubit/orders_states.dart';
import 'package:flutter_application_hungray/shared/custom_button.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';

class OrderHistoryView extends StatelessWidget {
  const OrderHistoryView({super.key});

  @override
  Widget build(BuildContext context) {
    return BlocListener<OrdersCubit, OrdersState>(
      listenWhen: (p, c) => c.message != null,
      listener: (context, state) {
        ScaffoldMessenger.of(context).showSnackBar(
          CustomSnackBar(state.message!, bottom: AppSpacing.navClearance),
        );
      },
      child: _buildBody(context),
    );
  }

  Widget _buildBody(BuildContext context) {
    final state = context.watch<OrdersCubit>().state;
    final isLoading = state.isLoading;
    final orders = state.orders;
    Future<void> fetchOrders() => context.read<OrdersCubit>().fetchOrders();
    return Scaffold(
      appBar: AppBar(
        automaticallyImplyLeading: false,
        title: const Text('Order history'),
      ),
      body: Builder(
        builder: (_) {
          if (isLoading) {
            return Skeletonizer(
              child: ListView(
                padding: const EdgeInsets.all(20),
                children: [
                  for (int i = 0; i < 3; i++)
                    const Padding(
                      padding: EdgeInsets.only(bottom: 12),
                      child: Card(
                        child: Padding(
                          padding: EdgeInsets.all(20),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Bone.text(words: 2),
                              Gap(16),
                              Bone.square(size: 64),
                              Gap(16),
                              Bone.text(words: 3),
                            ],
                          ),
                        ),
                      ),
                    ),
                ],
              ),
            );
          }
          if (orders.isEmpty) {
            final failed = state.message != null;
            return RefreshIndicator(
              onRefresh: fetchOrders,
              child: CustomScrollView(
                physics: const AlwaysScrollableScrollPhysics(),
                slivers: [
                  SliverFillRemaining(
                    hasScrollBody: false,
                    child: Padding(
                      padding: const EdgeInsets.fromLTRB(20, 24, 20, 96),
                      child: Column(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          CircleAvatar(
                            radius: 36,
                            backgroundColor: AppColors.chip,
                            child: Icon(
                              failed
                                  ? Icons.cloud_off_rounded
                                  : Icons.receipt_long_outlined,
                              size: 32,
                              color: AppColors.primary,
                            ),
                          ),
                          const Gap(16),
                          Text(
                            failed
                                ? 'Couldn’t load your orders'
                                : 'No orders yet',
                            textAlign: TextAlign.center,
                            style: const TextStyle(
                              fontWeight: FontWeight.bold,
                              fontSize: 20,
                            ),
                          ),
                          const Gap(8),
                          if (failed)
                            ElevatedButton(
                              onPressed: fetchOrders,
                              child: const Text('Retry'),
                            )
                          else
                            const Text(
                              'Your past orders will appear here.',
                              textAlign: TextAlign.center,
                              style: TextStyle(color: AppColors.textMuted),
                            ),
                        ],
                      ),
                    ),
                  ),
                ],
              ),
            );
          }
          return RefreshIndicator(
            onRefresh: fetchOrders,
            child: Padding(
              padding: EdgeInsets.symmetric(
                horizontal: ((MediaQuery.sizeOf(context).width - 600) / 2)
                    .clamp(20.0, double.infinity),
              ),
              child: ListView.builder(
                physics: const AlwaysScrollableScrollPhysics(),
                itemCount: orders.length,
                padding: const EdgeInsets.only(top: 10, bottom: 120),
                itemBuilder: (_, index) {
                  final order = orders[index];

                  return Card(
                    color: Colors.white,
                    borderOnForeground: true,
                    elevation: 0,
                    margin: const EdgeInsets.only(bottom: 15),
                    child: Padding(
                      padding: const EdgeInsets.symmetric(
                        horizontal: 16,
                        vertical: 16,
                      ),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          SizedBox(
                            width: double.infinity,
                            child: Wrap(
                              spacing: 8,
                              runSpacing: 4,
                              alignment: WrapAlignment.spaceBetween,
                              crossAxisAlignment: WrapCrossAlignment.center,
                              children: [
                                CustomText(
                                  text: 'Order #${order.id}',
                                  fontweight: FontWeight.bold,
                                ),
                                Chip(
                                  label: Text(order.status),
                                  backgroundColor: AppColors.chip,
                                  side: BorderSide.none,
                                  labelStyle: const TextStyle(
                                    color: AppColors.primary,
                                    fontWeight: FontWeight.w600,
                                    fontSize: 12,
                                  ),
                                ),
                              ],
                            ),
                          ),
                          const Gap(10),
                          for (final item in order.items)
                            Padding(
                              padding: const EdgeInsets.only(bottom: 8),
                              child: Row(
                                children: [
                                  ClipRRect(
                                    borderRadius: BorderRadius.circular(8),
                                    child: Image.network(
                                      item.image,
                                      width: 60,
                                      height: 60,
                                      fit: BoxFit.cover,
                                      errorBuilder:
                                          (_, __, ___) => Container(
                                            width: 60,
                                            height: 60,
                                            color: AppColors.placeholder,
                                          ),
                                    ),
                                  ),
                                  const Gap(12),
                                  Expanded(
                                    child: Column(
                                      crossAxisAlignment:
                                          CrossAxisAlignment.start,
                                      children: [
                                        CustomText(
                                          text: item.name,
                                          fontweight: FontWeight.bold,
                                        ),
                                        CustomText(
                                          text: 'Qty × ${item.quantity}',
                                        ),
                                        CustomText(
                                          text: '\$${item.price}',
                                          fontweight: FontWeight.bold,
                                        ),
                                      ],
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          Divider(color: AppColors.line, height: 24),
                          SizedBox(
                            width: double.infinity,
                            child: Wrap(
                              spacing: 8,
                              runSpacing: 4,
                              alignment: WrapAlignment.spaceBetween,
                              crossAxisAlignment: WrapCrossAlignment.center,
                              children: [
                                CustomText(
                                  text: 'Total',
                                  fontweight: FontWeight.bold,
                                ),
                                CustomText(
                                  text: '\$${order.total}',
                                  fontweight: FontWeight.bold,
                                ),
                              ],
                            ),
                          ),
                          const Gap(15),
                          CustomButton(
                            text: 'Order Again',
                            onPressed: () {},
                            width: double.infinity,
                            color: AppColors.chip,
                            textColor: AppColors.primary,
                          ),
                        ],
                      ),
                    ),
                  );
                },
              ),
            ),
          );
        },
      ),
    );
  }
}

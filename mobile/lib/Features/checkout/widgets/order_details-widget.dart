import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:gap/gap.dart';

class OrderDetailsWidget extends StatelessWidget {
  const OrderDetailsWidget({
    super.key,
    required this.order,
    required this.taxes,
    required this.deliveryFees,
    required this.total,
    required this.estimatedTime,
  });
  final String order, taxes, deliveryFees, total, estimatedTime;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(AppSpacing.lg),
        child: Column(
          children: [
            checkoutWidget(
              title: 'Subtotal',
              price: order,
              isBlod: false,
              isSmall: false,
            ),
            Gap(10),
            checkoutWidget(
              title: 'Taxes',
              price: taxes,
              isBlod: false,
              isSmall: false,
            ),
            Gap(10),
            checkoutWidget(
              title: 'Delivery fees',
              price: deliveryFees,
              isBlod: false,
              isSmall: false,
            ),

            Divider(height: 20),
            Gap(10),
            checkoutWidget(
              title: 'Total',
              price: total,
              isBlod: true,
              isSmall: false,
            ),
            Gap(10),
            checkoutWidget(
              title: 'Delivery estimate',
              price: estimatedTime,
              isBlod: true,
              isSmall: true,
            ),
          ],
        ),
      ),
    );
  }
}

Widget checkoutWidget({
  required String title,
  required String price,
  required bool isBlod,
  required bool isSmall,
}) {
  final style = TextStyle(
    color: isBlod ? AppColors.primary : AppColors.textMuted,
    fontSize:
        isSmall
            ? 13
            : isBlod
            ? 18
            : 15,
    fontWeight: isBlod ? FontWeight.w700 : FontWeight.w500,
  );
  return SizedBox(
    width: double.infinity,
    child: Wrap(
      alignment: WrapAlignment.spaceBetween,
      spacing: 8,
      children: [
        Text(title, style: style),
        Text(isSmall ? price : '\$$price', style: style),
      ],
    ),
  );
}

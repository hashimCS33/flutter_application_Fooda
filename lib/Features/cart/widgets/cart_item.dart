import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:gap/gap.dart';

class CartItem extends StatelessWidget {
  const CartItem({
    super.key,
    required this.image,
    required this.text,
    required this.desc,
    required this.onAdd,
    required this.onMins,
    required this.onRemoveItem,
    required this.num,
    this.spicy,
  });
  final String image, text, desc;
  final VoidCallback onAdd;
  final VoidCallback onMins;
  final VoidCallback onRemoveItem;
  final int num;
  final double? spicy;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(AppSpacing.md),
        child: Column(
          children: [
            Row(
              children: [
                ClipRRect(
                  borderRadius: BorderRadius.circular(AppRadius.image),
                  child: Image.network(
                    image,
                    width: 76,
                    height: 76,
                    fit: BoxFit.cover,
                    errorBuilder:
                        (_, error, stack) => const ColoredBox(
                          color: AppColors.placeholder,
                          child: SizedBox.square(
                            dimension: 76,
                            child: Icon(
                              Icons.fastfood_outlined,
                              color: AppColors.textMuted,
                            ),
                          ),
                        ),
                  ),
                ),
                const Gap(AppSpacing.md),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      CustomText(
                        text: text,
                        fontweight: FontWeight.w700,
                        fontsize: 15,
                      ),
                      const Gap(4),
                      CustomText(
                        text: desc,
                        fontsize: 12,
                        color: AppColors.textMuted,
                      ),
                      if (spicy != null) ...[
                        const Gap(4),
                        CustomText(
                          text: 'Spicy: ${(spicy! * 100).round()}%',
                          fontsize: 12,
                          color: AppColors.danger,
                        ),
                      ],
                    ],
                  ),
                ),
              ],
            ),
            const Gap(AppSpacing.md),
            const Divider(),
            const Gap(AppSpacing.sm),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                IconButton(
                  tooltip: 'Remove $text',
                  onPressed: onRemoveItem,
                  color: AppColors.danger,
                  icon: const Icon(Icons.delete_outline_rounded),
                ),
                Flexible(
                  child: DecoratedBox(
                    decoration: BoxDecoration(
                      color: AppColors.chip,
                      borderRadius: BorderRadius.circular(AppRadius.pill),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        IconButton(
                          tooltip: 'Decrease quantity',
                          onPressed: onMins,
                          color: AppColors.primary,
                          icon: const Icon(CupertinoIcons.minus, size: 18),
                        ),
                        Flexible(
                          child: Padding(
                            padding: const EdgeInsets.symmetric(horizontal: 6),
                            child: Text(
                              '$num',
                              style: const TextStyle(
                                fontWeight: FontWeight.bold,
                                fontSize: 16,
                              ),
                            ),
                          ),
                        ),
                        IconButton(
                          tooltip: 'Increase quantity',
                          onPressed: onAdd,
                          color: AppColors.primary,
                          icon: const Icon(CupertinoIcons.add, size: 18),
                        ),
                      ],
                    ),
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}

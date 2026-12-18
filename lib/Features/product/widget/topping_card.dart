import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:gap/gap.dart';

class ToppingCard extends StatelessWidget {
  final String title;
  final String imageurl;
  final VoidCallback onAddTap;
  final bool selected;

  const ToppingCard({
    super.key,
    required this.title,
    required this.imageurl,
    required this.onAddTap,
    this.selected = false,
  });

  @override
  Widget build(BuildContext context) {
    const fallback = Icon(Icons.fastfood, color: AppColors.textMuted, size: 40);
    return GestureDetector(
      onTap: onAddTap,
      child: AnimatedContainer(
        duration: const Duration(milliseconds: 200),
        width: 136,
        padding: const EdgeInsets.all(10),
        decoration: BoxDecoration(
          color: selected ? AppColors.chip : AppColors.surface,
          borderRadius: BorderRadius.circular(AppRadius.card),
          border: Border.all(
            color: selected ? AppColors.primary : AppColors.line,
            width: selected ? 2 : 1,
          ),
          boxShadow: AppShadows.soft,
        ),
        child: Column(
          children: [
            Expanded(
              child:
                  imageurl.isEmpty
                      ? fallback
                      : Image.network(
                        imageurl,
                        fit: BoxFit.contain,
                        cacheHeight:
                            (90 * MediaQuery.devicePixelRatioOf(context))
                                .round(),
                        errorBuilder: (context, error, stack) => fallback,
                      ),
            ),
            const Gap(AppSpacing.sm),
            Row(
              children: [
                Expanded(
                  child: CustomText(
                    text: title,
                    color: AppColors.textPrimary,
                    fontweight: FontWeight.w500,
                    fontsize: 14,
                    maxLines: 2,
                  ),
                ),
                Icon(
                  selected ? Icons.check_circle : Icons.add_circle_outline,
                  color: AppColors.primary,
                  size: 20,
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}

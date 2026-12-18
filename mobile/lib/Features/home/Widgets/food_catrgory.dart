import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';

class FoodCategory extends StatelessWidget {
  const FoodCategory({
    super.key,
    required this.category,
    required this.selectedIndex,
    this.onSelected,
  });
  final int selectedIndex;
  final List<String> category;
  final ValueChanged<int>? onSelected;

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      padding: const EdgeInsets.fromLTRB(
        AppSpacing.page,
        AppSpacing.sm,
        AppSpacing.sm,
        AppSpacing.md,
      ),
      child: Row(
        children: List.generate(category.length, (index) {
          final isSelected = selectedIndex == index;
          return Semantics(
            button: true,
            selected: isSelected,
            child: GestureDetector(
              onTap: () => onSelected?.call(index),
              child: AnimatedContainer(
                duration: const Duration(milliseconds: 200),
                margin: const EdgeInsets.only(right: AppSpacing.sm),
                padding: const EdgeInsets.symmetric(
                  vertical: 8,
                  horizontal: 20,
                ),
                decoration: BoxDecoration(
                  color: isSelected ? AppColors.primary : AppColors.chip,
                  borderRadius: BorderRadius.circular(AppRadius.pill),
                ),
                child: CustomText(
                  text: category[index],
                  color: isSelected ? Colors.white : AppColors.textPrimary,
                  fontweight: FontWeight.w600,
                  fontsize: 16,
                ),
              ),
            ),
          );
        }),
      ),
    );
  }
}

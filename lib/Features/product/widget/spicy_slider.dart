import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:gap/gap.dart';

class SpicySlider extends StatelessWidget {
  const SpicySlider({
    super.key,
    required this.productimage,
    required double sliderValue,
    required ValueChanged<double> onSliderChanged,
  }) : value = sliderValue,
       _onChanged = onSliderChanged;

  final String productimage;

  final double value;
  final ValueChanged<double> _onChanged;

  static const double _imageHeight = 240;

  @override
  Widget build(BuildContext context) {
    const placeholder = ColoredBox(
      color: AppColors.placeholder,
      child: Center(
        child: Icon(Icons.fastfood, size: 56, color: AppColors.textMuted),
      ),
    );
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.page),
      child: Column(
        children: [
          ClipRRect(
            borderRadius: BorderRadius.circular(AppRadius.card),
            child: SizedBox(
              height: _imageHeight,
              width: double.infinity,
              child:
                  productimage.isEmpty
                      ? placeholder
                      : Image.network(
                        productimage,
                        fit: BoxFit.contain,
                        cacheHeight:
                            (_imageHeight *
                                    MediaQuery.devicePixelRatioOf(context))
                                .round(),
                        frameBuilder:
                            (context, child, frame, sync) =>
                                sync || frame != null ? child : placeholder,
                        errorBuilder: (context, error, stack) => placeholder,
                      ),
            ),
          ),
          const Gap(AppSpacing.md),
          const CustomText(
            text: 'Spice level',
            fontweight: FontWeight.bold,
            color: AppColors.textPrimary,
            fontsize: 20,
            maxLines: 5,
          ),
          const Gap(AppSpacing.sm),
          Slider(
            value: value,
            onChanged: _onChanged,
            inactiveColor: AppColors.line,
            activeColor: AppColors.primary,
          ),
          const Padding(
            padding: EdgeInsets.symmetric(horizontal: AppSpacing.page),
            child: Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [Text('Mild'), Text('Hot')],
            ),
          ),
        ],
      ),
    );
  }
}

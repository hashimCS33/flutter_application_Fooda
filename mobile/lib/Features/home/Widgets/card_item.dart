import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:gap/gap.dart';

class CardItem extends StatelessWidget {
  const CardItem({
    super.key,
    required this.image,
    required this.name,
    required this.description,
    required this.rating,
    this.isFavorite = false,
    this.onFavoriteTap,
  });

  final String image;
  final String name;
  final String description;
  final String rating;
  final bool isFavorite;
  final VoidCallback? onFavoriteTap;

  @override
  Widget build(BuildContext context) {
    return Container(
      decoration: const BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.all(Radius.circular(AppRadius.card)),
        boxShadow: AppShadows.soft,
      ),
      padding: const EdgeInsets.all(10),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // The image takes the remaining height, so long names never overflow.
          Expanded(
            child: ClipRRect(
              borderRadius: BorderRadius.circular(AppRadius.image),
              child: SizedBox(width: double.infinity, child: _buildImage()),
            ),
          ),
          const Gap(AppSpacing.sm),
          CustomText(
            text: name,
            fontweight: FontWeight.w700,
            fontsize: 15,
            color: AppColors.primary,
            maxLines: 2,
          ),
          const Gap(2),
          CustomText(
            text: description,
            fontweight: FontWeight.w400,
            fontsize: 12,
            color: AppColors.textMuted,
            maxLines: 2,
          ),
          const Gap(AppSpacing.sm),
          Row(
            children: [
              const Icon(Icons.star_rounded, color: AppColors.star, size: 20),
              const Gap(4),
              Expanded(
                child: CustomText(
                  text: rating,
                  fontweight: FontWeight.w600,
                  fontsize: 15,
                  color: AppColors.primary,
                  maxLines: 1,
                ),
              ),
              IconButton(
                tooltip:
                    isFavorite ? 'Remove from favorites' : 'Add to favorites',
                isSelected: isFavorite,
                onPressed: onFavoriteTap,
                icon: Icon(
                  isFavorite
                      ? Icons.favorite_rounded
                      : Icons.favorite_border_rounded,
                  color: isFavorite ? AppColors.danger : AppColors.primary,
                  size: 22,
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildImage() {
    if (image.isEmpty) return const _ImagePlaceholder(Icons.fastfood);

    return LayoutBuilder(
      builder: (context, constraints) {
        final pixelRatio = MediaQuery.devicePixelRatioOf(context);
        return Image.network(
          image,
          fit: BoxFit.cover,
          height: constraints.maxHeight,
          // Decode close to the displayed size to save memory.
          cacheWidth: (constraints.maxWidth * pixelRatio).round(),
          frameBuilder: (context, child, frame, wasSynchronouslyLoaded) {
            if (wasSynchronouslyLoaded || frame != null) return child;
            return const _ImagePlaceholder(Icons.fastfood);
          },
          errorBuilder:
              (context, error, stackTrace) =>
                  const _ImagePlaceholder(Icons.broken_image),
        );
      },
    );
  }
}

class _ImagePlaceholder extends StatelessWidget {
  const _ImagePlaceholder(this.icon);

  final IconData icon;

  @override
  Widget build(BuildContext context) {
    return ColoredBox(
      color: AppColors.placeholder,
      child: Center(child: Icon(icon, color: AppColors.textMuted)),
    );
  }
}

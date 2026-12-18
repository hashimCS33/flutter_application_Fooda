import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_cubit.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';

class UserHeader extends StatelessWidget {
  const UserHeader({super.key});

  static const double _avatarRadius = 26;

  @override
  Widget build(BuildContext context) {
    final (name, imageUrl) = context.select<ProfileCubit, (String?, String?)>(
      (c) => (c.state.user?.name, c.state.user?.imageUrl),
    );
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.page),
      child: Row(
        children: [
          Expanded(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  'Hello, ${name ?? 'User'}',
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: const TextStyle(
                    color: AppColors.textPrimary,
                    fontWeight: FontWeight.bold,
                    letterSpacing: -0.6,
                    fontSize: 24,
                  ),
                ),
                const Gap(4),
                CustomText(
                  text: 'What are you craving?',
                  color: AppColors.textMuted,
                  fontweight: FontWeight.w500,
                  fontsize: 14,
                  maxLines: 1,
                ),
              ],
            ),
          ),
          const Gap(AppSpacing.md),
          CircleAvatar(
            radius: _avatarRadius,
            backgroundColor: AppColors.primary,
            child: ClipOval(
              child: SizedBox.square(
                dimension: (_avatarRadius - 2) * 2,
                child: _avatarImage(context, imageUrl),
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _avatarImage(BuildContext context, String? imageUrl) {
    const fallback = ColoredBox(
      color: AppColors.placeholder,
      child: Icon(Icons.person, size: 32, color: AppColors.primary),
    );
    if (imageUrl == null || imageUrl.isEmpty) return fallback;

    return Image.network(
      imageUrl,
      fit: BoxFit.cover,
      cacheWidth:
          (_avatarRadius * 2 * MediaQuery.devicePixelRatioOf(context)).round(),
      errorBuilder: (context, error, stackTrace) => fallback,
    );
  }
}

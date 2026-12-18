import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';

class SearchField extends StatelessWidget {
  const SearchField({super.key, this.controller, this.onChanged});

  final TextEditingController? controller;
  final ValueChanged<String>? onChanged;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.page),
      child: DecoratedBox(
        decoration: const BoxDecoration(
          borderRadius: BorderRadius.all(Radius.circular(AppRadius.card)),
          boxShadow: AppShadows.soft,
        ),
        child: TextField(
          controller: controller,
          onChanged: onChanged,
          textInputAction: TextInputAction.search,
          decoration: InputDecoration(
            hintText: 'Search for food',
            prefixIcon: const Icon(Icons.search, color: AppColors.textMuted),
            suffixIcon:
                controller == null
                    ? null
                    : ValueListenableBuilder<TextEditingValue>(
                      valueListenable: controller!,
                      builder:
                          (context, value, _) =>
                              value.text.isEmpty
                                  ? const SizedBox.shrink()
                                  : IconButton(
                                    tooltip: "Clear search",
                                    icon: const Icon(
                                      Icons.clear,
                                      color: AppColors.textMuted,
                                    ),
                                    onPressed: () {
                                      controller!.clear();
                                      onChanged?.call('');
                                    },
                                  ),
                    ),
            filled: true,
            fillColor: AppColors.surface,
            enabledBorder: const OutlineInputBorder(
              borderRadius: BorderRadius.all(Radius.circular(AppRadius.card)),
              borderSide: BorderSide(color: AppColors.line),
            ),
            focusedBorder: const OutlineInputBorder(
              borderRadius: BorderRadius.all(Radius.circular(AppRadius.card)),
              borderSide: BorderSide(color: AppColors.primary, width: 1.5),
            ),
          ),
        ),
      ),
    );
  }
}

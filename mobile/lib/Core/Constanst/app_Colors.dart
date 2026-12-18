import 'package:flutter/material.dart';

class AppColors {
  static const Color primary = Color(0xFF104838);
  static const Color canvas = Color(0xFFF7F8F4);
  static const Color line = Color(0xFFD7E0D9);
  static const Color danger = Color(0xFFA33032);
  static const Color accent = Color(0xFFFFCE78);
  static const Color surface = Colors.white;
  static const Color chip = Color(0xFFE4EFE7);
  static const Color textPrimary = Color(0xFF172C24);
  static const Color textMuted = Color(0xFF56685F);
  static const Color placeholder = Color(0xFFEAEDE7);
  static const Color star = Color(0xFFE69218);
}

class AppSpacing {
  static const double sm = 8;
  static const double md = 12;
  static const double lg = 16;
  static const double page = 20;

  /// Room left under scrolling content for the floating navigation bar.
  static const double navClearance = 96;
}

class AppRadius {
  static const double card = 16;
  static const double image = 12;
  static const double pill = 30;
}

class AppShadows {
  static const List<BoxShadow> soft = [
    BoxShadow(color: Color(0x1010382A), blurRadius: 10, offset: Offset(0, 3)),
  ];
}
